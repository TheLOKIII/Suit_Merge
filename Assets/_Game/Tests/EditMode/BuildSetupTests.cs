using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SuitMerge.Core.Config;

namespace SuitMerge.Tests
{
    /// <summary>Bước I1 (Docs 96, 03/12): thông tin build, scene, link.xml, menu build.</summary>
    public class BuildSetupTests
    {
        private static string _root;

        /// <summary>Thư mục gốc project (chứa Assets/).</summary>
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
        public void Identity_ValidAndChosen()
        {
            Assert.AreEqual("com.vutrong.suitmerge", AppBuildInfo.Package, "package bạn chốt 03/12");
            StringAssert.IsMatch(@"^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*){2,}$", AppBuildInfo.Package, "package Android hợp lệ");
            StringAssert.IsMatch(@"^\d+\.\d+\.\d+$", AppBuildInfo.Version);
            Assert.GreaterOrEqual(AppBuildInfo.VersionCode, 1);
            Assert.AreEqual("Suit Merge", AppBuildInfo.Product);
        }

        [Test]
        public void Window_IsPortraitPhoneRatio()
        {
            Assert.Less(AppBuildInfo.WindowWidth, AppBuildInfo.WindowHeight, "cửa sổ Windows dọc");
            Assert.AreEqual(20f / 9f, (float)AppBuildInfo.WindowHeight / AppBuildInfo.WindowWidth, 0.05f);
        }

        [Test]
        public void Scenes_ExistAndMatchBuildSettings_LoadingFirst()
        {
            StringAssert.EndsWith("Loading.unity", AppBuildInfo.Scenes[0]);
            foreach (string s in AppBuildInfo.Scenes) Assert.IsTrue(File.Exists(Root + s), "thiếu " + s);
            string[] inSettings = Regex.Matches(File.ReadAllText(Root + "ProjectSettings/EditorBuildSettings.asset"), @"path: (\S+\.unity)")
                .Cast<Match>().Select(m => m.Groups[1].Value).ToArray();
            CollectionAssert.AreEqual(AppBuildInfo.Scenes, inSettings, "Build Settings cùng thứ tự");
        }

        [Test]
        public void AppIcons_Dot34_Exist()
        {
            foreach (string f in new[] { AppBuildInfo.Icon, AppBuildInfo.IconForeground, AppBuildInfo.IconBackground })
                Assert.IsTrue(File.Exists(Root + f), "thiếu icon (Codex Đợt 34): " + f);
        }

        [Test]
        public void LinkXml_PreservesGameAssemblies()
        {
            string xml = File.ReadAllText(Root + "Assets/link.xml");
            foreach (string asm in new[] { "SuitMerge.Core", "SuitMerge.View", "SuitMerge.App" })
            {
                Assert.IsTrue(File.ReadAllText(Directory.GetFiles(Root + "Assets/_Game/Scripts", asm + ".asmdef", SearchOption.AllDirectories).Single())
                    .Contains("\"" + asm + "\""), "asmdef " + asm);
                StringAssert.Contains($"fullname=\"{asm}\" preserve=\"all\"", xml);
            }
        }

        [Test]
        public void BuildMenu_UsesAppBuildInfo_AndOutputIgnored()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Tools/BuildMenu.cs");
            foreach (string s in new[] { "AppBuildInfo.Package", "ScriptingImplementation.IL2CPP", "AndroidArchitecture.ARM64", "UIOrientation.Portrait", "IsBuildTargetSupported", "AppBuildInfo.ApkPath", "AppBuildInfo.WindowsPath" })
                StringAssert.Contains(s, src);
            StringAssert.StartsWith(AppBuildInfo.OutDir, AppBuildInfo.ApkPath);
            StringAssert.Contains("/[Bb]uilds/", File.ReadAllText(Root + ".gitignore"), "Builds/ không lên git");
        }
    }
}
