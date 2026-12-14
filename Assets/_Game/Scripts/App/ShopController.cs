using System;
using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using SuitMerge.View.Shop;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước K2 (Figma 49–64, 18): nối tab Cửa hàng với ví lưu (SaveData), cửa hàng giả lập (FakeStore) và quảng cáo
    /// giả lập (FakeAds).
    /// Luồng mua tiền thật: bấm giá → 54 Đang xử lý (1,5 giây) → 55 Mua thành công / 62 Đã mua (Gỡ QC)
    /// hoặc 57 Đã huỷ · 58 Chưa hoàn tất · 59 Mất kết nối (ép bằng menu thử trong Editor).
    /// Booster mua bằng coin qua popup 18. Quà mỗi ngày 50 coin, quảng cáo 30 coin × 3 lượt / ngày (làm mới 0 giờ).
    /// Gói khởi đầu: sau L8 về Home tự bật 52 một lần + thẻ trong Shop đếm 48 giờ; hết giờ báo 63 một lần.
    /// Bước K3b (Figma 06, 09–14, 56): mua theme bằng coin (09 chi tiết · 10 thiếu coin · 11 xác nhận · 12 đã mở),
    /// gói theme + quà / trọn bộ bằng tiền (giả lập → 56), chơi thử (13 → 1 ván Vô tận → 14), DÙNG THEME ngay trong Shop.
    /// </summary>
    public class ShopController : MonoBehaviour
    {
        [SerializeField] private ShopPage page;
        [SerializeField] private BoosterBuyPopup boosterPopup;
        [Tooltip("Figma 52 Ưu đãi khởi đầu.")]
        [SerializeField] private ShopOfferPopup starterPopup;
        [Tooltip("Figma 53 chi tiết gói Combo.")]
        [SerializeField] private ShopOfferPopup packPopup;
        [SerializeField] private ShopProcessingPopup processingPopup;
        [SerializeField] private ShopResultPopup resultPopup;
        [Tooltip("Bước K3b: popup theme Figma 09 / 10 / 11 / 12 / 13 / 14.")]
        [SerializeField] private ThemeOfferPopup themePopup;

        [Header("Hình minh hoạ popup")]
        [SerializeField] private Sprite heroGift;
        [SerializeField] private Sprite heroCross;
        [SerializeField] private Sprite heroOffline;
        [SerializeField] private Sprite heroCoins;
        [SerializeField] private Sprite heroNoAds;
        [SerializeField] private Sprite heroClock;
        [Tooltip("Hình gói ở popup Ưu đãi khởi đầu (Figma 52: xe coin).")]
        [SerializeField] private Sprite starterHero;
        [Tooltip("Hình 4 gói Combo theo thứ tự Mini, Sức mạnh, Siêu cấp, Huyền thoại.")]
        [SerializeField] private Sprite[] comboHeroes;
        [Tooltip("Bước K3b: ổ khoá mở (Figma 56 ĐÃ MỞ THEME).")]
        [SerializeField] private Sprite heroUnlock;
        [Tooltip("Bước K3b: ảnh xem trước theme theo thứ tự Velvet, Thủy Mặc, Midnight Neon (Common/Theme/CommonThemePreview_*).")]
        [SerializeField] private Sprite[] themePreviews;

        private static readonly string[] ComboKeys = { "shop.combo_mini", "shop.combo_power", "shop.combo_super", "shop.combo_legend" };
        private static readonly string[] BoosterKeys = { "booster.undo", "booster.swap", "booster.hammer", "booster.joker" };

        private const float MinProcessingSeconds = 0.7f; // Q16-B (06/12): giữ "ĐANG XỬ LÝ" tối thiểu 0,7s khi cửa hàng trả kết quả tức thì

        private int _currentLevel = 1;
        private float _tick;
        private bool _busy;

        private void OnEnable()
        {
            page.BuyClicked += OnBuy;
            page.DetailsClicked += OnDetails;
            page.BoosterClicked += OnBooster;
            page.DailyClicked += OnDaily;
            page.AdClicked += OnAd;
            page.RestoreClicked += OnRestore;
            page.CoinsClicked += ScrollToCoins;
            boosterPopup.BuyClicked += OnBoosterBuy;
            boosterPopup.MoreCoinsClicked += ScrollToCoins;
            starterPopup.BuyClicked += OnBuy;
            packPopup.BuyClicked += OnBuy;
            page.ThemeCoinClicked += OnThemeCoin;
            page.ThemeTrialClicked += ShowTrial;
            page.ThemeDetailsClicked += OnThemeDetails;
            page.ThemeUseClicked += ThemeService.Equip;
            SaveData.Changed += OnSaveChanged;
            Loc.Changed += OnLanguage;
            StoreService.StoreReady += OnStoreReady;
        }

        private void OnDisable()
        {
            page.BuyClicked -= OnBuy;
            page.DetailsClicked -= OnDetails;
            page.BoosterClicked -= OnBooster;
            page.DailyClicked -= OnDaily;
            page.AdClicked -= OnAd;
            page.RestoreClicked -= OnRestore;
            page.CoinsClicked -= ScrollToCoins;
            boosterPopup.BuyClicked -= OnBoosterBuy;
            boosterPopup.MoreCoinsClicked -= ScrollToCoins;
            starterPopup.BuyClicked -= OnBuy;
            packPopup.BuyClicked -= OnBuy;
            page.ThemeCoinClicked -= OnThemeCoin;
            page.ThemeTrialClicked -= ShowTrial;
            page.ThemeDetailsClicked -= OnThemeDetails;
            page.ThemeUseClicked -= ThemeService.Equip;
            SaveData.Changed -= OnSaveChanged;
            Loc.Changed -= OnLanguage;
            StoreService.StoreReady -= OnStoreReady;
            _busy = false;
        }

        /// <summary>
        /// Tắt popup ở Awake (không phải Start): HomeController.Start có thể chạy TRƯỚC Start của lớp này và bật
        /// popup Ưu đãi khởi đầu — tắt ở Start sẽ đóng mất popup vừa bật.
        /// </summary>
        private void Awake()
        {
            boosterPopup.HideImmediate();
            starterPopup.HideImmediate();
            packPopup.HideImmediate();
            processingPopup.HideImmediate();
            resultPopup.HideImmediate();
            if (themePopup != null) themePopup.HideImmediate();
        }

        private void Start() => Refresh(false);

        private void Update()
        {
            _tick += Time.unscaledDeltaTime;
            if (_tick < 1f) return;
            _tick = 0f;
            RefreshTimers();
        }

        // ------------------------------------------------------------------ gọi từ HomeController

        /// <summary>Level nút CHƠI đang trỏ tới (mở / khoá booster trong Shop).</summary>
        public void SetCurrentLevel(int levelId)
        {
            _currentLevel = levelId;
            Refresh(false);
        }

        /// <summary>Home vừa mở: đủ điều kiện Gói khởi đầu lần đầu → bắt đầu đếm 48 giờ và bật popup 52.</summary>
        public void OnHomeShown()
        {
            if (StarterNow() != StarterState.NotStarted) return;
            SaveData.StarterStartUtc = DateTime.UtcNow;
            Debug.Log("[Suit Merge] Gói khởi đầu: mở bán 48 giờ");
            ShowStarterPopup();
        }

        /// <summary>Vừa mở tab Cửa hàng: Gói khởi đầu hết hạn mà chưa báo → popup 63 (1 lần).</summary>
        public void OnShopShown()
        {
            Refresh(false);
            if (StarterNow() != StarterState.Expired || SaveData.StarterExpiredShown) return;
            SaveData.StarterExpiredShown = true;
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = heroClock,
                Title = Loc.Get("shop.expired"),
                Body = Loc.Get("shop.expired_body"),
                Primary = Loc.Get("btn.other_packs"),
                OnPrimary = () => page.ScrollTo(ShopPage.Section.Combo),
            });
        }

        public void ScrollToCoins() => page.ScrollTo(ShopPage.Section.Coins);

        /// <summary>Bước K3: Bộ sưu tập "XEM Ở SHOP" → cuộn tới mục Theme.</summary>
        public void ScrollToThemes() => page.ScrollTo(ShopPage.Section.Theme);

        // ------------------------------------------------------------------ hiển thị

        private void OnSaveChanged() => Refresh(true);

        private void OnLanguage() => Refresh(false);

        private void OnStoreReady() => Refresh(false);

        private void Refresh(bool animate)
        {
            page.SetCoins(SaveData.Coins, animate);
            page.SetPrices(StoreService.GetLocalizedPrice);
            page.SetNoAdsOwned(SaveData.NoAds);
            page.SetBoostersUnlocked(CanBuyBooster);
            List<string> owned = SaveData.OwnedThemes;
            page.SetThemes(id => ThemeRules.IsOwned(id, owned), SaveData.EquippedTheme, ThemeRules.AllThemesForSale(owned));
            RefreshTimers();
        }

        private void RefreshTimers()
        {
            DateTime utc = DateTime.UtcNow;
            DateTime local = DateTime.Now;
            StarterState starter = StarterNow();
            string starterLeft = StarterCountdown(utc);
            page.SetStarter(starter == StarterState.Active, starterLeft);
            if (starterPopup.IsShown) starterPopup.SetTimer(Loc.Format("shop.time_left", starterLeft), StarterUrgent(utc));

            string untilMidnight = ShopRules.Countdown(ShopRules.UntilMidnight(local));
            page.SetDaily(ShopRules.DailyGiftReady(SaveData.DailyGiftDay, local), untilMidnight);
            int left = AdLeft(local);
            page.SetAd(left > 0, Loc.Format("shop.watch", left, ShopCatalog.AdGiftsPerDay), untilMidnight);
        }

        private static StarterState StarterNow() =>
            ShopRules.Starter(SaveData.HighestLevelCleared, SaveData.StarterBought, SaveData.StarterStartUtc, DateTime.UtcNow);

        private static string StarterCountdown(DateTime utc)
        {
            DateTime? start = SaveData.StarterStartUtc;
            return ShopRules.Countdown(start.HasValue ? ShopRules.StarterRemaining(start.Value, utc) : TimeSpan.FromHours(ShopCatalog.StarterHours));
        }

        /// <summary>Docs 118: còn dưới 1 giờ → ô đồng hồ đỏ + lắc.</summary>
        private static bool StarterUrgent(DateTime utc)
        {
            DateTime? start = SaveData.StarterStartUtc;
            return start.HasValue && ShopRules.StarterRemaining(start.Value, utc) < TimeSpan.FromHours(1);
        }

        private static int AdLeft(DateTime local) => ShopRules.AdGiftsLeft(SaveData.AdGiftDay, SaveData.AdGiftCount, local);

        private void ShowStarterPopup()
        {
            starterPopup.Show(ShopCatalog.Starter, Loc.Get("shop.starter_title"), starterHero,
                Loc.Format("shop.starter_welcome", ShopCatalog.StarterAfterLevel.ToString("00")),
                Loc.Format("shop.time_left", StarterCountdown(DateTime.UtcNow)),
                StoreService.GetLocalizedPrice(ShopCatalog.Starter.Id));
        }

        private void ShowResult(ShopResultPopup.Spec spec) => resultPopup.Show(spec);

        // ------------------------------------------------------------------ gói tiền thật (giả lập)

        private void OnDetails(string id)
        {
            ShopProduct p = ShopCatalog.ById(id);
            if (p == null) return;
            if (p.Kind == ProductKind.Starter)
            {
                if (StarterNow() == StarterState.Active) ShowStarterPopup();
                return;
            }
            int i = IndexOf(ShopCatalog.Combos, p);
            if (i < 0) return;
            packPopup.Show(p, Loc.Get(ComboKeys[i]), comboHeroes != null && i < comboHeroes.Length ? comboHeroes[i] : null, null, null,
                StoreService.GetLocalizedPrice(p.Id));
        }

        private void OnBuy(string id)
        {
            ShopProduct p = ShopCatalog.ById(id) ?? ThemeCatalog.ProductById(id);
            if (p == null) return;
            if (p.Kind == ProductKind.ThemeBundle && !BundleForSale(p)) return;
            if (p.Kind == ProductKind.NoAds && SaveData.NoAds) return;
            if (p.Kind == ProductKind.Starter && StarterNow() != StarterState.Active) return;
            StartPurchase(p);
        }

        private void StartPurchase(ShopProduct p)
        {
            if (_busy) return;
            _busy = true;
            float startedAt = Time.unscaledTime;
            AnalyticsService.LogIapAttempt(p.Id, p.PriceVnd);
            processingPopup.Show();
            StoreService.Buy(p, outcome =>
            {
                if (this == null) return;
                FinishProcessing(startedAt, () =>
                {
                    Debug.Log($"[Suit Merge] Cửa hàng: {p.Id} → {outcome}");
                    switch (outcome)
                    {
                        case StoreOutcome.Success:
                            AnalyticsService.LogIapSuccess(p.Id, p.PriceVnd);
                            if (p.Kind == ProductKind.NoAds) AnalyticsService.SetNoAdsContext(true);
                            Deliver(p);
                            break;
                        case StoreOutcome.Cancelled:
                            AnalyticsService.LogIapFail(p.Id, outcome.ToString());
                            ShowFailure(p, heroCross, "shop.cancelled", "shop.cancelled_body", "btn.back_shop");
                            break;
                        case StoreOutcome.Failed:
                            AnalyticsService.LogIapFail(p.Id, outcome.ToString());
                            ShowFailure(p, heroCross, "shop.failed", "shop.failed_body", "btn.back_shop");
                            break;
                        default:
                            AnalyticsService.LogIapFail(p.Id, outcome.ToString());
                            ShowFailure(p, heroOffline, "shop.offline", "shop.offline_body", "btn.later");
                            break;
                    }
                });
            });
        }

        private void FinishProcessing(float startedAt, Action done)
        {
            float remaining = MinProcessingSeconds - (Time.unscaledTime - startedAt);
            if (remaining > 0f && isActiveAndEnabled)
            {
                StartCoroutine(WaitProcessingThen(remaining, done));
                return;
            }
            processingPopup.Hide();
            _busy = false;
            done?.Invoke();
        }

        private IEnumerator WaitProcessingThen(float seconds, Action done)
        {
            yield return new WaitForSecondsRealtime(seconds);
            if (this == null) yield break;
            processingPopup.Hide();
            _busy = false;
            done?.Invoke();
        }

        private void ShowFailure(ShopProduct p, Sprite hero, string title, string body, string secondary)
        {
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = hero,
                Title = Loc.Get(title),
                Body = Loc.Get(body),
                Primary = Loc.Get("btn.retry"),
                OnPrimary = () => StartPurchase(p),
                Secondary = Loc.Get(secondary),
            });
        }

        private void Deliver(ShopProduct p)
        {
            Wallet w = SaveData.LoadWallet();
            ShopRules.Grant(w, p.Reward);
            SaveData.StoreWallet(w);
            if (p.Kind == ProductKind.Starter) SaveData.StarterBought = true;
            if (p.Kind == ProductKind.NoAds) SaveData.NoAds = true;
            if (p.Kind == ProductKind.ThemeBundle) ThemeService.Unlock(p);
            AudioService.Play(SfxId.Purchase);

            if (p.Kind == ProductKind.ThemeBundle)
            {
                ShowBundleUnlocked(p);
                return;
            }

            if (p.Kind == ProductKind.NoAds)
            {
                ShowResult(new ShopResultPopup.Spec
                {
                    Hero = heroNoAds,
                    Title = Loc.Get("shop.owned"),
                    Body = Loc.Format("shop.noads_body", Loc.Number(p.Reward.Coins)),
                    Primary = Loc.Get("btn.to_shop"),
                });
                return;
            }
            ShowSuccess(p.Reward);
        }

        private void ShowSuccess(ShopReward reward)
        {
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = heroGift,
                Title = Loc.Get("shop.success"),
                Body = Loc.Get("shop.success_body"),
                Reward = reward,
                Primary = Loc.Get("btn.great"),
            });
        }

        private void OnRestore()
        {
            if (_busy) return;
            _busy = true;
            float startedAt = Time.unscaledTime;
            processingPopup.Show();
            StoreService.Restore(_ =>
            {
                if (this == null) return;
                FinishProcessing(startedAt, () =>
                {
                    var restored = new List<string>();
                    if (SaveData.NoAds) restored.Add(Loc.Get("shop.noads_name"));
                    List<string> ownedThemes = SaveData.OwnedThemes;
                    foreach (ThemeInfo t in ThemeCatalog.All)
                        if (!t.IsDefault && ThemeRules.IsOwned(t.Id, ownedThemes)) restored.Add(ThemeName(t.Id));
                    ShowResult(new ShopResultPopup.Spec
                    {
                        Hero = heroGift,
                        Title = Loc.Get("shop.restored"),
                        Body = restored.Count > 0
                            ? Loc.Format("shop.restored_body", restored.Count, string.Join(" · ", restored))
                            : Loc.Get("shop.restored_none"),
                        Primary = Loc.Get("btn.great"),
                    });
                });
            });
        }

        // ------------------------------------------------------------------ booster (coin)

        private void OnBooster(BoosterType type)
        {
            if (!CanBuyBooster(type)) return;
            boosterPopup.Show(type, Loc.Get(BoosterKeys[(int)type]), ShopCatalog.BoosterPrice(type), SaveData.Coins);
        }

        private bool CanBuyBooster(BoosterType type) => ShopRules.IsBoosterUnlocked(type, _currentLevel)
            || SaveData.HasPreviousUnlock(type, _currentLevel);

        private void OnBoosterBuy(BoosterType type)
        {
            Wallet w = SaveData.LoadWallet();
            if (!ShopRules.TrySpend(w, ShopCatalog.BoosterPrice(type))) return;
            w.SetBooster(type, w.Booster(type) + 1);
            SaveData.StoreWallet(w);
            AudioService.Play(SfxId.Purchase);
            Debug.Log($"[Suit Merge] Mua 1 lượt {type} — còn {w.Coins} coin, đang có {w.Booster(type)} lượt");
            ShowSuccess(new ShopReward(0,
                type == BoosterType.Undo ? 1 : 0, type == BoosterType.Swap ? 1 : 0,
                type == BoosterType.Hammer ? 1 : 0, type == BoosterType.Joker ? 1 : 0));
        }

        // ------------------------------------------------------------------ quà miễn phí

        private void OnDaily()
        {
            DateTime now = DateTime.Now;
            if (!ShopRules.DailyGiftReady(SaveData.DailyGiftDay, now)) return;
            SaveData.DailyGiftDay = ShopRules.DayKey(now);
            SaveData.AddCoins(ShopCatalog.DailyGiftCoins);
            AudioService.Play(SfxId.CoinGain);
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = heroCoins,
                Title = Loc.Format("shop.coins_plus", Loc.Number(ShopCatalog.DailyGiftCoins)),
                Body = Loc.Get("shop.daily_body"),
                Primary = Loc.Get("btn.great"),
            });
        }

        private void OnAd()
        {
            int left = AdLeft(DateTime.Now);
            if (left <= 0) return;
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = heroGift,
                Title = Loc.Format("shop.ad_title", Loc.Number(ShopCatalog.AdGiftCoins)),
                Body = Loc.Format("shop.ad_body", left, ShopCatalog.AdGiftsPerDay),
                Primary = Loc.Get("btn.watch_ad"),
                OnPrimary = WatchAd,
                Close = true,
            });
        }

        private void WatchAd()
        {
            AdService.ShowRewarded(ok =>
            {
                if (this == null) return;
                AnalyticsService.LogRewardedAd("shop_gift", ok);
                if (!ok)
                {
                    ShowResult(new ShopResultPopup.Spec
                    {
                        Hero = heroOffline,
                        Title = Loc.Get("ad.unavailable_title"),
                        Body = Loc.Get("ad.unavailable_body"),
                        Primary = Loc.Get("btn.back_shop"),
                    });
                    return;
                }
                DateTime now = DateTime.Now;
                if (AdLeft(now) <= 0) return;
                SaveData.SetAdGifts(ShopRules.DayKey(now), ShopRules.AdCountAfterWatch(SaveData.AdGiftDay, SaveData.AdGiftCount, now));
                SaveData.AddCoins(ShopCatalog.AdGiftCoins);
                AudioService.Play(SfxId.CoinGain);
                ShowResult(new ShopResultPopup.Spec
                {
                    Hero = heroCoins,
                    Title = Loc.Format("shop.coins_plus", Loc.Number(ShopCatalog.AdGiftCoins)),
                    Body = Loc.Format("shop.ad_left", AdLeft(now), ShopCatalog.AdGiftsPerDay),
                    Primary = Loc.Get("btn.great"),
                });
            });
        }

        // ------------------------------------------------------------------ Bước K3b: theme

        private static readonly string[] ThemeNameKeys = { "theme.velvet", "theme.ink", "theme.neon" };
        private static readonly string[] ThemeDetailKeys = { "theme.velvet_desc", "theme.ink_detail", "theme.neon_detail" };

        private static string ThemeName(string id)
        {
            int i = ThemeCatalog.IndexOf(id);
            return i >= 0 ? Loc.Get(ThemeNameKeys[i]) : id;
        }

        private Sprite ThemePreview(string id)
        {
            int i = ThemeCatalog.IndexOf(id);
            return themePreviews != null && i >= 0 && i < themePreviews.Length ? themePreviews[i] : null;
        }

        /// <summary>Gói theme còn bán: gói lẻ khi chưa có theme đó; trọn bộ khi chưa có theme nào (đã chốt).</summary>
        private static bool BundleForSale(ShopProduct p)
        {
            List<string> owned = SaveData.OwnedThemes;
            if (p == ThemeCatalog.AllThemes) return ThemeRules.AllThemesForSale(owned);
            foreach (string id in ThemeCatalog.ThemesOf(p))
                if (!ThemeRules.ForSale(id, owned)) return false;
            return true;
        }

        /// <summary>Nút coin "Chỉ theme" (thẻ / popup 09 / 14): đủ coin → 11 MUA THEME?, thiếu → 10.</summary>
        private void OnThemeCoin(string id)
        {
            if (themePopup == null || !ThemeRules.ForSale(id, SaveData.OwnedThemes)) return;
            if (ThemeRules.Shortfall(id, SaveData.Coins) > 0) ShowShort(id);
            else ShowConfirm(id);
        }

        /// <summary>Bấm ảnh theme trên thẻ: đủ coin → 09 chi tiết, thiếu → 10.</summary>
        private void OnThemeDetails(string id)
        {
            if (themePopup == null || !ThemeRules.ForSale(id, SaveData.OwnedThemes)) return;
            if (ThemeRules.Shortfall(id, SaveData.Coins) > 0)
            {
                ShowShort(id);
                return;
            }
            int price = ThemeCatalog.ById(id).CoinPrice;
            themePopup.Show(new ThemeOfferPopup.Spec
            {
                Title = ThemeName(id).ToUpperInvariant(),
                Preview = ThemePreview(id),
                Body = Loc.Get(ThemeDetailKeys[ThemeCatalog.IndexOf(id)]),
                Primary = Loc.Number(price),
                OnPrimary = () => ShowConfirm(id),
                // Docs 118 (bạn yêu cầu): bỏ CHƠI THỬ — không còn nút phụ
            });
        }

        /// <summary>Figma 10: Giá / Bạn đang có / Còn thiếu · MUA COIN (cuộn tới mục Coin) · CHƠI THỬ.</summary>
        private void ShowShort(string id)
        {
            int price = ThemeCatalog.ById(id).CoinPrice;
            int coins = SaveData.Coins;
            themePopup.Show(new ThemeOfferPopup.Spec
            {
                Title = ThemeName(id).ToUpperInvariant(),
                Preview = ThemePreview(id),
                Rows = new List<(string, string, bool)>
                {
                    (Loc.Get("theme.price"), Loc.Number(price), false),
                    (Loc.Get("shop.you_have"), Loc.Number(coins), false),
                    (Loc.Get("theme.short"), Loc.Number(ThemeRules.Shortfall(id, coins)), false),
                },
                Primary = Loc.Get("btn.buy_coins"),
                OnPrimary = ScrollToCoins,
                // Docs 118 (bạn yêu cầu): bỏ CHƠI THỬ — không còn nút phụ
            });
        }

        /// <summary>Figma 11 MUA THEME?: tên theme + giá · còn lại sau khi mua · XÁC NHẬN · HỦY.</summary>
        private void ShowConfirm(string id)
        {
            int price = ThemeCatalog.ById(id).CoinPrice;
            themePopup.Show(new ThemeOfferPopup.Spec
            {
                Title = Loc.Get("theme.buy_title"),
                Preview = ThemePreview(id),
                Rows = new List<(string, string, bool)>
                {
                    (ThemeName(id), Loc.Number(price), true),
                    (Loc.Get("theme.left_after"), Loc.Number(SaveData.Coins - price), false),
                },
                Primary = Loc.Format("btn.confirm_price", Loc.Number(price)),
                OnPrimary = () => BuyWithCoins(id),
                Secondary = Loc.Get("btn.cancel"),
            });
        }

        private void BuyWithCoins(string id)
        {
            List<string> owned = SaveData.OwnedThemes;
            Wallet w = SaveData.LoadWallet();
            if (!ThemeRules.TryBuyWithCoins(w, id, owned))
            {
                OnThemeCoin(id); // coin đã đổi trong lúc mở popup → hiện lại đúng màn
                return;
            }
            SaveData.StoreWallet(w);
            SaveData.AddOwnedTheme(id);
            AudioService.Play(SfxId.Purchase);
            Debug.Log($"[Suit Merge] Mua theme {id} bằng coin — còn {w.Coins} coin");
            // Figma 12 THEME ĐÃ MỞ!: ✓ · DÙNG NGAY / ĐỂ SAU, không có ✕
            themePopup.Show(new ThemeOfferPopup.Spec
            {
                Title = Loc.Get("theme.unlocked"),
                Preview = ThemePreview(id),
                Owned = true,
                Body = Loc.Format("theme.unlocked_body", ThemeName(id)),
                Kind = ThemeOfferPopup.PrimaryKind.Green,
                Primary = Loc.Get("btn.use_now"),
                OnPrimary = () => ThemeService.Equip(id),
                Secondary = Loc.Get("btn.later"),
                Close = false,
            });
        }

        /// <summary>Figma 13 CHƠI THỬ → 1 ván Vô tận bằng theme này (không thưởng, không kỷ lục).</summary>
        private void ShowTrial(string id)
        {
            if (themePopup == null || ThemeRules.IsOwned(id, SaveData.OwnedThemes)) return;
            themePopup.Show(new ThemeOfferPopup.Spec
            {
                Title = Loc.Get("theme.trial_title"),
                Preview = ThemePreview(id),
                Body = Loc.Get("theme.trial_body"),
                Kind = ThemeOfferPopup.PrimaryKind.Green,
                Primary = Loc.Get("btn.start_trial"),
                OnPrimary = () => SceneFlow.PlayTrial(id),
            });
        }

        /// <summary>Gọi từ Home sau ván chơi thử: Figma 14 THÍCH THEME NÀY? · nút giá · VỀ CỬA HÀNG.</summary>
        public void ShowTrialEnded(string id)
        {
            Refresh(false);
            if (themePopup == null || !ThemeRules.ForSale(id, SaveData.OwnedThemes)) return;
            themePopup.Show(new ThemeOfferPopup.Spec
            {
                Title = Loc.Get("theme.like_title"),
                Preview = ThemePreview(id),
                Body = Loc.Format("theme.like_body", ThemeName(id)),
                Primary = Loc.Number(ThemeCatalog.ById(id).CoinPrice),
                OnPrimary = () => OnThemeCoin(id),
                Secondary = Loc.Get("btn.back_shop"),
            });
        }

        /// <summary>Figma 56 ĐÃ MỞ THEME: khay quà · DÙNG NGAY / ĐỂ SAU. Trọn bộ: TUYỆT! (chọn theme trong Bộ sưu tập).</summary>
        private void ShowBundleUnlocked(ShopProduct p)
        {
            IReadOnlyList<string> ids = ThemeCatalog.ThemesOf(p);
            bool all = p == ThemeCatalog.AllThemes;
            string first = ids.Count > 0 ? ids[0] : ThemeCatalog.VelvetId;
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = heroUnlock != null ? heroUnlock : heroGift,
                Title = Loc.Get("theme.bundle_title"),
                Body = all ? Loc.Get("theme.all_body") : Loc.Format("theme.bundle_body", ThemeName(first)),
                Reward = p.Reward,
                Primary = Loc.Get(all ? "btn.great" : "btn.use_now"),
                OnPrimary = all ? (Action)null : () => ThemeService.Equip(first),
                Secondary = all ? null : Loc.Get("btn.later"),
            });
        }

        private static int IndexOf(IReadOnlyList<ShopProduct> list, ShopProduct p)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == p) return i;
            return -1;
        }
    }
}
