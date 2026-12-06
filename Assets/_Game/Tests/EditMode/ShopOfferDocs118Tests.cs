using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 118 (05/12, bạn chốt): popup ƯU ĐÃI KHỞI ĐẦU (ô đồng hồ, giá gạch trong nút, tiêu đề không tràn ruy băng, hiệu ứng mời mua),
    /// thẻ theme (2 nút to chứa nội dung, bỏ CHƠI THỬ), thẻ TRỌN BỘ (khay, giá lẻ gạch trong nút, nhãn TIẾT KIỆM 16%, ẩn khi đã có 1 theme).
    /// </summary>
    public class ShopOfferDocs118Tests
    {
        private static string Dir
        {
            get
            {
                if (Directory.Exists("Assets/_Game")) return "Assets/_Game/";
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (string.IsNullOrEmpty(env)) Assert.Inconclusive("Không thấy Assets/_Game.");
                return env.TrimEnd('/', '\\') + "/Assets/_Game/";
            }
        }

        private static string Src(string rel) => File.ReadAllText(Dir + rel);

        [Test]
        public void AllThemes_HiddenOnceAnyPaidThemeOwned()
        {
            Assert.IsTrue(ThemeRules.AllThemesForSale(new List<string> { "velvet" }), "chỉ có Velvet mặc định → còn bán TRỌN BỘ");
            Assert.IsFalse(ThemeRules.AllThemesForSale(new List<string> { "velvet", "ink" }), "có Thủy Mặc → ẩn");
            Assert.IsFalse(ThemeRules.AllThemesForSale(new List<string> { "velvet", "neon" }), "có Neon → ẩn");
        }

        [Test]
        public void AllThemes_SavePercent_Is16()
        {
            ShopProduct p = ThemeCatalog.AllThemes;
            Assert.AreEqual(16, (int)Math.Round(100.0 * (1.0 - (double)p.PriceVnd / p.FullPriceVnd)), "99.000 so với 118.000");
        }

        [Test]
        public void StarterPopup_Builder()
        {
            string k2 = Src("Scripts/Editor/Builders/VelvetK2Builder.cs");
            StringAssert.Contains("title.fontSizeMax = 34f", k2, "tiêu đề không tràn 2 đuôi ruy băng");
            StringAssert.Contains("title.margin = new Vector4(22f, 0f, 22f, 0f)", k2);
            StringAssert.Contains("TimerPill(panel, 65, 513, 300, 58, 28)", k2, "đồng hồ trong ô viên thuốc (Docs 120: viên vàng 300×58)");
            StringAssert.Contains("PriceStack(buy, price, \"109.000₫\", \"22.000₫\")", k2, "giá gạch nằm trong nút");
            StringAssert.DoesNotContain("\"Giá cũ\", \"<s>109.000₫</s>\", 40, 536", k2, "bỏ dòng giá cũ riêng");
            StringAssert.Contains("Highlight(panel.gameObject, rays.rectTransform, new[] { discount.rectTransform }, buy, shine, glow, new Graphic[] { pillGlow }, clock)", k2);
            StringAssert.Contains("SetRef(popup, \"timerIcon\", clock)", k2);
            StringAssert.Contains("StarterUrgent(utc)", Src("Scripts/App/ShopController.cs"), "dưới 1 giờ → đỏ + lắc");
        }

        [Test]
        public void ThemeCard_TwoBigButtons_NoTrial()
        {
            string k3 = Src("Scripts/Editor/Builders/VelvetK3Builder.cs");
            StringAssert.DoesNotContain("\"Nút CHƠI THỬ\"", k3);
            StringAssert.Contains("UiButton(g, \"Gold\", \"Nút coin\", 176, 94, 252, 56)", k3);
            StringAssert.Contains("UiButton(g, \"Gold\", \"Nút gói\", 176, 160, 252, 90)", k3);
            Assert.LessOrEqual(160 + 90, 300 - 27, "Docs 120: nút gói nằm gọn trong viền trong của thẻ bán cao 300");
            StringAssert.Contains("SaleHeight = 300f", Src("Scripts/View/Shop/ThemeShopCard.cs"));
            StringAssert.DoesNotContain("btn.try", Src("Scripts/App/ShopController.cs"), "popup chi tiết theme không còn CHƠI THỬ");
        }

        [Test]
        public void AllThemesCard_TrayStrikeInButtonTag()
        {
            string k3 = Src("Scripts/Editor/Builders/VelvetK3Builder.cs");
            StringAssert.Contains("\"Khay quà\"", k3);
            StringAssert.Contains("VelvetK2Builder.PriceStack(buy, price, Vnd(p.FullPriceVnd), Vnd(p.PriceVnd))", k3);
            StringAssert.Contains("SaveTag(c, p)", k3);
            StringAssert.DoesNotContain("\"Lẻ: \" + Vnd", k3, "bỏ dòng 'Lẻ:' mờ");
            StringAssert.Contains("\"shop.tag_save\": { \"vi\": \"TIẾT KIỆM\"", Src("Data/Localization/Resources/strings.json"));
        }
    }
}
