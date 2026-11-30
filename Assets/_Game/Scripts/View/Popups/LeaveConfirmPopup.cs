using System;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước B2 (Velvet, Figma 20 "RỜI VÁN?"): hỏi lại khi bấm VỀ HOME trong popup Tạm dừng.
    /// Level: "Tiến độ của ván đang chơi sẽ mất." · Endless: ván kết thúc, điểm vẫn tính kỷ lục. Ở LẠI / RỜI VÁN.
    /// Bước D2: cũng dùng khi bấm MUA COIN ở popup 29 (thiếu coin mua booster) — câu hỏi đổi thành "Bỏ ván để tới Cửa hàng…".
    /// </summary>
    public class LeaveConfirmPopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private Button stayButton;
        [SerializeField] private Button leaveButton;

        public event Action StayClicked;
        public event Action LeaveClicked;

        private bool _endless;
        private bool _forShop;

        /// <summary>Bước D2: lần hiện này là hỏi bỏ ván để sang Cửa hàng.</summary>
        public bool ForShop => _forShop;

        private void Awake()
        {
            stayButton.onClick.AddListener(() => StayClicked?.Invoke());
            leaveButton.onClick.AddListener(() => LeaveClicked?.Invoke());
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        public void Show(bool endless, bool forShop = false)
        {
            _endless = endless;
            _forShop = forShop;
            Refresh();
            Open();
        }

        private void Refresh()
        {
            if (bodyText != null) bodyText.text = Loc.Get((_forShop ? "leave.shop_body" : "leave.body") + (_endless ? "_endless" : ""));
        }
    }
}
