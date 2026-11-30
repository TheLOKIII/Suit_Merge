using System;
using SuitMerge.Core.Shop;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2: popup giới thiệu 1 gói rồi mua bằng tiền thật (giả lập).
    /// Dựng 2 bản: Figma 52 "ƯU ĐÃI KHỞI ĐẦU" (dòng chào · −80% · đếm giờ · giá gạch) và
    /// Figma 53 "GÓI MINI" (câu giới thiệu). Ô nào bản đó không có thì để trống trong Inspector.
    /// </summary>
    public class ShopOfferPopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image hero;
        [Tooltip("52: \"Chào mừng bạn vượt qua màn 08!\" (bỏ trống ở 53).")]
        [SerializeField] private TextMeshProUGUI subText;
        [Tooltip("52: \"−80%\".")]
        [SerializeField] private TextMeshProUGUI discountText;
        [SerializeField] private RewardTray tray;
        [Tooltip("52: \"Còn 47:59:12\".")]
        [SerializeField] private TextMeshProUGUI timerText;
        [Tooltip("52: giá gốc bị gạch.")]
        [SerializeField] private TextMeshProUGUI oldPriceText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button closeButton;

        public event Action<string> BuyClicked;

        private bool _ready;
        private string _productId;

        public string ProductId => IsShown ? _productId : null;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            buyButton.onClick.AddListener(() =>
            {
                Hide();
                if (_productId != null) BuyClicked?.Invoke(_productId);
            });
            closeButton.onClick.AddListener(Hide);
        }

        private void Awake() => Init();

        /// <param name="title">Tiêu đề đã dịch.</param>
        /// <param name="heroSprite">Hình gói (null = giữ hình dựng sẵn).</param>
        /// <param name="sub">Dòng phụ (52) — null nếu không có.</param>
        /// <param name="timer">"Còn 47:59:12" (52) — null nếu không có.</param>
        public void Show(ShopProduct product, string title, Sprite heroSprite, string sub, string timer)
        {
            Init();
            _productId = product.Id;
            titleText.text = title;
            if (heroSprite != null && hero != null) hero.sprite = heroSprite;
            if (subText != null) subText.text = sub ?? "";
            if (discountText != null)
            {
                bool hasFull = product.FullPriceVnd > product.PriceVnd;
                discountText.gameObject.SetActive(hasFull);
                if (hasFull) discountText.text = "−" + Mathf.RoundToInt(100f * (1f - (float)product.PriceVnd / product.FullPriceVnd)) + "%";
            }
            if (tray != null) tray.Show(product.Reward);
            SetTimer(timer);
            if (oldPriceText != null) oldPriceText.text = product.FullPriceVnd > 0 ? "<s>" + Vnd(product.FullPriceVnd) + "</s>" : "";
            priceText.text = Vnd(product.PriceVnd);
            Open();
        }

        public void SetTimer(string timer)
        {
            if (timerText != null) timerText.text = timer ?? "";
        }

        public static string Vnd(int amount) => Loc.Number(amount) + "₫";
    }
}
