using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Progress;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 124 (06/12, bạn chốt): màn KHÓ = độ khó 4, RẤT KHÓ = độ khó 5; báo ở nút CHƠI (đỏ / tím + ×2 / ×3),
    /// ô MÀN (1 / 3 đầu lâu), băng chữ sau màn vào level; thắng màn KHÓ coin thưởng ×2, RẤT KHÓ ×3 (rương giữ nguyên).
    /// </summary>
    public class HardLevelDocs124Tests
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

        private static LevelData Load(int id)
        {
            LevelLoadResult r = LevelLoader.Load(Src($"Data/Levels/level_{id:000}.json"), $"level_{id:000}");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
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
            CollectionAssert.AreEqual(new[] { 15, 20, 25, 34, 35, 39, 44, 49 }, hard, "KHÓ");
            CollectionAssert.AreEqual(new[] { 30, 40, 45, 50 }, veryHard, "RẤT KHÓ");
        }

        [Test]
        public void RewardCoins_MultiplyLevelCoinsOnly()
        {
            var plain = new RewardData { Coins = 40 };
            Assert.AreEqual(40, ProgressRules.RewardCoins(plain));
            Assert.AreEqual(40, ProgressRules.RewardCoins(plain, Hardness.Normal));
            Assert.AreEqual(80, ProgressRules.RewardCoins(plain, Hardness.Hard));
            Assert.AreEqual(120, ProgressRules.RewardCoins(plain, Hardness.VeryHard));
            var chest = new RewardData { Coins = 60, Chest = true };
            Assert.AreEqual(60 * 3 + ProgressRules.ChestCoins, ProgressRules.RewardCoins(chest, Hardness.VeryHard), "rương giữ nguyên");
            var big = new RewardData { Coins = 60, BigChest = true };
            Assert.AreEqual(60 * 3 + ProgressRules.BigChestCoins, ProgressRules.RewardCoins(big, Hardness.VeryHard));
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

            string k1 = Src("Scripts/Editor/Builders/VelvetK1Builder.cs");
            StringAssert.Contains("SetRefs(view, \"playNormal\"", k1);
            StringAssert.Contains("S(\"Velvet/Button/ButtonVeryHard_Normal\")", k1);
            StringAssert.Contains("SetRef(view, \"playBadge\", badge)", k1);
            string b1 = Src("Scripts/Editor/Builders/VelvetB1Builder.cs");
            StringAssert.Contains("HardSkulls(chip1, levelHud)", b1);
            StringAssert.Contains("BuildHardBanner(frame)", b1);
            StringAssert.Contains("SetRef(boot, \"hardLevelBanner\", view)", b1);

            string strings = Src("Data/Localization/Resources/strings.json");
            foreach (string key in new[] { "level.hard", "level.very_hard", "level.hard_banner", "level.very_hard_banner", "level.hard_bonus" })
                StringAssert.Contains("\"" + key + "\"", strings);
        }

        [Test]
        public void Art_AllThemes()
        {
            foreach (string theme in new[] { "Velvet", "Ink", "Neon" })
                foreach (string rel in new[] { "Button/ButtonVeryHard_Normal.png", "Button/ButtonVeryHard_Pressed.png", "UI/UIIconSkull.png", "Button/ButtonDanger_Normal.png" })
                {
                    string path = Dir + "Art/Images/" + theme + "/" + rel;
                    Assert.IsTrue(File.Exists(path), path);
                    Assert.IsTrue(File.Exists(path + ".meta"), path + ".meta");
                }
        }
    }
}
