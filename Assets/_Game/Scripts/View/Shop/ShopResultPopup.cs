using System;
using SuitMerge.Core.Shop;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2: 1 popup dùng chung cho các kết quả Cửa hàng (Figma 55 Mua thành công · 57 Đã huỷ · 58 Chưa hoàn tất ·
    /// 59 Mất kết nối · 60 / 61 Quà quảng cáo · 62 Đã mua · 63 Ưu đãi kết thúc · 64 Đã khôi phục).
    /// Hình minh hoạ 180 trên khung · tiêu đề · câu chữ 1–2 dòng · (khay vật phẩm) · nút chính xanh · (nút phụ tím) · (✕).
    /// Khung tự co giãn theo nội dung, tâm cố định như Figma.
    /// </summary>
    public class ShopResultPopup : PopupView
    {
        /// <summary>Nội dung 1 lần hiện.</summary>
        public sealed class Spec
        {
            public Sprite Hero;
            public string Title;
            public string Body;
            public ShopReward Reward;
            public string Primary;
            public Action OnPrimary;
            public string Secondary;
            public Action OnSecondary;
            public bool Close;
        }

        [SerializeField] private RectTransform panel;
        [Tooltip("Tâm dọc của khung trong khung thiết kế 1080 (Figma ≈ 602).")]
        [SerializeField] private float centerY = 602f;
        [SerializeField] private Image hero;
        [SerializeField] private RectTransform ribbon;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private RewardTray tray;
        [SerializeField] private RectTransform divider;
        [SerializeField] private Button primaryButton;
        [SerializeField] private TextMeshProUGUI primaryLabel;
        [SerializeField] private Button secondaryButton;
        [SerializeField] private TextMeshProUGUI secondaryLabel;
        [SerializeField] private Button closeButton;

        private bool _ready;
        private Spec _spec;
        private Rect _ribbonWide;
        private Rect _titleWide;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            _ribbonWide = new Rect(ribbon.anchoredPosition, ribbon.sizeDelta);
            var tr = titleText.rectTransform;
            _titleWide = new Rect(tr.anchoredPosition, tr.sizeDelta);
            primaryButton.onClick.AddListener(() => Finish(_spec?.OnPrimary));
            secondaryButton.onClick.AddListener(() => Finish(_spec?.OnSecondary));
            closeButton.onClick.AddListener(() => Finish(null));
        }

        private void Awake() => Init();

        private void Finish(Action then)
        {
            Hide();
            then?.Invoke();
        }

        public void Show(Spec spec)
        {
            Init();
            _spec = spec;
            if (spec.Hero != null) hero.sprite = spec.Hero;
            titleText.text = spec.Title ?? "";
            bodyText.text = spec.Body ?? "";
            primaryLabel.text = spec.Primary ?? "";
            bool second = !string.IsNullOrEmpty(spec.Secondary);
            secondaryButton.gameObject.SetActive(second);
            if (second) secondaryLabel.text = spec.Secondary;
            closeButton.gameObject.SetActive(spec.Close);

            // Có ✕: ruy băng hẹp 392 (Figma 60) để không đè nút đóng
            var tr = titleText.rectTransform;
            if (spec.Close)
            {
                ribbon.anchoredPosition = _ribbonWide.position + new Vector2(31f, 0f);
                ribbon.sizeDelta = new Vector2(392f, _ribbonWide.height);
                tr.anchoredPosition = _titleWide.position + new Vector2(19f, 0f);
                tr.sizeDelta = new Vector2(296f, _titleWide.height);
            }
            else
            {
                ribbon.anchoredPosition = _ribbonWide.position;
                ribbon.sizeDelta = _ribbonWide.size;
                tr.anchoredPosition = _titleWide.position;
                tr.sizeDelta = _titleWide.size;
            }

            Open(); // bật trước rồi mới đo chữ (TMP đo chính xác khi đối tượng đang bật)
            Layout(spec.Reward);
        }

        /// <summary>Xếp dọc theo số đo Figma: chữ ở y 100 · cách 12 · (khay + 14) · dải ngăn · +35 nút chính 64 · +12 nút phụ 56 · đáy 52.</summary>
        private void Layout(ShopReward reward)
        {
            float bodyWidth = bodyText.rectTransform.sizeDelta.x;
            float bodyH = bodyText.GetPreferredValues(bodyText.text, bodyWidth, 1000f).y > 40f ? 64f : 32f;
            float y = 100f;
            Size(bodyText.rectTransform, bodyH);
            Top(bodyText.rectTransform, y);
            y += bodyH + 12f;

            bool hasTray = reward != null && reward.ItemCount > 0;
            tray.gameObject.SetActive(hasTray);
            if (hasTray)
            {
                float h = tray.Show(reward);
                Top((RectTransform)tray.transform, y);
                y += h + 14f;
            }

            Top(divider, y);
            y += 35f;
            Top((RectTransform)primaryButton.transform, y);
            y += 64f;
            if (secondaryButton.gameObject.activeSelf)
            {
                y += 12f;
                Top((RectTransform)secondaryButton.transform, y);
                y += 56f;
            }
            float height = y + 52f;
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, height);
            panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, 540f - centerY);
        }

        private static void Size(RectTransform rt, float h) => rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);

        /// <summary>Đặt mép trên của <paramref name="rt"/> (neo trên-trái của khung) tại y, bất kể tâm xoay.</summary>
        private static void Top(RectTransform rt, float y) =>
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(y + (1f - rt.pivot.y) * rt.sizeDelta.y));
    }
}
