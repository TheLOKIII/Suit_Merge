using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E3 — Băng (spec 8.3): token "ICE1:7D" / "ICE2:9S", thấy rank nhưng không vào nhóm; merge kề cạnh (bước E8: kề Ô RA LÁ MỚI) −1 lớp
    /// (1 lần / lá / merge); hết băng → cuối hàng đợi → merge nối tiếp; ♠ xoá cả lá; Búa phá hết băng giữ lá;
    /// mục tiêu "Phá Băng" chỉ tính khi tan hẳn hoặc bị ♠ xoá.
    /// </summary>
    public class IceTests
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
            Board b = Board.FromText("ICE1:7D .\n. ICE2:10S");
            Assert.AreEqual(1, b.GetCard(new CellPos(0, 0)).IceLayers);
            Assert.AreEqual("7D", b.GetCard(new CellPos(0, 0)).ToString());
            Assert.AreEqual(2, b.GetCard(new CellPos(1, 1)).IceLayers);
            Assert.IsFalse(b.IsPlaceable(new CellPos(0, 0)));
            StringAssert.StartsWith("ICE1:7D", b.ToText());
            StringAssert.Contains("ICE2:10S", b.ToText());
            Assert.AreEqual(2, b.Clone().GetCard(new CellPos(1, 1)).IceLayers);
            Assert.IsFalse(Board.TryParseIce("ICE3:7D", out _));
            Assert.IsFalse(Board.TryParseIce("ICE0:7D", out _));
            Assert.IsFalse(Board.TryParseIce("ICE1:1X", out _));
        }

        [Test]
        public void Ice_DoesNotJoinGroup()
        {
            GameState s = State("ICE1:2H 2C .");
            TurnResult r = Place(s, "2D", 0, 2);
            Assert.AreEqual(0, r.MergeCount);
            Assert.AreEqual(1, At(s, 0, 0).IceLayers);
        }

        [Test]
        public void AdjacentMerge_ThawsOneLayer_AndCracksTwoLayer()
        {
            // Bước E8: lá mới ra ở (1,1) → ICE1 (0,1) và ICE2 (2,1) kề ô đó
            GameState s = State(@"
                .   ICE1:7S  .
                2H  .        2C
                .   ICE2:9C  .");
            TurnResult r = Place(s, "2D", 1, 1);
            Assert.AreEqual(1, r.MergeCount);
            Assert.AreEqual(0, At(s, 0, 1).IceLayers);
            Assert.AreEqual(1, At(s, 2, 1).IceLayers);
            Assert.AreEqual(new CellPos(0, 1), r.Events.OfType<IceThawedEvent>().Single().Cell);
            IceCrackedEvent crack = r.Events.OfType<IceCrackedEvent>().Single();
            Assert.AreEqual(2, crack.LayersBefore);
            Assert.AreEqual(1, crack.LayersAfter);
        }

        [Test]
        public void OneLayerPerMerge_EvenIfManyGroupCellsTouch()
        {
            // ICE2 kề cả 2 lá của nhóm → vẫn chỉ −1
            GameState s = State(@"
                2H  ICE2:9C
                2C  .");
            Place(s, "2D", 1, 1);
            Assert.AreEqual(1, At(s, 0, 1).IceLayers);
        }

        [Test]
        public void Thawed_FormsGroup_MergesAsNextChainStep()
        {
            GameState s = State(@"
                5H  5C  ICE1:5S
                2H  2C  .");
            TurnResult r = Place(s, "2D", 1, 2);
            Assert.AreEqual(2, r.MergeCount);
            Assert.AreEqual("6S", At(s, 0, 2).ToString());
            Assert.AreEqual(0, At(s, 0, 2).IceLayers);
            Assert.AreEqual(2, r.Events.OfType<ChainStepEvent>().Single().Step);
        }

        [Test]
        public void Chain_CracksTwoLayerTwice()
        {
            // merge 1 (2 → 3 ở (1,1)) và chain (3 → 4 ở (1,1)) đều kề ICE2 (0,1) → tan hẳn
            GameState s = State(@"
                .   ICE2:9S .
                2H  .       2C
                3D  3S      .");
            TurnResult r = Place(s, "2D", 1, 1);
            Assert.AreEqual(2, r.MergeCount);
            Assert.AreEqual(0, At(s, 0, 1).IceLayers);
            Assert.AreEqual(1, r.Events.OfType<IceCrackedEvent>().Count());
            Assert.AreEqual(1, r.Events.OfType<IceThawedEvent>().Count());
        }

        [Test]
        public void Spade_ClearsWholeIcedCard()
        {
            GameState s = State(@"
                ICE2:9H .   .
                2S      .   2S
                .       .   .", All);
            TurnResult r = Place(s, "2S", 1, 1);
            SpadeClearEvent spade = r.Events.OfType<SpadeClearEvent>().Single();
            Assert.IsTrue(spade.ClearedCards.Any(c => c.IceLayers == 2 && c.Rank == Rank.Nine));
            Assert.AreEqual(90, spade.Bonus);
            Assert.IsNull(At(s, 0, 0));
            Assert.IsFalse(r.Events.OfType<IceCrackedEvent>().Any());
        }

        // ------------------------------------------------------------------ mục tiêu + Búa

        private static GameSession LevelWithIce(string board, int goalCount, params string[] cards)
        {
            var level = new LevelData
            {
                Id = 926,
                Goals = new[] { new GoalData { Type = GoalType.ClearBlocker, Blocker = BlockerType.Ice, Count = goalCount } },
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
        public void Goal_CountsOnlyFullyThawed()
        {
            GameSession s = LevelWithIce(". ICE1:7S .\n2H . 2C\n. ICE2:9C .", 3, "2D", "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.AreEqual(1, s.Goals[0].Current, "ICE2 mới nứt 1 lớp → chưa tính");
        }

        [Test]
        public void Hammer_ThawsAllLayers_KeepsCard_CountsGoal_AndCanWin()
        {
            GameSession s = LevelWithIce("ICE2:5S . .\n. . .\n. . .", 1, "2D", "8S", "9S");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, new CellPos(0, 0)));
            int score = s.Score, turn = s.Turn;
            HammerEvent e = s.UseHammer(new CellPos(0, 0));
            Assert.IsTrue(e.Thawed);
            Assert.IsNull(e.Card);
            Card c = s.Board.GetCard(new CellPos(0, 0));
            Assert.AreEqual("5S", c.ToString());
            Assert.AreEqual(0, c.IceLayers);
            Assert.AreEqual(score, s.Score);
            Assert.AreEqual(turn, s.Turn);
            IceThawedEvent thaw = e.FollowUp.OfType<IceThawedEvent>().Single();
            Assert.IsTrue(thaw.ByHammer);
            Assert.AreEqual(2, thaw.LayersBefore);
            Assert.IsTrue(e.Won);
            Assert.AreEqual(GameStatus.Won, s.Status);
        }

        [Test]
        public void Hammer_ThawThatFormsGroup_MergesWithScore()
        {
            GameSession s = LevelWithIce("ICE1:5S 5H 5C\n. . .\n. . .", 2, "2D", "8S", "9S");
            int score = s.Score;
            HammerEvent e = s.UseHammer(new CellPos(0, 0));
            Assert.AreEqual(1, e.FollowUp.OfType<MergeStartedEvent>().Count());
            Assert.AreEqual("6S", s.Board.GetCard(new CellPos(0, 0)).ToString());
            Assert.Greater(s.Score, score);
            Assert.AreEqual(1, s.Goals[0].Current);
            Assert.IsFalse(e.Won);
        }

        [Test]
        public void Undo_RestoresIce()
        {
            GameSession s = LevelWithIce(". ICE1:7S .\n2H . 2C\n. . .", 3, "2D", "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.AreEqual(0, s.Board.GetCard(new CellPos(0, 1)).IceLayers);
            Assert.IsNotNull(s.UseUndo());
            Assert.AreEqual(1, s.Board.GetCard(new CellPos(0, 1)).IceLayers);
            Assert.AreEqual(0, s.Goals[0].Current);
        }

        [Test]
        public void Loader_AcceptsIceTokens_RejectsBadOnes()
        {
            const string ok = @"{""id"":926,""goals"":[{""type"":""CLEAR_BLOCKER"",""blocker"":""ICE"",""count"":1}],
                ""board"":[[""ICE1:7S"",""."",""ICE2:QH""],[""."",""."",""."" ]],""deck"":{""size"":4,""random"":{""rankRange"":[""2"",""4""],""seed"":1}}}";
            LevelLoadResult r = LevelLoader.Load(ok, "t");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.IsFalse(r.Warnings.Any(w => w.Contains("chưa chơi được")), string.Join("\n", r.Warnings));
            Assert.AreEqual(2, r.Level.CreateBoard().GetCard(new CellPos(0, 2)).IceLayers);

            LevelLoadResult bad = LevelLoader.Load(ok.Replace("ICE2:QH", "ICE3:QH"), "t");
            Assert.IsFalse(bad.Ok);
            StringAssert.Contains("ICE1:", string.Join("\n", bad.Errors));
        }
    }
}
