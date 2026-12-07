using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SuitMerge.Core.Level;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 128 (06/12, bạn chốt): ô MỤC TIÊU có 2 mục tiêu (L24, 25, 29, 35, 40, 48) tràn khỏi khung → bản gọn xếp ngang
    /// (icon 28, "0/4" cỡ 19) + cả hàng tự thu cho vừa; chữ KẾ TIẾP kem 16 có viền + bóng đậm.
    /// </summary>
    public class GoalChipDocs128Tests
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

        private static string Src(string rel) => File.ReadAllText(Dir + rel).Replace("\r\n", "\n");

        [Test]
        public void TwoGoalLevels_AreTheReportedOnes()
        {
            var two = new List<int>();
            for (int id = 1; id <= 50; id++)
            {
                LevelLoadResult r = LevelLoader.Load(File.ReadAllText(Dir + $"Data/Levels/level_{id:000}.json"), $"level_{id:000}");
                Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
                int n = 0;
                foreach (GoalData g in r.Level.Goals) if (g.Type != GoalType.Score) n++;
                if (n >= 2) two.Add(id);
            }
            CollectionAssert.AreEqual(new[] { 24, 25, 29, 35, 40, 48 }, two);
        }

        [Test]
        public void CompactChip_FitsDesignWidth()
        {
            string g = Src("Scripts/View/Hud/GoalItemView.cs");
            StringAssert.Contains("CompactIcon = 28f, CompactText = 19f", g);
            StringAssert.Contains("float icon = _compact ? CompactIcon : 38f;", g);
            StringAssert.Contains("(_compact ? \"/\" : \" / \")", g);
            // ước lượng bề rộng: 2 × (icon 28 + cách 2 + "0/6" ~0,55 em × 3 ký tự × 19) + cách hàng 6 ≤ 140
            float one = 28f + 2f + 0.55f * 3 * 19f;
            Assert.LessOrEqual(2 * one + 6f, 140f);

            string h = Src("Scripts/View/Hud/LevelHudView.cs");
            StringAssert.Contains("bool compact = goalStyle == GoalItemView.Style.Chip && shownGoals >= 2;", h);
            StringAssert.Contains("GoalItemView.Create(goalsRoot, theme, goals[i].Goal, goalStyle, compact)", h);
            StringAssert.Contains("CenterGoalsPivot();", h);
            StringAssert.Contains("float s = GoalsFit(_goalsWidth, pref);", h, "vẫn rộng → cả hàng thu cho vừa ô");
            StringAssert.Contains("goalsRoot.sizeDelta = new Vector2(w, goalsRoot.sizeDelta.y)", h, "nới hàng để không bóp méo từng mục tiêu");
        }

        [Test]
        public void NextLabel_CreamWithShadow()
        {
            string b1 = Src("Scripts/Editor/Builders/VelvetB1Builder.cs");
            StringAssert.Contains("Style(t, 16, Cream);", b1);
            StringAssert.Contains("VelvetPopupKit.OutlineMat(\"Next Label\", NextLabelEdge, 0.2f, NextLabelEdge)", b1);
            foreach (string theme in new[] { "velvet", "ink", "neon" })
                StringAssert.Contains("nextLabelColor: {r: 1, g: 0.95686275, b: 0.8392157, a: 1}",
                    Src("Data/Themes/Resources/Skins/" + theme + ".asset"), theme);
            string k3b = Src("Scripts/Editor/Builders/VelvetK3bBuilder.cs");
            Assert.AreEqual(3, Regex.Matches(Regex.Match(k3b, "NextLabel = \\{[^}]*\\}").Value, "0xFF, 0xF4, 0xD6").Count, "Dựng lại tất cả giữ chữ kem");
        }
    }
}
