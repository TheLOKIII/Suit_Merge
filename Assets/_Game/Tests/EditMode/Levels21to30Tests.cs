using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Màn 21–30, phương án B. Học Lá úp và Băng, tăng áp lực ở 25 và 30.
    /// </summary>
    public class Levels21to30Tests
    {
        private static LevelData Load(int id)
        {
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string path = roots.Select(r => Path.Combine(r, $"Assets/_Game/Data/Levels/level_{id:000}.json")).FirstOrDefault(File.Exists);
            if (path == null) Assert.Inconclusive($"Không tìm thấy level_{id:000}.json trong danh sách chính.");
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            Assert.IsTrue(r.Ok, $"L{id}: " + string.Join("\n", r.Errors));
            Assert.AreEqual(0, r.Warnings.Count, $"L{id}: " + string.Join("\n", r.Warnings));
            return r.Level;
        }

        // (deck, seed, số mục tiêu, loại, xu, rương)
        private static readonly Dictionary<int, (int deck, uint seed, int goals, string type, int coins, bool chest)> Table =
            new Dictionary<int, (int, uint, int, string, int, bool)>
            {
                { 21, (34, 21002, 1, "Onboarding", 20, false) },
                { 22, (30, 22015, 1, "Relief", 20, false) },
                { 23, (38, 23003, 1, "Relief", 20, false) },
                { 24, (32, 24006, 2, "Buildup", 20, false) },
                { 25, (32, 25013, 2, "Peak", 40, false) },
                { 26, (26, 26003, 1, "Onboarding", 20, false) },
                { 27, (32, 27005, 1, "Relief", 20, false) },
                { 28, (40, 28008, 1, "Relief", 20, false) },
                { 29, (34, 29008, 2, "Buildup", 20, false) },
                { 30, (32, 30025, 1, "Peak", 60, false) },
            };

        [Test]
        public void L21ToL30_LoadClean_AndMatchTable()
        {
            foreach (var e in Table)
            {
                LevelData l = Load(e.Key);
                Assert.AreEqual(e.Key, l.Id);
                Board board = l.CreateBoard();
                Assert.AreEqual(5, board.Rows, $"L{e.Key} hàng");
                Assert.AreEqual(5, board.Cols, $"L{e.Key} cột");
                Assert.AreEqual(e.Value.deck, l.Deck.Size, $"L{e.Key} deck");
                Assert.AreEqual(e.Value.seed, l.Deck.Random.Seed, $"L{e.Key} seed");
                Assert.AreEqual(e.Value.goals, l.Goals.Count, $"L{e.Key} goals");
                Assert.AreEqual(e.Value.type, l.Type.ToString(), $"L{e.Key} loại");
                Assert.AreEqual(e.Value.coins, l.Reward.Coins, $"L{e.Key} xu");
                Assert.AreEqual(e.Value.chest, l.Reward.Chest, $"L{e.Key} rương");
                Assert.AreEqual(0.2, l.Deck.Random.PairRatio, 1e-9, $"L{e.Key} khối đôi 20 %");
                Assert.AreEqual(e.Key >= 23, l.UnlockedBoosters.Contains(BoosterType.Swap));
                Assert.AreEqual(e.Key >= 28, l.UnlockedBoosters.Contains(BoosterType.Joker), $"L{e.Key} Joker mở từ L28");
            }
        }

        [Test]
        public void Blockers_AndGoals_FollowSpec()
        {
            Board b(int id) => Load(id).CreateBoard();
            int Count(Board bd, Func<Cell, bool> f) => bd.AllPositions().Count(p => f(bd[p]));
            Assert.AreEqual(4, Count(b(21), c => c.Card != null && c.Card.FaceDown));
            Assert.AreEqual(4, Count(b(24), c => c.Card != null && c.Card.FaceDown), "L24 có 4 Lá úp");
            Assert.AreEqual(Rank.King, Load(24).Goals[0].Rank, "L24 giữ mục tiêu K");
            Assert.AreEqual(5, Count(b(25), c => c.HasStone));
            Assert.AreEqual(4, Load(25).Goals[0].Count, "L25 giữ ♠ 4 lần");
            Assert.AreEqual(5, Count(b(26), c => c.Card != null && c.Card.IceLayers > 0));
            Assert.AreEqual(6, Count(b(29), c => c.Card != null && c.Card.IceLayers > 0), "L29 có 6 Băng");
            Assert.AreEqual(4, Load(24).Goals[1].Count);
            Assert.AreEqual(5, Load(25).Goals[1].Count);
            Assert.AreEqual(6, Load(29).Goals[0].Count);
            Assert.AreEqual(1, Count(b(29), c => c.HasStone));
            Assert.IsTrue(b(29)[new CellPos(2, 2)].HasStone);
            Assert.AreEqual(3000, Load(23).Goals[0].Score);
            Assert.AreEqual(3200, Load(28).Goals[0].Score);
            Assert.AreEqual(2, Load(30).Goals[0].Count, "L30 Tạo 2 Át");
            Board b30 = b(30);
            Assert.AreEqual(5, b30.Rows, "L30: 5 hàng");
            Assert.AreEqual(5, b30.Cols, "L30: 5 cột");
            Assert.IsTrue(Count(b30, c => c.HasStone) > 0 && Count(b30, c => c.Card != null && c.Card.FaceDown) > 0
                          && Count(b30, c => c.Card != null && c.Card.IceLayers > 0) > 0, "L30 Final Exam: đủ đá, lá úp, băng");
        }
    }
}
