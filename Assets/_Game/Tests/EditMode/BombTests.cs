using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước E5 — Bom (spec 8.4 + luật 29/11 + bạn chốt 02/12): token "BOMB8:7C"; bom ghép nhóm bình thường (= gỡ), ♠ dọn = gỡ;
    /// cuối mỗi lượt đặt lá CD −1 (khối đôi cũng −1, booster không đếm); về 0 → THUA (BombExploded), nhưng cùng lượt xong
    /// mục tiêu → THẮNG; hồi sinh gỡ MỌI bom, vẫn tính mục tiêu Gỡ Bom (đủ thì thắng ngay).
    /// </summary>
    public class BombTests
    {
        private static readonly Suit[] All = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };

        private static GameSession Level(string board, int goalCount, params string[] cards) =>
            Level(board, goalCount, cards.Select(c => new DeckScriptEntry { Cards = new[] { Card.Parse(c) } }).ToArray());

        private static GameSession Level(string board, int goalCount, DeckScriptEntry[] script)
        {
            var level = new LevelData
            {
                Id = 941,
                Goals = new[] { new GoalData { Type = GoalType.ClearBlocker, Blocker = BlockerType.Bomb, Count = goalCount } },
                EnabledSuitEffects = All,
                BoardTokens = board.Trim().Split('\n')
                    .Select(l => (System.Collections.Generic.IReadOnlyList<string>)l.Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                    .ToArray(),
                Deck = new DeckData { Size = script.Sum(e => e.Cards.Count), Script = script }
            };
            var session = new GameSession();
            session.StartLevel(level);
            return session;
        }

        private static int? Cd(GameSession s, int r, int c) => s.Board.GetCard(new CellPos(r, c))?.BombCountdown;

        [Test]
        public void Token_ParsesAndPrints()
        {
            Board b = Board.FromText("BOMB8:7C .\n. BOMB10:QH@S");
            Assert.AreEqual(8, b.GetCard(new CellPos(0, 0)).BombCountdown);
            Assert.AreEqual("7C", b.GetCard(new CellPos(0, 0)).ToString());
            Assert.AreEqual(10, b.GetCard(new CellPos(1, 1)).BombCountdown);
            Assert.AreEqual(Suit.Spade, b[1, 1].Sigil);
            StringAssert.StartsWith("BOMB8:7C", b.ToText());
            StringAssert.Contains("BOMB10:QH@S", b.ToText());
            Assert.AreEqual(8, b.Clone().GetCard(new CellPos(0, 0)).BombCountdown);
            Assert.IsFalse(Board.TryParseBomb("BOMB0:7C", out _));
            Assert.IsFalse(Board.TryParseBomb("BOMB16:7C", out _));
            Assert.IsFalse(Board.TryParseBomb("BOMB:7C", out _));
        }

        [Test]
        public void BombJoinsGroup_IsDefused_CountsGoal()
        {
            GameSession s = Level("BOMB8:7C 7H .\n. . .\n. . .", 2, "7D", "2S", "3S");
            TurnResult r = s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(1, r.MergeCount);
            BombDefusedEvent e = r.Events.OfType<BombDefusedEvent>().Single();
            Assert.AreEqual(BombDefuseCause.Merge, e.Cause);
            Assert.AreEqual(8, e.Countdown);
            Assert.IsNull(Cd(s, 0, 2), "lá kết quả không mang bom");
            Assert.AreEqual(1, s.Goals[0].Current);
            Assert.IsFalse(r.Events.OfType<BombTickEvent>().Any(), "hết bom trên bàn → không đếm");
        }

        [Test]
        public void SpadeClearsBomb_IsDefused()
        {
            var state = new GameState(Board.FromText("BOMB5:9H .  .\n2S . 2S"));
            foreach (Suit suit in All) state.EnabledSuitEffects.Add(suit);
            TurnResult r = new TurnResolver(GameConfig.Default).PlaceCard(state, new CellPos(1, 1), Card.Parse("2S"));
            Assert.AreEqual(BombDefuseCause.Spade, r.Events.OfType<BombDefusedEvent>().Single().Cause);
            Assert.IsNull(state.Board.GetCard(new CellPos(0, 0)));
        }

        [Test]
        public void EachPlacement_TicksOnce()
        {
            GameSession s = Level("BOMB3:9H . .\n. . .\n. . .", 1, "5S", "6S", "7S");
            TurnResult r = s.PlaceCard(new CellPos(2, 2));
            Assert.AreEqual(2, Cd(s, 0, 0));
            Assert.AreEqual(2, r.Events.OfType<BombTickEvent>().Single().Bombs.Single().Countdown);
        }

        [Test]
        public void PairPlacement_TicksOnlyOnce()
        {
            var script = new[]
            {
                new DeckScriptEntry { Cards = new[] { Card.Parse("5S"), Card.Parse("6S") } },
                new DeckScriptEntry { Cards = new[] { Card.Parse("8S") } },
                new DeckScriptEntry { Cards = new[] { Card.Parse("9S") } }
            };
            GameSession s = Level("BOMB3:9H . .\n. . .\n. . .", 1, script);
            Assert.IsTrue(s.CurrentPiece.IsPair);
            Assert.IsTrue(s.PlacePiece(new CellPos(2, 0)).Accepted);
            Assert.AreEqual(2, Cd(s, 0, 0));
        }

        [Test]
        public void Boosters_DoNotTick()
        {
            GameSession s = Level("BOMB3:9H 4C .\n. . .\n. . .", 1, "5S", "6S", "7S");
            Assert.IsNotNull(s.UseSwap());
            Assert.IsNotNull(s.UseHammer(new CellPos(0, 1)));
            Assert.AreEqual(BoosterDenyReason.Bomb, s.CanUse(BoosterType.Hammer, new CellPos(0, 0)));
            Assert.AreEqual(3, Cd(s, 0, 0));
        }

        [Test]
        public void CountdownZero_Loses_BombExploded()
        {
            GameSession s = Level("BOMB1:9H . .\n. . .\n. . .", 1, "5S", "6S", "7S");
            TurnResult r = s.PlaceCard(new CellPos(2, 2));
            Assert.AreEqual(GameStatus.Lost, s.Status);
            Assert.AreEqual(LoseReason.BombExploded, s.LoseReason);
            var list = r.Events.ToList();
            int boom = list.FindIndex(e => e is BombExplodedEvent);
            Assert.GreaterOrEqual(boom, 0);
            Assert.AreEqual(boom + 1, list.FindIndex(e => e is GameOverEvent));
            Assert.AreEqual(new CellPos(0, 0), ((BombExplodedEvent)list[boom]).Cells.Single());
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 0)), "Docs 130: lá bom nổ bị phá, ô trống");
        }

        [Test]
        public void GoalDoneSameTurnAsExplosion_Wins()
        {
            GameSession s = Level("BOMB5:7C 7H .\nBOMB1:2S . .\n. . .", 1, "7D", "5S", "6S");
            s.PlaceCard(new CellPos(0, 2));
            Assert.AreEqual(0, Cd(s, 1, 0));
            Assert.AreEqual(GameStatus.Won, s.Status, "thắng trước, thua sau (bạn chốt 02/12)");
        }

        [Test]
        public void BombAndBoardFull_ReasonIsBomb_ExplosionFreesCell()
        {
            GameSession s = Level("BOMB1:9H 2C\n3D .", 3, "5S", "6S", "7S");
            s.PlaceCard(new CellPos(1, 1));
            Assert.AreEqual(LoseReason.BombExploded, s.LoseReason);
            RevivePlan plan = s.PlanRevive();
            Assert.AreEqual(0, plan.DefusedCells.Count, "Docs 130: bom đã nổ không còn để gỡ");
            Assert.AreEqual(new CellPos(0, 0), plan.ExplodedCells.Single());
            Assert.AreEqual(0, plan.ExplodedCards[0].BombCountdown);
            Assert.AreEqual(0, plan.RemovedCells.Count, "lá bom bị phá đã để lại ô trống → không cần bỏ lá");
            ReviveEvent e = s.Revive();
            Assert.IsNotNull(e);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void Revive_DefusesAllBombs_CountsGoal()
        {
            GameSession s = Level("BOMB1:9H . BOMB6:3C\n. . .\n. . .", 5, "5S", "6S", "7S", "8S");
            s.PlaceCard(new CellPos(2, 2));
            Assert.AreEqual(LoseReason.BombExploded, s.LoseReason);
            ReviveEvent e = s.Revive();
            Assert.AreEqual(1, e.DefusedBombs.Count, "Docs 130: chỉ bom còn lại được gỡ");
            Assert.IsNull(s.Board.GetCard(new CellPos(0, 0)), "bom nổ không trả lại lá");
            Assert.IsNull(Cd(s, 0, 2));
            Assert.AreEqual("3C", s.Board.GetCard(new CellPos(0, 2)).ToString(), "bom còn lại thành lá thường");
            Assert.AreEqual(2, s.Goals[0].Current, "bom nổ + bom gỡ đều tính Gỡ Bom khi hồi sinh");
            Assert.AreEqual(GameStatus.Playing, s.Status);
            Assert.IsFalse(e.Won);
        }

        [Test]
        public void Revive_CompletingGoal_WinsImmediately()
        {
            GameSession s = Level("BOMB1:9H . .\n. . .\n. . .", 1, "5S", "6S", "7S");
            s.PlaceCard(new CellPos(2, 2));
            ReviveEvent e = s.Revive();
            Assert.IsTrue(e.Won);
            Assert.AreEqual(GameStatus.Won, s.Status);
            Assert.AreEqual(1, e.GoalChanges.Count);
        }

        [Test]
        public void Undo_RestoresCountdown()
        {
            GameSession s = Level("BOMB3:9H . .\n. . .\n. . .", 1, "5S", "6S", "7S");
            s.PlaceCard(new CellPos(2, 2));
            Assert.AreEqual(2, Cd(s, 0, 0));
            Assert.IsNotNull(s.UseUndo());
            Assert.AreEqual(3, Cd(s, 0, 0));
        }

        [Test]
        public void Loader_AcceptsBombTokens_NoWarning()
        {
            const string ok = @"{""id"":941,""goals"":[{""type"":""CLEAR_BLOCKER"",""blocker"":""BOMB"",""count"":1}],
                ""board"":[[""BOMB8:7S"",""."",""BOMB10:QH@D""],[""."",""."",""."" ]],""deck"":{""size"":4,""random"":{""rankRange"":[""2"",""4""],""seed"":1}}}";
            LevelLoadResult r = LevelLoader.Load(ok, "t");
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            Assert.IsFalse(r.Warnings.Any(w => w.Contains("chưa chơi được")), string.Join("\n", r.Warnings));
            Assert.AreEqual(10, r.Level.CreateBoard().GetCard(new CellPos(0, 2)).BombCountdown);
            Assert.IsFalse(LevelLoader.Load(ok.Replace("BOMB8:7S", "BOMB99:7S"), "t").Ok);
        }
    }
}
