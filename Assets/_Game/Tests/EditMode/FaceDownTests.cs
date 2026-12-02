using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E2 — Lá úp (spec 8.2): token "FD:7S", không vào nhóm khi úp, merge kề cạnh → lật → vào cuối hàng đợi → lật xong
    /// có nhóm ≥ 3 thì merge (1 bước chain); ♠ xoá + điểm theo rank ẩn; Búa lật ngay (tính mục tiêu, merge sau đó tính điểm
    /// bình thường); mục tiêu "Lật Lá úp" (lật hoặc bị ♠ xoá).
    /// </summary>
    public class FaceDownTests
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

        private static Card At(GameState s, int r, int c) => s.Board.GetCard(new CellPos(r, c));

        [Test]
        public void Token_ParsesAndPrints()
        {
            Board b = Board.FromText("FD:7S .\n. FD:10H");
            Card c = b.GetCard(new CellPos(0, 0));
            Assert.IsTrue(c.FaceDown);
            Assert.AreEqual(Rank.Seven, c.Rank);
            Assert.AreEqual(Suit.Spade, c.Suit);
            Assert.IsFalse(b.IsPlaceable(new CellPos(0, 0)));
            StringAssert.StartsWith("FD:7S", b.ToText());
            Assert.IsTrue(b.Clone().GetCard(new CellPos(1, 1)).FaceDown);
            Assert.IsFalse(Board.TryParseFaceDown("FD:1X", out _));
            Assert.IsFalse(Board.TryParseFaceDown("7S", out _));
        }

        [Test]
        public void FaceDown_DoesNotJoinGroup_NorFlipWithoutMerge()
        {
            GameState s = State("FD:2H 2C .");
            TurnResult r = Place(s, "2D", 0, 2);
            Assert.AreEqual(0, r.MergeCount);
            Assert.IsTrue(At(s, 0, 0).FaceDown);
            Assert.IsFalse(r.Events.OfType<CardFlippedEvent>().Any());
        }

        [Test]
        public void AdjacentMerge_FlipsFaceDown()
        {
            // Bước E8: lá mới ra ở (1,1) kề lá úp (0,1)
            GameState s = State(@"
                .   FD:7S  .
                2H  .      2C");
            TurnResult r = Place(s, "2D", 1, 1);
            Assert.AreEqual(1, r.MergeCount);
            Assert.IsFalse(At(s, 0, 1).FaceDown);
            Assert.AreEqual("7S", At(s, 0, 1).ToString());
            CardFlippedEvent e = r.Events.OfType<CardFlippedEvent>().Single();
            Assert.AreEqual(new CellPos(0, 1), e.Cell);
            Assert.IsFalse(e.ByHammer);
        }

        [Test]
        public void Flipped_FormsGroup_MergesAsNextChainStep()
        {
            GameState s = State(@"
                5H  5C  FD:5S
                2H  2C  .");
            TurnResult r = Place(s, "2D", 1, 2);
            Assert.AreEqual(2, r.MergeCount);
            Assert.AreEqual("6S", At(s, 0, 2).ToString(), "neo = ô vừa lật");
            Assert.AreEqual(2, r.Events.OfType<ChainStepEvent>().Single().Step);
            // lật xảy ra trước merge thứ hai
            int flip = r.Events.ToList().FindIndex(e => e is CardFlippedEvent);
            int second = r.Events.ToList().FindLastIndex(e => e is MergeStartedEvent);
            Assert.Less(flip, second);
        }

        [Test]
        public void Flip_GoesToQueueEnd_AfterChainAtAnchor()
        {
            // Merge 2 → 3D ở (1,1); chain tại neo trước (3D + 3H + 3C → 4D), rồi mới tới lá lật (0,1)
            GameState s = State(@"
                .   FD:9S  .
                2H  .      2C
                3H  3C     .");
            TurnResult r = Place(s, "2D", 1, 1);
            Assert.AreEqual(2, r.MergeCount);
            var list = r.Events.ToList();
            int flip = list.FindIndex(e => e is CardFlippedEvent);
            int secondMerge = list.FindLastIndex(e => e is MergeStartedEvent);
            Assert.Less(flip, secondMerge, "lật ngay sau merge 1");
            Assert.AreEqual(new CellPos(1, 1), ((MergeStartedEvent)list[secondMerge]).Anchor, "chain tại neo đi trước");
        }

        [Test]
        public void Spade_ClearsFaceDown_ScoresHiddenRank()
        {
            GameState s = State(@"
                FD:9H .   .
                2S    .   2S
                .     .   .", All);
            TurnResult r = Place(s, "2S", 1, 1);
            SpadeClearEvent spade = r.Events.OfType<SpadeClearEvent>().Single();
            Assert.IsTrue(spade.ClearedCards.Any(c => c.FaceDown && c.Rank == Rank.Nine));
            Assert.AreEqual(90, spade.Bonus);
            Assert.IsNull(At(s, 0, 0));
            Assert.IsFalse(r.Events.OfType<CardFlippedEvent>().Any(), "♠ xoá trước, không lật nữa");
        }

        // ------------------------------------------------------------------ mục tiêu + Búa

        private static GameSession LevelWithFaceDown(string board, int goalCount, params string[] cards)
        {
            var level = new LevelData
            {
                Id = 921,
                Goals = new[] { new GoalData { Type = GoalType.ClearBlocker, Blocker = BlockerType.FaceDown, Count = goalCount } },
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

        [Test]
        public void Goal_CountsFlipsAndSpadeClears()
        {
            GameSession s = LevelWithFaceDown(". FD:7S .\n2H . 2C\n. FD:9C .", 3, "2D", "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.AreEqual(2, s.Goals[0].Current, "2 lá úp kề ô ra lá mới được lật");
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void Hammer_FlipsFaceDown_CountsGoal_NoScore_AndCanWin()
        {
            GameSession s = LevelWithFaceDown("FD:5S . .\n. . .\n. . .", 1, "2D", "8S", "9S");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, new CellPos(0, 0)));
            int score = s.Score, turn = s.Turn;
            HammerEvent e = s.UseHammer(new CellPos(0, 0));
            Assert.IsNotNull(e);
            Assert.IsTrue(e.Flipped);
            Assert.IsNull(e.Card);
            Assert.AreEqual("5S", s.Board.GetCard(new CellPos(0, 0)).ToString());
            Assert.IsFalse(s.Board.GetCard(new CellPos(0, 0)).FaceDown);
            Assert.AreEqual(score, s.Score, "lật không cộng điểm");
            Assert.AreEqual(turn, s.Turn, "Búa không tốn lượt");
            Assert.IsTrue(e.FollowUp.OfType<CardFlippedEvent>().Single().ByHammer);
            Assert.IsTrue(e.FollowUp.OfType<LevelWonEvent>().Any());
            Assert.IsTrue(e.Won);
            Assert.AreEqual(GameStatus.Won, s.Status);
        }

        [Test]
        public void Hammer_FlipThatFormsGroup_MergesWithScore()
        {
            GameSession s = LevelWithFaceDown("FD:5S 5H 5C\n. . .\n. . .", 2, "2D", "8S", "9S");
            int score = s.Score;
            HammerEvent e = s.UseHammer(new CellPos(0, 0));
            Assert.AreEqual(1, e.FollowUp.OfType<MergeStartedEvent>().Count());
            Assert.AreEqual("6S", s.Board.GetCard(new CellPos(0, 0)).ToString());
            Assert.Greater(s.Score, score, "merge sau khi lật tính điểm bình thường");
            Assert.AreEqual(1, s.Goals[0].Current);
            Assert.IsFalse(e.Won);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void Undo_RestoresFaceDown()
        {
            GameSession s = LevelWithFaceDown(". FD:7S .\n2H . 2C\n. . .", 3, "2D", "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.IsFalse(s.Board.GetCard(new CellPos(0, 1)).FaceDown);
            Assert.IsNotNull(s.UseUndo());
            Assert.IsTrue(s.Board.GetCard(new CellPos(0, 1)).FaceDown);
            Assert.AreEqual(0, s.Goals[0].Current);
        }

        [Test]
        public void Loader_AcceptsFaceDownTokens_RejectsBadOnes()
        {
            const string ok = @"{""id"":921,""goals"":[{""type"":""CLEAR_BLOCKER"",""blocker"":""FACE_DOWN"",""count"":1}],
                ""board"":[[""FD:7S"",""."",""FD:QH""],[""."",""."",""."" ]],""deck"":{""size"":4,""random"":{""rankRange"":[""2"",""4""],""seed"":1}}}";
            LevelLoadResult r = LevelLoader.Load(ok, "t");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.IsFalse(r.Warnings.Any(w => w.Contains("chưa chơi được")), string.Join("\n", r.Warnings));
            Assert.IsTrue(r.Level.CreateBoard().GetCard(new CellPos(0, 2)).FaceDown);

            LevelLoadResult bad = LevelLoader.Load(ok.Replace("FD:QH", "FD:1X"), "t");
            Assert.IsFalse(bad.Ok);
            StringAssert.Contains("FD:", string.Join("\n", bad.Errors));
        }
    }
}
