using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 104 (04/12): L4 mở khoá Hoàn tác — vào màn đã có 4♥ 4♣ cạnh nhau giữa bàn và 4♠ "đặt nhầm" ở góc;
    /// Hoàn tác dùng được ngay → 4♠ về tay kèm gợi ý ô (2,1) → đặt vào thì 3 lá 4 ghép ra 5.
    /// </summary>
    public class LevelOpeningTests
    {
        private static readonly CellPos Corner = new CellPos(0, 0);
        private static readonly CellPos Fix = new CellPos(2, 1);

        private static string Json(int id)
        {
            string relative = $"Assets/_Game/Data/Levels/level_{id:000}.json";
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string path = roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
            if (path == null) Assert.Inconclusive("Không tìm thấy " + relative);
            return File.ReadAllText(path);
        }

        private static LevelLoadResult LoadRaw(int id) => LevelLoader.Load(Json(id), $"level_{id:000}");

        private static GameSession StartL4()
        {
            LevelLoadResult r = LoadRaw(4);
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            var s = new GameSession();
            s.StartLevel(r.Level);
            return s;
        }

        [Test]
        public void L4_StartsWithMisplacedFourInCorner()
        {
            GameSession s = StartL4();
            Assert.AreEqual(1, s.Turn, "lá mở đầu tính là lượt 1 đã chơi");
            Assert.AreEqual("4S", s.Board.GetCard(Corner)?.ToString());
            Assert.AreEqual("4H", s.Board.GetCard(new CellPos(2, 2))?.ToString());
            Assert.AreEqual("4C", s.Board.GetCard(new CellPos(2, 3))?.ToString());
            Assert.IsFalse(s.CurrentPiece.HasHint, "lá đang cầm là lá kế của deck, không khoá ô");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Undo), "Hoàn tác dùng được ngay khi vào màn");
        }

        [Test]
        public void L4_UndoReturnsFourWithHint_ThenMergesToFive()
        {
            GameSession s = StartL4();
            Piece nextBefore = s.CurrentPiece.Clone();
            UndoEvent undo = s.UseUndo();
            Assert.IsNotNull(undo);
            CollectionAssert.AreEqual(new[] { Corner }, undo.PlacedCells.ToArray(), "lá ở góc bay về tay");
            Assert.IsNull(s.Board.GetCard(Corner));
            Assert.AreEqual("4S", s.CurrentCard.ToString());
            CollectionAssert.AreEqual(new[] { Fix }, s.CurrentPiece.Hint.ToArray(), "bàn tay kéo 4♠ tới cạnh 2 lá 4");
            Assert.AreEqual(nextBefore.First.ToString(), s.NextCard.ToString(), "UP NEXT giữ lá kế của deck");
            Assert.AreEqual(0, s.Turn);

            TurnResult r = s.PlaceCard(Fix);
            Assert.IsTrue(r.Accepted);
            Assert.IsTrue(r.Events.OfType<MergeStartedEvent>().Any(), "3 lá 4 ghép");
            Assert.IsTrue(s.Board.AllPositions().Any(p => s.Board.GetCard(p)?.Rank == Rank.Five), "ra lá 5");
        }

        [Test]
        public void L4_HintLocksOtherCells_AfterUndo()
        {
            GameSession s = StartL4();
            s.UseUndo();
            Assert.IsFalse(s.PlaceCard(new CellPos(4, 4)).Accepted, "lượt hướng dẫn: chỉ đặt đúng ô gợi ý");
        }

        [Test]
        public void Opening_Validation()
        {
            string l4 = Json(4);
            StringAssert.Contains("\"opening\": [0, 0]", l4);
            Assert.IsFalse(LevelLoader.Load(l4.Replace("\"opening\": [0, 0]", "\"opening\": [2, 2]"), "level_004").Ok, "ô đã có lá 4♥");
            Assert.IsFalse(LevelLoader.Load(l4.Replace("\"opening\": [0, 0]", "\"opening\": [9, 9]"), "level_004").Ok, "ngoài bàn");
            int script = l4.IndexOf("\"script\"", System.StringComparison.Ordinal);
            int random = l4.IndexOf("\"random\"", System.StringComparison.Ordinal);
            Assert.GreaterOrEqual(script, 0);
            Assert.Greater(random, script);
            string noScript = l4.Remove(script, random - script);
            Assert.IsFalse(LevelLoader.Load(noScript, "level_004").Ok, "cần deck.script");
            Assert.IsTrue(LevelLoader.Load(noScript.Replace("\"opening\": [0, 0],", ""), "level_004").Ok, "bỏ cả hai vẫn là màn hợp lệ");
        }
    }
}
