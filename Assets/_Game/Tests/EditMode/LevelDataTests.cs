using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;
using SuitMerge.Core.Simulation;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước 4.4 — dữ liệu L1–L10 (Data/Levels) + kiểm chứng lời giải spec 12.2 / test bắt buộc spec 13.3.
    /// Số liệu kỳ vọng tính từ công thức điểm: scoreBase 10 × rank mới × N × (1 + 0.5 × (bước chain − 1)), ♦ ×3, ♠ +rank×10 mỗi lá bị xoá.
    /// </summary>
    public class LevelDataTests
    {
        private static string LevelPath(int id)
        {
            string relative = $"Assets/_Game/Data/Levels/level_{id:000}.json";
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            return roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
        }

        private static LevelData Load(int id)
        {
            string path = LevelPath(id);
            if (path == null) Assert.Inconclusive($"Không tìm thấy level_{id:000}.json (chạy từ thư mục project Unity).");
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        private static GameSession Start(int id)
        {
            var s = new GameSession();
            s.StartLevel(Load(id));
            return s;
        }

        private static TurnResult Place(GameSession s, int r, int c)
        {
            TurnResult t = s.PlacePiece(new CellPos(r, c));
            Assert.IsTrue(t.Accepted, $"Đặt ({r},{c}) bị từ chối: {t.RejectReason}");
            return t;
        }

        private static string At(GameSession s, int r, int c) => s.Board.GetCard(new CellPos(r, c))?.ToString() ?? ".";

        // ------------------------------------------------------------------ Cả 10 file

        [Test]
        public void AllTenLevels_LoadClean_AndMatchRoadmap()
        {
            var expected = new Dictionary<int, (int deck, int goals, string suits)>
            {
                { 1, (12, 1, "") }, { 2, (14, 1, "") }, { 3, (20, 1, "D") }, { 4, (24, 1, "D") }, { 5, (26, 1, "D") },
                { 6, (20, 1, "DC") }, { 7, (30, 1, "DC") }, { 8, (20, 1, "DCS") }, { 9, (25, 2, "DCS") }, { 10, (24, 2, "DCS") },
                { 11, (18, 1, "DCSH") }, { 12, (26, 1, "DCSH") }, { 13, (24, 1, "DCSH") }
            };
            foreach (KeyValuePair<int, (int deck, int goals, string suits)> e in expected)
            {
                string path = LevelPath(e.Key);
                if (path == null) Assert.Inconclusive("Không tìm thấy thư mục Data/Levels.");
                LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
                Assert.IsTrue(r.Ok, $"L{e.Key}: " + string.Join("\n", r.Errors));
                Assert.AreEqual(0, r.Warnings.Count, $"L{e.Key}: " + string.Join("\n", r.Warnings));
                Assert.AreEqual(e.Key, r.Level.Id);
                Assert.AreEqual(e.Value.deck, r.Level.Deck.Size, $"L{e.Key} deck");
                Assert.AreEqual(e.Value.goals, r.Level.Goals.Count, $"L{e.Key} goals");
                Assert.AreEqual(e.Value.suits, string.Concat(r.Level.EnabledSuitEffects.Select(x => x.ToCode())), $"L{e.Key} suits");
                Assert.AreEqual(e.Key >= 4, r.Level.UnlockedBoosters.Contains(BoosterType.Undo), $"L{e.Key} Undo mở từ L4");
            }
            Assert.AreEqual(1001u, Load(1).Deck.Random.Seed);
            Assert.AreEqual(40, Load(11).Reward.Coins);
            Assert.IsFalse(Load(11).Reward.Chest); // 14/12: bỏ thưởng rương
            Assert.IsFalse(Load(10).Reward.Chest);
        }

        // ------------------------------------------------------------------ Lời giải spec 12.2

        [Test]
        public void L1_Script_MakesFirstFour()
        {
            GameSession s = Start(1);
            Place(s, 0, 2);
            Assert.AreEqual("3S", At(s, 0, 2), "2♥2♣2♠ → 3♠");
            Place(s, 1, 2);
            Assert.AreEqual("4H", At(s, 1, 2), "3♠3♥3♦ cột → 4");
            Assert.AreEqual(".", At(s, 0, 2));
            Assert.AreEqual(".", At(s, 2, 2));
            Assert.AreEqual(1, s.Goals[0].Current);
        }

        [Test]
        public void L2_Script_ComboTwo_Makes4D()
        {
            GameSession s = Start(2);
            TurnResult t = Place(s, 1, 1);
            Assert.AreEqual(2, t.MergeCount, "Combo ×2");
            Assert.AreEqual("4D", At(s, 1, 1));
            Assert.AreEqual(90 + 180, t.ScoreGained, "3: 10×3×3 = 90 · 4: 10×4×3×1.5 = 180");
            Assert.AreEqual("4H", At(s, 3, 2), "Cặp 4♥4♣ vẫn nằm yên");
            Assert.AreEqual("4C", At(s, 3, 3));
            Assert.AreEqual(0, s.Goals[0].Current, "Lá 4 sinh ở (1,1) không kề cặp 4 → chưa có lá 5");
        }

        [Test]
        public void L3_Script_DiamondTriple_450()
        {
            GameSession s = Start(3);
            TurnResult t = Place(s, 2, 2);
            Assert.AreEqual("5D", At(s, 2, 2));
            Assert.AreEqual(450, t.ScoreGained, "spec: 450đ (10×5×3 ×3 ♦)");
            Assert.AreEqual(1, t.SuitActivations(Suit.Diamond));
            Assert.AreEqual(450, s.Goals[0].Current);
        }

        [Test]
        public void L5_SaveDiamondsForNextTurn_TriplesTheChain()
        {
            GameSession now = Start(5);
            Assert.AreEqual(1950, now.Goals[0].Target);
            Assert.AreEqual(150 + 270, Place(now, 1, 2).ScoreGained);
            GameSession wait = Start(5);
            Place(wait, 0, 0);
            Assert.AreEqual(450 + 810, Place(wait, 1, 2).ScoreGained);
        }

        [Test]
        public void L7_ClubSpawnAndBridge_WithoutHints()
        {
            GameSession s = Start(7);
            Assert.IsFalse(LevelDeck.Preview(Load(7).Deck).Any(p => p.HasHint));
            Place(s, 4, 0);
            Assert.AreEqual(1, Place(s, 1, 2).SuitActivations(Suit.Club));
            Assert.AreEqual("7C", At(s, 0, 2));
            Assert.AreEqual("7C", At(s, 1, 2));
            Place(s, 0, 0);
            Place(s, 4, 4);
            Place(s, 0, 4);
            Place(s, 2, 0);
            Place(s, 2, 4);
            Place(s, 2, 2);
            Assert.AreEqual("8H", At(s, 2, 2));
            Assert.AreEqual(1, s.Goals[0].Current);
            Place(s, 3, 0);
            Place(s, 3, 4);
            Place(s, 0, 1);
            Place(s, 0, 2);
            Place(s, 0, 3);
            Assert.IsTrue(s.IsWon);
        }

        [Test]
        public void L6_Script_ClubSpawn_ThenSeven()
        {
            GameSession s = Start(6);
            TurnResult t1 = Place(s, 1, 3);
            Assert.AreEqual("6C", At(s, 1, 3));
            Assert.AreEqual("6C", At(s, 0, 3), "Lá 6♣ sinh ra ở ô (0,3) — ô * trong spec");
            Assert.AreEqual(1, t1.SuitActivations(Suit.Club));

            Place(s, 2, 3);                                    // 6♣ 6♣ 6♥ cột → 7
            Assert.AreEqual(Rank.Seven, s.Board.GetCard(new CellPos(2, 3)).Rank);
            Assert.AreEqual(".", At(s, 0, 3));
            Assert.AreEqual(".", At(s, 1, 3));
            Assert.AreEqual(1, s.Goals[0].Current, "Tạo 2 lá 7: 1/2");
            Assert.AreEqual(180 + 210, s.Score);
        }

        [Test]
        public void L8_Script_SpadeClearsSix_210Plus190()
        {
            GameSession s = Start(8);
            TurnResult t = Place(s, 2, 2);
            Assert.AreEqual("7S", At(s, 2, 2));
            SpadeClearEvent clear = t.Events.OfType<SpadeClearEvent>().Single();
            Assert.AreEqual(6, clear.ClearedCells.Count, "Xoá 6 lá quanh");
            Assert.AreEqual(190, clear.Bonus, "(3+4+2+5+2+3) × 10");
            Assert.AreEqual(210 + 190, t.ScoreGained);
            Assert.AreEqual(1, s.Goals[0].Current, "Kích hoạt ♠ 1/3");
        }

        [Test]
        public void L9_RouteB_ClubChain_ThenNine_1050()
        {
            GameSession s = Start(9);
            Place(s, 4, 4); // Giữ tâm cho 6♣ bằng cách đặt 7♠ ra góc.

            TurnResult t1 = Place(s, 2, 2);
            Assert.AreEqual(2, t1.MergeCount);
            Assert.AreEqual("8C", At(s, 2, 2), "7♣ + 7♣ sinh ra + 7♠ 7♠ → 8♣");
            Assert.AreEqual(".", At(s, 1, 2), "Ô (1,2) trống lại (lá ♣ sinh ra bị cuốn vào chain)");
            Assert.AreEqual(210 + 480, t1.ScoreGained);

            TurnResult t2 = Place(s, 1, 2);                    // 8♥ 8 8♣ 8♦ → 9
            Assert.AreEqual(Rank.Nine, s.Board.GetCard(new CellPos(1, 2)).Rank);
            Assert.AreEqual(360, t2.ScoreGained);
            Assert.AreEqual(1050, s.Score, "spec: 210 + 480 + 360 = 1,050");
            Assert.IsTrue(s.Goals[0].IsDone, "Tạo 1 lá 9 ✓");
            Assert.AreEqual(2750, s.Goals[1].Target);
            Assert.IsFalse(s.Goals[1].IsDone);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void L9_RouteA_SpadeClear_NoNineYet()
        {
            GameSession s = Start(9);
            Assert.AreEqual("7S", s.CurrentPiece.ToString());
            TurnResult t = Place(s, 2, 2);
            Assert.AreEqual("8S", At(s, 2, 2));
            Assert.AreEqual(1, t.Events.OfType<SpadeClearEvent>().Count());
            Assert.AreEqual(0, s.Goals[0].Current);
        }

        [Test]
        public void L10_FreeOpeningCombinesAllThreeSuits()
        {
            GameSession s = Start(10);
            Assert.AreEqual(3, s.Goals[0].Target);
            Assert.AreEqual(3200, s.Goals[1].Target);
            Assert.IsFalse(LevelDeck.Preview(Load(10).Deck).Any(p => p.HasHint));
            Assert.AreEqual(1, Place(s, 1, 2).SuitActivations(Suit.Spade));
            Assert.AreEqual(".", At(s, 0, 1));
            Assert.AreEqual(".", At(s, 0, 3));
            TurnResult bridge = Place(s, 4, 2);
            Assert.AreEqual(1, bridge.SuitActivations(Suit.Club));
            Assert.AreEqual(2, bridge.MergeCount);
            Place(s, 0, 0);
            Place(s, 0, 1);
            Assert.AreEqual(1, Place(s, 0, 2).SuitActivations(Suit.Diamond));
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void L10_SaveTopDiamondsForAnEarlyNine()
        {
            GameSession s = Start(10);
            Place(s, 4, 4);
            Place(s, 4, 2);
            Place(s, 2, 0);
            Place(s, 2, 4);
            Place(s, 4, 0);
            Place(s, 0, 4);
            Assert.AreEqual("8D", s.CurrentPiece.ToString());
            Assert.AreEqual(1, Place(s, 0, 2).SuitActivations(Suit.Diamond));
            Assert.AreEqual("9D", At(s, 0, 2));
            Assert.AreEqual(1, s.Goals[0].Current);
            Assert.AreEqual(GameStatus.Playing, s.Status);
        }

        [Test]
        public void FirstTenLevels_NoReviveNeededForGreedyPlay()
        {
            for (int id = 1; id <= 10; id++)
            {
                var report = LevelSimulator.Run(Load(id), BotKind.Greedy, 20, null);
                Assert.AreEqual(1d, report.WinRate, $"L{id}");
            }
        }

        [Test]
        public void L11_RepeatHeartLeapWithoutPointer()
        {
            GameSession s = Start(11);
            Place(s, 1, 2);
            Assert.AreEqual(1, s.Goals[0].Current);
            Place(s, 0, 0);
            Place(s, 0, 3);
            Place(s, 2, 0);
            Place(s, 2, 3);
            Assert.IsFalse(s.CurrentPiece.HasHint);
            Assert.AreEqual(1, Place(s, 3, 1).SuitActivations(Suit.Heart));
            Assert.IsTrue(s.IsWon);
        }

        [Test]
        public void L14_PracticeEndsBeforeL15Peak()
        {
            var practice = LevelSimulator.Run(Load(14), BotKind.Greedy, 30, null);
            var peak = LevelSimulator.Run(Load(15), BotKind.Greedy, 30, null);
            Assert.GreaterOrEqual(practice.WinRate, 0.95);
            Assert.That(peak.WinRate, Is.InRange(0.65, 0.92));
            Assert.Greater(peak.AverageTurns, practice.AverageTurns + 2);
        }

        [Test]
        public void L15_TwoHeartLeapsSetUpTheDiamondFinish()
        {
            GameSession s = Start(15);
            for (int i = 0; i < 3; i++) s.RotateCurrentPiece();
            Place(s, 0, 2);
            Place(s, 0, 1);
            Place(s, 3, 2);
            Assert.AreEqual("JH", At(s, 1, 2));
            Assert.AreEqual("JH", At(s, 3, 2));

            // Keep the centre free and resolve the side groups away from the two diamonds.
            Place(s, 4, 0);
            Place(s, 0, 0);
            Place(s, 4, 1);
            Place(s, 4, 3);
            Place(s, 4, 2);
            Place(s, 3, 4);
            Place(s, 1, 0);
            Place(s, 0, 1);
            Place(s, 0, 4);
            Place(s, 0, 2);
            Place(s, 0, 3);
            Place(s, 1, 4);
            Place(s, 2, 0);
            Assert.AreEqual("10D", s.CurrentPiece.ToString());
            TurnResult finish = Place(s, 2, 2);
            Assert.AreEqual(1, finish.SuitActivations(Suit.Diamond));
            Assert.AreEqual(2, finish.MergeCount);
            Assert.AreEqual(Rank.Queen, s.Board.GetCard(new CellPos(2, 2)).Rank);
            Assert.IsTrue(s.IsWon);
        }

        [Test]
        public void L16_OneGuidedStoneThenTwoIndependentBreaks()
        {
            GameSession s = Start(16);
            Assert.IsTrue(s.CurrentPiece.HasHint);
            Place(s, 1, 1);
            Assert.AreEqual(1, s.Goals[0].Current);
            Assert.IsFalse(s.CurrentPiece.HasHint);
            Place(s, 3, 0);
            Assert.AreEqual(2, s.Goals[0].Current);
            Place(s, 0, 0);
            Place(s, 0, 1);
            Place(s, 1, 2);
            Place(s, 3, 3);
            Place(s, 1, 3);
            Assert.AreEqual(3, s.Goals[0].Current);
            Assert.IsTrue(s.IsWon);
        }

        [Test]
        public void TeachingBoardsAndUnlocksMatchTheCampaign()
        {
            for (int id = 1; id <= 50; id++)
            {
                LevelData level = Load(id);
                foreach (BoosterType type in Enum.GetValues(typeof(BoosterType)))
                    Assert.AreEqual(id >= SuitMerge.Core.Shop.ShopCatalog.BoosterUnlockLevel(type),
                        level.UnlockedBoosters.Contains(type), $"L{id} {type}");
                if (id < 20) Assert.IsFalse(level.Goals.Any(g => g.Type == GoalType.Ace), $"L{id}");
                if (id < 36) Assert.IsFalse(level.BoardTokens.SelectMany(row => row).Any(c => c.StartsWith("ST2")), $"L{id}");
                Assert.AreEqual(level.Rows, level.Cols, $"L{id} phải vừa khung vuông");
                if (new[] { 3, 6, 11, 13, 16, 41 }.Contains(id))
                    Assert.AreEqual((4, 4), (level.Rows, level.Cols), $"L{id}");
                if (new[] { 21, 30, 31, 39, 45, 49 }.Contains(id))
                    Assert.AreEqual((5, 5), (level.Rows, level.Cols), $"L{id}");
            }
        }

        [Test]
        public void ClearGoalsRequireEveryBlockerOfTheSpecifiedType()
        {
            for (int id = 1; id <= 50; id++)
            {
                LevelData level = Load(id);
                Board board = level.CreateBoard();
                var cells = board.AllPositions().Select(p => board[p]).Where(c => c.Exists).ToList();
                foreach (var g in level.Goals.Where(g => g.Type == GoalType.ClearBlocker))
                {
                    int count = g.Blocker switch
                    {
                        BlockerType.Stone => cells.Count(c => c.HasStone),
                        BlockerType.FaceDown => cells.Count(c => c.Card?.FaceDown == true),
                        BlockerType.Ice => cells.Count(c => c.Card?.IceLayers > 0),
                        BlockerType.Bomb => cells.Count(c => c.Card?.BombCountdown.HasValue == true),
                        _ => throw new ArgumentOutOfRangeException()
                    };
                    Assert.AreEqual(count, g.Count, $"L{id} {g.Blocker}");
                }
            }
        }

        [Test]
        public void L36_FirstMergeCracksStone_SecondBreaksIt()
        {
            GameSession s = Start(36);
            var stone = new CellPos(2, 2);
            Assert.AreEqual(2, s.Board[stone].StoneHp);
            Place(s, 1, 2);
            Assert.AreEqual(1, s.Board[stone].StoneHp);
            Place(s, 3, 2);
            Assert.IsFalse(s.Board[stone].HasStone);
            Assert.IsTrue(s.Goals[1].IsDone);
        }

        // ------------------------------------------------------------------ Mô phỏng Level

        [Test]
        public void Simulator_Deterministic_AndAlwaysFinishes()
        {
            LevelData level = Load(4);
            LevelSimulationResult a = LevelSimulator.Run(level, BotKind.Greedy, 5, null);
            LevelSimulationResult b = LevelSimulator.Run(level, BotKind.Greedy, 5, null);
            CollectionAssert.AreEqual(a.Runs.Select(r => (r.Won, r.Turns, r.Score)), b.Runs.Select(r => (r.Won, r.Turns, r.Score)));
            Assert.IsTrue(a.Runs.All(r => r.Won || r.LoseReason != LoseReason.None), "Ván nào cũng kết thúc");
        }

        [Test]
        public void Simulator_RespectsHints()
        {
            // L1 có 2 lượt gợi ý: bot thả sai sẽ bị từ chối → PlayOne ném lỗi
            LevelData level = Load(1);
            Assert.DoesNotThrow(() => LevelSimulator.Run(level, BotKind.Random, 20, null));
            Assert.DoesNotThrow(() => LevelSimulator.Run(level, BotKind.Greedy, 5, null));
        }

        [Test]
        public void Simulator_WithDeckSeed_DoesNotChangeOriginal()
        {
            LevelData level = Load(5);
            uint original = level.Deck.Random.Seed;
            LevelData alt = LevelSimulator.WithDeckSeed(level, 12345);
            Assert.AreEqual(original, level.Deck.Random.Seed);
            Assert.AreNotEqual(12345u, original);
            Assert.AreEqual(12345u, alt.Deck.Random.Seed);
            CollectionAssert.AreNotEqual(LevelDeck.Preview(level.Deck).Select(p => p.ToString()),
                LevelDeck.Preview(alt.Deck).Select(p => p.ToString()));
        }
    }
}
