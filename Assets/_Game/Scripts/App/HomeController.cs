using SuitMerge.Core.Level;
using SuitMerge.Core.Progress;
using SuitMerge.View.Animation;
using SuitMerge.View.Home;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using SuitMerge.View.Skins;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước K1 (Figma 02 Home): nối màn Home với dữ liệu lưu và luồng scene.
    /// CHƠI → Trước màn (04) → BẮT ĐẦU → scene Game · VÔ TẬN → Endless · avatar → Hồ sơ (70) · ⚙ → Cài đặt (05)
    /// · ví coin → tab Cửa hàng. Nhạc nền phát tiếp từ Game (cùng bảng âm).
    /// </summary>
    public class HomeController : MonoBehaviour
    {
        [Tooltip("Data/Levels/level_0xx.json — giống danh sách của GameBootstrap.")]
        [SerializeField] private TextAsset[] levelFiles;
        [SerializeField] private SfxTheme sfxTheme;
        [Tooltip("6 ảnh avatar (Common/Avatar 1–6) theo thứ tự.")]
        [SerializeField] private Sprite[] avatars;

        [SerializeField] private HomeView home;
        [SerializeField] private PreLevelPopup preLevelPopup;
        [SerializeField] private ProfilePopup profilePopup;
        [SerializeField] private SettingsPopup settingsPopup;
        [Tooltip("Công cụ thử chọn level — chỉ hiện trong Editor.")]
        [SerializeField] private DevLevelPicker devLevelPicker;
        [Tooltip("Bước K2: tab Cửa hàng.")]
        [SerializeField] private ShopController shop;
        [Tooltip("Bước K3: tab Bộ sưu tập.")]
        [SerializeField] private CollectionController collection;

        private LevelFlow _levels;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _levels = new LevelFlow(levelFiles);
            // Bước K3b: âm thanh theo theme đang dùng ở MỌI màn (đã chốt) — chưa dựng ThemeRegistry thì dùng bảng âm gán sẵn
            GameSkin skin = ThemeRegistry.Get(SaveData.EquippedTheme);
            if (skin != null && skin.audio != null) AudioService.Theme = skin.audio;
            else if (sfxTheme != null) AudioService.Theme = sfxTheme;
            AppSkinSwap.Apply(skin); // bước H: Home, Shop, Bộ sưu tập, popup theo theme đang dùng
        }

        private void OnEnable()
        {
            home.PlayClicked += OnPlay;
            home.EndlessClicked += OnEndless;
            home.ProfileClicked += OnProfile;
            home.SettingsClicked += OnSettings;
            home.CoinsClicked += OnCoins;
            if (preLevelPopup != null) preLevelPopup.StartClicked += OnStartLevel;
            if (profilePopup != null) profilePopup.Saved += OnProfileSaved;
            if (devLevelPicker != null) devLevelPicker.LevelChosen += OnDevLevel;
            home.TabShown += OnTabShown;
            SaveData.Changed += OnSaveChanged;
            if (collection != null)
            {
                collection.CoinsClicked += OnCoins;
                collection.ShopRequested += OnShopThemes;
            }
        }

        private void OnDisable()
        {
            home.PlayClicked -= OnPlay;
            home.EndlessClicked -= OnEndless;
            home.ProfileClicked -= OnProfile;
            home.SettingsClicked -= OnSettings;
            home.CoinsClicked -= OnCoins;
            if (preLevelPopup != null) preLevelPopup.StartClicked -= OnStartLevel;
            if (profilePopup != null) profilePopup.Saved -= OnProfileSaved;
            if (devLevelPicker != null) devLevelPicker.LevelChosen -= OnDevLevel;
            home.TabShown -= OnTabShown;
            SaveData.Changed -= OnSaveChanged;
            if (collection != null)
            {
                collection.CoinsClicked -= OnCoins;
                collection.ShopRequested -= OnShopThemes;
            }
        }

        private void Start()
        {
            AudioService.PlayMusic();
            if (devLevelPicker != null) devLevelPicker.SetLevels(_levels.Ids);
            if (preLevelPopup != null) preLevelPopup.HideImmediate();
            if (profilePopup != null) profilePopup.HideImmediate();
            if (settingsPopup != null) settingsPopup.HideImmediate();
            Refresh();
            if (shop != null)
            {
                shop.SetCurrentLevel(CurrentLevelId);
                // Bước K3b: vừa chơi thử theme → Cửa hàng, mục Theme + popup "THÍCH THEME NÀY?"
                string trial = SceneFlow.ConsumeTrialEnded();
                if (trial != null)
                {
                    home.SelectTab(NavBar.Shop);
                    shop.ScrollToThemes();
                    shop.ShowTrialEnded(trial);
                }
                else if (SceneFlow.ConsumeShopCoins()) // bước D2: bỏ ván để mua coin (popup 29) → Cửa hàng, mục Coin
                {
                    home.SelectTab(NavBar.Shop);
                    shop.ScrollToCoins();
                }
                else shop.OnHomeShown(); // bước K2: Gói khởi đầu tự bật 1 lần sau L8
            }
        }

        private int CurrentLevelId => ProgressRules.CurrentLevelId(_levels.Ids, SaveData.HighestLevelCleared);

        private void Refresh()
        {
            home.SetProfile(Avatar(SaveData.AvatarIndex), SaveData.PlayerName);
            home.SetCoins(SaveData.Coins);
            home.SetLevel(CurrentLevelId);
        }

        private Sprite Avatar(int index) =>
            avatars != null && index >= 0 && index < avatars.Length ? avatars[index] : null;

        private void OnPlay()
        {
            LevelData level = _levels.ById(CurrentLevelId);
            if (level == null)
            {
                Debug.LogError("[Suit Merge] Chưa gán file level cho HomeController — chạy lại menu K1.");
                return;
            }
            if (preLevelPopup != null) preLevelPopup.Show(level, SaveData.BoosterCounts());
            else SceneFlow.PlayLevel(level.Id);
        }

        private void OnStartLevel(int levelId)
        {
            Debug.Log($"[Suit Merge] Home → Level {levelId}");
            SceneFlow.PlayLevel(levelId);
        }

        private void OnDevLevel(int levelId)
        {
            Debug.Log($"[Suit Merge] (Thử) chọn Level {levelId}");
            LevelData level = _levels.ById(levelId);
            if (level != null && preLevelPopup != null) preLevelPopup.Show(level, SaveData.BoosterCounts());
            else SceneFlow.PlayLevel(levelId);
        }

        private void OnEndless() => SceneFlow.PlayEndless();

        private void OnProfile()
        {
            if (profilePopup != null) profilePopup.Show(SaveData.AvatarIndex, SaveData.PlayerName, SaveData.MaxNameLength);
        }

        private void OnProfileSaved(int avatar, string playerName)
        {
            SaveData.AvatarIndex = avatar;
            // Giữ nguyên chữ mặc định "Người chơi" (không lưu cứng theo ngôn ngữ đang chọn)
            SaveData.PlayerName = playerName == Loc.Get("home.player") ? "" : playerName;
            Refresh();
        }

        private void OnSettings()
        {
            if (settingsPopup != null) settingsPopup.Show();
        }

        /// <summary>Nút + ở ví: sang tab Cửa hàng và cuộn tới mục Coin.</summary>
        private void OnCoins()
        {
            home.SelectTab(NavBar.Shop);
            if (shop != null) shop.ScrollToCoins();
        }

        /// <summary>Bước K3: Bộ sưu tập "XEM Ở SHOP" → tab Cửa hàng, cuộn tới mục Theme.</summary>
        private void OnShopThemes()
        {
            home.SelectTab(NavBar.Shop);
            if (shop != null) shop.ScrollToThemes();
        }

        private void OnTabShown(int tab)
        {
            if (tab == NavBar.Shop && shop != null) shop.OnShopShown();
        }

        /// <summary>Bước K2: coin đổi (mua, nhận quà) → ví Home đếm dần tới số mới.</summary>
        private void OnSaveChanged() => home.SetCoins(SaveData.Coins, animate: true);
    }
}
