using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SuitMerge.Core.Rules;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 90 (03/12) — dọn nốt theme:
    /// T1 màu chữ / bóng chữ tím Velvet đổi sang tông theme (ThemeTint), T2 ảnh popup hướng dẫn, T3 21 âm vật cản.
    /// </summary>
    public class ThemeTextTests
    {
        private static string _root;

        private static string Root
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game/Art")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game/Art.");
                return _root = Path.Combine(r, "Assets/_Game/").Replace('\\', '/');
            }
        }

        private static string BuilderSource => File.ReadAllText(Root + "Scripts/Editor/Builders/ThemeSkinBuilder.cs");

        /// <summary>Màu chữ tím trong bảng của bộ dựng (đọc từ mã nguồn).</summary>
        private static int[] BuilderColors()
        {
            Match m = Regex.Match(BuilderSource, @"VelvetTextColors =\s*\{([^}]*)\}");
            Assert.IsTrue(m.Success, "không thấy VelvetTextColors trong ThemeSkinBuilder");
            return Regex.Matches(m.Groups[1].Value, @"0x([0-9A-Fa-f]{6})").Cast<Match>()
                .Select(x => Convert.ToInt32(x.Groups[1].Value, 16)).ToArray();
        }

        [Test]
        public void Shift_KeepsSaturationAndValue_ChangesHue()
        {
            int ink = ThemeTint.Shift(0x3B0F5C, 11f);
            ThemeTint.ToHsv(0x3B0F5C, out _, out float s0, out float v0);
            ThemeTint.ToHsv(ink, out float h1, out float s1, out float v1);
            Assert.AreEqual(11f, h1, 2f);
            Assert.AreEqual(s0, s1, 0.02f);
            Assert.AreEqual(v0, v1, 0.01f);
            Assert.IsFalse(ThemeTint.IsPurple(ink, 0.06f), "bóng Thủy Mặc không còn tím");
        }

        [TestCase(0x2B0F60, true)]  // bóng nút phụ tím
        [TestCase(0x3B0F5C, true)]  // bóng chữ tím
        [TestCase(0x3E075C, true)]  // viền tiêu đề
        [TestCase(0x560813, false)] // bóng nút đỏ
        [TestCase(0x0C4518, false)] // bóng nút xanh lá
        [TestCase(0x6A3500, false)] // bóng nâu vàng
        [TestCase(0x2A3550, false)] // tiêu đề thua xanh xám
        [TestCase(0x33000D, false)] // tiêu đề Shop đỏ đậm
        public void IsPurple_OnlyVelvetPurples(int rgb, bool purple) => Assert.AreEqual(purple, ThemeTint.IsPurple(rgb, 0.2f));

        [Test]
        public void BuilderTextColors_AllPurple_AndThemedDistinct()
        {
            int[] velvet = BuilderColors();
            Assert.GreaterOrEqual(velvet.Length, 10);
            foreach (int c in velvet) Assert.IsTrue(ThemeTint.IsPurple(c, 0.06f), $"{c:X6} không phải màu tím");
            foreach (var hues in new[] { (37f, 11f), (211f, 226f) })
            {
                int[] themed = ThemeTint.Table(velvet, hues.Item1, hues.Item2);
                Assert.AreEqual(velvet.Length, themed.Distinct().Count(), "màu theme trùng nhau → không quy ngược được");
                Assert.IsEmpty(themed.Intersect(velvet), "màu theme trùng màu Velvet");
                foreach (int c in themed) Assert.IsFalse(ThemeTint.IsPurple(c, 0.06f), $"{c:X6} vẫn tím");
            }
        }

        [Test]
        public void Table_LightStaysLight_DarkStaysDark()
        {
            int[] velvet = { 0xD9C2EA, 0x290F38 };
            int[] neon = ThemeTint.Table(velvet, 211f, 226f);
            Assert.IsTrue(ThemeTint.IsLight(neon[0]));
            Assert.IsFalse(ThemeTint.IsLight(neon[1]));
        }

        [Test]
        public void VelvetFontMaterials_Exist()
        {
            string[] mats = Directory.GetFiles(Root + "Fonts/Velvet", "Baloo2 Velvet *.mat");
            Assert.GreaterOrEqual(mats.Length, 20, "bộ dựng chép mỗi material Velvet thành bản Thủy Mặc / Neon");
        }

        [Test]
        public void GuideArt_NewStone_AndPairs()
        {
            Assert.IsTrue(File.Exists(Root + "Art/Images/Velvet/Blocker/VelvetStoneV2_HP3.png"), "thiếu đá Velvet Đợt 32");
            string src = BuilderSource;
            StringAssert.Contains("GameSkinSlot.CellEmpty", src);
            StringAssert.Contains("GameSkinSlot.HintBanner", src);
            StringAssert.Contains("GuideStonePath", File.ReadAllText(Root + "Scripts/Editor/Builders/HammerJokerBuilder.cs"));
        }

        [Test]
        public void BlockerSfx_AllThemes_Have7Files()
        {
            var missing = new List<string>();
            foreach (string t in new[] { "Velvet", "Ink", "Neon" })
                foreach (string n in new[] { "CardFlip", "IceCrack", "IceBreak", "BombTick", "BombDefuse", "BombExplode", "SigilTrigger" })
                    if (!File.Exists(Root + "Audio/" + t + "/" + n + ".ogg")) missing.Add(t + "/" + n);
            Assert.IsEmpty(missing, "thiếu âm vật cản: " + string.Join(", ", missing));
        }

        /// <summary>08/12 (bạn chốt): chữ màn Loading Thủy Mặc nâu mực #5E2529 (nền giấy dó sáng); Velvet / Neon giữ màu gốc.</summary>
        [Test]
        public void LoadingText_InkDarkBrown_OthersKeepOriginal()
        {
            string skins = Root + "Data/Themes/Resources/Skins/";
            StringAssert.Contains("loadingTextColor: {r: 0.36862746, g: 0.14509805, b: 0.16078432, a: 1}", File.ReadAllText(skins + "ink.asset"));
            foreach (string id in new[] { "velvet", "neon" })
                StringAssert.Contains("loadingTextColor: {r: 0, g: 0, b: 0, a: 0}", File.ReadAllText(skins + id + ".asset"), id);
            StringAssert.Contains("LoadingText = { Color.clear, new Color32(0x5E, 0x25, 0x29, 0xFF), Color.clear }", BuilderSource);
            StringAssert.Contains("skin.loadingTextColor = LoadingText[t];", BuilderSource);
            StringAssert.Contains("view.ApplyTextColor(themeSkin.loadingTextColor)", File.ReadAllText(Root + "Scripts/App/LoadingController.cs"));
            string view = File.ReadAllText(Root + "Scripts/View/Home/LoadingView.cs");
            StringAssert.Contains("if (color.a <= 0f) return;", view, "trong suốt = giữ màu gốc");
            StringAssert.Contains("StatusAlpha = 0.85f, VersionAlpha = 0.6f", view);
        }
    }
}
