using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;

namespace SuitMerge.Tests
{
    /// <summary>Docs 99 / 101 (03/12): luật nén ảnh theo nền tảng (T1), nhóm Sprite Atlas (T3), âm thanh (T5).</summary>
    public class TextureBudgetTests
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

        private const string R = TextureBudget.Root;

        [TestCase(R + "Velvet/Button/ButtonPrimary.png", TextureBudget.Kind.Ui)]
        [TestCase(R + "Ink/Popup/PopupBody.png", TextureBudget.Kind.Ui)]
        [TestCase(R + "Velvet/Background/BgHome.png", TextureBudget.Kind.Large)]
        [TestCase(R + "Ink/Hero/HeroLose.png", TextureBudget.Kind.Large)]
        [TestCase(R + "Common/Shop/CommonShopHeroRays.png", TextureBudget.Kind.Large)]
        [TestCase(R + "Velvet/FX/FXWinRays.png", TextureBudget.Kind.Large)]
        [TestCase(R + "App/SplashLogo.png", TextureBudget.Kind.Large)]
        [TestCase(R + "App/AppIcon.png", TextureBudget.Kind.Raw)]
        [TestCase(R + "App/AppIcon_Background.png", TextureBudget.Kind.Raw)]
        public void Classify(string path, TextureBudget.Kind kind) => Assert.AreEqual(kind, TextureBudget.Classify(path));

        [Test]
        public void InScope_OnlyArtPng()
        {
            Assert.IsTrue(TextureBudget.InScope(R + "Velvet/FX/VelvetDebrisIce1.png"));
            Assert.IsFalse(TextureBudget.InScope("Assets/_Game/Art/Shared/Old.png"));
            Assert.IsFalse(TextureBudget.InScope(R + "Velvet/Data.asset"));
        }

        [Test]
        public void AtlasGroup_SmallUiByThemeFolder()
        {
            Assert.AreEqual("Velvet", TextureBudget.AtlasGroup(R + "Velvet/Goal/Icon.png", 128, 128));
            Assert.AreEqual("Ink", TextureBudget.AtlasGroup(R + "Ink/Button/Small.png", 256, 96));
            Assert.IsNull(TextureBudget.AtlasGroup(R + "Ink/Button/Big.png", 400, 120), "ảnh to không vào atlas");
            Assert.IsNull(TextureBudget.AtlasGroup(R + "Ink/Hero/HeroGift.png", 128, 128), "hero không vào atlas UI");
            Assert.IsNull(TextureBudget.AtlasGroup(R + "InkHammer.png", 128, 128), "ảnh nằm thẳng dưới Images không có nhóm");
        }

        [Test]
        public void CompressSource_SkipsAtlasMembers_NoDoubleCompression()
        {
            Assert.IsFalse(TextureBudget.CompressSource(R + "Ink/Button/Small.png", 256, 96), "ảnh trong atlas: atlas tự nén, giữ gốc");
            Assert.IsFalse(TextureBudget.CompressSource(R + "Ink/DebrisStone2.png", 128, 128), "ảnh phẳng ở gốc theme vẫn vào atlas Ink");
            Assert.IsTrue(TextureBudget.CompressSource(R + "Ink/Button/Big.png", 400, 120), "ảnh to ngoài atlas: nén");
            Assert.IsTrue(TextureBudget.CompressSource(R + "Ink/Hero/HeroGift.png", 128, 128), "hero ngoài atlas: nén ASTC 6×6");
            Assert.IsFalse(TextureBudget.CompressSource(R + "App/AppIcon.png", 1024, 1024), "icon app giữ gốc");

            string menu = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Tools/BuildOptimizeMenu.cs");
            StringAssert.Contains("bool raw = !TextureBudget.CompressSource(path, w, h);", menu, "T1 + bộ tự nhận ảnh mới dùng luật này");
        }

        [Test]
        public void Estimate_CompressedIsAtLeast4xSmaller()
        {
            long raw = TextureBudget.EstimateBytes(512, 512, TextureBudget.Kind.Ui, false);
            Assert.AreEqual(512 * 512 * 4, raw);
            Assert.LessOrEqual(TextureBudget.EstimateBytes(512, 512, TextureBudget.Kind.Ui, true) * 4, raw);
            Assert.Less(TextureBudget.EstimateBytes(512, 512, TextureBudget.Kind.Large, true), TextureBudget.EstimateBytes(512, 512, TextureBudget.Kind.Ui, true));
            Assert.AreEqual(raw, TextureBudget.EstimateBytes(512, 512, TextureBudget.Kind.Raw, true), "icon giữ gốc");
        }

        [Test]
        public void RealArt_LargeKindIsMinority_AndIconsRaw()
        {
            string[] files = Directory.GetFiles(Root + R, "*.png", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/').Substring(Root.Length)).ToArray();
            Assert.Greater(files.Length, 500);
            int large = files.Count(f => TextureBudget.Classify(f) == TextureBudget.Kind.Large);
            Assert.That(large, Is.InRange(20, files.Length / 5), "nền / hero là thiểu số, còn lại UI nén 4×4");
            Assert.IsTrue(files.Where(f => f.Contains("/App/AppIcon")).All(f => TextureBudget.Classify(f) == TextureBudget.Kind.Raw));
        }

        [Test]
        public void Menu_UsesAstcAndBc7_KeepsMusicStream()
        {
            string src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Tools/BuildOptimizeMenu.cs");
            foreach (string s in new[] { "TextureImporterFormat.ASTC_4x4", "TextureImporterFormat.ASTC_6x6", "TextureImporterFormat.BC7",
                         "SpriteAtlasAsset.Save", "AudioClipLoadType.Streaming", "importSettingsMissing" })
                StringAssert.Contains(s, src);
            StringAssert.DoesNotContain("forceToMono", src, "giữ kênh stereo — không lệch độ to bước A");
        }
    }
}
