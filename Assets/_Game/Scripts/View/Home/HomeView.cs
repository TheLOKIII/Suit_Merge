using System;
using SuitMerge.View.Localization;
using SuitMerge.View.Shop;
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

        [Header("Bước K2: thanh trên + nền theo tab")]
        [Tooltip("Thanh trên của từng tab theo thứ tự NavBar (cùng 1 đối tượng được dùng cho nhiều tab). Trống = không đổi.")]
        [SerializeField] private GameObject[] tabHeaders;
        [Tooltip("Ảnh nền phủ kín màn hình (Canvas/Nền).")]
        [SerializeField] private Image background;
        [Tooltip("Nền của từng tab theo thứ tự NavBar (trống = giữ nền hiện tại).")]
        [SerializeField] private Sprite[] tabBackgrounds;

        public event Action ProfileClicked;
        /// <summary>Bước K2: vừa chuyển sang tab (vd mở Cửa hàng → báo ưu đãi hết hạn).</summary>
        public event Action<int> TabShown;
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

        /// <summary>Số coin ở ví; <paramref name="animate"/> = đếm dần (bước K2, khi mua / nhận quà).</summary>
        public void SetCoins(int coins, bool animate = false)
        {
            if (coinText == null) return;
            var counter = coinText.GetComponent<CoinCounter>();
            if (counter != null) counter.Set(coins, animate);
            else coinText.text = Loc.Number(coins);
        }

        public int CurrentTab => navBar != null ? navBar.Current : NavBar.Home;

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

            if (tabHeaders != null && tabHeaders.Length > 0)
            {
                foreach (GameObject h in tabHeaders)
                    if (h != null) h.SetActive(false);
                if (tab >= 0 && tab < tabHeaders.Length && tabHeaders[tab] != null) tabHeaders[tab].SetActive(true);
            }

            if (background != null && tabBackgrounds != null && tab >= 0 && tab < tabBackgrounds.Length && tabBackgrounds[tab] != null)
            {
                background.sprite = tabBackgrounds[tab];
                var fitter = background.GetComponent<AspectRatioFitter>();
                if (fitter != null) fitter.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;
            }
            TabShown?.Invoke(tab);
        }

        private void Refresh()
        {
            if (nameText != null) nameText.text = string.IsNullOrEmpty(_playerName) ? Loc.Get("home.player") : _playerName;
            if (playLevelText != null) playLevelText.text = Loc.Format("home.level", _levelId.ToString("00"));
        }
    }
}
