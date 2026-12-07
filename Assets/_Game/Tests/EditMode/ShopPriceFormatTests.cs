using System;
using System.IO;
using NUnit.Framework;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Q24-A / Q25-A + sửa tràn chữ khung gợi ý (07/12):
    /// kiểm tra quy đổi giá VNĐ ↔ USD chuẩn Google Play, ưu tiên giá thực từ Store,
    /// ký hiệu tiền tệ và cấu hình tự co cỡ chữ trong bong bóng hướng dẫn.
    /// </summary>
    public class ShopPriceFormatTests
    {
        [TestCase(22000, "22.000₫", "$0.99")]
        [TestCase(49000, "49.000₫", "$1.99")]
        [TestCase(69000, "69.000₫", "$2.99")]
        [TestCase(99000, "99.000₫", "$3.99")]
        [TestCase(109000, "109.000₫", "$4.99")]
        [TestCase(118000, "118.000₫", "$4.98")]
        [TestCase(199000, "199.000₫", "$7.99")]
        [TestCase(399000, "399.000₫", "$15.99")]
        [TestCase(499000, "499.000₫", "$19.99")]
        [TestCase(999000, "999.000₫", "$39.99")]
        public void Format_MatchesGooglePlayUsdTiers(int vnd, string expectedVi, string expectedEn)
        {
            Assert.AreEqual(expectedVi, ShopPriceFormat.Format(vnd, english: false));
            Assert.AreEqual(expectedEn, ShopPriceFormat.Format(vnd, english: true));
        }

        [Test]
        public void Format_AllCatalogProducts_HaveCleanUsdAndVnd()
        {
            foreach (ShopProduct p in ShopCatalog.All)
                AssertProductFormats(p);
            AssertProductFormats(ThemeCatalog.Ink.Bundle);
            AssertProductFormats(ThemeCatalog.Neon.Bundle);
            AssertProductFormats(ThemeCatalog.AllThemes);
        }

        [Test]
        public void ResolvePrice_PrefersStoreLocalizedPrice_WhenAvailable()
        {
            Assert.AreEqual("€1.99", ShopPriceFormat.ResolvePrice(49000, english: true, "€1.99"));
            Assert.AreEqual("$1.99", ShopPriceFormat.ResolvePrice(49000, english: true, null));
            Assert.AreEqual("49.000₫", ShopPriceFormat.ResolvePrice(49000, english: false, ""));
        }

        [Test]
        public void CurrencySymbol_MatchesLanguageOrStorePrice()
        {
            Assert.AreEqual("₫", ShopPriceFormat.CurrencySymbol(english: false));
            Assert.AreEqual("$", ShopPriceFormat.CurrencySymbol(english: true));
            Assert.AreEqual("€", ShopPriceFormat.CurrencySymbol(english: false, "€4.99"));
            Assert.AreEqual("¥", ShopPriceFormat.CurrencySymbol(english: true, "¥160"));
            Assert.AreEqual("₫", ShopPriceFormat.CurrencySymbol(english: true, "22.000 ₫"));
        }

        [Test]
        public void TutorialBubble_UsesAutoSizingAndFullBodyHeight()
        {
            string root = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (string.IsNullOrEmpty(root))
                root = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", "..", "..", ".."));

            string overlayPath = Path.Combine(root, "Assets/_Game/Scripts/View/Tutorial/TutorialOverlay.cs");
            string builderPath = Path.Combine(root, "Assets/_Game/Scripts/Editor/Builders/TutorialBuilder.cs");
            if (!File.Exists(overlayPath) || !File.Exists(builderPath))
                Assert.Ignore("Chạy ngoài thư mục dự án — bỏ qua kiểm tra mã nguồn.");

            string overlay = File.ReadAllText(overlayPath);
            string builder = File.ReadAllText(builderPath);

            StringAssert.Contains("new Vector2(320f, 88f)", overlay);
            StringAssert.Contains("bubbleText.enableAutoSizing = true", overlay);
            StringAssert.Contains("bubbleText.fontSizeMin = 12f", overlay);
            StringAssert.Contains("bubbleText.fontSizeMax = 19f", overlay);

            StringAssert.Contains("20, 14, 320, 88, 19", builder);
            StringAssert.Contains("text.enableAutoSizing = true", builder);
            StringAssert.Contains("text.fontSizeMin = 12f", builder);
            StringAssert.Contains("text.fontSizeMax = 19f", builder);
        }

        private static void AssertProductFormats(ShopProduct p)
        {
            string vi = ShopPriceFormat.Format(p.PriceVnd, english: false);
            string en = ShopPriceFormat.Format(p.PriceVnd, english: true);
            StringAssert.EndsWith("₫", vi, p.Id);
            StringAssert.StartsWith("$", en, p.Id);
            StringAssert.DoesNotContain("₫", en, p.Id);
            if (p.FullPriceVnd > 0)
            {
                StringAssert.EndsWith("₫", ShopPriceFormat.Format(p.FullPriceVnd, english: false), p.Id + " full");
                StringAssert.StartsWith("$", ShopPriceFormat.Format(p.FullPriceVnd, english: true), p.Id + " full");
            }
        }
    }
}
