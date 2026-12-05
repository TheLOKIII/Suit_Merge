using System;
using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước E6 (Figma 41 Đá · 42 Lá úp · 43 Băng · 44 Ô ấn · 45 Bom): giới thiệu vật cản lần đầu gặp — tên trên ruy băng,
    /// "Xuất hiện từ màn N", khay TRƯỚC → SAU (bàn mini 3×2 vẽ LÚC CHẠY bằng lá + ảnh vật cản của theme đang dùng),
    /// nhãn vàng, dòng đậm + ghi chú, ĐÃ HIỂU. Minh hoạ 44 / 45 vẽ theo luật game (bạn chốt 02/12).
    /// Ghi chú dài 2 dòng → khung cao thêm 1 dòng (như Figma 45).
    /// </summary>
    public class BlockerGuidePopup : PopupView
    {
        /// <summary>Toạ độ trong khay 146 × 103.8 (Figma 41): ô 40.5, bước 45.7, lề 8.8.</summary>
        private const float Cell = 40.5f;
        private const float Step = 45.7f;
        private const float Pad = 8.8f;
        private const float NoteLine = 27f;

        [SerializeField] private UiTheme theme;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI noteText;
        [SerializeField] private TextMeshProUGUI tagText;
        [SerializeField] private RectTransform beforeTray;
        [SerializeField] private RectTransform afterTray;
        [Tooltip("Khối dưới (dải ngăn + nút) — dời xuống khi ghi chú 2 dòng.")]
        [SerializeField] private RectTransform lowerBlock;
        [SerializeField] private float baseHeight = 526.8f;
        [SerializeField] private Sprite cellFallback;
        [Tooltip("Viền sáng ô vừa đặt (TRƯỚC).")]
        [SerializeField] private Sprite placedGlow;
        [Tooltip("Quầng sáng ô kết quả (SAU).")]
        [SerializeField] private Sprite mergeGlow;
        [SerializeField] private Sprite handSprite;
        [SerializeField] private Button okButton;

        public event Action<BlockerKind> Closed;

        private BlockerKind _kind;
        private readonly List<GameObject> _spawned = new List<GameObject>();
        private Vector2 _lowerHome;
        private bool _homeSaved;

        /// <summary>Minh hoạ: 2 hàng token kiểu file level (TRƯỚC, SAU). Ô vừa đặt / ô kết quả luôn là (1,1).</summary>
        private static readonly Dictionary<BlockerKind, (string before, string after)> Art = new Dictionary<BlockerKind, (string, string)>
        {
            { BlockerKind.Stone, (". ST3 .\n7C 7C 7C", ". ST2 .\n. 8C .") },
            { BlockerKind.FaceDown, (". FD:8H .\n6D 6D 6D", ". 8H .\n. 7D .") },
            { BlockerKind.Ice, (". ICE2:9H .\n7S 7S 7S", ". ICE1:9H .\n. 8S .") },
            { BlockerKind.Sigil, (". . .\n7C 7H@D 7S", ". . .\n. 8H .") },     // lẫn chất trên ấn ♦ (T9)
            { BlockerKind.Bomb, (". BOMB3:6C .\n6H 6S 6D", ". . .\n. 7S .") }, // bom NẰM TRONG nhóm 6
        };

        private void Awake()
        {
            okButton.onClick.AddListener(() =>
            {
                Hide();
                Closed?.Invoke(_kind);
            });
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        public void Show(BlockerKind kind)
        {
            _kind = kind;
            Clear();
            (string before, string after) = Art[kind];
            DrawBoard(beforeTray, before, placed: true);
            DrawBoard(afterTray, after, placed: false);
            Refresh();
            Open();
        }

        private static string Key(BlockerKind kind)
        {
            switch (kind)
            {
                case BlockerKind.Stone: return "stone";
                case BlockerKind.FaceDown: return "facedown";
                case BlockerKind.Ice: return "ice";
                case BlockerKind.Sigil: return "sigil";
                default: return "bomb";
            }
        }

        private void Refresh()
        {
            string k = "blocker." + Key(_kind);
            titleText.text = Loc.Get(k + ".name");
            if (levelText != null) levelText.text = Loc.Format("blocker.guide_level", LevelBlockers.IntroLevel(_kind)); // Docs 104: bộ dựng mới bỏ dòng này
            descText.text = Loc.Get(k + ".desc");
            noteText.text = TextAccent.Apply(Loc.Get(k + ".note"), descText.color);
            if (tagText != null) tagText.text = Loc.Get(k + ".tag");
            Resize();
        }

        /// <summary>Ghi chú 2 dòng → khung cao thêm 1 dòng, khối nút dời xuống (khung đổi quanh tâm).</summary>
        private void Resize()
        {
            if (lowerBlock == null || noteText == null) return;
            if (!_homeSaved)
            {
                _lowerHome = lowerBlock.anchoredPosition;
                _homeSaved = true;
            }
            noteText.ForceMeshUpdate();
            float extra = noteText.preferredHeight > NoteLine * 1.3f ? NoteLine : 0f;
            lowerBlock.anchoredPosition = _lowerHome + new Vector2(0f, -extra);
            var nrt = noteText.rectTransform;
            nrt.sizeDelta = new Vector2(nrt.sizeDelta.x, NoteLine + extra);
            if (transform.Find("Panel") is RectTransform panel)
                panel.sizeDelta = new Vector2(panel.sizeDelta.x, baseHeight + extra);
        }

        // ------------------------------------------------------------------ bàn mini

        private void DrawBoard(RectTransform tray, string text, bool placed)
        {
            if (tray == null) return;
            Core.Model.Board board = Core.Model.Board.FromText(text);
            for (int r = 0; r < board.Rows; r++)
                for (int c = 0; c < board.Cols; c++)
                {
                    float x = Pad + Step * c, y = Pad + Step * r;
                    Cell cell = board[r, c];
                    Img(tray, CellView.SkinEmpty != null ? CellView.SkinEmpty : cellFallback, x, y, Cell, Cell);
                    if (cell.Sigil != Suit.None)
                    {
                        Sprite floor = SigilFloor(cell.Sigil);
                        if (floor != null) Img(tray, floor, x, y, Cell, Cell);
                        Image g = Img(tray, CellView.SigilGlyph(cell.Sigil), x + Cell * 0.27f, y + Cell * 0.27f, Cell * 0.46f, Cell * 0.46f);
                        if (g != null) g.color = CellView.SigilColor(cell.Sigil);
                    }
                    if (cell.HasStone)
                    {
                        Sprite stone = CellView.StoneSprite(cell.StoneHp);
                        if (stone != null) Img(tray, stone, x, y, Cell, Cell * 1.047f);
                    }
                    bool center = r == 1 && c == 1;
                    if (center && placed && placedGlow != null) Img(tray, placedGlow, x - 3.5f, y - 3.5f, Cell + 7f, Cell + 7f);
                    if (center && !placed && mergeGlow != null) Img(tray, mergeGlow, x - 15f, y - 15f, Cell + 30f, Cell + 30f);
                    if (cell.Card != null) CardAt(tray, cell.Card, x, y, cell.Sigil, ghost: center && placed && cell.Sigil != Suit.None);
                }
            if (placed && handSprite != null) Hand(tray);
        }

        /// <summary>Docs 106 (04/12): đầu ngón (pivot) trên ảnh tay V3 (Codex Đợt 35, 480×596, đầu ngón (240, 36)).</summary>
        private static readonly Vector2 HandTipV3 = new Vector2(240f / 480f, 1f - 36f / 596f);
        /// <summary>Docs 108: tay V4 (ảnh Codex chỉ ngang, xoay lên + nghiêng 20° sẵn) — đầu ngón (100,3; 30,5) trên 520×600.</summary>
        private static readonly Vector2 HandTipV4 = new Vector2(100.3f / 520f, 1f - 30.5f / 600f);
        private static readonly Vector2 HandTipOld = new Vector2(102f / 240f, 1f - 14f / 298f);
        private const float HandWidth = 34f;
        private const float HandTilt = 20f; // nghiêng ~20°: ngón chỉ chéo lên trái, bàn tay nằm dưới-phải lá giữa

        /// <summary>Bàn tay ấn vào lá giữa vừa đặt: đầu ngón ở (60 %, 64 %) lá, xoay quanh đầu ngón.</summary>
        private void Hand(RectTransform tray)
        {
            Rect r = handSprite.rect;
            float h = HandWidth * r.height / r.width;
            Image img = Img(tray, handSprite, 0f, 0f, HandWidth, h);
            var rt = img.rectTransform;
            bool v4 = handSprite.name.Contains("V4");
            rt.pivot = v4 ? HandTipV4 : handSprite.name.Contains("V3") ? HandTipV3 : HandTipOld;
            rt.anchoredPosition = new Vector2(Pad + Step + Cell * 0.6f, -(Pad + Step + Cell * 0.64f));
            rt.localEulerAngles = new Vector3(0f, 0f, v4 ? 0f : HandTilt); // V4 đã nghiêng 20° trong ảnh
        }

        private static Sprite SigilFloor(Suit suit)
        {
            Sprite[] list = CellView.SkinSigils;
            int i = suit == Suit.Heart ? 0 : suit == Suit.Diamond ? 1 : suit == Suit.Club ? 2 : 3;
            return list != null && i < list.Length ? list[i] : null;
        }

        /// <param name="ghost">Lá đang thả xuống ô ấn (Figma 44): hơi trong để thấy ấn bên dưới.</param>
        private void CardAt(RectTransform tray, Card card, float x, float y, Suit sigil, bool ghost = false)
        {
            if (theme == null || theme.cardPrefab == null) return;
            CardView view = Instantiate(theme.cardPrefab, tray);
            view.name = "Lá " + card;
            Place((RectTransform)view.transform, x, y, Cell, Cell);
            view.SetShadowVisible(false);
            view.SetRaycastTarget(false);
            view.SetCard(card);
            if (ghost) view.gameObject.AddComponent<CanvasGroup>().alpha = 0.7f;
            _spawned.Add(view.gameObject);
            if (sigil == Suit.None || CellView.SigilDisc == null || ghost) return;
            // huy hiệu ấn góc dưới-trái (như trên bàn)
            float d = Cell * 0.36f;
            Image ring = Img(tray, CellView.SigilDisc, x - 1f, y + Cell - d + 1f, d, d);
            ring.color = CellView.SigilColor(sigil);
            Image inner = Img(tray, CellView.SigilDisc, x - 1f + d * 0.09f, y + Cell - d + 1f + d * 0.09f, d * 0.82f, d * 0.82f);
            inner.color = new Color32(0x1C, 0x14, 0x28, 0xEB);
            Image glyph = Img(tray, CellView.SigilGlyph(sigil), x - 1f + d * 0.21f, y + Cell - d + 1f + d * 0.21f, d * 0.58f, d * 0.58f);
            if (glyph != null) glyph.color = CellView.SigilColor(sigil);
        }

        private Image Img(RectTransform parent, Sprite sprite, float x, float y, float w, float h)
        {
            if (sprite == null) return null;
            var go = new GameObject(sprite.name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, x, y, w, h);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            _spawned.Add(go);
            return img;
        }

        /// <summary>Toạ độ trên-trái trong khay (như Figma).</summary>
        private static void Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w / 2f, -(y + h / 2f));
            rt.localScale = Vector3.one;
        }

        private void Clear()
        {
            foreach (GameObject go in _spawned)
                if (go != null) Destroy(go);
            _spawned.Clear();
        }
    }
}
