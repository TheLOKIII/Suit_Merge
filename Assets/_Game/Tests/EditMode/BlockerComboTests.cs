using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E7 — kiểm tổng bước E: các vật cản PHỐI HỢP với nhau (mỗi loại đã có test riêng ở Stone / FaceDown / Ice / Sigil / Bomb).
    /// Lá úp / băng trên ô ấn, bom trong nhóm Bích, Búa trên từng loại, Undo trả lại mọi vật cản cùng lúc, hồi sinh khi đá chặn bàn.
    /// </summary>
    public class BlockerComboTests
    {
        private static readonly Suit[] All = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };

        private static GameState State(string boardText, params Suit[] enabled)
        {
            var s = new GameState(Board.FromText(boardText));
            foreach (Suit suit in enabled) s.EnabledSuitEffects.Add(suit);
            return s;
        }

        private static TurnResult Place(GameState s, string card, int r, int c) =>
            new TurnResolver(GameConfig.Default).PlaceCard(s, new CellPos(r, c), Card.Parse(card));

        private static GameSession Level(string board, GoalData goal, params string[] cards)
        {
            var level = new LevelData
            {
                Id = 977,
                Goals = new[] { goal },
                EnabledSuitEffects = All,
                BoardTokens = board.Trim().Split('\n')
                    .Select(l => (System.Collections.Generic.IReadOnlyList<string>)l.Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                    .ToArray(),
                Deck = new DeckData { Size = cards.Length, Script = cards.Select(c => new DeckScriptEntry { Cards = new[] { Card.Parse(c) } }).ToArray() }
            };
            var session = new GameSession();
            session.StartLevel(level);
            return session;
        }

        private static GoalData Score(int target) => new GoalData { Type = GoalType.Score, Score = target };

        // ------------------------------------------------------------------ lá úp / băng nằm trên ô ấn

        [Test]
        public void FaceDownOnSigil_FlipsByAdjacentMerge_SigilStays()
        {
            // Bước E8: lá mới ra ở (1,0) kề lá úp (0,0)
            GameState s = State("FD:7H@S 5C .\n. 5D .\n. . .");
            TurnResult r = Place(s, "5H", 1, 0);
            Assert.AreEqual(1, r.Events.OfType<CardFlippedEvent>().Count());
            Card c = s.Board.GetCard(new CellPos(0, 0));
            Assert.IsFalse(c.FaceDown);
            Assert.AreEqual(Suit.Spade, s.Board[0, 0].Sigil, "lá lật không phải neo → ấn còn");
            Assert.IsFalse(r.Events.OfType<SigilConsumedEvent>().Any());
        }

        [Test]
        public void IceOnSigil_ThawsByAdjacentMerge_SigilStays()
        {
            GameState s = State("ICE1:7H@D 5C .\n. 5D .\n. . .");
            TurnResult r = Place(s, "5H", 1, 0);
            Assert.AreEqual(1, r.Events.OfType<IceThawedEvent>().Count());
            Assert.AreEqual(0, s.Board.GetCard(new CellPos(0, 0)).IceLayers);
            Assert.AreEqual(Suit.Diamond, s.Board[0, 0].Sigil);
            Assert.IsFalse(r.Events.OfType<SigilConsumedEvent>().Any());
        }

        [Test]
        public void FaceDownAndIce_FlipAndThawInRowMajorOrder_SameMerge()
        {
            // ô ra lá mới (1,1) kề cả lá úp (0,1) lẫn lá băng (2,1) → cùng 1 merge, thứ tự hàng-cột
            GameState s = State(". FD:9H .\n5C . 5D\n. ICE1:9S .");
            TurnResult r = Place(s, "5H", 1, 1);
            var order = r.Events.Where(e => e is CardFlippedEvent || e is IceThawedEvent).ToList();
            Assert.AreEqual(2, order.Count);
            Assert.IsInstanceOf<CardFlippedEvent>(order[0]);
            Assert.IsInstanceOf<IceThawedEvent>(order[1]);
        }

        // ------------------------------------------------------------------ bom trong nhóm Bích

        [Test]
        public void BombInsideSpadeGroup_DefusedOnce_ByMerge()
        {
            GameState s = State("BOMB5:4S 4S .\n. . .\n. . .", Suit.Spade);
            TurnResult r = Place(s, "4S", 0, 2);
            BombDefusedEvent e = r.Events.OfType<BombDefusedEvent>().Single();
            Assert.AreEqual(BombDefuseCause.Merge, e.Cause, "bom là thành viên nhóm → gỡ do ghép, không tính 2 lần");
            Assert.IsFalse(s.Board.AllPositions().Any(p => s.Board.GetCard(p)?.BombCountdown != null));
        }

        [Test]
        public void SpadeBlastNextToStone_IceAndBomb_HandlesEachOnce()
        {
            // ♠ neo tại (1,2): 3×3 phủ cột 1–2 → xoá lá băng (0,1) + bom (0,2); đá (0,0) ngoài vùng nổ và (bước E8) không kề ô ra lá → giữ nguyên
            GameState s = State("ST3 ICE2:9H BOMB6:8C\n4S 4S .\n. . .", Suit.Spade);
            TurnResult r = Place(s, "4S", 1, 2);
            Assert.AreEqual(1, r.Events.OfType<BombDefusedEvent>().Count(e => e.Cause == BombDefuseCause.Spade));
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 1)), "♠ xoá cả lá băng");
            Assert.AreEqual(3, s.Board[0, 0].StoneHp, "đá ngoài 3×3, không kề ô ra lá mới (E8) → không trúng");
        }

        // ------------------------------------------------------------------ Búa trên từng loại

        [Test]
        public void Hammer_OnEveryBlockerKind()
        {
            GameSession s = Level("ST2 FD:7H ICE1:8D\nBOMB9:6C 3S@H .\n. . .", Score(99999), "2D", "2C", "2H", "2S");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, new CellPos(0, 0)), "đá");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, new CellPos(0, 1)), "lá úp");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, new CellPos(0, 2)), "băng");
            Assert.AreEqual(BoosterDenyReason.Bomb, s.CanUse(BoosterType.Hammer, new CellPos(1, 0)), "bom: Búa không phá");
            Assert.AreEqual(BoosterDenyReason.EmptyCell, s.CanUse(BoosterType.Hammer, new CellPos(2, 0)));

            HammerEvent onSigilCard = s.UseHammer(new CellPos(1, 1));
            Assert.IsNotNull(onSigilCard.Card, "lá thường trên ô ấn: bị đập");
            Assert.IsNull(s.Board.GetCard(new CellPos(1, 1)));
            Assert.AreEqual(Suit.Heart, s.Board[1, 1].Sigil, "Búa không xoá ấn");
            Assert.AreEqual(BoosterDenyReason.EmptyCell, s.CanUse(BoosterType.Hammer, new CellPos(1, 1)), "ô ấn trống không phải mục tiêu");
        }

        // ------------------------------------------------------------------ Undo trả lại mọi vật cản cùng lúc

        [Test]
        public void Undo_RestoresAllBlockersOfOneTurn()
        {
            const string board = "ST1 FD:9H .\n5C 5D ICE2:9S\nBOMB7:KC . .";
            GameSession s = Level(board, Score(99999), "5H", "2C", "3C", "4C");
            string before = s.Board.ToText();
            s.PlaceCard(new CellPos(2, 1)); // nhóm 5 chạm đá, lá úp, băng; bom −1
            Assert.AreNotEqual(before, s.Board.ToText(), "lượt có đổi bàn");
            Assert.IsNotNull(s.UseUndo());
            Assert.AreEqual(before, s.Board.ToText(), "đá, lá úp, băng, đếm bom đều về như trước");
        }

        // ------------------------------------------------------------------ hồi sinh khi đá chặn kín bàn

        [Test]
        public void Revive_WhenStonesFillBoard_RemovesCardsOnly()
        {
            var session = new GameSession();
            session.Start(Board.FromText("ST3 2H 9C\n3D ST2 KS\nQH 4C ."), new ScriptedCardSource("5D", "6D", "7D", "8D"), GameMode.Level, All);
            session.PlaceCard(new CellPos(2, 2));
            Assert.AreEqual(GameStatus.Lost, session.Status);
            Assert.AreEqual(LoseReason.BoardFull, session.LoseReason);
            ReviveEvent e = session.Revive();
            Assert.IsNotNull(e);
            Assert.AreEqual(GameStatus.Playing, session.Status);
            Assert.IsTrue(session.Board[0, 0].HasStone && session.Board[1, 1].HasStone, "hồi sinh không đụng đá");
            Assert.AreEqual(3, e.RemovedCells.Count, "bỏ 3 lá thấp nhất");
            Assert.IsTrue(e.RemovedCells.All(p => !session.Board[p].HasStone));
        }
    }
}
