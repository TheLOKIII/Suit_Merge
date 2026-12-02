using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E4 — Ô ấn (spec 4.8, 3.3 bước 2, T9, T10): sàn mang 1 chất; merge lẫn chất có neo trên ấn → hiệu ứng của ấn,
    /// ấn tiêu hao; nhóm đồng chất → hiệu ứng nhóm, ấn giữ; lá nằm trên ấn mà không làm neo → ấn không kích hoạt;
    /// merge ra Át → ấn giữ (bạn chốt 02/12); mục tiêu SIGIL_TRIGGER.
    /// </summary>
    public class SigilTests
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

        private static TurnResult Place(GameState s, Card card, int r, int c) =>
            new TurnResolver(GameConfig.Default).PlaceCard(s, new CellPos(r, c), card);

        private static Suit SigilAt(GameState s, int r, int c) => s.Board[r, c].Sigil;

        [Test]
        public void Token_ParsesAndPrints()
        {
            Board b = Board.FromText("@S 8C@H\nFD:7S@D ICE1:7D@C");
            Assert.AreEqual(Suit.Spade, b[0, 0].Sigil);
            Assert.IsNull(b.GetCard(new CellPos(0, 0)));
            Assert.IsTrue(b.IsPlaceable(new CellPos(0, 0)), "ô ấn trống vẫn thả lá được");
            Assert.AreEqual("8C", b.GetCard(new CellPos(0, 1)).ToString());
            Assert.AreEqual(Suit.Heart, b[0, 1].Sigil);
            Assert.IsTrue(b.GetCard(new CellPos(1, 0)).FaceDown);
            Assert.AreEqual(Suit.Diamond, b[1, 0].Sigil);
            Assert.AreEqual(1, b.GetCard(new CellPos(1, 1)).IceLayers);
            string text = b.ToText();
            StringAssert.Contains("@S", text);
            StringAssert.Contains("8C@H", text);
            StringAssert.Contains("FD:7S@D", text);
            StringAssert.Contains("ICE1:7D@C", text);
            Assert.AreEqual(Suit.Club, Board.FromText(text)[1, 1].Sigil);
            Assert.AreEqual(Suit.Spade, b.Clone()[0, 0].Sigil);
        }

        [Test]
        public void T9_MixedGroupOnSpadeSigil_AppliesSpade_ConsumesSigil()
        {
            GameState s = State(@"
                7H  7C  @S
                .   4D  .", All);
            TurnResult r = Place(s, "7D", 0, 2);
            Assert.AreEqual(1, r.MergeCount);
            Assert.AreEqual(Suit.Spade, r.Events.OfType<SigilConsumedEvent>().Single().Suit);
            Assert.IsTrue(r.Events.OfType<SpadeClearEvent>().Any());
            Assert.IsNull(s.Board.GetCard(new CellPos(1, 1)), "♠ của ấn dọn 4♦");
            Assert.AreEqual(Suit.None, SigilAt(s, 0, 2));
            Assert.AreEqual(1, r.SuitActivations(Suit.Spade), "kích hoạt ♠ qua ấn vẫn tính");
            Assert.AreEqual("8D", s.Board.GetCard(new CellPos(0, 2)).ToString(), "chất kết quả = chất lá neo");
        }

        [Test]
        public void T10_SameSuitGroupOnSigil_UsesGroupEffect_KeepsSigil()
        {
            GameState s = State("7D  7D  @S", All);
            TurnResult r = Place(s, "7D", 0, 2);
            Assert.IsTrue(r.Events.OfType<DiamondBonusEvent>().Any());
            Assert.IsFalse(r.Events.OfType<SpadeClearEvent>().Any());
            Assert.IsFalse(r.Events.OfType<SigilConsumedEvent>().Any());
            Assert.AreEqual(Suit.Spade, SigilAt(s, 0, 2));
        }

        [Test]
        public void SameSuitButSuitNotEnabled_SigilActivates()
        {
            GameState s = State("7D  7D  @H"); // chưa mở chất nào
            TurnResult r = Place(s, "7D", 0, 2);
            Assert.AreEqual(Suit.Heart, r.Events.OfType<SigilConsumedEvent>().Single().Suit);
            Assert.IsTrue(r.Events.OfType<HeartLeapEvent>().Any());
        }

        [Test]
        public void CardOnSigil_NotAnchor_DoesNotActivate_SigilStays()
        {
            // 8♣ nằm trên ấn ♠ ở (0,0); thả 8♦ ở (0,2) → neo (0,2) không có ấn → không hiệu ứng, ấn còn
            GameState s = State("8C@S 8H .", All);
            TurnResult r = Place(s, "8D", 0, 2);
            Assert.AreEqual(1, r.MergeCount);
            Assert.IsFalse(r.Events.OfType<SigilConsumedEvent>().Any());
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 0)));
            Assert.AreEqual(Suit.Spade, SigilAt(s, 0, 0), "lá rời đi → ấn trống lại");
        }

        [Test]
        public void PlaceOnSigilWithoutMerge_SigilStays()
        {
            GameState s = State("@D  .  5C", All);
            TurnResult r = Place(s, "9H", 0, 0);
            Assert.AreEqual(0, r.MergeCount);
            Assert.AreEqual(Suit.Diamond, SigilAt(s, 0, 0));
        }

        [Test]
        public void Chain_SameSuitKeeps_ThenMixedChainConsumes()
        {
            GameState s = State(@"
                2D  2D  @S
                .   3C  3H", All);
            TurnResult r = Place(s, "2D", 0, 2);
            Assert.AreEqual(2, r.MergeCount);
            var list = r.Events.ToList();
            int consumed = list.FindIndex(e => e is SigilConsumedEvent);
            int secondMerge = list.FindLastIndex(e => e is MergeStartedEvent);
            Assert.Greater(consumed, secondMerge, "ấn kích hoạt ở bước chain");
            Assert.IsTrue(r.Events.OfType<DiamondBonusEvent>().Any());
            Assert.IsTrue(r.Events.OfType<SpadeClearEvent>().Any());
            Assert.AreEqual(Suit.None, SigilAt(s, 0, 2));
        }

        [Test]
        public void AceMerge_OnSigil_KeepsSigil()
        {
            GameState s = State("KH  KC  @S", All);
            TurnResult r = Place(s, "KD", 0, 2);
            Assert.AreEqual(1, r.AcesCreated);
            Assert.IsFalse(r.Events.OfType<SigilConsumedEvent>().Any());
            Assert.AreEqual(Suit.Spade, SigilAt(s, 0, 2));
        }

        [Test]
        public void SpadeClearsCardOnSigil_SigilStays()
        {
            GameState s = State(@"
                5H@C  .   .
                2S    .   2S", All);
            TurnResult r = Place(s, "2S", 1, 1);
            Assert.IsTrue(r.Events.OfType<SpadeClearEvent>().Any());
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 0)));
            Assert.AreEqual(Suit.Club, SigilAt(s, 0, 0));
        }

        [Test]
        public void Joker_SameSuitOthers_UsesGroupEffect_KeepsSigil()
        {
            GameState s = State("7D  7D  @S", All);
            TurnResult r = Place(s, Card.CreateJoker(), 0, 2);
            Assert.AreEqual(1, r.MergeCount);
            Assert.IsTrue(r.Events.OfType<DiamondBonusEvent>().Any());
            Assert.AreEqual(Suit.Spade, SigilAt(s, 0, 2));
        }

        [Test]
        public void Joker_MixedOthers_UsesSigil()
        {
            GameState s = State("7D  7C  @H", All);
            TurnResult r = Place(s, Card.CreateJoker(), 0, 2);
            Assert.AreEqual(Suit.Heart, r.Events.OfType<SigilConsumedEvent>().Single().Suit);
        }

        // ------------------------------------------------------------------ mục tiêu, Hoàn tác, xem trước, file level

        private static GameSession LevelWithSigils(string board, int goalCount, Suit goalSuit, params string[] cards)
        {
            var level = new LevelData
            {
                Id = 931,
                Goals = new[] { new GoalData { Type = GoalType.SigilTrigger, Suit = goalSuit, Count = goalCount } },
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
        public void Goal_CountsConsumedSigils_WithOptionalSuitFilter()
        {
            GameSession any = LevelWithSigils("7H 7C @D\n. . .\n. . .", 2, Suit.None, "7S", "9S", "10S");
            any.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(1, any.Goals[0].Current);

            GameSession onlySpade = LevelWithSigils("7H 7C @D\n. . .\n. . .", 2, Suit.Spade, "7S", "9S", "10S");
            onlySpade.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(0, onlySpade.Goals[0].Current, "ấn ♦ không tính cho mục tiêu ấn ♠");
        }

        [Test]
        public void Undo_RestoresSigil()
        {
            GameSession s = LevelWithSigils("7H 7C @D\n. . .\n. . .", 3, Suit.None, "7S", "9S", "10S", "JS");
            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(Suit.None, s.Board[0, 2].Sigil);
            Assert.IsNotNull(s.UseUndo());
            Assert.AreEqual(Suit.Diamond, s.Board[0, 2].Sigil);
            Assert.AreEqual(0, s.Goals[0].Current);
        }

        [Test]
        public void Preview_ReportsSigilCell()
        {
            GameSession s = LevelWithSigils("7H 7C @D\n. . .\n. . .", 3, Suit.None, "7S", "9S", "10S");
            PlacementPreview p = s.PreviewPlacement(new CellPos(0, 2));
            Assert.AreEqual(new CellPos(0, 2), p.SigilCell);
            Assert.AreEqual(Suit.Diamond, p.FirstEffectSuit);
            Assert.IsNull(s.PreviewPlacement(new CellPos(1, 0)).SigilCell);
            Assert.AreEqual(Suit.Diamond, s.Board[0, 2].Sigil, "xem trước không đổi ván");
        }

        [Test]
        public void Loader_AcceptsSigilTokens_AndOptionalGoalSuit()
        {
            const string ok = @"{""id"":931,""goals"":[{""type"":""SIGIL_TRIGGER"",""count"":2}],
                ""board"":[[""@S"",""8C@H"",""FD:7S@D""],[""ICE1:7D@C"",""."","".""]],""deck"":{""size"":4,""random"":{""rankRange"":[""2"",""4""],""seed"":1}}}";
            LevelLoadResult r = LevelLoader.Load(ok, "t");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.IsFalse(r.Warnings.Any(w => w.Contains("chưa chơi được")), string.Join("\n", r.Warnings));
            Board b = r.Level.CreateBoard();
            Assert.AreEqual(Suit.Spade, b[0, 0].Sigil);
            Assert.AreEqual(Suit.Club, b[1, 0].Sigil);

            LevelLoadResult suit = LevelLoader.Load(ok.Replace(@"""count"":2}", @"""suit"":""S"",""count"":2}"), "t");
            Assert.IsTrue(suit.Ok, string.Join("\n", suit.Errors));
            Assert.AreEqual(Suit.Spade, suit.Level.Goals[0].Suit);

            LevelLoadResult bad = LevelLoader.Load(ok.Replace("8C@H", "8C@X"), "t");
            Assert.IsFalse(bad.Ok);
            StringAssert.Contains("ô ấn", string.Join("\n", bad.Errors));
        }
    }
}
