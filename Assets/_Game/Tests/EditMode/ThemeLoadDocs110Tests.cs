using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 110 · T2 (05/12): chỉ nạp theme đang dùng — registry giữ tên theme (không trỏ thẳng GameSkin), GameSkin nằm ở
    /// Resources/Skins/&lt;id&gt;.asset nạp theo tên; AppSkinSwap chỉ quy ngược bằng AppSkin cũ + mới; đổi theme thì nhả theme cũ.
    /// </summary>
    public class ThemeLoadDocs110Tests
    {
        private static string _root;
        private static readonly string[] Ids = { "velvet", "ink", "neon" };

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
                return _root = r.Replace('\\', '/').TrimEnd('/') + "/Assets/_Game/";
            }
        }

        private static string Src(string rel) => File.ReadAllText(Root + rel);

        [Test]
        public void Registry_HoldsThemeIds_NotSkinReferences()
        {
            string asset = Src("Data/Themes/Resources/ThemeRegistry.asset");
            StringAssert.Contains("themeIds:\n  - velvet\n  - ink\n  - neon", asset.Replace("\r\n", "\n"));
            StringAssert.DoesNotContain("guid:", asset.Substring(asset.IndexOf("m_Name", StringComparison.Ordinal)),
                "registry không trỏ thẳng asset nào (trỏ thẳng → mở game là nạp cả 3 theme)");
            string cs = Src("Scripts/View/Skins/ThemeRegistry.cs");
            StringAssert.DoesNotContain("GameSkin[]", cs);
            StringAssert.Contains("Resources.Load<GameSkin>(SkinFolder", cs);
            StringAssert.Contains("RuntimeInitializeLoadType.SubsystemRegistration", cs, "Play không nạp lại domain → xoá bộ đệm");
        }

        [Test]
        public void Skins_LiveInResourcesSkins_ById_WithSameGuid()
        {
            var expected = new Dictionary<string, string>
            {
                { "velvet", "02e81ac8a7d7f954b8948113e626d430" },
                { "ink", "843f74328d50ed940bdd5b0a928eca0b" },
                { "neon", "23192b8fee2c5434a8dccf77675c5dcc" },
            };
            foreach (string id in Ids)
            {
                string p = Root + "Data/Themes/Resources/Skins/" + id + ".asset";
                Assert.IsTrue(File.Exists(p), p);
                StringAssert.Contains("guid: " + expected[id], File.ReadAllText(p + ".meta"), "giữ GUID cũ → chỗ đang trỏ không mất");
                StringAssert.Contains("themeId: " + id, File.ReadAllText(p));
            }
            foreach (string t in new[] { "Velvet", "Ink", "Neon" })
                Assert.IsFalse(File.Exists(Root + "Data/Themes/" + t + "/GameSkin.asset"), "bản cũ đã chuyển đi");
        }

        [Test]
        public void AppSkinSwap_ReversesOnlyPreviousAndNew()
        {
            string cs = Src("Scripts/View/Skins/AppSkinSwap.cs");
            StringAssert.DoesNotContain("ThemeRegistry", cs, "không duyệt AppSkin của cả 3 theme");
            StringAssert.Contains("AllSkins(previous, app)", cs);
        }

        [Test]
        public void EquipAndTrial_ReleaseOldTheme_AndLogMemory()
        {
            StringAssert.Contains("ThemeMemoryLog.ReleaseAndLog", Src("Scripts/App/ThemeService.cs"));
            StringAssert.Contains("ThemeMemoryLog.ReleaseAndLog", Src("Scripts/App/GameBootstrap.cs"));
            StringAssert.Contains("ThemeMemoryLog.Log(", Src("Scripts/App/LoadingController.cs"));
            string log = Src("Scripts/View/Skins/ThemeMemoryLog.cs");
            StringAssert.Contains("Debug.isDebugBuild", log, "bản phát hành không đếm");
            StringAssert.Contains("ThemeRegistry.ReleaseUnused()", log);
        }

        [Test]
        public void Builders_UseNewSkinPath()
        {
            string k3b = Src("Scripts/Editor/Builders/VelvetK3bBuilder.cs");
            StringAssert.Contains("AssetDatabase.MoveAsset(oldPath, path)", k3b);
            StringAssert.Contains("reg.themeIds", k3b);
            string build = Src("Scripts/Editor/Tools/BuildMenu.cs");
            StringAssert.Contains("Resources/Skins/", build);
            StringAssert.Contains("reg.themeIds", build);
        }
    }
}
