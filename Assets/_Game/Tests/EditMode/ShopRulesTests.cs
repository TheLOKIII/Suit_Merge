using System;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>Bước K2 — Cửa hàng: danh mục đúng Figma, trừ / cộng ví, Gói khởi đầu 48 giờ, quà mỗi ngày, 3 lượt quảng cáo.</summary>
    public class ShopRulesTests
    {
        private static readonly DateTime Now = new DateTime(2026, 11, 30, 10, 0, 0, DateTimeKind.Utc);

        // ------------------------------------------------------------------ danh mục

        [Test]
        public void Catalog_MatchesFigma()
        {
            Assert.AreEqual(22000, ShopCatalog.Starter.PriceVnd);
            Assert.AreEqual(109000, ShopCatalog.Starter.FullPriceVnd);
            Assert.AreEqual(500, ShopCatalog.Starter.Reward.Coins);
            Assert.AreEqual(3, ShopCatalog.Starter.Reward.Booster(BoosterType.Undo));
            Assert.AreEqual(300, ShopCatalog.NoAds.Reward.Coins);
            Assert.AreEqual(new[] { 49000, 99000, 199000, 499000 }, ShopCatalog.Combos.Select(p => p.PriceVnd).ToArray());
            Assert.AreEqual(new[] { 500, 1200, 2600, 5500, 12000, 32000 }, ShopCatalog.CoinPacks.Select(p => p.Reward.Coins).ToArray());
            Assert.AreEqual(12, ShopCatalog.Combos[3].Reward.Booster(BoosterType.Joker));
        }

        [Test]
        public void Catalog_MiniPack_MatchesLockedDecision()
        {
            // Lộ trình v2 #6: Gói mini = 1.000 coin + Undo×2 Swap×1 Hammer×1 Joker×1
            ShopReward r = ShopCatalog.ById("combo_mini").Reward;
            Assert.AreEqual(1000, r.Coins);
            Assert.AreEqual(2, r.Booster(BoosterType.Undo));
            Assert.AreEqual(1, r.Booster(BoosterType.Swap));
            Assert.AreEqual(1, r.Booster(BoosterType.Hammer));
            Assert.AreEqual(1, r.Booster(BoosterType.Joker));
            Assert.AreEqual(5, r.ItemCount);
        }

        [Test]
        public void Catalog_IdsAreUnique_AndOneTimeOnlyForStarterAndNoAds()
        {
            var all = ShopCatalog.All.ToList();
            Assert.AreEqual(all.Count, all.Select(p => p.Id).Distinct().Count());
            Assert.AreEqual(new[] { "starter", "no_ads" }, all.Where(p => p.OneTime).Select(p => p.Id).ToArray());
            Assert.IsNull(ShopCatalog.ById("khong_co"));
        }

        [Test]
        public void BoosterPrices_AndUnlockLevels()
        {
            Assert.AreEqual(60, ShopCatalog.BoosterPrice(BoosterType.Undo));
            Assert.AreEqual(80, ShopCatalog.BoosterPrice(BoosterType.Swap));
            Assert.AreEqual(120, ShopCatalog.BoosterPrice(BoosterType.Hammer));
            Assert.AreEqual(new[] { 4, 12, 18, 23 },
                new[] { BoosterType.Undo, BoosterType.Swap, BoosterType.Hammer, BoosterType.Joker }.Select(ShopCatalog.BoosterUnlockLevel).ToArray());
        }

        [Test]
        public void ItemCount_CoinsOnly_IsOne()
        {
            Assert.AreEqual(1, ShopCatalog.CoinPacks[0].Reward.ItemCount);
            Assert.AreEqual(1, new ShopReward(0, hammer: 1).ItemCount);
        }

        // ------------------------------------------------------------------ ví

        [Test]
        public void TrySpend_EnoughCoins_Deducts()
        {
            var w = new Wallet { Coins = 640 };
            Assert.IsTrue(ShopRules.TrySpend(w, 120));
            Assert.AreEqual(520, w.Coins);
        }

        [Test]
        public void TrySpend_NotEnough_ChangesNothing()
        {
            var w = new Wallet { Coins = 100 };
            Assert.IsFalse(ShopRules.TrySpend(w, 120));
            Assert.AreEqual(100, w.Coins);
            Assert.IsFalse(ShopRules.CanAfford(119, 120));
            Assert.IsTrue(ShopRules.CanAfford(120, 120));
        }

        [Test]
        public void Grant_AddsCoinsAndBoosters()
        {
            var w = new Wallet { Coins = 40 };
            w.SetBooster(BoosterType.Undo, 1);
            ShopRules.Grant(w, ShopCatalog.Starter.Reward);
            Assert.AreEqual(540, w.Coins);
            Assert.AreEqual(4, w.Booster(BoosterType.Undo));
            Assert.AreEqual(1, w.Booster(BoosterType.Swap));
            Assert.AreEqual(1, w.Booster(BoosterType.Hammer));
            Assert.AreEqual(1, w.Booster(BoosterType.Joker));
        }

        [Test]
        public void BoosterUnlocked_ByCurrentLevel()
        {
            Assert.IsFalse(ShopRules.IsBoosterUnlocked(BoosterType.Undo, 3));
            Assert.IsTrue(ShopRules.IsBoosterUnlocked(BoosterType.Undo, 4));
            Assert.IsFalse(ShopRules.IsBoosterUnlocked(BoosterType.Hammer, 10));
        }

        // ------------------------------------------------------------------ Gói khởi đầu

        [Test]
        public void Starter_LockedBeforeLevel10()
        {
            Assert.AreEqual(StarterState.Locked, ShopRules.Starter(9, false, null, Now));
        }

        [Test]
        public void Starter_AfterLevel10_NotStartedUntilShown()
        {
            Assert.AreEqual(StarterState.NotStarted, ShopRules.Starter(10, false, null, Now));
        }

        [Test]
        public void Starter_ActiveWithin48Hours_ThenExpired()
        {
            DateTime start = Now;
            Assert.AreEqual(StarterState.Active, ShopRules.Starter(10, false, start, Now.AddHours(47.9)));
            Assert.AreEqual(StarterState.Expired, ShopRules.Starter(10, false, start, Now.AddHours(48)));
        }

        [Test]
        public void Starter_Bought_WinsOverEverything()
        {
            Assert.AreEqual(StarterState.Bought, ShopRules.Starter(2, true, null, Now));
            Assert.AreEqual(StarterState.Bought, ShopRules.Starter(11, true, Now.AddDays(-5), Now));
        }

        [Test]
        public void StarterRemaining_CountsDown_AndClampsClockGoingBack()
        {
            Assert.AreEqual(TimeSpan.FromHours(47), ShopRules.StarterRemaining(Now, Now.AddHours(1)));
            Assert.AreEqual(TimeSpan.Zero, ShopRules.StarterRemaining(Now, Now.AddHours(60)));
            Assert.AreEqual(TimeSpan.FromHours(48), ShopRules.StarterRemaining(Now, Now.AddHours(-3)));
        }

        // ------------------------------------------------------------------ quà miễn phí

        [Test]
        public void DailyGift_ReadyOncePerCalendarDay()
        {
            var t = new DateTime(2026, 11, 30, 23, 59, 0);
            Assert.IsTrue(ShopRules.DailyGiftReady("", t));
            Assert.IsFalse(ShopRules.DailyGiftReady("2026-11-30", t));
            Assert.IsTrue(ShopRules.DailyGiftReady("2026-11-30", t.AddMinutes(2)), "Qua 0 giờ là nhận lại được");
        }

        [Test]
        public void AdGifts_ThreePerDay_ResetNextDay()
        {
            var t = new DateTime(2026, 11, 30, 9, 0, 0);
            Assert.AreEqual(3, ShopRules.AdGiftsLeft("", 0, t));
            Assert.AreEqual(1, ShopRules.AdGiftsLeft("2026-11-30", 2, t));
            Assert.AreEqual(0, ShopRules.AdGiftsLeft("2026-11-30", 5, t));
            Assert.AreEqual(3, ShopRules.AdGiftsLeft("2026-11-29", 3, t));
        }

        [Test]
        public void AdCountAfterWatch_RestartsOnNewDay()
        {
            var t = new DateTime(2026, 11, 30, 9, 0, 0);
            Assert.AreEqual(2, ShopRules.AdCountAfterWatch("2026-11-30", 1, t));
            Assert.AreEqual(1, ShopRules.AdCountAfterWatch("2026-11-29", 3, t));
        }

        [Test]
        public void UntilMidnight_AndCountdownFormat()
        {
            var t = new DateTime(2026, 11, 30, 18, 47, 30);
            Assert.AreEqual(new TimeSpan(5, 12, 30), ShopRules.UntilMidnight(t));
            Assert.AreEqual("05:12:30", ShopRules.Countdown(new TimeSpan(5, 12, 30)));
            Assert.AreEqual("47:59:12", ShopRules.Countdown(new TimeSpan(47, 59, 12)));
            Assert.AreEqual("00:00:00", ShopRules.Countdown(TimeSpan.FromSeconds(-4)));
            Assert.AreEqual("00:00:01", ShopRules.Countdown(TimeSpan.FromMilliseconds(300)), "Làm tròn lên: chưa hết giờ thì không hiện 00:00:00");
        }
    }
}
