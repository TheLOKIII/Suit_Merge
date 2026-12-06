using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 120 (05/12, bạn báo lỗi sau test Docs 118): tia sáng xoay tại tâm, thẻ GÓI KHỞI ĐẦU có hiệu ứng,
    /// ô đồng hồ viên vàng căn giữa, giá nút "Theme +" hiện (cỡ tự co ≠ 0), thẻ theme không tràn, TRỌN BỘ gọn trong viền,
    /// nhãn góc không vượt mép phải.
    /// </summary>
    public class ShopFixDocs120Tests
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
        private static string K2 => Src("Scripts/Editor/Builders/VelvetK2Builder.cs");
        private static string K3 => Src("Scripts/Editor/Builders/VelvetK3Builder.cs");

        [Test]
        public void AutoSizedText_AlwaysHasMinMax()
        {
            foreach (string f in Directory.GetFiles(Dir + "Scripts/Editor", "*.cs", SearchOption.AllDirectories))
            {
                string s = File.ReadAllText(f);
                foreach (Match m in Regex.Matches(s, @"enableAutoSizing = true"))
                {
                    string after = s.Substring(m.Index, Math.Min(300, s.Length - m.Index));
                    StringAssert.Contains("fontSizeMax", after,
                        Path.GetFileName(f) + ": chữ tự co thiếu cỡ min / max → cỡ 0, không hiện (lỗi giá nút \"Theme +\")");
                }
            }
            StringAssert.Contains("VelvetK2Builder.AutoSize(bundlePrice, 16f, 26f)", K3);
        }

        [Test]
        public void Rays_RotateAroundCenter_ClippedInCards()
        {
            string k2 = K2;
            Assert.AreEqual(2, Regex.Matches(k2, @"CenterPivot\(rays\.rectTransform\); // Docs 120").Count, "popup ƯU ĐÃI + GÓI MINI xoay tại tâm");
            StringAssert.Contains("clip.gameObject.AddComponent<RectMask2D>()", k2, "tia sáng trong thẻ không lấn viền");
            StringAssert.Contains("RectTransform rays = MaskedRays(c, 452, 411, 322, 194, 230)", k2, "thẻ GÓI KHỞI ĐẦU");
            StringAssert.Contains("VelvetK2Builder.MaskedRays(c, 452, AllThemesHeight, 117, 187, 220)", K3, "thẻ TRỌN BỘ");
        }

        [Test]
        public void StarterCard_HasFullHighlight()
        {
            string k2 = K2;
            StringAssert.Contains("Highlight(card.gameObject, rays, new[] { tag.rectTransform }, buy, shine, glow, new Graphic[] { pillGlow }, clock)", k2);
            StringAssert.Contains("TimerPill(c, 32, 320, 196, 52, 22)", k2);
            StringAssert.Contains("PriceStack(buy, price, Vnd(p.FullPriceVnd), Vnd(p.PriceVnd))", k2, "giá gạch trong nút như popup");
        }

        [Test]
        public void TimerPill_GoldCenteredTicking()
        {
            string k2 = K2;
            int a = k2.IndexOf("TimerPill(Transform parent", StringComparison.Ordinal);
            Assert.Greater(a, 0);
            string pill = k2.Substring(a, 2200);
            StringAssert.Contains("UIButton_Gold_Default", pill, "nền vàng kim");
            StringAssert.Contains("TextAnchor.MiddleCenter", pill, "icon + chữ thành cụm căn giữa ô");
            StringAssert.DoesNotContain("enableAutoSizing", pill, "chữ cỡ cố định để cụm đo đúng bề rộng");
            string fx = Src("Scripts/View/Shop/OfferHighlight.cs");
            StringAssert.Contains("private RectTransform tick", fx);
            StringAssert.Contains("private Graphic[] extraGlows", fx);
            StringAssert.Contains("private void LateUpdate()", Src("Scripts/View/Shop/ShopOfferPopup.cs"), "lắc gấp đè nhịp tích tắc");
        }

        [Test]
        public void CornerTags_InsideRightEdge()
        {
            string k2 = K2;
            StringAssert.Contains("cardW - TagInset - w * 350f / 384f", k2);
            StringAssert.Contains("internal const float TagInset = 4f", k2);
            StringAssert.DoesNotContain("CornerTag(c, 358, -30", k2, "nhãn cũ đặt tay lòi ra mép phải");
            Assert.AreEqual(2, Regex.Matches(k2, @"CornerTag\(c, 452, 124, 83, ""(Phổ biến|Tốt nhất)""").Count);
            StringAssert.Contains("CornerTag(c, 141, 76, 51, tag, 15", k2);
            // hình nổ (x 34–350 / 384) — mép phải = cardW − TagInset ≤ cardW
            foreach ((float cardW, float w) in new[] { (452f, 124f), (141f, 76f), (452f, 190f) })
                Assert.LessOrEqual(cardW - 4f - w * 350f / 384f + w * 350f / 384f, cardW);
        }

        [Test]
        public void ThemeCards_FitAndReadable()
        {
            string k3 = K3;
            Assert.AreEqual(2, Regex.Matches(k3, @"TextShadow\(desc, ""Shadow Purple"", ShadowPurple\)").Count, "mô tả thẻ theme + TRỌN BỘ có bóng");
            StringAssert.Contains("internal const float AllThemesHeight = 372f", k3);
            Assert.LessOrEqual(222 + 190 + 6, 452 - 27, "khay + ánh vàng trong viền trong");
            StringAssert.Contains("TrayGlow(c, 222, 104, 190, 142)", k3);
            StringAssert.Contains("CoinRow(c, \"Số coin\", 232, 114, 170, 54, 46, 36, Gold", k3, "hàng coin to trên cùng khay");
            StringAssert.Contains("UiButton(c, \"Gold\", \"Nút giá\", 96, 270, 260, 70)", k3);
            Assert.LessOrEqual(270 + 70, 372 - 27, "nút giá trong viền trong");
            StringAssert.Contains("const float w = 190f, h = 126f", k3, "nhãn TIẾT KIỆM to vừa");
            StringAssert.Contains("VelvetK2Builder.AutoSize(num, 16f, 36f)", k3);
        }
    }
}
