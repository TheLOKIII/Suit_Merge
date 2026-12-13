using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Level Editor Đợt 2 (13/12): thao tác bàn (<see cref="LevelBoardOps"/>) và quy trình sửa của cửa sổ —
    /// sửa LevelData → ghi JSON → đọc lại phải giữ đúng thay đổi và giữ nguyên phần không sửa (tutorial, script, opening).
    /// </summary>
    public class LevelEditorWindowCoreTests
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

        private static LevelData LoadLevel(int id)
        {
            string path = $"{Dir}Data/Levels/{LevelWriter.FileName(id)}";
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        private static LevelData RoundTrip(LevelData level)
        {
            LevelLoadResult r = LevelLoader.Load(LevelWriter.Write(level), "edited");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        private static string[][] Grid(params string[] rows) => rows.Select(r => r.Split(' ')).ToArray();

        [Test]
        public void CreateEmpty_AllDots()
        {
            var b = LevelBoardOps.CreateEmpty(4, 6);
            Assert.AreEqual(4, b.Count);
            Assert.IsTrue(b.All(r => r.Count == 6 && r.All(t => t == ".")));
        }

        [Test]
        public void Resize_KeepsTopLeft_PadsWithEmpty()
        {
            var b = Grid("1H 2H", "3H 4H");
            var big = LevelBoardOps.Resize(b, 3, 3);
            Assert.AreEqual("1H", big[0][0]);
            Assert.AreEqual("4H", big[1][1]);
            Assert.AreEqual(".", big[2][2]);
            Assert.AreEqual(".", big[0][2]);
            var small = LevelBoardOps.Resize(big, 1, 1);
            Assert.AreEqual(1, small.Count);
            Assert.AreEqual(1, small[0].Count);
            Assert.AreEqual("1H", small[0][0]);
        }

        [Test]
        public void Resize_InvalidSize_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LevelBoardOps.Resize(Grid(". ."), 0, 2));
        }

        [Test]
        public void SetCell_ReturnsCopy_OriginalUnchanged()
        {
            var b = Grid(". .", ". .");
            var c = LevelBoardOps.SetCell(b, 1, 0, "ST2");
            Assert.AreEqual("ST2", c[1][0]);
            Assert.AreEqual(".", b[1][0]);
            var outside = LevelBoardOps.SetCell(b, 5, 5, "#");
            Assert.IsTrue(outside.SelectMany(r => r).All(t => t == "."));
        }

        [Test]
        public void Count_ByKind()
        {
            var b = Grid("ST1 ST3 .", "ICE1:5H FD:2S #", ".@D BOMB8:7C 9S@H");
            Assert.AreEqual(2, LevelBoardOps.Count(b, LevelCellKind.Stone));
            Assert.AreEqual(1, LevelBoardOps.Count(b, LevelCellKind.Ice));
            Assert.AreEqual(1, LevelBoardOps.Count(b, LevelCellKind.FaceDown));
            Assert.AreEqual(1, LevelBoardOps.Count(b, LevelCellKind.Hole));
            Assert.AreEqual(1, LevelBoardOps.Count(b, LevelCellKind.Bomb));
            Assert.AreEqual(1, LevelBoardOps.Count(b, LevelCellKind.Card));
            Assert.AreEqual(2, LevelBoardOps.Count(b, LevelCellKind.Empty));
        }

        [Test]
        public void FlipHorizontal_MirrorsColumns()
        {
            var f = LevelBoardOps.FlipHorizontal(Grid("1H 2H 3H", "4H 5H 6H"));
            Assert.AreEqual(new[] { "3H", "2H", "1H" }, f[0].ToArray());
            Assert.AreEqual(new[] { "6H", "5H", "4H" }, f[1].ToArray());
        }

        [Test]
        public void FlipVertical_MirrorsRows()
        {
            var f = LevelBoardOps.FlipVertical(Grid("1H 2H", "3H 4H", "5H 6H"));
            Assert.AreEqual(new[] { "5H", "6H" }, f[0].ToArray());
            Assert.AreEqual(new[] { "1H", "2H" }, f[2].ToArray());
        }

        [Test]
        public void RotateClockwise_SwapsSize_AndFourTimesIsIdentity()
        {
            var b = Grid("1H 2H 3H", "4H 5H 6H");
            var r = LevelBoardOps.RotateClockwise(b);
            Assert.AreEqual(3, r.Count);
            Assert.AreEqual(2, r[0].Count);
            Assert.AreEqual(new[] { "4H", "1H" }, r[0].ToArray());
            Assert.AreEqual(new[] { "6H", "3H" }, r[2].ToArray());
            var back = LevelBoardOps.RotateClockwise(LevelBoardOps.RotateClockwise(LevelBoardOps.RotateClockwise(r)));
            Assert.AreEqual(b.Select(x => string.Join(" ", x)), back.Select(x => string.Join(" ", x)));
        }

        [Test]
        public void HasCellReferences_TutorialLevelYes_PlainLevelNo()
        {
            Assert.IsTrue(LevelBoardOps.HasCellReferences(LoadLevel(1)));
            Assert.IsFalse(LevelBoardOps.HasCellReferences(new LevelData()));
        }

        [Test]
        public void NextId_MaxPlusOne()
        {
            Assert.AreEqual(51, LevelTemplates.NextId(Enumerable.Range(1, 50)));
            Assert.AreEqual(1, LevelTemplates.NextId(new int[0]));
        }

        [Test]
        public void NewLevel_CopiesInfo_EmptyBoard_SavesAndLintsClean()
        {
            LevelData basis = LoadLevel(50);
            LevelData n = LevelTemplates.NewLevel(51, basis);
            Assert.AreEqual(51, n.Id);
            Assert.AreEqual(basis.Type, n.Type);
            Assert.AreEqual(basis.Difficulty, n.Difficulty);
            Assert.AreEqual(5, n.Rows);
            Assert.AreEqual(5, n.Cols);
            Assert.IsEmpty(n.Tutorial);
            Assert.IsEmpty(n.Deck.Script);
            Assert.AreEqual(51001u, n.Deck.Random.Seed);
            Assert.AreNotSame(basis.Deck.Random, n.Deck.Random);
            LevelData back = RoundTrip(n);
            Assert.IsEmpty(LevelLint.Check(back).Errors);
            Assert.IsNotNull(RoundTrip(LevelTemplates.NewLevel(1, null)));
        }

        [Test]
        public void Duplicate_KeepsBoardAndDeck_DropsTutorialAndBigChest()
        {
            LevelData src = LoadLevel(4);
            LevelData d = LevelTemplates.Duplicate(src, 60);
            Assert.AreEqual(60, d.Id);
            Assert.IsEmpty(d.Tutorial);
            Assert.IsFalse(d.TutorialOnce);
            Assert.AreEqual(src.Deck.Script.Count, d.Deck.Script.Count);
            Assert.AreEqual(src.Opening, d.Opening);
            Assert.AreEqual(string.Join("|", src.BoardTokens.Select(r => string.Join(" ", r))), string.Join("|", d.BoardTokens.Select(r => string.Join(" ", r))));
            Assert.IsFalse(LevelTemplates.Duplicate(LoadLevel(50), 61).Reward.BigChest);
            Assert.AreEqual(4, src.Id); // gốc không đổi
            RoundTrip(d);
        }

        [Test]
        public void EditBoardGoalsDeck_SurvivesSave_KeepsTutorialAndScript()
        {
            LevelData level = LoadLevel(4); // có tutorial + opening + script
            int tutorial = level.Tutorial.Count;
            int script = level.Deck.Script.Count;
            CellPos? opening = level.Opening;

            level.BoardTokens = LevelBoardOps.SetCell(level.BoardTokens, level.Rows - 1, level.Cols - 1, "ST2@D");
            level.Goals = level.Goals.Concat(new[] { new GoalData { Type = GoalType.Score, Score = 777 } }).Take(2).ToList();
            level.Difficulty = 3;
            level.Reward.Coins = 42;

            LevelData back = RoundTrip(level);
            Assert.AreEqual("ST2@D", back.BoardTokens[back.Rows - 1][back.Cols - 1]);
            Assert.IsTrue(back.Goals.Any(g => g.Type == GoalType.Score && g.Score == 777));
            Assert.AreEqual(3, back.Difficulty);
            Assert.AreEqual(42, back.Reward.Coins);
            Assert.AreEqual(tutorial, back.Tutorial.Count);
            Assert.AreEqual(script, back.Deck.Script.Count);
            Assert.AreEqual(opening, back.Opening);
            Assert.IsEmpty(LevelDiff.Compare(level, back));
        }

        [Test]
        public void ResizeBoard_SurvivesSave()
        {
            LevelData level = LoadLevel(30);
            level.BoardTokens = LevelBoardOps.Resize(level.BoardTokens, 6, 4);
            LevelData back = RoundTrip(level);
            Assert.AreEqual(6, back.Rows);
            Assert.AreEqual(4, back.Cols);
        }

        [Test]
        public void RandomDeckWeights_EditSurvivesSave()
        {
            LevelData level = LoadLevel(30);
            Assume.That(level.Deck.Random, Is.Not.Null);
            level.Deck.Random.SuitWeights = new System.Collections.Generic.Dictionary<Suit, double> { { Suit.Heart, 0.4 } };
            level.Deck.Random.PairRatio = 0.25;
            level.Deck.Random.Seed = 123456;
            LevelData back = RoundTrip(level);
            Assert.AreEqual(0.4, back.Deck.Random.SuitWeights[Suit.Heart], 1e-9);
            Assert.AreEqual(0.2, back.Deck.Random.SuitProbability(Suit.Spade), 1e-9);
            Assert.AreEqual(0.25, back.Deck.Random.PairRatio, 1e-9);
            Assert.AreEqual(123456u, back.Deck.Random.Seed);
        }

        [Test]
        public void TurnOffRandomDeck_ScriptOnly_SurvivesSave()
        {
            LevelData level = LoadLevel(10);
            level.Deck.Random = null;
            level.Deck.Size = level.Deck.ScriptCardCount;
            LevelData back = RoundTrip(level);
            Assert.IsNull(back.Deck.Random);
        }
    }
}
