using System;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Collection
{
    /// <summary>
    /// Bước K3: popup theme trong Bộ sưu tập — Figma 15 (đã có: ✓ + DÙNG THEME / ĐANG DÙNG) và
    /// Figma 16 (chưa có: XEM Ở SHOP; K3 dùng cho "Sắp ra mắt" + ĐÃ HIỂU).
    /// Ảnh theme trong khung vàng · 1–2 dòng chữ · 1 nút (xanh bấm được hoặc xám). Khung co theo số dòng, tâm cố định.
    /// </summary>
    public class ThemeInfoPopup : PopupView
    {
        [SerializeField] private RectTransform panel;
        [Tooltip("Tâm dọc của khung trong khung thiết kế 1080 (Figma 15 / 16: 547,5).")]
        [SerializeField] private float centerY = 547.5f;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image preview;
        [SerializeField] private GameObject ownedMark;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private RectTransform divider;
        [SerializeField] private Button actionButton;
        [SerializeField] private TextMeshProUGUI actionLabel;
        [Tooltip("Nút xám (không bấm được), vd ĐANG DÙNG.")]
        [SerializeField] private GameObject disabledLook;
        [SerializeField] private TextMeshProUGUI disabledLabel;
        [SerializeField] private Button closeButton;

        private bool _ready;
        private Action _action;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            actionButton.onClick.AddListener(() =>
            {
                Action a = _action;
                Hide();
                a?.Invoke();
            });
            closeButton.onClick.AddListener(Hide);
        }

        private void Awake() => Init();

        /// <param name="action">Bấm nút xanh (null = chỉ đóng).</param>
        /// <param name="enabled">false = hiện nút xám không bấm được.</param>
        public void Show(string title, Sprite previewSprite, bool owned, string body, string buttonLabel, bool enabled, Action action)
        {
            Init();
            _action = action;
            titleText.text = title;
            if (previewSprite != null) preview.sprite = previewSprite;
            if (ownedMark != null) ownedMark.SetActive(owned);
            bodyText.text = body;
            actionButton.gameObject.SetActive(enabled);
            disabledLook.SetActive(!enabled);
            actionLabel.text = buttonLabel;
            disabledLabel.text = buttonLabel;
            Open();
            Layout();
        }

        /// <summary>Figma: chữ ở y 450 · cách 12 · dải ngăn · +35 nút 64 · đáy 52 (1 dòng → khung 645, 2 dòng → 677).</summary>
        private void Layout()
        {
            var body = bodyText.rectTransform;
            float bodyH = bodyText.GetPreferredValues(bodyText.text, body.sizeDelta.x, 1000f).y > 40f ? 64f : 32f;
            body.sizeDelta = new Vector2(body.sizeDelta.x, bodyH);
            float y = 450f;
            Top(body, y);
            y += bodyH + 12f;
            Top(divider, y);
            y += 35f;
            Top((RectTransform)actionButton.transform, y);
            Top((RectTransform)disabledLook.transform, y);
            y += 64f + 52f;
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, y);
            panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, 540f - centerY);
        }

        private static void Top(RectTransform rt, float y) =>
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(y + (1f - rt.pivot.y) * rt.sizeDelta.y));
    }
}
