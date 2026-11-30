using System;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 02 Home): thẻ người chơi (avatar + tên) · ví coin + nút + · bánh răng · logo · bàn bài ·
    /// CHƠI / MÀN N · VÔ TẬN · thanh điều hướng. Tab Cửa hàng / Bộ sưu tập hiện trang riêng (bước K2 / K3 làm nội dung).
    /// Chỉ hiển thị + báo sự kiện; HomeController (App) quyết định làm gì.
    /// </summary>
    public class HomeView : MonoBehaviour
    {
        [Header("Thanh trên")]
        [SerializeField] private Button profileButton;
        [SerializeField] private Image avatarImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private Button coinButton;
        [SerializeField] private Button settingsButton;

        [Header("Trang chủ")]
        [SerializeField] private Button playButton;
        [SerializeField] private TextMeshProUGUI playLevelText;
        [SerializeField] private Button endlessButton;

        [Header("Tab")]
        [SerializeField] private NavBar navBar;
        [Tooltip("Nội dung từng tab theo thứ tự NavBar: Cửa hàng, Trang chủ, Bộ sưu tập.")]
        [SerializeField] private GameObject[] pages;

        public event Action ProfileClicked;
        public event Action CoinsClicked;
        public event Action SettingsClicked;
        public event Action PlayClicked;
        public event Action EndlessClicked;

        private string _playerName = "";
        private int _levelId;

        private void Awake()
        {
            profileButton.onClick.AddListener(() => ProfileClicked?.Invoke());
            coinButton.onClick.AddListener(() => CoinsClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            endlessButton.onClick.AddListener(() => EndlessClicked?.Invoke());
            if (navBar != null) navBar.TabChanged += ShowPage;
            Loc.Changed += Refresh;
        }

        private void OnDestroy()
        {
            if (navBar != null) navBar.TabChanged -= ShowPage;
            Loc.Changed -= Refresh;
        }

        /// <summary>Avatar + tên (rỗng = "Người chơi" theo ngôn ngữ).</summary>
        public void SetProfile(Sprite avatar, string playerName)
        {
            if (avatarImage != null && avatar != null) avatarImage.sprite = avatar;
            _playerName = playerName ?? "";
            Refresh();
        }

        public void SetCoins(int coins)
        {
            if (coinText != null) coinText.text = Loc.Number(coins);
        }

        /// <summary>Level nút CHƠI sẽ vào (chữ "MÀN 09").</summary>
        public void SetLevel(int levelId)
        {
            _levelId = levelId;
            Refresh();
        }

        /// <summary>Chuyển tab (vd bấm ví coin → Cửa hàng).</summary>
        public void SelectTab(int tab)
        {
            if (navBar != null) navBar.Select(tab);
            ShowPage(tab);
        }

        private void ShowPage(int tab)
        {
            for (int i = 0; i < pages.Length; i++)
                if (pages[i] != null) pages[i].SetActive(i == tab);
        }

        private void Refresh()
        {
            if (nameText != null) nameText.text = string.IsNullOrEmpty(_playerName) ? Loc.Get("home.player") : _playerName;
            if (playLevelText != null) playLevelText.text = Loc.Format("home.level", _levelId.ToString("00"));
        }
    }
}
