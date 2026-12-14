using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Progress;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Màn KHÓ / RẤT KHÓ (Docs 124 + 126, bạn chốt 06/12).
    /// · Luật: KHÓ = độ khó 4, RẤT KHÓ = độ khó 5; nút CHƠI đỏ / tím + huy hiệu ×2 / ×3, ô MÀN 1 / 3 đầu lâu; thắng KHÓ coin ×2, RẤT KHÓ ×3 (rương giữ nguyên).
    /// · Màn vào màn khó: tối màn, viền nhịp tim, dải sọc 2 nửa, vòm + đầu lâu to mắt đảo, chữ KHÓ! đập, nháy đỏ RẤT KHÓ; 2 âm HardLevel / VeryHardLevel.
    /// </summary>
    public class HardLevelTests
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

        private static LevelData Load(int id)
        {
            LevelLoadResult r = LevelLoader.Load(Src($"Data/Levels/level_{id:000}.json"), $"level_{id:000}");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        private static (int w, int h) PngSize(string path)
        {
            byte[] b = File.ReadAllBytes(path);
            int W(int o) => (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
            return (W(16), W(20));
        }

        [Test]
        public void Classification_ByDifficulty()
        {
            Assert.AreEqual(Hardness.Normal, HardnessRules.Of(1));
            Assert.AreEqual(Hardness.Normal, HardnessRules.Of(3));
            Assert.AreEqual(Hardness.Hard, HardnessRules.Of(4));
            Assert.AreEqual(Hardness.VeryHard, HardnessRules.Of(5));
            Assert.AreEqual(Hardness.Normal, HardnessRules.Of((LevelData)null));
            Assert.AreEqual(1, HardnessRules.CoinMultiplier(Hardness.Normal));
            Assert.AreEqual(2, HardnessRules.CoinMultiplier(Hardness.Hard));
            Assert.AreEqual(3, HardnessRules.CoinMultiplier(Hardness.VeryHard));
            Assert.AreEqual(0, HardnessRules.Skulls(Hardness.Normal));
            Assert.AreEqual(1, HardnessRules.Skulls(Hardness.Hard));
            Assert.AreEqual(3, HardnessRules.Skulls(Hardness.VeryHard));
        }

        [Test]
        public void LevelList_MatchesDocs124Table()
        {
            var hard = new List<int>();
            var veryHard = new List<int>();
            for (int id = 1; id <= 50; id++)
            {
                Hardness h = HardnessRules.Of(Load(id));
                if (h == Hardness.Hard) hard.Add(id);
                if (h == Hardness.VeryHard) veryHard.Add(id);
            }
            CollectionAssert.AreEqual(new[] { 10, 15, 25, 35, 45 }, hard, "KHÓ");
            CollectionAssert.AreEqual(new[] { 20, 30, 40, 50 }, veryHard, "RẤT KHÓ");
        }

        [Test]
        public void RewardCoins_MultiplyLevelCoinsOnly()
        {
            var plain = new RewardData { Coins = 40 };
            Assert.AreEqual(40, ProgressRules.RewardCoins(plain));
            Assert.AreEqual(40, ProgressRules.RewardCoins(plain, Hardness.Normal));
            Assert.AreEqual(80, ProgressRules.RewardCoins(plain, Hardness.Hard));
            Assert.AreEqual(120, ProgressRules.RewardCoins(plain, Hardness.VeryHard));
            // 14/12 (bạn chốt): bỏ thưởng rương — cờ rương không cộng coin nữa
            var chest = new RewardData { Coins = 60, Chest = true };
            Assert.AreEqual(60 * 3, ProgressRules.RewardCoins(chest, Hardness.VeryHard), "rương không cộng coin");
            var big = new RewardData { Coins = 60, BigChest = true };
            Assert.AreEqual(60 * 3, ProgressRules.RewardCoins(big, Hardness.VeryHard), "rương lớn không cộng coin");
            Assert.AreEqual(0, ProgressRules.RewardCoins(null, Hardness.VeryHard));
        }

        [Test]
        public void Wiring_HomeHudBannerReward()
        {
            string boot = Src("Scripts/App/GameBootstrap.cs") + Src("Scripts/App/GameBootstrap.Level.cs") + Src("Scripts/App/GameBootstrap.Input.cs");
            StringAssert.Contains("ProgressRules.RewardCoins(level.Reward, HardnessRules.Of(level))", boot, "popup thắng hiện đúng coin đã nhân");
            StringAssert.Contains("levelHud.SetHardness(HardnessRules.Of(level))", boot);
            StringAssert.Contains("yield return hardLevelBanner.Play(HardnessRules.Of(CurrentLevel))", boot);
            StringAssert.Contains("home.SetLevel(CurrentLevelId, HardnessRules.Of(_levels.ById(CurrentLevelId)))", Src("Scripts/App/HomeController.cs"));

            string k1 = Src("Scripts/Editor/Builders/LoadingHomeBuilder.cs");
            StringAssert.Contains("SetRefs(view, \"playNormal\"", k1);
            StringAssert.Contains("S(\"Velvet/Button/ButtonVeryHard_Normal\")", k1);
            StringAssert.Contains("SetRef(view, \"playBadge\", badge)", k1);
            string b1 = Src("Scripts/Editor/Builders/GameScreenBuilder.cs");
            StringAssert.Contains("HardSkulls(chip1, levelHud)", b1);
            StringAssert.Contains("BuildHardBanner(frame)", b1);
            StringAssert.Contains("SetRef(boot, \"hardLevelBanner\", view)", b1);

            string strings = Src("Data/Localization/Resources/strings.json");
            foreach (string key in new[] { "level.hard", "level.very_hard", "level.hard_banner", "level.very_hard_banner", "level.hard_bonus" })
                StringAssert.Contains("\"" + key + "\"", strings);
        }

        [Test]
        public void ButtonArt_AllThemes()
        {
            foreach (string theme in new[] { "Velvet", "Ink", "Neon" })
                foreach (string rel in new[] { "Button/ButtonVeryHard_Normal.png", "Button/ButtonVeryHard_Pressed.png", "UI/UIIconSkull.png", "Button/ButtonDanger_Normal.png" })
                {
                    string path = Dir + "Art/Images/" + theme + "/" + rel;
                    Assert.IsTrue(File.Exists(path), path);
                    Assert.IsTrue(File.Exists(path + ".meta"), path + ".meta");
                }
        }

        [Test]
        public void IntroArt_AllThemes()
        {
            foreach (string theme in Themes)
            {
                foreach (string rel in new[]
                         {
                             "UI/HardBandStripeRed.png", "UI/HardBandStripePurple.png", "UI/HardDomeRed.png", "UI/HardDomePurple.png",
                             "UI/HardBandEdge.png", "UI/HardSkullBig.png", "UI/HardSkullPupil.png", "UI/HardVignette.png", "Home/HomeHardBadge.png",
                         })
                {
                    string path = Dir + "Art/Images/" + theme + "/" + rel;
                    Assert.IsTrue(File.Exists(path), path);
                    Assert.IsTrue(File.Exists(path + ".meta"), path + ".meta");
                }
                // ô sọc lặp: rộng = bội chu kỳ 128 đơn vị (PPU 200 → 256 px), cao 150 đơn vị = dải 164 trừ 2 viền 7
                var (w, h) = PngSize(Dir + "Art/Images/" + theme + "/UI/HardBandStripeRed.png");
                Assert.AreEqual(256, w, theme);
                Assert.AreEqual(300, h, theme);
                Assert.AreEqual((224, 224), PngSize(Dir + "Art/Images/" + theme + "/Home/HomeHardBadge.png"), theme);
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
            StringAssert.Contains("\"hardLevel\",\"veryHardLevel\"", Src("Scripts/Editor/Builders/ThemeAssetBuilder.cs"), "Dựng lại tất cả gán lại ô âm");
            foreach (string theme in Themes)
            {
                string asset = Src("Data/Themes/" + theme + "/Audio.asset");
                foreach (string clip in new[] { "HardLevel", "VeryHardLevel" })
                {
                    string ogg = Dir + "Audio/" + theme + "/" + clip + ".ogg";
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

            string b1 = Src("Scripts/Editor/Builders/GameScreenBuilder.cs");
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
            string k1 = Src("Scripts/Editor/Builders/LoadingHomeBuilder.cs");
            StringAssert.Contains("S(\"Velvet/Home/HomeHardBadge\")", k1);
            StringAssert.Contains("S(\"Velvet/Currency/CurrencyCoin\"), 40 - 15", k1);
            StringAssert.Contains("badge.gameObject.AddComponent<BadgeBounce>()", k1);
            StringAssert.DoesNotContain("CommonShopCornerTag\"), 330", k1, "bỏ nhãn nổ đỏ Docs 124");
            StringAssert.Contains("Time.unscaledTime", Src("Scripts/View/Home/BadgeBounce.cs"));
        }
    }
}
