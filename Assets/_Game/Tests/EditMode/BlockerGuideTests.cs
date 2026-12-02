using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Localization;
using SuitMerge.Core.Model;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E6 — popup giới thiệu vật cản (Figma 41–45): nhận ra loại vật cản trên bàn, màn mở, đủ chữ Việt / Anh,
    /// mỗi level giới thiệu (Data/Levels/VatCan) cho đúng 1 loại vật cản của nó.
    /// </summary>
    public class BlockerGuideTests
    {
        private static string ProjectFile(string relative)
        {
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            return roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
        }

        [Test]
        public void KindsOn_FindsEveryKind_InOrder_NoDuplicates()
        {
            Board b = Board.FromText("BOMB5:7C @S FD:2H\nICE1:3D ST1 ST2\n. 4C@H .");
            CollectionAssert.AreEqual(
                new[] { BlockerKind.Stone, BlockerKind.FaceDown, BlockerKind.Ice, BlockerKind.Sigil, BlockerKind.Bomb },
                LevelBlockers.KindsOn(b));
            Assert.IsEmpty(LevelBlockers.KindsOn(Board.FromText("2H . #\n. 3C .")));
            Assert.IsEmpty(LevelBlockers.KindsOn(null));
        }

        [Test]
        public void IntroLevels_MatchSpec()
        {
            Assert.AreEqual(16, LevelBlockers.IntroLevel(BlockerKind.Stone));
            Assert.AreEqual(21, LevelBlockers.IntroLevel(BlockerKind.FaceDown));
            Assert.AreEqual(26, LevelBlockers.IntroLevel(BlockerKind.Ice));
            Assert.AreEqual(31, LevelBlockers.IntroLevel(BlockerKind.Sigil));
            Assert.AreEqual(41, LevelBlockers.IntroLevel(BlockerKind.Bomb));
        }

        [TestCase(16, BlockerKind.Stone)]
        [TestCase(21, BlockerKind.FaceDown)]
        [TestCase(26, BlockerKind.Ice)]
        [TestCase(31, BlockerKind.Sigil)]
        [TestCase(41, BlockerKind.Bomb)]
        public void IntroLevel_ShowsItsOwnGuide(int id, BlockerKind kind)
        {
            string path = ProjectFile($"Assets/_Game/Data/Levels/VatCan/level_{id:000}.json")
                          ?? ProjectFile($"Assets/_Game/Data/Levels/level_{id:000}.json"); // bước F: đã vào danh sách chính
            if (path == null) Assert.Inconclusive("Không tìm thấy level giới thiệu (chạy từ thư mục project Unity).");
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            CollectionAssert.AreEqual(new[] { kind }, LevelBlockers.KindsOn(r.Level.CreateBoard()));
        }

        [Test]
        public void Strings_HaveEveryGuideKey()
        {
            string path = ProjectFile("Assets/_Game/Data/Localization/Resources/strings.json");
            if (path == null) Assert.Inconclusive("Không tìm thấy strings.json.");
            StringTable table = StringTable.Parse(File.ReadAllText(path));
            var missing = new List<string>();
            if (!table.Contains("blocker.guide_level")) missing.Add("blocker.guide_level");
            foreach (string k in new[] { "stone", "facedown", "ice", "sigil", "bomb" })
                foreach (string part in new[] { "name", "desc", "note", "tag" })
                    if (!table.Contains($"blocker.{k}.{part}")) missing.Add($"blocker.{k}.{part}");
            Assert.IsEmpty(missing, string.Join(", ", missing));
        }
    }
}
