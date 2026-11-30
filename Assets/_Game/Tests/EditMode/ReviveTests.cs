using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước C1 — Hồi sinh (luật đổi 29/11, Figma 72–74): bàn đầy → bỏ 3 lá thấp nhất; hết bài → +5 lá đơn;
    /// khối đôi hết chỗ → lá ①. 1 lần mỗi ván; 1 lần hồi sinh chữa mọi chỗ đang kẹt.
    /// </summary>
    public class ReviveTests
    {
        private sealed class QueuePieceSource : IPieceSource
        {
            private readonly Queue<Piece> _pieces;
            public QueuePieceSource(params Piece[] pieces) => _pieces = new Queue<Piece>(pieces);
            public Piece Draw(Board board) => _pieces.Count > 0 ? _pieces.Dequeue() : null;
        }

        private static Piece Single(string card) => Piece.Single(Card.Parse(card));
        private static Piece Pair(string a, string b) => Piece.Pair(Card.Parse(a), Card.Parse(b));

        private static GameSession Start(string board, params Piece[] pieces)
        {
            var s = new GameSession();
            s.Start(Board.FromText(board), new QueuePieceSource(pieces), GameMode.Level);
            return s;
        }

        private static LevelData Load(string json)
        {
            LevelLoadResult r = LevelLoader.Load(json.Replace('\'', '"'));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        /// <summary>Level 2×3 trống, deck 2 lá script (không merge được) rồi random 2–5: đặt 2 lá là hết bài.</summary>
        private static GameSession OutOfCards(string random = "'rankRange':['2','5'],'seed':5")
        {
            LevelData level = Load("{'id':30,'goals':[{'type':'SCORE','score':999999}],'board':[['.','.','.'],['.','.','.']]," +
                                   "'deck':{'size':2,'script':['2H','7S'],'random':{" + random + "}}}");
            var s = new GameSession();
            s.StartLevel(level);
            Assert.IsTrue(s.PlacePiece(new CellPos(0, 0)).Accepted);
            Assert.IsTrue(s.PlacePiece(new CellPos(1, 2)).Accepted);
            Assert.AreEqual(GameStatus.Lost, s.Status);
            Assert.AreEqual(LoseReason.OutOfCards, s.LoseReason);
            return s;
        }

        private static string At(GameSession s, int r, int c) => s.Board.GetCard(new CellPos(r, c))?.ToString() ?? ".";

        // ------------------------------------------------------------------ Bàn đầy

        [Test]
        public void BoardFull_RemovesThreeLowest_TiesTopLeftFirst()
        {
            GameSession s = Start("3H 2C 5D\n2S 6H 2D\n4C 2H 7S", Single("9C"));
            Assert.AreEqual(LoseReason.BoardFull, s.LoseReason);
            Assert.IsTrue(s.CanRevive);

            ReviveEvent e = s.Revive();
            Assert.IsNotNull(e);
            Assert.AreEqual(LoseReason.BoardFull, e.Reason);
            CollectionAssert.AreEqual(new[] { new CellPos(0, 1), new CellPos(1, 0), new CellPos(1, 2) }, e.RemovedCells,
                "4 lá 2 → bỏ 3 lá đầu theo hàng trên trước, trái sang phải");
            CollectionAssert.AreEqual(new[] { "2C", "2S", "2D" }, e.RemovedCards.Select(c => c.ToString()));
            Assert.AreEqual("2H", At(s, 2, 1), "Lá 2 thứ tư còn lại");
            Assert.AreEqual(GameStatus.Playing, s.Status);
            Assert.AreEqual(1, s.RevivesUsed);
            Assert.AreEqual("9C", s.CurrentPiece.ToString(), "Lá trên tay giữ nguyên");
            Assert.AreEqual(0, e.AddedCards);
            Assert.IsFalse(e.SplitPair);
        }

        [Test]
        public void BoardFull_LowestRankFirst_NotPosition()
        {
            GameSession s = Start("9H 8C 7D\n6S 5H 4D\nKC QH JS", Single("2C"));
            ReviveEvent e = s.Revive();
            CollectionAssert.AreEqual(new[] { "4D", "5H", "6S" }, e.RemovedCards.Select(c => c.ToString()));
        }

        [Test]
        public void BoardFull_NoScoreNoGoal_TurnUnchanged()
        {
            LevelData level = Load("{'id':31,'goals':[{'type':'CREATE_RANK','rank':'3','count':5}]," +
                                   "'board':[['2H','4C'],['5D','.']],'deck':{'size':4,'script':['6S'],'random':{'rankRange':['7','9'],'seed':3}}}");
            var s = new GameSession();
            s.StartLevel(level);
            s.PlacePiece(new CellPos(1, 1));
            Assert.AreEqual(LoseReason.BoardFull, s.LoseReason);
            int score = s.Score, turn = s.Turn, goal = s.Goals[0].Current;
            int deck = s.CardsLeftInDeck.Value;

            s.Revive();
            Assert.AreEqual(score, s.Score);
            Assert.AreEqual(turn, s.Turn);
            Assert.AreEqual(goal, s.Goals[0].Current);
            Assert.AreEqual(deck, s.CardsLeftInDeck, "Bàn đầy không thêm lá");
            Assert.AreEqual("6S", At(s, 1, 1), "Bàn 4 ô: bỏ 3 lá thấp, giữ lá cao nhất");
        }

        [Test]
        public void LowestCards_SpecialCardsOnlyWhenNoNormalLeft()
        {
            Board board = Board.FromText("2H 2C\n9D 8S");
            board[new CellPos(0, 0)].Card.FaceDown = true;
            CollectionAssert.AreEqual(new[] { new CellPos(0, 1), new CellPos(1, 1), new CellPos(1, 0) },
                GameSession.LowestCards(board, 3), "Lá úp (M6) xếp sau mọi lá thường");
            Assert.AreEqual(4, GameSession.LowestCards(board, 10).Count, "Ít lá hơn số cần bỏ → bỏ hết");
        }

        // ------------------------------------------------------------------ Hết bài

        [Test]
        public void OutOfCards_AddsFiveSingles_DrawsHandAndNext()
        {
            GameSession s = OutOfCards();
            RevivePlan plan = s.PlanRevive();
            Assert.AreEqual(5, plan.AddedCards);
            Assert.IsNull(plan.PieceBefore);
            Assert.AreEqual(0, plan.RemovedCells.Count);

            ReviveEvent e = s.Revive();
            Assert.AreEqual(LoseReason.OutOfCards, e.Reason);
            Assert.AreEqual(5, e.AddedCards);
            Assert.AreEqual(GameStatus.Playing, s.Status);
            Assert.IsNotNull(s.CurrentPiece);
            Assert.IsNotNull(s.NextPiece);
            Assert.AreEqual(3, s.CardsLeftInDeck, "+5 − lá trên tay − UP NEXT");
            Assert.AreEqual(s.CurrentPiece.ToString(), e.CurrentPiece.ToString());
            foreach (Piece p in new[] { s.CurrentPiece, s.NextPiece })
                Assert.That(p.First.Rank, Is.InRange(Rank.Two, Rank.Five), "Cùng khoảng hạng của level");
        }

        [Test]
        public void OutOfCards_ExtraCardsAreSingles_EvenWithPairRatio()
        {
            GameSession s = OutOfCards("'rankRange':['2','5'],'pairRatio':1,'seed':5");
            s.Revive();
            Assert.IsFalse(s.CurrentPiece.IsPair, "Lá thêm khi hồi sinh luôn là lá đơn");
            Assert.IsFalse(s.NextPiece.IsPair);
            Assert.AreEqual(3, s.CardsLeftInDeck);
            Assert.IsTrue(s.PlacePiece(new CellPos(0, 1)).Accepted);
            Assert.IsFalse(s.NextPiece.IsPair, "Lá rút tiếp cũng là lá đơn");
        }

        [Test]
        public void OutOfCards_SameSeed_SameCards()
        {
            GameSession a = OutOfCards(), b = OutOfCards();
            a.Revive();
            b.Revive();
            Assert.AreEqual(a.CurrentPiece.ToString(), b.CurrentPiece.ToString());
            Assert.AreEqual(a.NextPiece.ToString(), b.NextPiece.ToString());
        }

        [Test]
        public void OutOfCards_SourceCannotGrow_NoRevive()
        {
            GameSession s = Start(". . .\n. . .", Single("2H"));
            s.PlacePiece(new CellPos(0, 0));
            Assert.AreEqual(LoseReason.OutOfCards, s.LoseReason);
            Assert.IsFalse(s.CanRevive, "Nguồn lá không thêm được → thua luôn");
            Assert.IsNull(s.Revive());
            Assert.AreEqual(GameStatus.Lost, s.Status);
        }

        [Test]
        public void LevelDeck_UndoStateKeepsBonusCards()
        {
            LevelData level = Load("{'id':32,'goals':[{'type':'SCORE','score':10}],'board':[['.']]," +
                                   "'deck':{'size':1,'random':{'rankRange':['2','3'],'seed':1}}}");
            var deck = new LevelDeck(level.Deck);
            object before = deck.CaptureState();
            deck.AddCards(5);
            Assert.AreEqual(6, deck.CardsLeft);
            object after = deck.CaptureState();
            deck.RestoreState(before);
            Assert.AreEqual(1, deck.CardsLeft);
            deck.RestoreState(after);
            Assert.AreEqual(6, deck.CardsLeft);
        }

        // ------------------------------------------------------------------ Khối đôi

        [Test]
        public void PairNoSpace_PairBecomesFirstCard()
        {
            GameSession s = Start("2H . 3C\n4D 5S 6H\n. 7C .", Pair("9H", "10D"));
            Assert.AreEqual(LoseReason.NoSpaceForPair, s.LoseReason);
            RevivePlan plan = s.PlanRevive();
            Assert.IsTrue(plan.SplitPair);
            Assert.AreEqual("9H", plan.KeptCard.ToString());
            Assert.AreEqual("10D", plan.DroppedCard.ToString());

            ReviveEvent e = s.Revive();
            Assert.AreEqual(LoseReason.NoSpaceForPair, e.Reason);
            Assert.AreEqual("9H", s.CurrentPiece.ToString());
            Assert.IsFalse(s.CurrentPiece.IsPair);
            Assert.AreEqual(0, e.RemovedCells.Count, "Bàn còn ô trống → không bỏ lá");
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void PairNoSpace_RotatedPair_KeepsCardOne()
        {
            GameSession s = Start("2H . 3C\n4D 5S 6H\n. 7C .", Pair("9H", "10D"));
            Assert.AreEqual(LoseReason.NoSpaceForPair, s.LoseReason);
            s.SetHand(Piece.Pair(Card.Parse("9H"), Card.Parse("10D"), PieceOrientation.H_BA), null);
            s.Revive();
            Assert.AreEqual("10D", s.CurrentPiece.ToString(), "Lá ① của khối đã xoay");
        }

        // ------------------------------------------------------------------ Lỗi kép (chữa hết)

        [Test]
        public void BoardFull_PairStillStuck_AlsoSplits()
        {
            GameSession s = Start("2H 9C 2D\n9S 8H 9D\n2C 9H 8C", Pair("JH", "QD"));
            Assert.AreEqual(LoseReason.BoardFull, s.LoseReason);
            ReviveEvent e = s.Revive();
            Assert.AreEqual(LoseReason.BoardFull, e.Reason, "Popup hiện lý do chính");
            Assert.AreEqual(3, e.RemovedCells.Count);
            Assert.IsTrue(e.SplitPair, "3 ô trống không kề nhau → khối đôi cũng thành lá ①");
            Assert.AreEqual("JH", s.CurrentPiece.ToString());
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void BoardFull_PairFitsAfterRemoval_KeepsPair()
        {
            GameSession s = Start("2H 2D 9C\n9S 8H 9D\n2C 9H 8C", Pair("JH", "QD"));
            ReviveEvent e = s.Revive();
            Assert.IsFalse(e.SplitPair, "(0,0)+(0,1) trống kề nhau → giữ khối đôi");
            Assert.IsTrue(s.CurrentPiece.IsPair);
        }

        [Test]
        public void BoardFullAndOutOfCards_RemovesAndAdds()
        {
            LevelData level = Load("{'id':33,'goals':[{'type':'SCORE','score':999999}],'board':[['.','9C'],['8D','7S']]," +
                                   "'deck':{'size':1,'script':['KH'],'random':{'rankRange':['2','3'],'seed':9}}}");
            var s = new GameSession();
            s.StartLevel(level);
            s.PlacePiece(new CellPos(0, 0));
            Assert.AreEqual(LoseReason.BoardFull, s.LoseReason, "Bàn đầy được xét trước hết bài");
            Assert.IsNull(s.CurrentPiece);

            ReviveEvent e = s.Revive();
            Assert.AreEqual(3, e.RemovedCells.Count);
            Assert.AreEqual(5, e.AddedCards);
            Assert.IsNotNull(s.CurrentPiece);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        // ------------------------------------------------------------------ 1 lần mỗi ván

        [Test]
        public void OnlyOncePerGame_SecondLoseIsFinal()
        {
            GameSession s = Start("2H . 3C\n4D 5S 6H\n. 7C .", Pair("9H", "10D"));
            s.Revive();
            Assert.IsTrue(s.PlacePiece(new CellPos(0, 1)).Accepted);
            Assert.AreEqual(GameStatus.Lost, s.Status);
            Assert.AreEqual(1, s.RevivesUsed);
            Assert.IsFalse(s.CanRevive);
            Assert.IsNull(s.PlanRevive());
            Assert.IsNull(s.Revive());
        }

        [Test]
        public void RestartLevel_GetsReviveAgain()
        {
            GameSession s = OutOfCards();
            s.Revive();
            Assert.AreEqual(1, s.RevivesUsed);
            s.StartLevel(s.CurrentLevel);
            Assert.AreEqual(0, s.RevivesUsed);
        }

        [Test]
        public void NotLost_NoRevive_PlanDoesNotChangeState()
        {
            GameSession playing = Start(". .\n. .", Single("2H"), Single("3C"));
            Assert.IsFalse(playing.CanRevive);
            Assert.IsNull(playing.Revive());

            GameSession lost = Start("3H 2C 5D\n2S 6H 2D\n4C 2H 7S", Single("9C"));
            string board = lost.Board.ToText();
            Assert.IsNotNull(lost.PlanRevive());
            Assert.AreEqual(board, lost.Board.ToText(), "Xem trước không đổi bàn");
            Assert.AreEqual(GameStatus.Lost, lost.Status);
            Assert.AreEqual(0, lost.RevivesUsed);
        }

        [Test]
        public void Endless_BoardFull_Revives()
        {
            var s = new GameSession();
            s.StartEndless(42);
            foreach (CellPos p in s.Board.AllPositions())
                s.SetCell(p, new Card((Rank)(2 + (p.Row * 5 + p.Col) % 12), (p.Row + p.Col) % 2 == 0 ? Suit.Heart : Suit.Club));
            Assert.AreEqual(LoseReason.BoardFull, s.LoseReason);
            ReviveEvent e = s.Revive();
            Assert.AreEqual(3, e.RemovedCells.Count);
            Assert.AreEqual(GameStatus.Playing, s.Status);
            Assert.AreEqual(GameMode.Endless, s.Mode);
        }
    }
}
