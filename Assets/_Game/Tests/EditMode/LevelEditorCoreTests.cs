using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Simulation;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Level Editor Đợt 1 (13/12): ghi JSON (<see cref="LevelWriter"/>), so sánh (<see cref="LevelDiff"/>),
    /// token ô (<see cref="LevelCellToken"/>), kiểm tra thêm (<see cref="LevelLint"/>), dải độ khó (<see cref="DifficultyBands"/>).
    /// </summary>
    public class LevelEditorCoreTests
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

        private static IEnumerable<string> LevelFiles() =>
            Directory.GetFiles(Dir + "Data/Levels", "level_*.json").OrderBy(f => f);

        private static LevelData Load(string json, string name = "test")
        {
            LevelLoadResult r = LevelLoader.Load(json, name);
            Assert.IsTrue(r.Ok, name + ":\n" + string.Join("\n", r.Errors));
            return r.Level;
        }

        private static LevelData LoadFile(string path) =>
            Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));

        private static string J(string s) => s.Replace('\'', '"');

        private static string Minimal(string board = "[['.','.','.','.'],['.','.','.','.'],['.','.','.','.'],['.','.','.','.']]",
            string goals = "[{ 'type': 'SCORE', 'score': 500 }]", int id = 60, string extra = "") => J($@"{{
  'id': {id}, 'phase': 6, 'type': 'Relief', 'difficulty': 3,
  'goals': {goals},
  'enabledSuitEffects': ['H','D','C','S'],
  'unlockedBoosters': ['UNDO'],
  'board': {board},
  'deck': {{ 'size': 20, 'random': {{ 'rankRange': ['2','6'], 'rankWeights': null, 'suitWeights': null, 'pairRatio': 0.2, 'seed': 60001 }} }},
  'tutorial': []{extra},
  'reward': {{ 'coins': 20, 'chest': false }}
}}");

        // ------------------------------------------------------------------ Ghi JSON

        [Test]
        public void AllLevels_ReadWriteRead_KeepsEveryField()
        {
            int count = 0;
            foreach (string path in LevelFiles())
            {
                LevelData original = LoadFile(path);
                string written = LevelWriter.Write(original);
                LevelData again = Load(written, Path.GetFileNameWithoutExtension(path));
                List<string> diff = LevelDiff.Compare(original, again);
                Assert.IsEmpty(diff, $"{Path.GetFileName(path)} mất dữ liệu khi ghi lại:\n{string.Join("\n", diff)}\n---\n{written}");
                Assert.AreEqual(written, LevelWriter.Write(again), $"{Path.GetFileName(path)}: ghi 2 lần ra khác nhau");
                count++;
            }
            Assert.GreaterOrEqual(count, 50);
        }

        [Test]
        public void AllLevels_WrittenFile_HasNoMoreWarningsThanOriginal()
        {
            foreach (string path in LevelFiles())
            {
                string name = Path.GetFileNameWithoutExtension(path);
                LevelLoadResult before = LevelLoader.Load(File.ReadAllText(path), name);
                LevelLoadResult after = LevelLoader.Load(LevelWriter.Write(before.Level), name);
                CollectionAssert.AreEquivalent(before.Warnings, after.Warnings, name);
            }
        }

        [Test]
        public void Writer_KeepsPairHintOrientationOpeningAndBigChest()
        {
            LevelData l13 = LoadFile(Dir + "Data/Levels/level_013.json");
            DeckScriptEntry pair = l13.Deck.Script.First(e => e.IsPair && e.HintOrientation.HasValue);
            LevelData again13 = Load(LevelWriter.Write(l13));
            DeckScriptEntry pair2 = again13.Deck.Script.First(e => e.IsPair && e.HintOrientation.HasValue);
            Assert.AreEqual(pair.Orientation, pair2.Orientation);
            Assert.AreEqual(pair.HintOrientation, pair2.HintOrientation);
            CollectionAssert.AreEqual(pair.Hint, pair2.Hint);

            LevelData l4 = Load(LevelWriter.Write(LoadFile(Dir + "Data/Levels/level_004.json")));
            Assert.AreEqual(new CellPos(0, 0), l4.Opening);

            // 14/12: màn thật không còn rương; vẫn kiểm Writer giữ cờ rương lớn (file cũ / màn tự tạo)
            LevelData l50 = LoadFile(Dir + "Data/Levels/level_050.json");
            l50.Reward.Chest = l50.Reward.BigChest = true;
            LevelData again50 = Load(LevelWriter.Write(l50));
            Assert.IsTrue(again50.Reward.BigChest);
            StringAssert.Contains("\"chest\": \"big\"", LevelWriter.Write(again50));
        }

        [Test]
        public void Writer_EscapesTutorialText()
        {
            string extra = J(",\n  'tutorialOnce': true") ;
            string json = Minimal(extra: extra).Replace("\"tutorial\": []",
                "\"tutorial\": [{ \"turn\": 1, \"text\": { \"vi\": \"Kéo \\\"lá\\\" vào ô\\ncạnh \\\\ đây\", \"en\": \"Drag\" }, \"handPointer\": [1, 1], \"path\": true }]");
            LevelData level = Load(json);
            LevelData again = Load(LevelWriter.Write(level));
            Assert.AreEqual("Kéo \"lá\" vào ô\ncạnh \\ đây", again.Tutorial[0].Text.Vi);
            Assert.IsEmpty(LevelDiff.Compare(level, again));
        }

        [Test]
        public void Writer_BoardRowsAreAlignedOneRowPerLine()
        {
            string board = "[['.','ST1','.','.'],['.','.','ICE2:KS','.'],['#','.','.','#'],['.','.','.','.']]";
            string written = LevelWriter.Write(Load(Minimal(board)));
            string[] rows = written.Split('\n').Where(l => l.TrimStart().StartsWith("[\"")).ToArray();
            Assert.AreEqual(4, rows.Length);
            Assert.AreEqual(1, rows.Select(r => r.TrimEnd(',').Length).Distinct().Count(), string.Join("\n", rows));
        }

        [Test]
        public void FileName_IsThreeDigits()
        {
            Assert.AreEqual("level_007.json", LevelWriter.FileName(7));
            Assert.AreEqual("level_051.json", LevelWriter.FileName(51));
        }

        // ------------------------------------------------------------------ So sánh

        [Test]
        public void Diff_ReportsChangedCellAndGoal()
        {
            LevelData a = Load(Minimal());
            LevelData b = Load(Minimal(board: "[['.','.','.','.'],['.','ST2','.','.'],['.','.','.','.'],['.','.','.','.']]",
                goals: "[{ 'type': 'SCORE', 'score': 900 }]"));
            List<string> diff = LevelDiff.Compare(a, b);
            Assert.IsTrue(diff.Any(x => x.StartsWith("board[1]")), string.Join("\n", diff));
            Assert.IsTrue(diff.Any(x => x.StartsWith("goals[0].score")), string.Join("\n", diff));
            Assert.AreEqual(2, diff.Count, string.Join("\n", diff));
        }

        // ------------------------------------------------------------------ Token ô

        [Test]
        public void CellToken_EveryTokenInAllLevels_RoundTrips()
        {
            var seen = new HashSet<string>();
            foreach (string path in LevelFiles())
                foreach (IReadOnlyList<string> row in LoadFile(path).BoardTokens)
                    foreach (string token in row)
                    {
                        Assert.IsTrue(LevelCellToken.TryParse(token, out LevelCellToken cell), token);
                        Assert.AreEqual(token, cell.ToToken());
                        seen.Add(token);
                    }
            Assert.Greater(seen.Count, 10);
        }

        [TestCase(".", LevelCellKind.Empty)]
        [TestCase("#", LevelCellKind.Hole)]
        [TestCase("10H", LevelCellKind.Card)]
        [TestCase("ST3", LevelCellKind.Stone)]
        [TestCase("FD:QC", LevelCellKind.FaceDown)]
        [TestCase("ICE2:9S", LevelCellKind.Ice)]
        [TestCase("BOMB14:QD", LevelCellKind.Bomb)]
        [TestCase("@D", LevelCellKind.Empty)]
        [TestCase("8C@S", LevelCellKind.Card)]
        [TestCase("ICE1:7D@H", LevelCellKind.Ice)]
        public void CellToken_ParsesAndWritesBack(string token, LevelCellKind kind)
        {
            Assert.IsTrue(LevelCellToken.TryParse(token, out LevelCellToken cell));
            Assert.AreEqual(kind, cell.Kind);
            Assert.AreEqual(token, cell.ToToken());
        }

        [TestCase("")]
        [TestCase("ST4")]
        [TestCase("ICE3:7D")]
        [TestCase("BOMB0:7C")]
        [TestCase("#@S")]
        [TestCase("AH")]
        [TestCase("1H")]
        public void CellToken_RejectsInvalid(string token)
        {
            Assert.IsFalse(LevelCellToken.TryParse(token, out _));
        }

        [Test]
        public void CellToken_BuiltInCode_MatchesLoaderFormat()
        {
            Assert.AreEqual("BOMB5:KH", new LevelCellToken(LevelCellKind.Bomb, Rank.King, Suit.Heart, 5).ToToken());
            Assert.AreEqual("ST2@C", new LevelCellToken(LevelCellKind.Stone, value: 2, sigil: Suit.Club).ToToken());
            Assert.AreEqual("#", LevelCellToken.Hole.WithSigil(Suit.Spade).ToToken());
        }

        // ------------------------------------------------------------------ Kiểm tra thêm

        [Test]
        public void Lint_AllLevels_NoErrors()
        {
            foreach (string path in LevelFiles())
            {
                LevelLintResult r = LevelLint.Check(LoadFile(path));
                Assert.IsTrue(r.Ok, Path.GetFileName(path) + ":\n" + string.Join("\n", r.Errors));
            }
        }

        [Test]
        public void Lint_StoneGoalWithoutStones_IsError()
        {
            LevelLintResult r = LevelLint.Check(Load(Minimal(goals: "[{ 'type': 'CLEAR_BLOCKER', 'blocker': 'STONE', 'count': 3 }]")));
            Assert.IsFalse(r.Ok);
            StringAssert.Contains("không có Đá", r.Errors[0]);
        }

        [Test]
        public void Lint_TooFewIce_IsError()
        {
            string board = "[['ICE1:5H','.','.','.'],['.','.','.','.'],['.','.','.','.'],['.','.','.','.']]";
            LevelLintResult r = LevelLint.Check(Load(Minimal(board, "[{ 'type': 'CLEAR_BLOCKER', 'blocker': 'ICE', 'count': 2 }]")));
            Assert.IsFalse(r.Ok);
            StringAssert.Contains("chỉ có 1", r.Errors[0]);
        }

        [Test]
        public void Lint_SigilGoal_NeedsMatchingSigil()
        {
            string board = "[['@H','.','.','.'],['.','.','.','.'],['.','.','.','.'],['.','.','.','.']]";
            Assert.IsTrue(LevelLint.Check(Load(Minimal(board, "[{ 'type': 'SIGIL_TRIGGER', 'count': 1 }]"))).Ok);
            Assert.IsFalse(LevelLint.Check(Load(Minimal(board, "[{ 'type': 'SIGIL_TRIGGER', 'suit': 'S', 'count': 1 }]"))).Ok);
            Assert.IsFalse(LevelLint.Check(Load(Minimal(goals: "[{ 'type': 'SIGIL_TRIGGER', 'count': 1 }]"))).Ok);
        }

        [Test]
        public void Lint_WarnsForRectangularFrameAndPartialClear()
        {
            string board = "[['ST1','.','.','.','.'],['.','.','.','.','.'],['.','.','.','.','.'],['.','.','.','.','ST1']]";
            var level = Load(Minimal(board, "[{ 'type': 'CLEAR_BLOCKER', 'blocker': 'STONE', 'count': 1 }]"));
            var result = LevelLint.Check(level);
            Assert.IsTrue(result.Warnings.Any(w => w.Contains("khung vuông")));
            Assert.IsTrue(result.Warnings.Any(w => w.Contains("còn 1")));
            level.Goals[0].Count = 2;
            Assert.IsFalse(LevelLint.Check(level).Warnings.Any(w => w.Contains("còn 1")));
        }

        [Test]
        public void Lint_BlockerBeforeIntroLevel_IsWarning()
        {
            string board = "[['ST1','.','.','.'],['.','.','.','.'],['.','.','.','.'],['.','.','.','.']]";
            LevelLintResult early = LevelLint.Check(Load(Minimal(board, id: 10)));
            Assert.IsTrue(early.Ok);
            Assert.IsTrue(early.Warnings.Any(w => w.Contains("màn 16")), string.Join("\n", early.Warnings));
            Assert.IsFalse(LevelLint.Check(Load(Minimal(board, id: 16))).Warnings.Any(w => w.Contains("màn 16")));
        }

        [Test]
        public void Lint_BoardOutsideFourToSix_IsWarning()
        {
            string board = "[['.','.','.'],['.','.','.'],['.','.','.']]";
            LevelLintResult r = LevelLint.Check(Load(Minimal(board)));
            Assert.IsTrue(r.Warnings.Any(w => w.Contains("ngoài cỡ")), string.Join("\n", r.Warnings));
        }

        // ------------------------------------------------------------------ Dải độ khó

        [TestCase("Onboarding", 1, 0.90, 1.0)]
        [TestCase("Relief", 3, 0.80, 1.0)]
        [TestCase("Buildup", 4, 0.50, 0.80)]
        [TestCase("Peak", 4, 0.30, 0.60)]
        [TestCase("Peak", 5, 0.30, 0.45)]
        public void Bands_MatchDocs(string type, int difficulty, double min, double max)
        {
            DifficultyBand band = DifficultyBands.For(type, difficulty).Value;
            Assert.AreEqual(min, band.Min, 1e-9);
            Assert.AreEqual(max, band.Max, 1e-9);
        }

        [Test]
        public void Bands_Judge()
        {
            DifficultyBand peak = DifficultyBands.For("Peak", 4).Value;
            Assert.AreEqual(BandVerdict.TooHard, peak.Judge(0.2));
            Assert.AreEqual(BandVerdict.Within, peak.Judge(0.45));
            Assert.AreEqual(BandVerdict.TooEasy, peak.Judge(0.7));
            Assert.IsNull(DifficultyBands.For("Normal", 2));
            Assert.AreEqual("30–60%", peak.ToString());
            Assert.AreEqual("≥ 90%", DifficultyBands.For("Onboarding", 1).Value.ToString());
        }

        [Test]
        public void Bands_EveryLevelHasBand()
        {
            foreach (string path in LevelFiles())
                Assert.IsTrue(DifficultyBands.For(LoadFile(path)).HasValue, Path.GetFileName(path));
        }
    }
}
