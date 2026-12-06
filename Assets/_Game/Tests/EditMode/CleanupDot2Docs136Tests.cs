using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>Docs 136 (06/12): kiểm tra các bộ dựng sau Đợt 2 không còn trỏ tới asset/prefab đời cũ đã xoá.</summary>
    public class CleanupDot2Docs136Tests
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
        public void VelvetB1_UpdatesCellVelvetInPlace_WithoutOldCellPrefab()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/VelvetB1Builder.cs");
            StringAssert.DoesNotContain("Prefabs/Board/Cell.prefab", src, "không còn phụ thuộc Cell.prefab đời cũ");
            StringAssert.DoesNotContain("Data/Theme/UiTheme.asset", src, "không còn tham chiếu UiTheme.asset đã xoá");
            StringAssert.Contains("LoadPrefabContents(CellPrefabPath)", src, "mở trực tiếp Cell_Velvet.prefab");
            Assert.IsTrue(File.Exists(Root + "Assets/_Game/Prefabs/Velvet/Cell_Velvet.prefab"), "Cell_Velvet.prefab tồn tại");
        }

        [Test]
        public void ArtV4AssetBuilder_DoesNotReferenceDeletedUiTheme()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/ArtV4AssetBuilder.cs");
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
    }
}
