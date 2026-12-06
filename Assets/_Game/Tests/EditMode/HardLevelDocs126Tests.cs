using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 126 (06/12, bạn chốt): màn vào màn KHÓ / RẤT KHÓ căng hơn (tối màn, viền đập nhịp tim, dải sọc 2 nửa lao vào,
    /// vòm + đầu lâu to mắt đảo, chữ KHÓ! đập, nháy đỏ RẤT KHÓ), huy hiệu ×2 / ×3 cùng bộ nút VÔ TẬN, 2 âm mới HardLevel / VeryHardLevel.
    /// </summary>
    public class HardLevelDocs126Tests
    {
        private static readonly string[] Themes = { "Velvet", "Ink", "Neon" };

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

        private static (int w, int h) PngSize(string path)
        {
            byte[] b = File.ReadAllBytes(path);
            int W(int o) => (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
            return (W(16), W(20));
        }

        [Test]
        public void Art_AllThemes()
        {
            foreach (string theme in Themes)
            {
                foreach (string rel in new[]
                         {
                             "UI/HardBandStripeRed.png", "UI/HardBandStripePurple.png", "UI/HardDomeRed.png", "UI/HardDomePurple.png",
                             "UI/HardBandEdge.png", "UI/HardSkullBig.png", "UI/HardSkullPupil.png", "UI/HardVignette.png", "Home/HomeHardBadge.png",
                         })
                {
                    string path = Dir + "ArtV4/Images/" + theme + "/" + rel;
                    Assert.IsTrue(File.Exists(path), path);
                    Assert.IsTrue(File.Exists(path + ".meta"), path + ".meta");
                }
                // ô sọc lặp: rộng = bội chu kỳ 128 đơn vị (PPU 200 → 256 px), cao 150 đơn vị = dải 164 trừ 2 viền 7
                var (w, h) = PngSize(Dir + "ArtV4/Images/" + theme + "/UI/HardBandStripeRed.png");
                Assert.AreEqual(256, w, theme);
                Assert.AreEqual(300, h, theme);
                Assert.AreEqual((224, 224), PngSize(Dir + "ArtV4/Images/" + theme + "/Home/HomeHardBadge.png"), theme);
            }
        }

        [Test]
        public void Audio_NewSfxWiredInAllThemes()
        {
            string sfx = Src("Scripts/View/Animation/SfxTheme.cs");
            StringAssert.Contains("BombTick, BombDefuse, BombExplode, SigilTrigger,", sfx);
            StringAssert.Contains("HardLevel, VeryHardLevel\n", sfx.Replace("\r\n", "\n"), "thêm CUỐI enum (giữ số thứ tự 43 / 44)");
            StringAssert.Contains("case SfxId.HardLevel: return hardLevel;", sfx);
            StringAssert.Contains("case SfxId.VeryHardLevel: return veryHardLevel;", sfx);
            StringAssert.Contains("\"hardLevel\",\"veryHardLevel\"", Src("Scripts/Editor/Builders/ArtV4AssetBuilder.cs"), "Dựng lại tất cả gán lại ô âm");
            foreach (string theme in Themes)
            {
                string asset = Src("ArtV4/Data/" + theme + "/Audio.asset");
                foreach (string clip in new[] { "HardLevel", "VeryHardLevel" })
                {
                    string ogg = Dir + "ArtV4/Audio/" + theme + "/" + clip + ".ogg";
                    Assert.IsTrue(File.Exists(ogg), ogg);
                    Assert.Greater(new FileInfo(ogg).Length, 8000, ogg);
                    string guid = Regex.Match(File.ReadAllText(ogg + ".meta"), "guid: ([0-9a-f]{32})").Groups[1].Value;
                    string field = char.ToLower(clip[0]) + clip.Substring(1);
                    StringAssert.Contains("  " + field + ": {fileID: 8300000, guid: " + guid + ", type: 3}", asset, theme + " " + field);
                }
                StringAssert.Contains("- id: 43\n", asset.Replace("\r\n", "\n"), theme);
                StringAssert.Contains("- id: 44\n", asset.Replace("\r\n", "\n"), theme);
            }
        }

        [Test]
        public void Banner_SequenceAndSound()
        {
            string b = Src("Scripts/View/Hud/HardLevelBanner.cs");
            StringAssert.Contains("AudioService.Play(very ? SfxId.VeryHardLevel : SfxId.HardLevel", b);
            StringAssert.Contains("Time.unscaledDeltaTime", b, "giờ thực");
            StringAssert.Contains("dim.raycastTarget = true", b, "chặn chạm khi chạy");
            StringAssert.Contains("DimIn = 0.2f, SlamEnd = 0.45f", b, "dải đập 0,45 s khớp âm");
            StringAssert.Contains("TitleImpact = 1.0f", b, "chữ đập 1,0 s khớp âm");
            StringAssert.Contains("ExitHard = 1.85f, ExitVeryHard = 2.05f", b);
            StringAssert.Contains("FitToCanvas(vignette)", b, "viền phủ cả màn hình, không chỉ khung");
            StringAssert.Contains("Heartbeat(t, very ? 0.62f : 0.8f)", b);

            string b1 = Src("Scripts/Editor/Builders/VelvetB1Builder.cs");
            StringAssert.Contains("BandHalf(\"Nửa trái\", stage, true, stripes)", b1);
            StringAssert.Contains("stripe.type = Image.Type.Tiled", b1);
            StringAssert.Contains("AddComponent<RectMask2D>()", b1);
            StringAssert.Contains("SkullWithPupils(\"Đầu lâu to\"", b1);
            StringAssert.Contains("OldBannerName", b1, "xoá băng chữ cũ Docs 124 khi dựng lại");
            StringAssert.Contains("BandHalfWidth = 640f, BandHeight = 164f, BandPeriod = 128f", b1);

            string strings = Src("Data/Localization/Resources/strings.json");
            StringAssert.Contains("\"vi\": \"KHÓ!\"", strings);
            StringAssert.Contains("\"vi\": \"RẤT KHÓ!\"", strings);
        }

        [Test]
        public void HomeBadge_MatchesEndlessButton()
        {
            string k1 = Src("Scripts/Editor/Builders/VelvetK1Builder.cs");
            StringAssert.Contains("S(\"Velvet/Home/HomeHardBadge\")", k1);
            StringAssert.Contains("S(\"Velvet/Currency/CurrencyCoin\"), 40 - 15", k1);
            StringAssert.Contains("badge.gameObject.AddComponent<BadgeBounce>()", k1);
            StringAssert.DoesNotContain("CommonShopCornerTag\"), 330", k1, "bỏ nhãn nổ đỏ Docs 124");
            StringAssert.Contains("Time.unscaledTime", Src("Scripts/View/Home/BadgeBounce.cs"));
        }
    }
}
