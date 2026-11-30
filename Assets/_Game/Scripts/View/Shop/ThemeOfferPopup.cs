using System;
using System.Collections.Generic;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K3b: 1 popup cho các màn mua theme trong Cửa hàng —
    /// 09 Chi tiết (mô tả · nút giá · CHƠI THỬ) · 10 Thiếu coin (Giá / Bạn đang có / Còn thiếu · MUA COIN · CHƠI THỬ) ·
    /// 11 MUA THEME? (theme + giá / còn lại · XÁC NHẬN · HỦY) · 12 THEME ĐÃ MỞ! (✓ · DÙNG NGAY · ĐỂ SAU, không ✕) ·
    /// 13 CHƠI THỬ (VÀO CHƠI THỬ) · 14 THÍCH THEME NÀY? (nút giá · VỀ CỬA HÀNG).
    /// Bố cục Figma: ảnh theme 191×324 · nội dung từ y 450 · +12 dải ngăn (bảng thông số: +14) · +35 nút chính 64 ·
    /// nút phụ cách 18 (cao 64) hoặc 12 (cao 56) · đáy 52; tâm khung cố định y 547,5.
    /// </summary>
    public class ThemeOfferPopup : PopupView
    {
        public enum PrimaryKind { Buy, Green }

        public sealed class Spec
        {
            public string Title;
            public Sprite Preview;
            /// <summary>Dấu ✓ góc ảnh (Figma 12).</summary>
            public bool Owned;
            /// <summary>Chữ nội dung (1–3 dòng); null = dùng bảng thông số <see cref="Rows"/>.</summary>
            public string Body;
            /// <summary>Bảng thông số (Figma 10: 3 hàng, 11: 2 hàng) — (nhãn, giá trị, nhãn chữ trắng nhỏ?).</summary>
            public List<(string label, string value, bool small)> Rows;
            public PrimaryKind Kind = PrimaryKind.Buy;
            public string Primary;
            /// <summary>Nút vàng có icon coin bên trái (Figma 09 / 10 / 11 / 14).</summary>
            public bool CoinIcon = true;
            public Action OnPrimary;
            public string Secondary;
            /// <summary>Nút phụ cao 64 (Figma 09 / 10 — CHƠI THỬ); false = cao 56.</summary>
            public bool SecondaryTall;
            public Action OnSecondary;
            public bool Close = true;
        }

        [SerializeField] private RectTransform panel;
        [SerializeField] private float centerY = 547.5f;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image preview;
        [SerializeField] private GameObject ownedMark;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private RectTransform table;
        [Tooltip("3 hàng: nhãn trái (tím nhạt / trắng nhỏ) + giá trị phải (vàng).")]
        [SerializeField] private TextMeshProUGUI[] rowLabels = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private TextMeshProUGUI[] rowValues = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private RectTransform divider;
        [SerializeField] private Button buyButton;
        [SerializeField] private TextMeshProUGUI buyLabel;
        [SerializeField] private GameObject buyCoinIcon;
        [SerializeField] private Button greenButton;
        [SerializeField] private TextMeshProUGUI greenLabel;
        [SerializeField] private Button secondaryButton;
        [SerializeField] private TextMeshProUGUI secondaryLabel;
        [SerializeField] private Button closeButton;
        [Tooltip("Ruy băng hẹp (có ✕) / rộng (không ✕) — Figma 12 dùng ruy băng rộng.")]
        [SerializeField] private RectTransform ribbon;
        [SerializeField] private float labelSize = 20f;
        [SerializeField] private float smallLabelSize = 16f;
        [SerializeField] private Color labelColor = new Color32(0xE8, 0xC6, 0xF0, 0xFF);

        private Spec _spec;
        private bool _ready;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            buyButton.onClick.AddListener(() => Run(_spec?.OnPrimary));
            greenButton.onClick.AddListener(() => Run(_spec?.OnPrimary));
            secondaryButton.onClick.AddListener(() => Run(_spec?.OnSecondary));
            closeButton.onClick.AddListener(Hide);
        }

        private void Awake() => Init();

        private void Run(Action action)
        {
            if (!IsShown) return;
            Hide();
            action?.Invoke();
        }

        public void Show(Spec spec)
        {
            Init();
            _spec = spec ?? throw new ArgumentNullException(nameof(spec));
            titleText.text = spec.Title;
            if (spec.Preview != null) preview.sprite = spec.Preview;
            if (ownedMark != null) ownedMark.SetActive(spec.Owned);

            bool rows = spec.Body == null && spec.Rows != null && spec.Rows.Count > 0;
            bodyText.gameObject.SetActive(!rows);
            bodyText.text = spec.Body ?? "";
            table.gameObject.SetActive(rows);
            for (int i = 0; i < rowLabels.Length; i++)
            {
                bool on = rows && i < spec.Rows.Count;
                rowLabels[i].gameObject.SetActive(on);
                rowValues[i].gameObject.SetActive(on);
                if (!on) continue;
                (string label, string value, bool small) = spec.Rows[i];
                rowLabels[i].text = label;
                rowLabels[i].fontSize = small ? smallLabelSize : labelSize;
                rowLabels[i].color = small ? Color.white : labelColor;
                rowValues[i].text = value;
            }

            bool buy = spec.Kind == PrimaryKind.Buy;
            buyButton.gameObject.SetActive(buy);
            greenButton.gameObject.SetActive(!buy);
            buyLabel.text = spec.Primary;
            greenLabel.text = spec.Primary;
            if (buyCoinIcon != null) buyCoinIcon.SetActive(spec.CoinIcon);
            secondaryButton.gameObject.SetActive(!string.IsNullOrEmpty(spec.Secondary));
            secondaryLabel.text = spec.Secondary ?? "";
            closeButton.gameObject.SetActive(spec.Close);
            Open();
            Layout(rows);
        }

        private void Layout(bool rows)
        {
            float y = 450f;
            if (rows)
            {
                int n = Mathf.Min(_spec.Rows.Count, rowLabels.Length);
                float h = 24f + 40f * n; // Figma 10: 3 hàng → 144 · 11: 2 hàng → 104
                table.sizeDelta = new Vector2(table.sizeDelta.x, h);
                Top(table, y);
                for (int i = 0; i < n; i++)
                {
                    Top(rowLabels[i].rectTransform, y + 14f + 40f * i);
                    Top(rowValues[i].rectTransform, y + 14f + 40f * i);
                }
                y += h + 14f;
            }
            else
            {
                RectTransform body = bodyText.rectTransform;
                float pref = bodyText.GetPreferredValues(bodyText.text, body.sizeDelta.x, 1000f).y;
                float bodyH = pref > 72f ? 96f : pref > 40f ? 64f : 32f;
                body.sizeDelta = new Vector2(body.sizeDelta.x, bodyH);
                Top(body, y);
                y += bodyH + 12f;
            }
            Top(divider, y);
            y += 35f;
            Top((RectTransform)buyButton.transform, y);
            Top((RectTransform)greenButton.transform, y);
            y += 64f;
            if (secondaryButton.gameObject.activeSelf)
            {
                var rt = (RectTransform)secondaryButton.transform;
                float h = _spec.SecondaryTall ? 64f : 56f;
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);
                y += _spec.SecondaryTall ? 18f : 12f;
                Top(rt, y);
                y += h;
            }
            y += 52f;
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, y);
            panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, 540f - centerY);
            if (ribbon != null)
            {
                // Figma: có ✕ → ruy băng hẹp 392 lệch trái (x 7); không ✕ → ruy băng rộng 454 (x −12)
                ribbon.sizeDelta = new Vector2(_spec.Close ? 392f : 454f, ribbon.sizeDelta.y);
                ribbon.anchoredPosition = new Vector2((_spec.Close ? 7f : -12f) + (ribbon.pivot.x * ribbon.sizeDelta.x), ribbon.anchoredPosition.y);
                RectTransform tr = titleText.rectTransform;
                tr.sizeDelta = new Vector2(_spec.Close ? 296f : 358f, tr.sizeDelta.y);
                tr.anchoredPosition = new Vector2((_spec.Close ? 55f : 36f) + tr.pivot.x * tr.sizeDelta.x, tr.anchoredPosition.y);
            }
        }

        private static void Top(RectTransform rt, float y) =>
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(y + (1f - rt.pivot.y) * rt.sizeDelta.y));
    }
}
