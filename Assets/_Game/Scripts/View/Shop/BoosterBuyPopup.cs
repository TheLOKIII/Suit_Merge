using System;
using SuitMerge.Core.Level;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2 (Figma 18): "MUA BÚA?" — icon booster lớn · Giá 1 lượt / Bạn đang có · nút MUA 120 · HỦY · ✕.
    /// Thiếu coin: số "Bạn đang có" đỏ, nút đổi thành MUA THÊM COIN (đóng popup và cuộn tới mục Coin).
    /// </summary>
    public class BoosterBuyPopup : PopupView
    {
        [SerializeField] private Image icon;
        [Tooltip("Icon booster lớn theo thứ tự Undo, Swap, Hammer, Joker.")]
        [SerializeField] private Sprite[] boosterIcons;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private TextMeshProUGUI haveText;
        [SerializeField] private Color haveColor = new Color32(0xFF, 0xE0, 0x8A, 0xFF);
        [SerializeField] private Color shortColor = new Color32(0xFF, 0x6B, 0x6B, 0xFF);
        [SerializeField] private Button buyButton;
        [SerializeField] private TextMeshProUGUI buyLabel;
        [SerializeField] private GameObject buyCoinIcon;
        [SerializeField] private Button cancelButton;
        [SerializeField] private Button closeButton;

        /// <summary>Đủ coin, bấm MUA.</summary>
        public event Action<BoosterType> BuyClicked;
        /// <summary>Thiếu coin, bấm MUA THÊM COIN.</summary>
        public event Action MoreCoinsClicked;

        private bool _ready;
        private BoosterType _type;
        private bool _enough;
        private float _labelLeft;
        private float _labelRight;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            _labelLeft = buyLabel.rectTransform.offsetMin.x;
            _labelRight = buyLabel.rectTransform.offsetMax.x;
            buyButton.onClick.AddListener(() =>
            {
                Hide();
                if (_enough) BuyClicked?.Invoke(_type);
                else MoreCoinsClicked?.Invoke();
            });
            cancelButton.onClick.AddListener(Hide);
            closeButton.onClick.AddListener(Hide);
        }

        private void Awake() => Init();

        /// <param name="name">Tên booster đã dịch (vd "BÚA").</param>
        public void Show(BoosterType type, string name, int price, int coins)
        {
            Init();
            _type = type;
            _enough = coins >= price;
            int i = (int)type;
            if (boosterIcons != null && i < boosterIcons.Length) icon.sprite = boosterIcons[i];
            titleText.text = Loc.Format("shop.buy_title", name);
            priceText.text = Loc.Number(price);
            haveText.text = Loc.Number(coins);
            haveText.color = _enough ? haveColor : shortColor;

            buyCoinIcon.SetActive(_enough);
            buyLabel.text = _enough ? Loc.Format("shop.buy_coins", Loc.Number(price)) : Loc.Get("shop.more_coins");
            // Có icon coin: chữ nằm bên phải icon; không có: chữ căn giữa cả nút
            RectTransform rt = buyLabel.rectTransform;
            rt.offsetMin = new Vector2(_enough ? _labelLeft : 10f, rt.offsetMin.y);
            rt.offsetMax = new Vector2(_enough ? _labelRight : -10f, rt.offsetMax.y);
            Open();
        }
    }
}
