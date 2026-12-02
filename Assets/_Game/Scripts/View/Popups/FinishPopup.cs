using System;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước F4 (bạn chốt 02/12): popup "HOÀN THÀNH 50 MÀN!". Hiện 1 lần, sau popup thắng của màn cuối (L50, rương lớn).
    /// CHƠI VÔ TẬN → chơi Vô tận · VỀ HOME. Dùng khung Velvet có sẵn (ruy băng vàng, cúp).
    /// </summary>
    public class FinishPopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private Button endlessButton;
        [SerializeField] private Button homeButton;

        public event Action EndlessClicked;
        public event Action HomeClicked;

        private int _levels;

        private void Awake()
        {
            endlessButton.onClick.AddListener(() => EndlessClicked?.Invoke());
            homeButton.onClick.AddListener(() => HomeClicked?.Invoke());
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        /// <param name="levels">Số màn đã vượt qua (id màn cuối).</param>
        public void Show(int levels)
        {
            _levels = levels;
            Refresh();
            Open();
        }

        private void Refresh()
        {
            if (bodyText != null) bodyText.text = Loc.Format("finish.body", _levels);
        }
    }
}
