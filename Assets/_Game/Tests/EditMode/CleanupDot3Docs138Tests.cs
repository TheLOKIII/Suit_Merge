using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>Docs 138 (06/12): kiểm tra bố cục thư mục sau Đợt 3 (gộp Font về Fonts/Rank và chia Editor thành Builders + Tools).</summary>
    public class CleanupDot3Docs138Tests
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
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game.");
                return _root = r.Replace('\\', '/').TrimEnd('/') + "/";
            }
        }

        [Test]
        public void RankFonts_ConsolidatedUnderFontsRank()
        {
            Assert.IsFalse(Directory.Exists(Root + "Assets/_Game/ArtV4/Fonts"), "không còn thư mục ArtV4/Fonts trùng");
            foreach (string f in new[] { "AbrilFatface-Regular", "KaiseiTokumin-ExtraBold", "Oxanium-ExtraBold" })
            {
                Assert.IsTrue(File.Exists(Root + "Assets/_Game/Fonts/Rank/" + f + " SDF.asset"), "thiếu SDF " + f);
                Assert.IsTrue(File.Exists(Root + "Assets/_Game/Fonts/Rank/" + f + ".ttf"), "thiếu TTF " + f);
            }
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Tools/ArtV4RankFontBuilder.cs");
            StringAssert.Contains("Assets/_Game/Fonts/Rank/", src);
        }

        [Test]
        public void EditorScripts_SplitIntoBuildersAndTools()
        {
            string editorRoot = Root + "Assets/_Game/Scripts/Editor";
            string[] looseCs = Directory.GetFiles(editorRoot, "*.cs", SearchOption.TopDirectoryOnly);
            Assert.AreEqual(0, looseCs.Length, "không còn file .cs nằm rải ở gốc Scripts/Editor");
            Assert.IsTrue(File.Exists(editorRoot + "/SuitMerge.Editor.asmdef"), "giữ nguyên SuitMerge.Editor.asmdef ở gốc");
            Assert.GreaterOrEqual(Directory.GetFiles(editorRoot + "/Builders", "*.cs").Length, 20);
            Assert.GreaterOrEqual(Directory.GetFiles(editorRoot + "/Tools", "*.cs").Length, 8);
        }
    }
}
