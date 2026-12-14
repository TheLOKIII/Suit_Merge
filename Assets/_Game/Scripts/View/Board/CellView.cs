using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Model;
using SuitMerge.View.Animation;
using SuitMerge.View.Cards;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Board
{
    /// <summary>Lớp phủ màu trên ô (bước 1.4).</summary>
    public enum CellZone
    {
        None,
        /// <summary>♠: ô trong vùng 3×3 sẽ bị dọn — đỏ.</summary>
        Danger,
        /// <summary>♣: ô sẽ sinh lá — xanh dương.</summary>
        Spawn
    }

    /// <summary>
    /// Một ô bàn: nền (trống / khóa) + 1 lá bài (có thể ẩn)
    /// + lớp sáng khi lá đang lơ lửng phía trên + quầng sáng vàng khi lá trong ô sắp merge.
    /// Bước 4.5: có FxTheme (ảnh overlay Figma 177:410) thì dùng overlay Figma — Valid / MergeGlow / SpadeClear /
    /// ClubSpawn / Hint / Invalid, nằm TRÊN lá; chưa có ảnh thì giữ cách vẽ cũ (bước 2.5 / 1.4).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class CellView : MonoBehaviour
    {
        private static readonly Color HighlightColor = new Color(1f, 1f, 1f, 0.25f);
        private static readonly Color GlowColor = new Color32(0xF6, 0xD4, 0x77, 0xFF);
        private const float GlowScale = 224f / 200f; // ảnh bóng lá to hơn lá 12%
        private const float GlowPulseSpeed = 6f;
        private const float GlowMinAlpha = 0.45f;
        private const float GlowMaxAlpha = 0.95f;

        [SerializeField] private Image background;
        [SerializeField] private Sprite emptySprite;
        [SerializeField] private Sprite lockedSprite;

        /// <summary>Bước K3b: ảnh ô trống / ô khoá của theme màn chơi (null = dùng ảnh gán sẵn trong prefab).</summary>
        public static Sprite SkinEmpty { get; set; }
        public static Sprite SkinLocked { get; set; }
        /// <summary>Bước E1: ảnh Đá theo HP của theme màn chơi (chỉ số 0 = HP1, 1 = HP2, 2 = HP3). Rỗng = không vẽ đá.</summary>
        public static Sprite[] SkinStones { get; set; } = System.Array.Empty<Sprite>();

        /// <summary>Ảnh đá HP <paramref name="hp"/> (1–3) của theme đang dùng; null nếu chưa có.</summary>
        public static Sprite StoneSprite(int hp)
        {
            if (SkinStones == null || SkinStones.Length == 0 || hp <= 0) return null;
            return SkinStones[Mathf.Clamp(hp, 1, SkinStones.Length) - 1];
        }

        private Image _stone;
        [SerializeField] private CardView cardView;

        // ---------- Bước E4: Ô ấn ----------
        /// <summary>Sàn ô ấn theo theme: H, D, C, S.</summary>
        public static Sprite[] SkinSigils { get; set; } = System.Array.Empty<Sprite>();
        /// <summary>Icon chất trắng (tô màu theo chất): H, D, C, S.</summary>
        public static Sprite[] SigilGlyphs { get; set; } = System.Array.Empty<Sprite>();
        public static Sprite SigilDisc { get; set; }
        public static Sprite SigilGlow { get; set; }

        /// <summary>Màu sáng của ấn theo chất (mô phỏng 02/12: đọc rõ trên nền ô cả 3 theme).</summary>
        public static Color SigilColor(Suit suit)
        {
            switch (suit)
            {
                case Suit.Heart: return new Color32(0xFF, 0x8F, 0xA0, 0xFF);
                case Suit.Diamond: return new Color32(0xFF, 0xC2, 0x66, 0xFF);
                case Suit.Club: return new Color32(0x8F, 0xE8, 0xA8, 0xFF);
                case Suit.Spade: return new Color32(0xB4, 0xBE, 0xFF, 0xFF);
                default: return Color.white;
            }
        }

        private static int SigilIndex(Suit suit) =>
            suit == Suit.Heart ? 0 : suit == Suit.Diamond ? 1 : suit == Suit.Club ? 2 : suit == Suit.Spade ? 3 : -1;

        private static Sprite Pick(Sprite[] list, Suit suit)
        {
            int i = SigilIndex(suit);
            return list != null && i >= 0 && i < list.Length ? list[i] : null;
        }

        /// <summary>Icon chất trắng của ấn (nguồn bay về mục tiêu).</summary>
        public static Sprite SigilGlyph(Suit suit) => Pick(SigilGlyphs, suit);

        private const float SigilGlyphSize = 0.46f;
        private const float SigilGlowSize = 0.9f;
        private const float SigilGlowAlpha = 0.55f;
        private const float BadgeSize = 0.32f;
        private Suit _sigil = Suit.None;
        private Image _sigilFloor, _sigilGlowImg, _sigilGlyph;
        private SigilBreath _sigilBreath;
        private RectTransform _badge;
        private Image _badgeRing, _badgeInner, _badgeGlyph;

        /// <summary>Chất ô ấn đang vẽ (Suit.None = không có ấn).</summary>
        public Suit Sigil => _sigil;

        // Bước 1.4 — lớp phủ vùng hiệu ứng chất (nằm TRÊN lá để thấy được cả khi ô có lá)
        private static readonly Color DangerColor = new Color32(0xD8, 0x48, 0x3F, 0xFF); // token đỏ (nút Trash)
        private static readonly Color SpawnColor = new Color32(0x4F, 0xA3, 0xF7, 0xFF);  // xanh dương
        private const float ZoneMinAlpha = 0.35f;
        private const float ZoneMaxAlpha = 0.7f;

        private Image _highlight;
        private Image _zone;
        private CellZone _zoneKind;
        private Coroutine _zoneRoutine;
        private Image _glow;
        private Coroutine _glowRoutine;

        // Bước 4.5 — overlay Figma
        private enum Overlay { Valid, Merge, Spade, Club, Hint, Invalid }
        private const float FigmaOverlayScale = 240f / 200f; // ảnh 240 chừa chỗ cho quầng sáng; ô = vùng 200 ở giữa
        private const float FigmaPulseMin = 0.55f;
        private FxTheme _fxTheme;
        private readonly Dictionary<Overlay, Image> _figma = new Dictionary<Overlay, Image>();
        private readonly Dictionary<Overlay, Coroutine> _figmaPulse = new Dictionary<Overlay, Coroutine>();

        public CellPos Pos { get; private set; }
        public CardView CardView => cardView;
        public RectTransform RectTransform => (RectTransform)transform;

        /// <summary>Toạ độ thế giới của tâm ô.</summary>
        public Vector3 CenterWorld => RectTransform.TransformPoint(RectTransform.rect.center);

        public void Init(CellPos pos)
        {
            Pos = pos;
            name = $"Cell {pos.Row},{pos.Col}";
        }

        /// <summary>Ảnh overlay Figma (null = dùng cách vẽ cũ).</summary>
        public void SetFxTheme(FxTheme theme) => _fxTheme = theme;

        /// <summary>Vẽ ô theo dữ liệu Core: ô không tồn tại → khóa; có lá → hiện lá.</summary>
        public void Render(Cell cell)
        {
            bool locked = cell == null || !cell.Exists;
            background.sprite = locked ? (SkinLocked != null ? SkinLocked : lockedSprite) : (SkinEmpty != null ? SkinEmpty : emptySprite);
            // 27/11 (Trọng): ô không đặt được thì không vẽ gì — bàn chỉ hiện ô chơi được.
            background.enabled = !locked;
            ShowSigil(locked ? Suit.None : cell.Sigil);
            ShowCard(locked ? null : cell.Card);
            ShowStone(locked ? 0 : cell.StoneHp);
        }

        /// <summary>
        /// Bước E4: vẽ ô ấn <paramref name="suit"/> (None = bỏ): sàn ấn của theme + quầng sáng màu chất "thở" chậm +
        /// icon chất sáng màu ở giữa. Lá nằm trên thì có huy hiệu tròn ở góc dưới-trái lá.
        /// </summary>
        public void ShowSigil(Suit suit)
        {
            _sigil = suit;
            Sprite floor = Pick(SkinSigils, suit);
            bool on = suit != Suit.None && (floor != null || SigilGlyph(suit) != null);
            if (!on)
            {
                if (_sigilFloor != null)
                {
                    _sigilFloor.gameObject.SetActive(false);
                    _sigilGlowImg.gameObject.SetActive(false);
                    _sigilGlyph.gameObject.SetActive(false);
                }
                UpdateSigilBadge();
                return;
            }
            if (_sigilFloor == null)
            {
                _sigilFloor = CreateOverlay("SigilFloor", null, Color.white, 1f);
                _sigilFloor.preserveAspect = true;
                _sigilGlowImg = CreateOverlay("SigilGlow", null, Color.white, SigilGlowSize);
                _sigilGlyph = CreateOverlay("SigilGlyph", null, Color.white, SigilGlyphSize);
                _sigilGlyph.preserveAspect = true;
                _sigilBreath = _sigilGlowImg.gameObject.AddComponent<SigilBreath>();
            }
            EnsureSigilBelowCard();
            Color col = SigilColor(suit);
            _sigilFloor.sprite = floor;
            _sigilFloor.enabled = floor != null;
            _sigilFloor.color = Color.white;
            _sigilGlowImg.sprite = SigilGlow;
            _sigilGlowImg.enabled = SigilGlow != null;
            _sigilGlowImg.rectTransform.localScale = Vector3.one;
            if (_sigilBreath != null) _sigilBreath.enabled = true;
            _sigilBreath.Setup(_sigilGlowImg, _sigilGlyph, col, SigilGlowAlpha, Pos.Row * 0.7f + Pos.Col * 1.3f);
            _sigilGlyph.sprite = SigilGlyph(suit);
            _sigilGlyph.enabled = _sigilGlyph.sprite != null;
            _sigilGlyph.color = col;
            _sigilGlyph.rectTransform.localScale = Vector3.one;
            _sigilFloor.gameObject.SetActive(true);
            _sigilGlowImg.gameObject.SetActive(true);
            _sigilGlyph.gameObject.SetActive(true);
            UpdateSigilBadge();
        }

        /// <summary>Kéo lá: ô ấn này sẽ kích hoạt → quầng sáng mạnh + icon nhấp nháy.</summary>
        public void SetSigilPreview(bool on)
        {
            if (_sigilBreath != null) _sigilBreath.Boost = on;
        }

        /// <summary>
        /// Ấn kích hoạt: icon phồng 1.6 + quầng sáng bừng → mờ dần (sàn ấn cũng mờ) → ô thường. Trả về khi tắt hẳn.
        /// </summary>
        public System.Collections.IEnumerator PlaySigilConsume(float duration)
        {
            if (_sigilFloor == null || !_sigilFloor.gameObject.activeSelf) { ShowSigil(Suit.None); yield break; }
            Suit suit = _sigil;
            _sigil = Suit.None;
            UpdateSigilBadge();
            if (_sigilBreath != null) _sigilBreath.enabled = false;
            Color col = SigilColor(suit);
            RectTransform glyph = _sigilGlyph.rectTransform, glow = _sigilGlowImg.rectTransform;
            _sigilGlyph.transform.SetAsLastSibling(); // icon nổi trên lá trong lúc sáng
            _sigilGlowImg.transform.SetSiblingIndex(_sigilGlyph.transform.GetSiblingIndex());
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                float pop = k < 0.35f ? Mathf.Lerp(1f, 1.6f, k / 0.35f) : Mathf.Lerp(1.6f, 1.9f, (k - 0.35f) / 0.65f);
                float a = k < 0.35f ? 1f : 1f - (k - 0.35f) / 0.65f;
                glyph.localScale = Vector3.one * pop;
                glow.localScale = Vector3.one * Mathf.Lerp(1f, 1.8f, k);
                _sigilGlyph.color = new Color(col.r, col.g, col.b, a);
                _sigilGlowImg.color = new Color(col.r, col.g, col.b, (k < 0.35f ? Mathf.Lerp(SigilGlowAlpha, 1f, k / 0.35f) : a));
                _sigilFloor.color = new Color(1f, 1f, 1f, 1f - k);
                yield return null;
            }
            glyph.localScale = glow.localScale = Vector3.one;
            EnsureSigilBelowCard();
            if (_sigilBreath != null) _sigilBreath.enabled = true;
            ShowSigil(Suit.None);
        }

        /// <summary>Huy hiệu tròn góc dưới-trái lá khi lá nằm trên ô ấn (bạn chốt 02/12).</summary>
        private void UpdateSigilBadge()
        {
            bool show = _sigil != Suit.None && cardView != null && cardView.gameObject.activeSelf && cardView.Card != null
                && SigilDisc != null;
            if (!show)
            {
                if (_badge != null) _badge.gameObject.SetActive(false);
                return;
            }
            if (_badge == null)
            {
                var go = new GameObject("SigilBadge", typeof(RectTransform)) { layer = gameObject.layer };
                _badge = (RectTransform)go.transform;
                _badge.SetParent(cardView.transform, false);
                _badge.anchorMin = new Vector2(-0.02f, -0.02f);
                _badge.anchorMax = new Vector2(-0.02f + BadgeSize, -0.02f + BadgeSize);
                _badge.offsetMin = _badge.offsetMax = Vector2.zero;
                _badgeRing = BadgePart("Ring", 0f);
                _badgeInner = BadgePart("Inner", 0.09f);
                _badgeGlyph = BadgePart("Glyph", 0.21f);
                _badgeGlyph.preserveAspect = true;
            }
            Color col = SigilColor(_sigil);
            _badgeRing.sprite = SigilDisc;
            _badgeRing.color = col;
            _badgeInner.sprite = SigilDisc;
            _badgeInner.color = new Color32(0x1C, 0x14, 0x28, 0xEB);
            _badgeGlyph.sprite = SigilGlyph(_sigil);
            _badgeGlyph.enabled = _badgeGlyph.sprite != null;
            _badgeGlyph.color = col;
            _badge.SetAsLastSibling();
            _badge.gameObject.SetActive(true);
        }

        private Image BadgePart(string partName, float inset)
        {
            var go = new GameObject(partName, typeof(RectTransform)) { layer = gameObject.layer };
            var rt = (RectTransform)go.transform;
            rt.SetParent(_badge, false);
            rt.anchorMin = new Vector2(inset, inset);
            rt.anchorMax = new Vector2(1f - inset, 1f - inset);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Bước E1: hiện đá HP <paramref name="hp"/> (0 = ẩn) — nằm trên nền ô, dưới lá.</summary>
        public void ShowStone(int hp)
        {
            Sprite sprite = StoneSprite(hp);
            if (sprite == null)
            {
                if (_stone != null) _stone.gameObject.SetActive(false);
                return;
            }
            if (_stone == null)
            {
                _stone = CreateOverlay("Stone", sprite, Color.white, 1f);
                _stone.preserveAspect = true;
                FitStoneToCard();
            }
            _stone.transform.SetSiblingIndex(UnderCardBaseIndex());
            _stone.sprite = sprite;
            _stone.color = Color.white;
            _stone.rectTransform.localScale = Vector3.one;
            _stone.gameObject.SetActive(true);
        }

        /// <summary>
        /// Docs 14/12: ảnh đá (ô vuông bo góc, cùng khuôn ảnh Lá úp / Băng 336×352) đặt đúng khung LÁ BÀI trong ô —
        /// thêm 5 % chiều cao phía dưới cho phần đáy dày, giống ảnh lưng lá (<c>CardView</c> "Back").
        /// </summary>
        private void FitStoneToCard()
        {
            if (_stone == null || cardView == null) return;
            var card = (RectTransform)cardView.transform;
            Vector2 min = card.anchorMin, max = card.anchorMax;
            float h = max.y - min.y;
            RectTransform rt = _stone.rectTransform;
            rt.anchorMin = new Vector2(min.x, min.y - 0.05f * h);
            rt.anchorMax = max;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>Ảnh đá đang hiện (cho hiệu ứng rung / vỡ); null nếu ô không có đá.</summary>
        public RectTransform StoneRect => _stone != null && _stone.gameObject.activeSelf ? _stone.rectTransform : null;

        /// <summary>Hiện lá (null = ẩn) mà không cần dữ liệu Core — dùng khi phát animation.</summary>
        public void ShowCard(Card card)
        {
            cardView.SetCard(card);
            cardView.transform.localScale = Vector3.one;
            UpdateSigilBadge(); // bước E4
        }

        /// <summary>Bật/tắt lớp sáng mờ (ô trống mà lá đang kéo nằm phía trên).</summary>
        public void SetHighlight(bool on)
        {
            if (!on) StopBump();
            if (SetFigma(Overlay.Valid, on, pulse: false)) return;
            // Dùng ảnh mặt lá (kem) phủ trắng 25% → ô sáng lên thật.
            // (Bản 2.4 dùng ảnh ô tím: tím × trắng vẫn là tím → gần như không thấy sáng.)
            if (on && _highlight == null)
            {
                Sprite sprite = cardView.Theme != null ? cardView.Theme.cardFace : emptySprite;
                _highlight = CreateOverlay("Highlight", sprite, HighlightColor, 1f);
            }
            if (_highlight != null) _highlight.gameObject.SetActive(on);
        }

        /// <summary>Bật/tắt quầng sáng vàng nhấp nháy quanh lá (lá sẽ merge nếu thả lá đang kéo).</summary>
        public void SetGlow(bool on)
        {
            if (SetFigma(Overlay.Merge, on, pulse: true)) return;
            if (on && _glow == null)
            {
                // Ảnh mặt lá (kem) tô vàng, to hơn lá 12% → viền vàng ấm quanh lá.
                // (Không dùng ảnh bóng: ảnh bóng màu đen, tô màu kiểu nhân thì vẫn ra đen.)
                Sprite sprite = cardView.Theme != null ? cardView.Theme.cardFace : null;
                _glow = CreateOverlay("Glow", sprite, GlowColor, GlowScale);
            }
            if (_glow == null) return;

            if (_glowRoutine != null) StopCoroutine(_glowRoutine);
            _glowRoutine = null;
            _glow.gameObject.SetActive(on);
            if (on && isActiveAndEnabled) _glowRoutine = StartCoroutine(PulseGlow());
        }

        private IEnumerator PulseGlow()
        {
            float t = 0f;
            while (true)
            {
                float k = (Mathf.Sin(t * GlowPulseSpeed) + 1f) / 2f;
                Color c = GlowColor;
                c.a = Mathf.Lerp(GlowMinAlpha, GlowMaxAlpha, k);
                _glow.color = c;
                t += Time.deltaTime;
                yield return null;
            }
        }

        public CellZone Zone => _zoneKind;

        /// <summary>
        /// Phủ màu lên ô (đè lên cả lá): Danger = đỏ, Spawn = xanh dương, None = tắt.
        /// <paramref name="pulse"/> = nhấp nháy (xem trước khi kéo); false = màu đứng (lúc phát animation).
        /// </summary>
        public void SetZone(CellZone zone, bool pulse = true)
        {
            if (FigmaSprite(Overlay.Spade) != null && FigmaSprite(Overlay.Club) != null)
            {
                _zoneKind = zone;
                SetFigma(Overlay.Spade, zone == CellZone.Danger, pulse);
                SetFigma(Overlay.Club, zone == CellZone.Spawn, pulse);
                return;
            }
            if (zone != CellZone.None && _zone == null)
            {
                Sprite sprite = cardView.Theme != null ? cardView.Theme.cardFace : emptySprite;
                _zone = CreateOverlay("Zone", sprite, Color.white, 1f);
            }
            _zoneKind = zone;
            if (_zone == null) return;

            if (_zoneRoutine != null) StopCoroutine(_zoneRoutine);
            _zoneRoutine = null;
            _zone.transform.SetAsLastSibling(); // trên lá bài
            _zone.gameObject.SetActive(zone != CellZone.None);
            if (zone == CellZone.None) return;

            Color c = zone == CellZone.Danger ? DangerColor : SpawnColor;
            c.a = ZoneMaxAlpha;
            _zone.color = c;
            if (pulse && isActiveAndEnabled) _zoneRoutine = StartCoroutine(PulseZone(c));
        }

        /// <summary>Độ đậm lớp phủ (0..1) — EventPlayer dùng để làm mờ dần.</summary>
        public void SetZoneAlpha(float alpha)
        {
            if (FigmaSprite(Overlay.Spade) != null)
            {
                foreach (Overlay o in new[] { Overlay.Spade, Overlay.Club })
                    if (_figma.TryGetValue(o, out Image img) && img.gameObject.activeSelf)
                    {
                        StopPulse(o);
                        img.color = new Color(1f, 1f, 1f, alpha);
                    }
                return;
            }
            if (_zone == null || !_zone.gameObject.activeSelf) return;
            Color c = _zone.color;
            c.a = alpha * ZoneMaxAlpha;
            _zone.color = c;
        }

        private IEnumerator PulseZone(Color baseColor)
        {
            float t = 0f;
            while (true)
            {
                float k = (Mathf.Sin(t * GlowPulseSpeed) + 1f) / 2f;
                Color c = baseColor;
                c.a = Mathf.Lerp(ZoneMinAlpha, ZoneMaxAlpha, k);
                _zone.color = c;
                t += Time.deltaTime;
                yield return null;
            }
        }

        /// <summary>Bước 4.5: viền vàng nét đứt nhấp nháy — ô gợi ý của lượt tutorial (chỉ có khi FxTheme có ảnh).</summary>
        public void SetHint(bool on) => SetFigma(Overlay.Hint, on, pulse: true);

        // Animation phần 2 — ô vừa được trỏ vào nảy 1,1 → 1
        private const float BumpScale = 1.1f;
        private const float BumpDuration = 0.16f;
        private Coroutine _bump;
        private Transform _bumped;

        /// <summary>Lớp sáng của ô (đang bật) nảy 1,1 → 1 — gọi khi lá đang kéo vừa trỏ vào ô này.</summary>
        public void Bump()
        {
            Transform target = null;
            if (_figma.TryGetValue(Overlay.Valid, out Image img) && img != null && img.gameObject.activeSelf) target = img.transform;
            else if (_highlight != null && _highlight.gameObject.activeSelf) target = _highlight.transform;
            if (target == null || !isActiveAndEnabled) return;
            StopBump();
            _bumped = target;
            _bump = StartCoroutine(BumpRoutine(target));
        }

        private IEnumerator BumpRoutine(Transform target)
        {
            yield return Tween.Run(BumpDuration, k =>
            {
                if (target != null) target.localScale = Vector3.one * Mathf.LerpUnclamped(BumpScale, 1f, Ease.OutBack(k));
            });
            _bump = null;
        }

        private void StopBump()
        {
            if (_bump != null) StopCoroutine(_bump);
            _bump = null;
            if (_bumped != null) _bumped.localScale = Vector3.one;
            _bumped = null;
        }

        /// <summary>Bước 4.5: ô đang trỏ tới nhưng KHÔNG thả được (ô có lá / ô khóa / không phải ô gợi ý).</summary>
        public void SetInvalid(bool on) => SetFigma(Overlay.Invalid, on, pulse: false);

        private Sprite FigmaSprite(Overlay o)
        {
            if (_fxTheme == null) return null;
            switch (o)
            {
                case Overlay.Valid: return _fxTheme.overlayValid;
                case Overlay.Merge: return _fxTheme.overlayMerge;
                case Overlay.Spade: return _fxTheme.overlaySpade;
                case Overlay.Club: return _fxTheme.overlayClub;
                case Overlay.Hint: return _fxTheme.overlayHint;
                default: return _fxTheme.overlayInvalid;
            }
        }

        /// <summary>Bật/tắt 1 overlay Figma. Trả false nếu chưa có ảnh (để dùng cách vẽ cũ).</summary>
        private bool SetFigma(Overlay o, bool on, bool pulse)
        {
            Sprite sprite = FigmaSprite(o);
            if (sprite == null) return false;
            _figma.TryGetValue(o, out Image img);
            if (on && img == null)
            {
                img = CreateOverlay("Overlay" + o, sprite, Color.white, FigmaOverlayScale);
                _figma[o] = img;
            }
            if (img == null) return true;

            StopPulse(o);
            img.gameObject.SetActive(on);
            if (!on) return true;
            img.transform.SetAsLastSibling(); // trên lá bài
            img.color = Color.white;
            if (pulse && isActiveAndEnabled) _figmaPulse[o] = StartCoroutine(PulseAlpha(img));
            return true;
        }

        private void StopPulse(Overlay o)
        {
            if (_figmaPulse.TryGetValue(o, out Coroutine c) && c != null) StopCoroutine(c);
            _figmaPulse.Remove(o);
        }

        private IEnumerator PulseAlpha(Image img)
        {
            float t = 0f;
            while (img != null)
            {
                float k = (Mathf.Sin(t * GlowPulseSpeed) + 1f) / 2f;
                img.color = new Color(1f, 1f, 1f, Mathf.Lerp(FigmaPulseMin, 1f, k));
                t += Time.deltaTime;
                yield return null;
            }
        }

        private void OnDisable()
        {
            // Coroutine dừng khi ô bị tắt → xoá sổ để lần bật sau tạo lại
            _figmaPulse.Clear();
        }

        /// <summary>
        /// Chỉ số con an toàn để đặt các lớp nền (Ô Ấn, Đá) luôn nằm DƯỚI lá bài.
        /// Trong Cell_Velvet.prefab, background nằm ngay trên GameObject gốc của ô (background.transform == transform)
        /// nên không được lấy background.transform.GetSiblingIndex() (vốn là vị trí ô trên bàn chơi).
        /// </summary>
        private int UnderCardBaseIndex()
        {
            int cardIdx = cardView != null && cardView.transform.parent == transform
                ? cardView.transform.GetSiblingIndex()
                : transform.childCount;
            if (background != null && background.transform.parent == transform)
                return Mathf.Min(background.transform.GetSiblingIndex() + 1, cardIdx);
            return 0;
        }

        /// <summary>Sắp xếp lại 3 lớp Ô Ấn theo thứ tự Floor → Glow → Glyph và luôn nằm DƯỚI lá bài.</summary>
        private void EnsureSigilBelowCard()
        {
            if (_sigilFloor == null) return;
            int at = UnderCardBaseIndex();
            _sigilFloor.transform.SetSiblingIndex(at);
            _sigilGlowImg.transform.SetSiblingIndex(at + 1);
            _sigilGlyph.transform.SetSiblingIndex(at + 2);
        }

        /// <summary>Lớp phủ nằm trên nền ô, dưới lá bài.</summary>
        private Image CreateOverlay(string overlayName, Sprite sprite, Color color, float scale)
        {
            var go = new GameObject(overlayName, typeof(RectTransform));
            go.layer = gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(transform, false);
            rt.SetSiblingIndex(cardView.transform.GetSiblingIndex()); // ngay dưới lá bài
            float half = (scale - 1f) / 2f;
            rt.anchorMin = new Vector2(-half, -half);
            rt.anchorMax = new Vector2(1f + half, 1f + half);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }
    }
}
