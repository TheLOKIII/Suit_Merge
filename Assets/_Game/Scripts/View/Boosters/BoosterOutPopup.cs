using System;
using SuitMerge.Core.Level;
using SuitMerge.Core.Session;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D2 (Figma 26 "HẾT HOÀN TÁC"): hết lượt booster trong màn — ô booster + mô tả, nút vàng "60 · MUA 1 LƯỢT",
    /// "Bạn đang có 640 coin", ✕. Bấm mua → App trừ coin, +1 lượt và dùng luôn (quyết định 30/11).
    /// </summary>
    public class BoosterOutPopup : PopupView
    {
        [SerializeField] private Image hero;
        [SerializeField] private Image slotIcon;
        [Tooltip("Icon booster theo thứ tự Undo, Swap, Hammer, Joker.")]
        [SerializeField] private Sprite[] icons = Array.Empty<Sprite>();
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI buyLabel;
        [SerializeField] private TextMeshProUGUI haveText;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button closeButton;

        public event Action<BoosterType> BuyClicked;
        public event Action Closed;

        private BoosterType _type;
        private int _price;
        private int _coins;

        private void Awake()
        {
            buyButton.onClick.AddListener(() =>
            {
                Hide();
                BuyClicked?.Invoke(_type);
            });
            closeButton.onClick.AddListener(() =>
            {
                Hide();
                Closed?.Invoke();
            });
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        public void Show(BoosterType type, int price, int coins)
        {
            _type = type;
            _price = price;
            _coins = coins;
            Sprite icon = (int)type < icons.Length ? icons[(int)type] : null;
            if (icon != null)
            {
                hero.sprite = icon;
                slotIcon.sprite = icon;
            }
            Refresh();
            Open();
        }

        private void Refresh()
        {
            titleText.text = Loc.Format("booster.out_title", BoosterText.Upper(_type));
            bodyText.text = Loc.Format("booster.out_body", BoosterText.Name(_type));
            nameText.text = BoosterText.Upper(_type);
            descText.text = BoosterText.Desc(_type);
            buyLabel.text = Loc.Format("booster.buy_one", Loc.Number(_price));
            haveText.text = Loc.Format("booster.have_coins", Loc.Number(_coins));
        }
    }
}
