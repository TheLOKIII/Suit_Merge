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
    /// Bước D2 (Figma 29 "CHƯA ĐỦ COIN"): "Mua Búa cần 120 coin. Bạn còn thiếu" + số thiếu lớn, ô "Bạn có 80 / Cần 120"
    /// + thanh tiến độ, nút vàng MUA COIN (App hỏi bỏ ván rồi sang Cửa hàng), ✕.
    /// </summary>
    public class BoosterNoCoinPopup : PopupView
    {
        [SerializeField] private Image needIcon;
        [SerializeField] private Sprite[] icons = Array.Empty<Sprite>();
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI shortText;
        [SerializeField] private TextMeshProUGUI haveText;
        [SerializeField] private TextMeshProUGUI needText;
        [Tooltip("Thanh đầy (9-slice) — rộng theo tỉ lệ coin đang có / giá.")]
        [SerializeField] private RectTransform fill;
        [SerializeField] private float trackWidth = 320f;
        [SerializeField] private float minFillWidth = 40f;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button closeButton;

        public event Action BuyCoinsClicked;
        public event Action Closed;

        private BoosterType _type;
        private int _price;
        private int _coins;

        private void Awake()
        {
            buyButton.onClick.AddListener(() =>
            {
                Hide();
                BuyCoinsClicked?.Invoke();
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
            _price = Mathf.Max(1, price);
            _coins = Mathf.Max(0, coins);
            if ((int)type < icons.Length && icons[(int)type] != null) needIcon.sprite = icons[(int)type];
            float ratio = Mathf.Clamp01((float)_coins / _price);
            fill.gameObject.SetActive(ratio > 0f);
            fill.sizeDelta = new Vector2(Mathf.Max(minFillWidth, trackWidth * ratio), fill.sizeDelta.y);
            Refresh();
            Open();
        }

        private void Refresh()
        {
            bodyText.text = Loc.Format("booster.nocoin_body", BoosterText.Name(_type), Loc.Number(_price));
            shortText.text = Loc.Number(Mathf.Max(0, _price - _coins));
            haveText.text = Loc.Format("booster.have_n", Loc.Number(_coins));
            needText.text = Loc.Format("booster.need_n", Loc.Number(_price));
        }
    }
}
