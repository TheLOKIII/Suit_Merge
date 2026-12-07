using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bố cục project sau dọn dẹp (Docs 136 + 138, Gemini 06/12): bộ dựng không còn trỏ tới asset đời cũ đã xoá,
    /// font số hạng gom về Fonts/Rank, Scripts/Editor chia Builders/ + Tools/.
    /// </summary>
    public class ProjectLayoutTests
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
        public void GameScreenBuilder_UpdatesCellVelvetInPlace_WithoutOldCellPrefab()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/GameScreenBuilder.cs");
            StringAssert.DoesNotContain("Prefabs/Board/Cell.prefab", src, "không còn phụ thuộc Cell.prefab đời cũ");
            StringAssert.DoesNotContain("Data/Theme/UiTheme.asset", src, "không còn tham chiếu UiTheme.asset đã xoá");
            StringAssert.Contains("LoadPrefabContents(CellPrefabPath)", src, "mở trực tiếp Cell_Velvet.prefab");
            Assert.IsTrue(File.Exists(Root + "Assets/_Game/Prefabs/Cell_Velvet.prefab"), "Cell_Velvet.prefab tồn tại");
        }

        [Test]
        public void ThemeAssetBuilder_DoesNotReferenceDeletedUiTheme()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/ThemeAssetBuilder.cs");
            StringAssert.DoesNotContain("Data/Theme/UiTheme.asset", src);
        }

        [Test]
        public void EditorBuilders_DoNotReferenceDeletedDot2Assets()
        {
            string[] removed =
            {
                "Prefabs/Board/Cell.prefab",
                "Data/Theme/UiTheme.asset",
                "Images/UI/hand-pointer.png",
                "Scenes/Sandbox.unity",
                "Data/Sandbox/sandbox_presets.json",
                "AnimationSceneBuilder",
                "GameSceneBuilder",
                "GameSceneUpdater",
                "Step45SceneBuilder",
                "PairSceneBuilder",
                "SandboxSceneBuilder",
            };

            foreach (string file in Directory.GetFiles(Root + "Assets/_Game/Scripts/Editor", "*.cs", SearchOption.AllDirectories))
            {
                string src = File.ReadAllText(file);
                string name = Path.GetFileName(file);
                foreach (string bad in removed)
                    StringAssert.DoesNotContain(bad, src, $"{name} không được nhắc tới mục đã xoá: {bad}");
            }
        }

        [Test]
        public void RankFonts_ConsolidatedUnderFontsRank()
        {
            Assert.IsFalse(Directory.Exists(Root + "Assets/_Game/Art/Fonts"), "không còn thư mục Art/Fonts trùng");
            foreach (string f in new[] { "AbrilFatface-Regular", "KaiseiTokumin-ExtraBold", "Oxanium-ExtraBold" })
            {
                Assert.IsTrue(File.Exists(Root + "Assets/_Game/Fonts/Rank/" + f + " SDF.asset"), "thiếu SDF " + f);
                Assert.IsTrue(File.Exists(Root + "Assets/_Game/Fonts/Rank/" + f + ".ttf"), "thiếu TTF " + f);
            }
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Tools/RankFontBuilder.cs");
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
