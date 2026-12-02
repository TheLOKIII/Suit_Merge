using System.Collections;
using SuitMerge.Core.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Cards
{
    /// <summary>
    /// Hiển thị 1 lá bài vuông. Bố cục thống nhất (theo lá 9♠ đang cầm trong Figma), tính theo % cạnh lá
    /// nên dùng được ở mọi cỡ (84px trên bàn, 112px trên tay):
    /// - Icon chất: cách trái/trên 7.5%, cỡ 42.5%
    /// - Rank: cỡ chữ 64% cạnh lá, căn phải cách mép 8%, hộp chữ bắt đầu ở 18% từ trên
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class CardView : MonoBehaviour
    {
        public const float SuitInset = 0.075f;
        public const float SuitSize = 0.425f;
        public const float RankFontSize = 0.64f;
        public const float RankRightMargin = 0.08f;
        public const float RankBoxTop = 0.18f;
        /// <summary>Chiều cao dòng "normal" của Baloo 2 = 1.6 × cỡ chữ (giống Figma).</summary>
        public const float LineHeightEm = 1.6f;
        /// <summary>Bóng đổ: ảnh 224 cho lá 200, dịch xuống 6/112 cạnh lá.</summary>
        public const float ShadowScale = 224f / 200f;
        public const float ShadowOffset = 6f / 112f;

        [SerializeField] private CardTheme theme;
        [SerializeField] private Image shadow;
        [SerializeField] private Image face;
        [SerializeField] private Image suitIcon;
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private bool showShadow;

        private Card _card;

        public Card Card => _card;
        /// <summary>Bộ lá đang dùng: bước K3b ưu tiên <see cref="CardTheme.Active"/> (theme màn chơi).</summary>
        public CardTheme Theme => CardTheme.Active != null ? CardTheme.Active : theme;

        /// <summary>Hiện lá <paramref name="card"/>; null = ẩn lá.</summary>
        public void SetCard(Card card)
        {
            _card = card;
            gameObject.SetActive(card != null);
            if (card == null) return;
            ShowBack(null); // hiện lại nội dung mặt lá trước khi vẽ (lá vừa lật / ô dùng lại)

            suitIcon.sprite = Theme.GetSuitSprite(card.Suit);
            suitIcon.enabled = suitIcon.sprite != null;
            // Bước D4: Joker có ảnh riêng (cả lá) → không chất, không hạng
            bool jokerArt = card.IsJoker && Theme.jokerFace != null;
            rankText.text = jokerArt ? string.Empty : card.IsJoker ? "★" : card.Rank.ToLabel();
            rankText.color = Theme.GetRankColor(card.Suit);
            if (V4) CardLayoutV4.ApplyCard(Theme, card, transform, face, rankText);
            else if (face != null && (jokerArt || (Theme.jokerFace != null && face.sprite == Theme.jokerFace)))
            {
                // Bố cục cũ: chỉ đổi mặt lá khi là Joker (hoặc vừa thôi là Joker) — lá thường giữ ảnh của prefab
                face.sprite = jokerArt ? Theme.jokerFace : Theme.cardFace;
                face.preserveAspect = jokerArt;
            }
            ShowIce(card.FaceDown ? 0 : card.IceLayers); // bước E3
            ShowBomb(card.FaceDown ? null : card.BombCountdown); // bước E5
            if (card.FaceDown)
            {
                Sprite back = Theme != null ? Theme.GetBack(card.Suit) : null;
                if (back != null) ShowBack(back);
                else rankText.text = "?"; // theme thiếu ảnh lưng: không lộ hạng
            }
            ApplyLayout();
        }

        // ---------- Bước E2: Lá úp — ảnh lưng phủ cả lá, ẩn mặt / chất / hạng / hình chìm (bóng đổ giữ nguyên) ----------
        private const float BackBottomBleed = 0.05f;
        private Image _back;
        private readonly System.Collections.Generic.List<GameObject> _hiddenByBack = new System.Collections.Generic.List<GameObject>();

        /// <summary>Đang hiện lưng lá (lá úp).</summary>
        public bool ShowingBack => _back != null && _back.gameObject.activeSelf;

        /// <summary>Hiện lưng <paramref name="sprite"/>; null = bỏ lưng, hiện lại mặt lá.</summary>
        private void ShowBack(Sprite sprite)
        {
            if (sprite == null)
            {
                if (_back != null) _back.gameObject.SetActive(false);
                foreach (GameObject go in _hiddenByBack)
                    if (go != null) go.SetActive(true);
                _hiddenByBack.Clear();
                return;
            }
            if (_back == null)
            {
                var go = new GameObject("Back", typeof(RectTransform)) { layer = gameObject.layer };
                go.transform.SetParent(transform, false);
                _back = go.AddComponent<Image>();
                _back.raycastTarget = false;
                _back.preserveAspect = true;
                // Ảnh lưng có lề trong suốt + đáy dày → khung cao hơn lá 5% về phía dưới, mép trên trùng lá (mô phỏng 02/12)
                SetAnchors(_back.rectTransform, 0f, -BackBottomBleed, 1f, 1f);
            }
            _back.sprite = sprite;
            _back.transform.SetAsLastSibling();
            _back.gameObject.SetActive(true);
            foreach (Transform child in transform)
            {
                if (child == _back.transform || (shadow != null && child == shadow.transform)) continue;
                if (!child.gameObject.activeSelf) continue;
                child.gameObject.SetActive(false);
                _hiddenByBack.Add(child.gameObject);
            }
        }

        // ---------- Bước E5: Bom — huy hiệu góc trên-phải + số CD (chữ), đỏ + đập nhịp khi CD ≤ 3 ----------
        private Image _bomb;
        private TextMeshProUGUI _bombText;
        private BombPulse _bombPulse;
        private int? _bombCd;

        /// <summary>Huy hiệu bom đang hiện (cho hiệu ứng); null nếu không phải bom.</summary>
        public RectTransform BombRect => _bomb != null && _bomb.gameObject.activeSelf ? _bomb.rectTransform : null;

        /// <summary>Hiện bom CD <paramref name="countdown"/> (null = bỏ bom).</summary>
        public void ShowBomb(int? countdown)
        {
            _bombCd = countdown;
            Sprite sprite = countdown.HasValue && Theme != null ? Theme.GetBomb(countdown.Value) : null;
            if (!countdown.HasValue)
            {
                if (_bomb != null) _bomb.gameObject.SetActive(false);
                return;
            }
            if (_bomb == null)
            {
                _bomb = NewChild("Bomb");
                _bomb.preserveAspect = true;
                var go = new GameObject("BombCD", typeof(RectTransform)) { layer = gameObject.layer };
                go.transform.SetParent(_bomb.transform, false);
                _bombText = go.AddComponent<TextMeshProUGUI>();
                _bombText.raycastTarget = false;
                _bombText.alignment = TextAlignmentOptions.Center;
                _bombText.textWrappingMode = TextWrappingModes.NoWrap;
                _bombText.overflowMode = TextOverflowModes.Overflow;
                _bombPulse = _bomb.gameObject.AddComponent<BombPulse>();
            }
            Vector4 r = Theme != null ? Theme.bombRect : new Vector4(0.575f, 0.53f, 0.9875f, 0.9875f);
            SetAnchors(_bomb.rectTransform, r.x, r.y, r.z, r.w);
            _bomb.sprite = sprite;
            _bomb.enabled = sprite != null;
            _bomb.color = Color.white;
            LayoutBombText();
            _bombText.text = countdown.Value.ToString();
            if (Theme != null)
            {
                _bombText.color = Theme.bombTextColor;
                if (Theme.font != null) _bombText.font = Theme.font;
                else if (rankText != null) _bombText.font = rankText.font;
            }
            _bombText.fontStyle = FontStyles.Bold;
            _bomb.transform.SetAsLastSibling();
            _bomb.gameObject.SetActive(true);
            _bombPulse.Rate = countdown.Value <= 1 ? 2.6f : countdown.Value <= CardTheme.BombDangerAt ? 1.6f : 0f;
        }

        /// <summary>Ô chữ số đặt theo <see cref="CardTheme.bombTextBox"/> (toạ độ lá) → đổi sang toạ độ trong khung ảnh bom.</summary>
        private void LayoutBombText()
        {
            if (_bomb == null || _bombText == null) return;
            Vector4 r = Theme != null ? Theme.bombRect : new Vector4(0.575f, 0.53f, 0.9875f, 0.9875f);
            Vector4 t = Theme != null ? Theme.bombTextBox : new Vector4(0.64f, 0.56f, 0.94f, 0.86f);
            float w = Mathf.Max(0.0001f, r.z - r.x), h = Mathf.Max(0.0001f, r.w - r.y);
            SetAnchors(_bombText.rectTransform, (t.x - r.x) / w, (t.y - r.y) / h, (t.z - r.x) / w, (t.w - r.y) / h);
            float size = ((RectTransform)transform).rect.height;
            if (size > 0f) _bombText.fontSize = size * 0.22f;
        }

        /// <summary>Kéo lá: bom này sẽ được gỡ (nằm trong nhóm sắp merge) → huy hiệu sáng xanh ngọc.</summary>
        public void SetBombDefusePreview(bool on)
        {
            if (_bomb == null) return;
            _bomb.color = on ? new Color(0.62f, 1f, 0.9f, 1f) : Color.white;
            if (_bombPulse != null) _bombPulse.Defuse = on;
        }

        // ---------- Bước E3: Băng — sương xanh phủ mặt lá (dưới chất / hạng) + ảnh băng của theme ở trên cùng ----------
        /// <summary>Màu sương (nhân với mặt lá): mô phỏng 02/12 — 1 lớp 0,55, 2 lớp 0,85; hạng / chất vẫn rõ.</summary>
        private static readonly Color FrostTint = new Color32(150, 205, 255, 255);
        private const float FrostAlpha1 = 0.55f;
        private const float FrostAlpha2 = 0.85f;
        private Image _frost;
        private Image _ice;

        /// <summary>Ảnh lớp băng đang hiện (cho hiệu ứng nứt); null nếu lá không băng.</summary>
        public RectTransform IceRect => _ice != null && _ice.gameObject.activeSelf ? _ice.rectTransform : null;

        /// <summary>Hiện băng <paramref name="layers"/> lớp (0 = bỏ băng).</summary>
        public void ShowIce(int layers)
        {
            if (layers <= 0)
            {
                if (_frost != null) _frost.gameObject.SetActive(false);
                if (_ice != null) _ice.gameObject.SetActive(false);
                return;
            }
            if (_frost == null)
            {
                _frost = NewChild("Frost");
                SetAnchors(_frost.rectTransform, 0f, 0f, 1f, 1f);
                _ice = NewChild("Ice");
                _ice.preserveAspect = true;
                SetAnchors(_ice.rectTransform, 0f, -BackBottomBleed, 1f, 1f); // ảnh băng cùng khuôn ảnh lưng
            }
            // Sương: cùng hình mặt lá, nằm ngay trên mặt lá (dưới chất / hạng)
            _frost.sprite = face != null ? face.sprite : null;
            _frost.type = face != null ? face.type : Image.Type.Simple;
            _frost.preserveAspect = face != null && face.preserveAspect;
            Color c = FrostTint;
            c.a = layers >= 2 ? FrostAlpha2 : FrostAlpha1;
            _frost.color = c;
            _frost.enabled = _frost.sprite != null;
            if (face != null && face.transform.parent == transform)
                _frost.transform.SetSiblingIndex(face.transform.GetSiblingIndex() + 1);
            _frost.gameObject.SetActive(true);

            Sprite ice = Theme != null ? Theme.GetIce(layers) : null;
            _ice.sprite = ice;
            _ice.enabled = ice != null;
            _ice.color = Color.white;
            _ice.rectTransform.localScale = Vector3.one;
            _ice.rectTransform.anchoredPosition = Vector2.zero;
            _ice.transform.SetAsLastSibling();
            _ice.gameObject.SetActive(true);
        }

        private Image NewChild(string name)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = gameObject.layer };
            go.transform.SetParent(transform, false);
            var img = go.AddComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Bước B1: theme Velvet vẽ lá theo bố cục Figma v4.</summary>
        private bool V4 => Theme != null && Theme.v4Layout;
        private float CurSuitInset => V4 ? CardLayoutV4.SuitInset : SuitInset;
        private float CurSuitSize => V4 ? CardLayoutV4.SuitSize : SuitSize;

        /// <summary>Cho mặt lá nhận chạm/kéo (chỉ lá trên tay cần; lá trên bàn để false).</summary>
        public void SetRaycastTarget(bool value)
        {
            if (face != null) face.raycastTarget = value;
        }

        public void SetShadowVisible(bool visible)
        {
            showShadow = visible;
            if (shadow != null) shadow.gameObject.SetActive(visible);
        }

        // ---------- Nhấc lá (Animation phần 2): bóng dịch xa hơn + nhạt bớt → lá như đang bay cao khỏi bàn ----------
        /// <summary>Bóng dịch thêm tối đa 8/112 cạnh lá khi nhấc hẳn (k = 1).</summary>
        private const float LiftShadowOffset = 8f / 112f;
        private const float LiftShadowFade = 0.3f;
        private float _shadowAlpha = -1f;

        /// <summary>Độ nhấc <paramref name="k"/> ∈ [0,1]: 0 = nằm trên bàn (bóng như cũ), 1 = nhấc cao.</summary>
        public void SetLift(float k)
        {
            if (shadow == null) return;
            if (_shadowAlpha < 0f) _shadowAlpha = shadow.color.a;
            float size = ((RectTransform)transform).rect.height;
            shadow.rectTransform.anchoredPosition = new Vector2(0f, -LiftShadowOffset * size * k);
            Color c = shadow.color;
            c.a = _shadowAlpha * (1f - LiftShadowFade * k);
            shadow.color = c;
        }

        // ---------- Icon chất sáng lên (bước 1.4: lá đang kéo sẽ kích hoạt hiệu ứng chất — spec 10.3) ----------
        private static readonly Color SuitGlowColor = new Color32(0xF6, 0xD4, 0x77, 0xFF);
        private const float SuitGlowScale = 1.5f;   // nền vàng to hơn icon 50%
        private const float SuitPulseSpeed = 8f;
        private const float SuitPulseScale = 1.15f;

        private Image _suitGlow;
        private Coroutine _suitPulse;

        /// <summary>Bật/tắt hiệu ứng "icon chất sáng lên": nền vàng nhấp nháy sau icon chất + icon phập phồng.</summary>
        public void SetSuitHighlight(bool on)
        {
            if (on && _suitGlow == null && Theme != null && suitIcon != null)
            {
                // Ảnh mặt lá (kem) tô vàng → ô vàng bo góc sau icon (tint là phép nhân màu nên phải dùng ảnh sáng)
                var go = new GameObject("SuitGlow", typeof(RectTransform));
                go.layer = gameObject.layer;
                var rt = (RectTransform)go.transform;
                rt.SetParent(suitIcon.transform.parent, false);
                rt.SetSiblingIndex(suitIcon.transform.GetSiblingIndex()); // ngay dưới icon
                _suitGlow = go.AddComponent<Image>();
                _suitGlow.sprite = Theme.cardFace;
                _suitGlow.color = SuitGlowColor;
                _suitGlow.raycastTarget = false;
                LayoutSuitGlow();
            }

            if (_suitPulse != null) StopCoroutine(_suitPulse);
            _suitPulse = null;
            if (suitIcon != null) suitIcon.rectTransform.localScale = Vector3.one;
            if (_suitGlow == null) return;
            _suitGlow.gameObject.SetActive(on);
            if (on && isActiveAndEnabled) _suitPulse = StartCoroutine(PulseSuit());
        }

        private IEnumerator PulseSuit()
        {
            float t = 0f;
            while (true)
            {
                float k = (Mathf.Sin(t * SuitPulseSpeed) + 1f) / 2f;
                Color c = SuitGlowColor;
                c.a = Mathf.Lerp(0.55f, 1f, k);
                _suitGlow.color = c;
                float scale = Mathf.Lerp(1f, SuitPulseScale, k);
                suitIcon.rectTransform.localScale = Vector3.one * scale;
                _suitGlow.rectTransform.localScale = Vector3.one * scale;
                t += Time.deltaTime;
                yield return null;
            }
        }

        private void LayoutSuitGlow()
        {
            if (_suitGlow == null) return;
            float inset = CurSuitInset, sz = CurSuitSize;
            float grow = sz * (SuitGlowScale - 1f) / 2f;
            SetAnchors(_suitGlow.rectTransform,
                inset - grow, 1f - inset - sz - grow,
                inset + sz + grow, 1f - inset + grow);
        }

        private void OnDisable()
        {
            // Lá bị ẩn / tắt giữa chừng → không để icon kẹt ở cỡ phóng to
            _suitPulse = null;
            if (suitIcon != null) suitIcon.rectTransform.localScale = Vector3.one;
            if (_suitGlow != null) _suitGlow.gameObject.SetActive(false);
        }

        private void OnEnable() => ApplyLayout();

        private void OnRectTransformDimensionsChange() => ApplyLayout();

        /// <summary>
        /// Đặt bố cục bằng anchor theo tỉ lệ (tự co giãn theo cỡ lá); chỉ cỡ chữ phải tính theo cạnh lá.
        /// </summary>
        public void ApplyLayout()
        {
            if (rankText == null || suitIcon == null) return;

            if (face != null) SetAnchors(face.rectTransform, 0f, 0f, 1f, 1f);

            LayoutBombText(); // bước E5
            if (V4)
            {
                CardLayoutV4.Layout((RectTransform)transform, suitIcon, rankText);
                LayoutSuitGlow();
                LayoutShadow();
                return;
            }

            // Icon chất: góc trên-trái, cách 7.5%, cỡ 42.5%
            SetAnchors(suitIcon.rectTransform,
                SuitInset, 1f - SuitInset - SuitSize,
                SuitInset + SuitSize, 1f - SuitInset);
            LayoutSuitGlow();

            // Rank: hộp 1 dòng (cao 1.6 × cỡ chữ), mép trên ở 18%, mép phải ở 92%, rộng = cạnh lá
            float boxTop = 1f - RankBoxTop;
            float boxBottom = boxTop - RankFontSize * LineHeightEm;
            float boxRight = 1f - RankRightMargin;
            SetAnchors(rankText.rectTransform, boxRight - 1f, boxBottom, boxRight, boxTop);
            rankText.alignment = TextAlignmentOptions.TopRight;
            rankText.textWrappingMode = TextWrappingModes.NoWrap;
            rankText.overflowMode = TextOverflowModes.Overflow;
            rankText.margin = Vector4.zero;

            float size = ((RectTransform)transform).rect.height;
            if (size > 0f) rankText.fontSize = RankFontSize * size;

            LayoutShadow();
        }

        private void LayoutShadow()
        {
            if (shadow != null)
            {
                // Ảnh bóng to 1.12 × lá, dịch xuống 6/112 cạnh lá
                float half = (ShadowScale - 1f) / 2f;
                SetAnchors(shadow.rectTransform,
                    -half, -half - ShadowOffset,
                    1f + half, 1f + half - ShadowOffset);
                shadow.gameObject.SetActive(showShadow);
            }
        }

        private static void SetAnchors(RectTransform t, float minX, float minY, float maxX, float maxY)
        {
            t.anchorMin = new Vector2(minX, minY);
            t.anchorMax = new Vector2(maxX, maxY);
            t.offsetMin = t.offsetMax = Vector2.zero;
        }
    }
}
