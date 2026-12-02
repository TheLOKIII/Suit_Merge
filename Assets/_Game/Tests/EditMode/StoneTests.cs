using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Goals;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E1 — Đá (spec 8.1): chiếm ô, merge kề cạnh −1 HP (1 lần / viên / merge; bước E8: "kề" = kề Ô RA LÁ MỚI), ♠ −2 HP (không cộng dồn kề cạnh),
    /// vỡ = ô trống + 50 × HP ban đầu, ♣ không sinh lên đá, Búa phá ngay (tính mục tiêu, không điểm), mục tiêu Phá Đá.
    /// </summary>
    public class StoneTests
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

        private static Cell At(GameState s, int r, int c) => s.Board[r, c];

        [Test]
        public void Token_ParsesAndPrints_AndCellIsNotPlaceable()
        {
            Board b = Board.FromText("ST2 . \n . ST3");
            Assert.AreEqual(2, b[0, 0].StoneHp);
            Assert.AreEqual(2, b[0, 0].StoneInitialHp);
            Assert.IsTrue(b[0, 0].HasStone);
            Assert.IsNull(b.GetCard(new CellPos(0, 0)));
            Assert.IsFalse(b.IsPlaceable(new CellPos(0, 0)));
            Assert.IsTrue(b.IsPlaceable(new CellPos(0, 1)));
            StringAssert.StartsWith("ST2", b.ToText());
            Assert.AreEqual(3, b.Clone()[1, 1].StoneHp);
            Assert.IsFalse(Board.TryParseStone("ST4", out _));
            Assert.IsFalse(Board.TryParseStone("ST0", out _));
        }

        [Test]
        public void PlaceOnStone_IsRejected()
        {
            GameState s = State("ST1 .");
            TurnResult r = Place(s, "2H", 0, 0);
            Assert.IsFalse(r.Accepted);
            Assert.AreEqual(PlaceRejectReason.CellOccupied, r.RejectReason);
            Assert.AreEqual(1, At(s, 0, 0).StoneHp);
        }

        [Test]
        public void AdjacentMerge_HitsOnlyStonesNextToNewCard()
        {
            // Bước E8: lá mới ra ở (1,1) → ST3 (0,1) và ST2 (2,1) kề ô đó bị −1; ST2 (0,0) chỉ kề lá 2H bị hút → KHÔNG trúng
            GameState s = State(@"
                ST2 ST3 .
                2H  .   2C
                .   ST2 .");
            TurnResult r = Place(s, "2D", 1, 1);
            Assert.AreEqual(1, r.MergeCount);
            Assert.AreEqual(2, At(s, 0, 0).StoneHp);
            Assert.AreEqual(2, At(s, 0, 1).StoneHp);
            Assert.AreEqual(1, At(s, 2, 1).StoneHp);
            Assert.AreEqual(2, r.Events.OfType<StoneHitEvent>().Count());
            Assert.IsFalse(r.Events.OfType<StoneBrokenEvent>().Any());
        }

        /// <summary>Bước E8 — đúng ca bạn báo ở L20: lá kề đá bị hút sang ô khác, lá mới ra ở ô không kề đá → đá giữ nguyên.</summary>
        [Test]
        public void MergeAwayFromStone_DoesNotHitIt_EvenIfAbsorbedCardTouchedIt()
        {
            GameState s = State(@"
                .  ST1 .
                .  9H  .
                9C .   .");
            TurnResult r = Place(s, "9S", 2, 1); // hút 9H (kề đá) + 9C; lá 10 ra ở (2,1), không kề đá
            Assert.AreEqual(1, r.MergeCount);
            Assert.AreEqual(1, At(s, 0, 1).StoneHp);
            Assert.IsFalse(r.Events.OfType<StoneHitEvent>().Any());
            Assert.IsFalse(r.Events.OfType<StoneBrokenEvent>().Any());
        }

        [Test]
        public void StoneBreaks_CellEmpty_ScoresFiftyTimesInitialHp()
        {
            GameState s = State(@"
                .  ST1 .
                2H .   2C");
            int before = s.Score;
            TurnResult r = Place(s, "2D", 1, 1);
            StoneBrokenEvent broken = r.Events.OfType<StoneBrokenEvent>().Single();
            Assert.AreEqual(new CellPos(0, 1), broken.Cell);
            Assert.AreEqual(50, broken.Score);
            Assert.IsFalse(At(s, 0, 1).HasStone);
            Assert.IsTrue(s.Board.IsPlaceable(new CellPos(0, 1)));
            // điểm merge (10 × 3 × 3 = 90) + đá 50
            Assert.AreEqual(before + 90 + 50, s.Score);
        }

        [Test]
        public void HitStone_KeepsInitialHp_ForBreakScore()
        {
            GameState s = State(". ST2 .\n2H . 2C\n. . .");
            Place(s, "2D", 1, 1);                // ST2 → 1 (lá mới ra ở (1,1) kề đá)
            Assert.AreEqual(1, At(s, 0, 1).StoneHp);
            Assert.AreEqual(2, At(s, 0, 1).StoneInitialHp);
            s.Board[1, 0].Card = Card.Parse("4H");
            s.Board[1, 2].Card = Card.Parse("4C");
            s.Board[1, 1].Card = null;           // bỏ lá 3 vừa tạo để ghép 4 ở cùng ô kề đá lần nữa
            TurnResult r = Place(s, "4D", 1, 1);
            Assert.AreEqual(100, r.Events.OfType<StoneBrokenEvent>().Single().Score); // 50 × HP ban đầu 2
        }

        [Test]
        public void Spade_HitsStoneTwo_AndAdjacencyDoesNotStack()
        {
            // ♠ đồng chất: neo (1,1); đá ST3 ở (0,1) vừa kề nhóm vừa trong vùng 3×3 → chỉ −2 (không −3)
            GameState s = State(@"
                .   ST3 .
                2S  .   2S
                .   .   ST2", All);
            TurnResult r = Place(s, "2S", 1, 1);
            Assert.AreEqual(1, At(s, 0, 1).StoneHp);
            Assert.IsFalse(At(s, 2, 2).HasStone, "ST2 trong vùng ♠ −2 → vỡ");
            Assert.AreEqual(1, r.Events.OfType<StoneHitEvent>().Count(e => e.BySpade));
            Assert.AreEqual(1, r.Events.OfType<StoneBrokenEvent>().Count(e => e.BySpade));
            Assert.IsFalse(r.Events.OfType<StoneHitEvent>().Any(e => !e.BySpade));
        }

        [Test]
        public void Club_DoesNotSpawnOnStone()
        {
            // Neo (0,1); ô kề duy nhất còn trống là (1,1)? → không, (1,1) là đá → lá ♣ sinh ở ô trống gần nhất khác
            GameState s = State(@"
                2C  .   2C
                ST3 ST3 ST3
                .   .   .", All);
            TurnResult r = Place(s, "2C", 0, 1);
            ClubSpawnEvent club = r.Events.OfType<ClubSpawnEvent>().Single();
            Assert.IsTrue(club.SpawnCell.HasValue);
            Assert.IsFalse(s.Board[club.SpawnCell.Value].HasStone);
            Assert.AreNotEqual(1, club.SpawnCell.Value.Row);
        }

        [Test]
        public void Chain_EachMergeHitsStoneOnce()
        {
            // 2+2+2 → 3 ở (1,1), chain 3 + 3D + 3S → 4 ở (1,1): cả 2 merge đều có ô (1,1) kề ST3 (0,1) → −2 tổng
            GameState s = State(@"
                .   ST3 .
                2H  .   2C
                3D  3S  .");
            TurnResult r = Place(s, "2D", 1, 1);
            Assert.AreEqual(2, r.MergeCount);
            Assert.AreEqual(1, At(s, 0, 1).StoneHp);
            Assert.AreEqual(2, r.Events.OfType<StoneHitEvent>().Count());
        }

        [Test]
        public void AceMerge_AlsoHitsAdjacentStone()
        {
            // Bước E8: lá Át biến mất ngay nhưng ô vừa ra Át (1,1) vẫn tính kề đá (0,1)
            GameState s = State(@"
                .  ST1 .
                KH .   KC");
            TurnResult r = Place(s, "KD", 1, 1);
            Assert.AreEqual(1, r.AcesCreated);
            Assert.AreEqual(1, r.Events.OfType<StoneBrokenEvent>().Count());
        }

        [Test]
        public void BoardOnlyStonesAndCards_IsBoardFull()
        {
            var session = new GameSession();
            session.Start(Board.FromText("ST1 2H\n3C ."), new ScriptedCardSource("5D", "6D", "7D"), GameMode.Level, All);
            TurnResult r = session.PlaceCard(new CellPos(1, 1));
            Assert.IsTrue(r.Accepted);
            Assert.AreEqual(GameStatus.Lost, session.Status);
            Assert.AreEqual(LoseReason.BoardFull, session.LoseReason);
        }

        // ------------------------------------------------------------------ mục tiêu + Búa (bạn chốt: tính mục tiêu, không điểm)

        private static GameSession LevelWithStones(string board, int goalCount, params string[] cards)
        {
            var level = new LevelData
            {
                Id = 916,
                Goals = new[] { new GoalData { Type = GoalType.ClearBlocker, Blocker = BlockerType.Stone, Count = goalCount } },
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
        public void Goal_ClearStone_CountsBrokenStones()
        {
            GameSession s = LevelWithStones(". ST1 .\n2H . 2C\n. . .", 2, "2D", "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.AreEqual(1, s.Goals[0].Current);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void Hammer_BreaksStone_NoScore_CountsGoal_AndCanWin()
        {
            GameSession s = LevelWithStones("ST3 . .\n. . .\n. . .", 1, "2D", "5S", "6S");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer, new CellPos(0, 0)));
            int score = s.Score;
            HammerEvent e = s.UseHammer(new CellPos(0, 0));
            Assert.IsNotNull(e);
            Assert.AreEqual(3, e.StoneHp);
            Assert.IsNull(e.Card);
            Assert.AreEqual(score, s.Score, "Búa không cộng điểm");
            Assert.IsFalse(s.Board[0, 0].HasStone);
            Assert.AreEqual(1, e.GoalChanges.Count);
            Assert.IsTrue(e.Won);
            Assert.AreEqual(GameStatus.Won, s.Status);
        }

        [Test]
        public void Hammer_OnlyStonesOnBoard_StillHasTarget()
        {
            GameSession s = LevelWithStones("ST1 . .\n. . .\n. . .", 2, "2D", "5S");
            Assert.AreEqual(BoosterDenyReason.None, s.CanUse(BoosterType.Hammer));
        }

        [Test]
        public void Undo_RestoresStone()
        {
            GameSession s = LevelWithStones(". ST1 .\n2H . 2C\n. . .", 3, "2D", "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.IsFalse(s.Board[0, 1].HasStone);
            Assert.IsNotNull(s.UseUndo());
            Assert.AreEqual(1, s.Board[0, 1].StoneHp);
            Assert.AreEqual(0, s.Goals[0].Current);
        }

        [Test]
        public void Loader_AcceptsStoneTokens_RejectsBadHp()
        {
            const string ok = @"{""id"":916,""goals"":[{""type"":""CLEAR_BLOCKER"",""blocker"":""STONE"",""count"":1}],
                ""board"":[[""ST1"",""."",""ST3""],[""."",""."",""."" ]],""deck"":{""size"":4,""random"":{""rankRange"":[""2"",""4""],""seed"":1}}}";
            LevelLoadResult r = LevelLoader.Load(ok, "t");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.IsFalse(r.Warnings.Any(w => w.Contains("chưa chơi được")), string.Join("\n", r.Warnings));
            Assert.AreEqual(3, r.Level.CreateBoard()[0, 2].StoneHp);

            LevelLoadResult bad = LevelLoader.Load(ok.Replace("ST3", "ST4"), "t");
            Assert.IsFalse(bad.Ok);
        }
    }
}
