using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước K3 — Theme: danh mục đúng Figma 06, Velvet luôn có, chỉ dùng được theme đã mở bán + đã sở hữu.
    /// Bước K3b — mở bán Thủy Mặc + Neon: mua bằng coin, gói theme + quà, trọn bộ (chỉ khi chưa có theme nào).
    /// </summary>
    public class ThemeRulesTests
    {
        [Test]
        public void Catalog_MatchesFigma06()
        {
            Assert.AreEqual(new[] { "velvet", "ink", "neon" }, ThemeCatalog.All.Select(t => t.Id).ToArray());
            Assert.AreEqual(500, ThemeCatalog.Ink.CoinPrice);
            Assert.AreEqual(700, ThemeCatalog.Neon.CoinPrice);
            Assert.AreEqual(49000, ThemeCatalog.Ink.Bundle.PriceVnd);
            Assert.AreEqual(600, ThemeCatalog.Ink.Bundle.Reward.Coins);
            Assert.AreEqual(3, ThemeCatalog.Ink.Bundle.Reward.Booster(BoosterType.Undo));
            Assert.AreEqual(69000, ThemeCatalog.Neon.Bundle.PriceVnd);
            Assert.AreEqual(2, ThemeCatalog.Neon.Bundle.Reward.Booster(BoosterType.Hammer));
            Assert.AreEqual(99000, ThemeCatalog.AllThemes.PriceVnd);
            Assert.AreEqual(118000, ThemeCatalog.AllThemes.FullPriceVnd);
        }

        [Test]
        public void K3b_AllThemesReleased()
        {
            Assert.IsTrue(ThemeCatalog.Velvet.Released);
            Assert.IsTrue(ThemeCatalog.Ink.Released);
            Assert.IsTrue(ThemeCatalog.Neon.Released);
        }

        [Test]
        public void ThemeBundles_NotSoldInK2Catalog()
        {
            Assert.IsFalse(ShopCatalog.All.Any(p => p.Kind == ProductKind.ThemeBundle), "Gói theme nằm ở ThemeCatalog, không lẫn vào danh mục K2");
        }

        [Test]
        public void Velvet_AlwaysOwned()
        {
            Assert.IsTrue(ThemeRules.IsOwned("velvet", null));
            Assert.IsTrue(ThemeRules.IsOwned("velvet", new List<string>()));
            Assert.AreEqual(1, ThemeRules.OwnedCount(new List<string>()));
        }

        [Test]
        public void OtherThemes_OwnedOnlyWhenBought()
        {
            var owned = new List<string> { "ink" };
            Assert.IsTrue(ThemeRules.IsOwned("ink", owned));
            Assert.IsFalse(ThemeRules.IsOwned("neon", owned));
            Assert.AreEqual(2, ThemeRules.OwnedCount(owned));
            Assert.IsFalse(ThemeRules.IsOwned("khong_co", owned));
        }

        [Test]
        public void CanEquip_NeedsReleasedAndOwned()
        {
            var owned = new List<string> { "ink" };
            Assert.IsTrue(ThemeRules.CanEquip("velvet", owned));
            Assert.IsTrue(ThemeRules.CanEquip("ink", owned), "K3b: đã mở bán + đã có");
            Assert.IsFalse(ThemeRules.CanEquip("neon", owned), "Chưa có");
        }

        [Test]
        public void Effective_FallsBackToVelvet()
        {
            Assert.AreEqual("velvet", ThemeRules.Effective("", null));
            Assert.AreEqual("neon", ThemeRules.Effective("neon", new List<string> { "neon" }), "K3b: Neon dùng được");
            Assert.AreEqual("velvet", ThemeRules.Effective("neon", new List<string> { "ink" }), "Lưu Neon nhưng chưa có → Velvet");
            Assert.AreEqual("velvet", ThemeRules.Effective("velvet", null));
        }

        [Test]
        public void IndexOf_ById()
        {
            Assert.AreEqual(1, ThemeCatalog.IndexOf("ink"));
            Assert.AreEqual(-1, ThemeCatalog.IndexOf("x"));
            Assert.AreSame(ThemeCatalog.Neon, ThemeCatalog.ById("neon"));
        }
    
        // ------------------------------------------------------------------ Bước K3b: mua theme

        [Test]
        public void ForSale_OnlyReleasedNotOwnedNotDefault()
        {
            var owned = new List<string> { "ink" };
            Assert.IsFalse(ThemeRules.ForSale("velvet", owned), "Velvet có sẵn");
            Assert.IsFalse(ThemeRules.ForSale("ink", owned), "Đã có");
            Assert.IsTrue(ThemeRules.ForSale("neon", owned));
            Assert.IsFalse(ThemeRules.ForSale("x", owned));
        }

        [Test]
        public void BuyWithCoins_SpendsExactPrice_OrRefuses()
        {
            var owned = new List<string>();
            var w = new Wallet { Coins = 640 };
            Assert.AreEqual(0, ThemeRules.Shortfall("ink", w.Coins));
            Assert.AreEqual(60, ThemeRules.Shortfall("neon", w.Coins), "Figma 10: 700 − 640 = 60");
            Assert.IsFalse(ThemeRules.TryBuyWithCoins(w, "neon", owned), "Thiếu coin");
            Assert.AreEqual(640, w.Coins);
            Assert.IsTrue(ThemeRules.TryBuyWithCoins(w, "ink", owned));
            Assert.AreEqual(140, w.Coins, "Figma 11: còn lại sau khi mua 140");
            owned.Add("ink");
            Assert.IsFalse(ThemeRules.TryBuyWithCoins(w, "ink", owned), "Đã có thì không trừ coin nữa");
            Assert.AreEqual(140, w.Coins);
        }

        [Test]
        public void Bundles_FoundById_UnlockRightThemes()
        {
            Assert.AreSame(ThemeCatalog.Ink.Bundle, ThemeCatalog.ProductById("theme_ink"));
            Assert.AreSame(ThemeCatalog.Neon.Bundle, ThemeCatalog.ProductById("theme_neon"));
            Assert.AreSame(ThemeCatalog.AllThemes, ThemeCatalog.ProductById("theme_all"));
            Assert.IsNull(ThemeCatalog.ProductById("coins_500"));
            CollectionAssert.AreEqual(new[] { "ink" }, ThemeCatalog.ThemesOf(ThemeCatalog.Ink.Bundle));
            CollectionAssert.AreEqual(new[] { "neon" }, ThemeCatalog.ThemesOf(ThemeCatalog.Neon.Bundle));
            CollectionAssert.AreEqual(new[] { "ink", "neon" }, ThemeCatalog.ThemesOf(ThemeCatalog.AllThemes));
            Assert.AreEqual(0, ThemeCatalog.ThemesOf(ShopCatalog.NoAds).Count);
        }

        [Test]
        public void AllThemes_HiddenOnceAnyThemeOwned()
        {
            Assert.IsTrue(ThemeRules.AllThemesForSale(null));
            Assert.IsTrue(ThemeRules.AllThemesForSale(new List<string>()));
            Assert.IsFalse(ThemeRules.AllThemesForSale(new List<string> { "neon" }), "Đã có 1 theme → ẩn trọn bộ");
        }
    }
}
