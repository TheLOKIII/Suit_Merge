using System;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K3b: 1 thẻ theme trong mục THEME (Figma 06).
    /// Chưa có → cao 300 (Docs 120): nút to "Chỉ theme · coin" · nút to "Theme + quà · ₫" (ShopProductHook); bỏ CHƠI THỬ.
    /// Đã có (đã chốt: giống thẻ Velvet) → cao 228: nút xanh DÙNG THEME / xám ĐANG DÙNG + "Đổi theme trong Bộ sưu tập".
    /// Bấm ảnh theme (chưa có) → chi tiết (Figma 09 / 10).
    /// </summary>
    public class ThemeShopCard : MonoBehaviour
    {
        /// <summary>Docs 118: bỏ CHƠI THỬ, 2 nút gói to. Docs 120: cao 300 để nút gói nằm gọn trong viền trong (lòng tới y 273).</summary>
        public const float SaleHeight = 300f;
        public const float OwnedHeight = 228f;

        [SerializeField] private string themeId;
        [SerializeField] private Button thumbButton;
        [Tooltip("Giá coin + gói ₫ + CHƠI THỬ (chỉ khi chưa có).")]
        [SerializeField] private GameObject saleGroup;
        [SerializeField] private Button coinButton;
        [SerializeField] private Button trialButton;
        [Tooltip("Docs 118: khối ảnh + khung — căn giữa theo chiều cao thẻ (bán / đã có).")]
        [SerializeField] private RectTransform thumbRoot;
        [Tooltip("DÙNG THEME / ĐANG DÙNG + dòng gợi ý (khi đã có).")]
        [SerializeField] private GameObject ownedGroup;
        [SerializeField] private Button useButton;
        [SerializeField] private GameObject inUseLook;

        public string ThemeId => themeId;

        public event Action<string> CoinClicked;
        public event Action<string> TrialClicked;
        public event Action<string> DetailsClicked;
        public event Action<string> UseClicked;

        private bool _ready, _owned;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            if (coinButton != null) coinButton.onClick.AddListener(() => CoinClicked?.Invoke(themeId));
            if (trialButton != null) trialButton.onClick.AddListener(() => TrialClicked?.Invoke(themeId));
            if (useButton != null) useButton.onClick.AddListener(() => UseClicked?.Invoke(themeId));
            if (thumbButton != null) thumbButton.onClick.AddListener(() => { if (!_owned) DetailsClicked?.Invoke(themeId); });
        }

        private void Awake() => Init();

        /// <summary>Đổi trạng thái thẻ; trả chiều cao mới (ShopPage xếp lại mục THEME).</summary>
        public float Set(bool owned, bool inUse)
        {
            Init();
            _owned = owned;
            if (saleGroup != null) saleGroup.SetActive(!owned);
            if (ownedGroup != null) ownedGroup.SetActive(owned);
            if (useButton != null) useButton.gameObject.SetActive(owned && !inUse);
            if (inUseLook != null) inUseLook.SetActive(owned && inUse);
            float h = owned ? OwnedHeight : SaleHeight;
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);
            if (thumbRoot != null) // neo trên-trái: y âm = xuống dưới
                thumbRoot.anchoredPosition = new Vector2(thumbRoot.anchoredPosition.x, -Mathf.Round((h - thumbRoot.rect.height) * 0.5f));
            return h;
        }
    }
}
