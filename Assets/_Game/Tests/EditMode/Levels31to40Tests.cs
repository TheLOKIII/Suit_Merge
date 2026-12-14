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
    /// Bước F3 — L31–L40 theo bảng thiết kế, seed chọn bằng mô phỏng. Các điều chỉnh cân bằng đã chốt:
    /// L32 34 → 40 lá + 8.000 → 5.500 điểm; L36 36 → 42 lá + 9.000 → 4.000; L38 38 → 44 lá + 9.000 → 6.500;
    /// L33 hạng 7–J → 8–Q (giữ mục tiêu 2 lá K, như L24); L34 tỉ lệ K 5 % + bỏ 1 bậc nhảy ♥ (spec quá dễ: 100 %);
    /// L40 tỉ lệ K 12 % (Very Hard 30–45 %).
    /// </summary>
    public class Levels31to40Tests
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
                { 31, (30, 31004, 1, "Onboarding", 20, false) }, // Docs 108: seed 31001 → 31004 (kịch bản ô ấn mới)
                { 32, (40, 32009, 1, "Relief", 20, false) },
                { 33, (34, 33011, 1, "Relief", 20, false) },
                { 34, (38, 34005, 1, "Buildup", 40, false) },
                { 35, (43, 35008, 2, "Peak", 40, false) },
                { 36, (42, 36004, 2, "Relief", 20, false) },
                { 37, (42, 37006, 1, "Relief", 20, false) },
                { 38, (44, 38002, 1, "Relief", 20, false) },
                { 39, (42, 39001, 1, "Buildup", 40, false) },
                { 40, (48, 40021, 2, "Peak", 60, false) },
            };

        [Test]
        public void L31ToL40_LoadClean_AndMatchTable()
        {
            foreach (var e in Table)
            {
                LevelData l = Load(e.Key);
                Assert.AreEqual(e.Key, l.Id);
                Assert.AreEqual(e.Value.deck, l.Deck.Size, $"L{e.Key} deck");
                Assert.AreEqual(e.Value.seed, l.Deck.Random.Seed, $"L{e.Key} seed");
                Assert.AreEqual(e.Value.goals, l.Goals.Count, $"L{e.Key} goals");
                Assert.AreEqual(e.Value.type, l.Type.ToString(), $"L{e.Key} loại");
                Assert.AreEqual(e.Value.coins, l.Reward.Coins, $"L{e.Key} xu");
                Assert.AreEqual(e.Value.chest, l.Reward.Chest, $"L{e.Key} rương");
                Assert.AreEqual(0.2, l.Deck.Random.PairRatio, 1e-9, $"L{e.Key} khối đôi 20 %");
            }
        }

        private static int Cells(Board b) => b.AllPositions().Count(p => b[p].Exists);
        private static int Count(Board b, Func<Cell, bool> f) => b.AllPositions().Count(p => b[p].Exists && f(b[p]));

        [Test]
        public void ShapedBoards_AndBlockers_FollowSpec()
        {
            Assert.AreEqual(21, Cells(Load(33).CreateBoard()), "L33 chữ thập 21 ô");
            Assert.AreEqual(22, Cells(Load(35).CreateBoard()), "L35 hai đảo + cầu 22 ô");
            Assert.AreEqual(24, Cells(Load(40).CreateBoard()), "L40 vòng 24 ô");
            Board b39 = Load(39).CreateBoard();
            Assert.AreEqual(5, b39.Rows, "L39: 5 hàng");
            Assert.AreEqual(5, b39.Cols, "L39: 5 cột");
            Assert.IsTrue(Count(b39, c => c.HasStone) > 0 && Count(b39, c => c.Card != null && c.Card.FaceDown) > 0
                          && Count(b39, c => c.Card != null && c.Card.IceLayers > 0) > 0 && Count(b39, c => c.Sigil != Suit.None) > 0,
                "L39 Final Exam bản nhẹ: đủ đá, lá úp, băng, ấn");
            Assert.AreEqual(6, Count(Load(35).CreateBoard(), c => c.HasStone), "L35 Phá 6 Đá");
            Assert.AreEqual(10, Count(Load(40).CreateBoard(), c => c.HasStone), "L40 Phá 10 Đá");
            Assert.AreEqual(6, Count(Load(37).CreateBoard(), c => c.Card != null && c.Card.IceLayers > 0), "L37 có 6 Băng");
            Assert.AreEqual(6, Load(37).Goals[0].Count);
            Assert.IsTrue(Count(Load(38).CreateBoard(), c => c.Card != null && c.Card.FaceDown && c.Sigil != Suit.None) > 0, "L38 lá úp trên ô ấn");
            Assert.AreEqual(Rank.King, Load(33).Goals[0].Rank, "L33 giữ mục tiêu K");
            Assert.AreEqual(2, Load(33).Goals[0].Count);
            Assert.AreEqual(3, Load(39).Goals[0].Count, "L39 Tạo 3 lá K");
            Assert.AreEqual(GoalType.Ace, Load(40).Goals[0].Type);
            Assert.AreEqual(2, Load(40).Goals[0].Count, "L40 Tạo 2 Át");
        }
    }
}
