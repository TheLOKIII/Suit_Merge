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

        private static readonly string[] ComboKeys = { "shop.combo_mini", "shop.combo_power", "shop.combo_super", "shop.combo_legend" };
        private static readonly string[] BoosterKeys = { "booster.undo", "booster.swap", "booster.hammer", "booster.joker" };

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
            SaveData.Changed += OnSaveChanged;
            Loc.Changed += OnLanguage;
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
            SaveData.Changed -= OnSaveChanged;
            Loc.Changed -= OnLanguage;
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

        private void Refresh(bool animate)
        {
            page.SetCoins(SaveData.Coins, animate);
            page.SetNoAdsOwned(SaveData.NoAds);
            page.SetBoostersUnlocked(t => ShopRules.IsBoosterUnlocked(t, _currentLevel));
            RefreshTimers();
        }

        private void RefreshTimers()
        {
            DateTime utc = DateTime.UtcNow;
            DateTime local = DateTime.Now;
            StarterState starter = StarterNow();
            string starterLeft = StarterCountdown(utc);
            page.SetStarter(starter == StarterState.Active, starterLeft);
            if (starterPopup.IsShown) starterPopup.SetTimer(Loc.Format("shop.time_left", starterLeft));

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

        private static int AdLeft(DateTime local) => ShopRules.AdGiftsLeft(SaveData.AdGiftDay, SaveData.AdGiftCount, local);

        private void ShowStarterPopup()
        {
            starterPopup.Show(ShopCatalog.Starter, Loc.Get("shop.starter_title"), starterHero,
                Loc.Format("shop.starter_welcome", ShopCatalog.StarterAfterLevel.ToString("00")),
                Loc.Format("shop.time_left", StarterCountdown(DateTime.UtcNow)));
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
            packPopup.Show(p, Loc.Get(ComboKeys[i]), comboHeroes != null && i < comboHeroes.Length ? comboHeroes[i] : null, null, null);
        }

        private void OnBuy(string id)
        {
            ShopProduct p = ShopCatalog.ById(id);
            if (p == null) return;
            if (p.Kind == ProductKind.NoAds && SaveData.NoAds) return;
            if (p.Kind == ProductKind.Starter && StarterNow() != StarterState.Active) return;
            StartPurchase(p);
        }

        private void StartPurchase(ShopProduct p)
        {
            if (_busy) return;
            _busy = true;
            processingPopup.Show();
            StartCoroutine(Process(p));
        }

        private IEnumerator Process(ShopProduct p)
        {
            yield return new WaitForSecondsRealtime(FakeStore.ProcessingSeconds);
            processingPopup.Hide();
            _busy = false;
            StoreOutcome outcome = FakeStore.NextOutcome;
            Debug.Log($"[Suit Merge] Cửa hàng (giả lập): {p.Id} → {outcome}");
            switch (outcome)
            {
                case StoreOutcome.Success:
                    Deliver(p);
                    break;
                case StoreOutcome.Cancelled:
                    ShowFailure(p, heroCross, "shop.cancelled", "shop.cancelled_body", "btn.back_shop");
                    break;
                case StoreOutcome.Failed:
                    ShowFailure(p, heroCross, "shop.failed", "shop.failed_body", "btn.back_shop");
                    break;
                default:
                    ShowFailure(p, heroOffline, "shop.offline", "shop.offline_body", "btn.later");
                    break;
            }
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
            AudioService.Play(SfxId.Purchase);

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
            processingPopup.Show();
            StartCoroutine(RestoreRun());
        }

        private IEnumerator RestoreRun()
        {
            yield return new WaitForSecondsRealtime(FakeStore.ProcessingSeconds);
            processingPopup.Hide();
            _busy = false;
            var restored = new List<string>();
            if (SaveData.NoAds) restored.Add(Loc.Get("shop.noads_name"));
            // Bước K3: thêm theme đã mua vào danh sách này
            ShowResult(new ShopResultPopup.Spec
            {
                Hero = heroGift,
                Title = Loc.Get("shop.restored"),
                Body = restored.Count > 0
                    ? Loc.Format("shop.restored_body", restored.Count, string.Join(" · ", restored))
                    : Loc.Get("shop.restored_none"),
                Primary = Loc.Get("btn.great"),
            });
        }

        // ------------------------------------------------------------------ booster (coin)

        private void OnBooster(BoosterType type)
        {
            if (!ShopRules.IsBoosterUnlocked(type, _currentLevel)) return;
            boosterPopup.Show(type, Loc.Get(BoosterKeys[(int)type]), ShopCatalog.BoosterPrice(type), SaveData.Coins);
        }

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
            FakeAds.ShowRewarded(ok =>
            {
                if (!ok) return;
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

        private static int IndexOf(IReadOnlyList<ShopProduct> list, ShopProduct p)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == p) return i;
            return -1;
        }
    }
}
