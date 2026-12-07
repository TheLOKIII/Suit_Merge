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
        [Tooltip("Docs 118: icon đồng hồ trong ô viên thuốc — lắc nhẹ khi còn dưới 1 giờ.")]
        [SerializeField] private RectTransform timerIcon;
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
        public void Show(ShopProduct product, string title, Sprite heroSprite, string sub, string timer, string localizedPrice = null)
        {
            Init();
            _productId = product.Id;
            titleText.text = title;
            if (heroSprite != null && hero != null) hero.sprite = heroSprite;
            if (subText != null)
            {
                subText.text = sub ?? "";
                if (!string.IsNullOrEmpty(sub))
                {
                    subText.color = new Color32(0xFF, 0xF8, 0xE7, 0xFF);
                    if (discountText != null && discountText.fontSharedMaterial != null)
                        subText.fontSharedMaterial = discountText.fontSharedMaterial;
                }
            }
            if (discountText != null)
            {
                bool hasFull = product.FullPriceVnd > product.PriceVnd;
                discountText.gameObject.SetActive(hasFull);
                if (hasFull) discountText.text = "−" + Mathf.RoundToInt(100f * (1f - (float)product.PriceVnd / product.FullPriceVnd)) + "%";
            }
            if (tray != null) tray.Show(product.Reward);
            SetTimer(timer, _urgent);
            if (oldPriceText != null)
            {
                bool hasOld = product.FullPriceVnd > product.PriceVnd;
                oldPriceText.gameObject.SetActive(hasOld);
                oldPriceText.text = hasOld ? "<s>" + ShopPriceFormat.Format(product.FullPriceVnd, Loc.IsEnglish) + "</s>" : "";
            }
            priceText.text = ShopPriceFormat.ResolvePrice(product.PriceVnd, Loc.IsEnglish, localizedPrice);
            Transform signTf = buyButton != null ? buyButton.transform.Find("Ký hiệu ₫") : null;
            if (signTf != null && signTf.TryGetComponent(out TextMeshProUGUI sign))
                sign.text = ShopPriceFormat.CurrencySymbol(Loc.IsEnglish, localizedPrice);
            Open();
        }

        private static readonly Color UrgentRed = new Color32(0xC8, 0x14, 0x1E, 0xFF); // Docs 120: chữ đỏ đậm trên ô vàng
        private Color? _timerColor;
        private bool _urgent;

        public void SetTimer(string timer) => SetTimer(timer, false);

        /// <summary>Docs 118 (bạn chốt): <paramref name="urgent"/> = còn dưới 1 giờ → chữ đỏ, icon đồng hồ lắc nhẹ.</summary>
        public void SetTimer(string timer, bool urgent)
        {
            if (timerText == null) return;
            timerText.text = timer ?? "";
            _timerColor ??= timerText.color;
            timerText.color = urgent ? UrgentRed : _timerColor.Value;
            _urgent = urgent;
            if (!urgent && timerIcon != null) timerIcon.localRotation = Quaternion.identity;
        }

        // Docs 120: LateUpdate → khi gấp, nhịp lắc này đè nhịp "tích tắc" của OfferHighlight
        private void LateUpdate()
        {
            if (!_urgent || timerIcon == null) return;
            // lắc 3 nhịp nhanh rồi nghỉ, mỗi 1,5 giây
            float k = Time.unscaledTime % 1.5f;
            timerIcon.localRotation = Quaternion.Euler(0f, 0f, k < 0.45f ? Mathf.Sin(k / 0.45f * Mathf.PI * 6f) * 12f * (1f - k / 0.45f) : 0f);
        }

        public static string Vnd(int amount) => Loc.Number(amount) + "₫";
    }
}
