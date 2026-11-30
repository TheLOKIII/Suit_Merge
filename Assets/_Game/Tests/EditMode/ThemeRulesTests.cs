using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>Bước K3 — Theme: danh mục đúng Figma 06, Velvet luôn có, chỉ dùng được theme đã mở bán + đã sở hữu.</summary>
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
        public void K3_OnlyVelvetReleased()
        {
            Assert.IsTrue(ThemeCatalog.Velvet.Released);
            Assert.IsFalse(ThemeCatalog.Ink.Released);
            Assert.IsFalse(ThemeCatalog.Neon.Released);
        }

        [Test]
        public void ThemeBundles_NotSoldInK2Catalog()
        {
            Assert.IsFalse(ShopCatalog.All.Any(p => p.Kind == ProductKind.ThemeBundle), "Gói theme mở bán ở K3b");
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
            Assert.IsFalse(ThemeRules.CanEquip("ink", owned), "Đã có nhưng chưa mở bán (K3)");
        }

        [Test]
        public void Effective_FallsBackToVelvet()
        {
            Assert.AreEqual("velvet", ThemeRules.Effective("", null));
            Assert.AreEqual("velvet", ThemeRules.Effective("neon", new List<string> { "neon" }), "Neon chưa mở bán");
            Assert.AreEqual("velvet", ThemeRules.Effective("velvet", null));
        }

        [Test]
        public void IndexOf_ById()
        {
            Assert.AreEqual(1, ThemeCatalog.IndexOf("ink"));
            Assert.AreEqual(-1, ThemeCatalog.IndexOf("x"));
            Assert.AreSame(ThemeCatalog.Neon, ThemeCatalog.ById("neon"));
        }
    }
}
