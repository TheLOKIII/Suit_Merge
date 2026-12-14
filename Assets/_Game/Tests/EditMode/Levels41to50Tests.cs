using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Progress;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Bước F4: L41–L50 theo bảng spec 12.3, seed chọn bằng mô phỏng (Docs/75), cùng rương lớn L50 (bạn chốt 02/12: 60 + 300 coin).
    /// Các điều chỉnh cân bằng đã chốt:
    /// - L42: 36 → 42 lá, 10.000 → 4.500 điểm.
    /// - L46: 40 → 46 lá, 12.000 → 5.500 điểm.
    /// - L43: hạng 7–J → 8–Q (giữ mục tiêu 2 lá K).
    /// - L45: tỉ lệ K 5 %.
    /// - L48: dọn đủ 6 lá băng.
    /// - L50: tỉ lệ K 8 %.
    /// Vô tận vẫn mở sẵn từ đầu (bạn chốt, khác spec).
    /// </summary>
    public class Levels41to50Tests
    {
        private static LevelLoadResult LoadResult(int id)
        {
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string path = roots.Select(r => Path.Combine(r, $"Assets/_Game/Data/Levels/level_{id:000}.json")).FirstOrDefault(File.Exists);
            if (path == null) Assert.Inconclusive($"Không tìm thấy level_{id:000}.json trong danh sách chính.");
            return LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
        }

        private static LevelData Load(int id)
        {
            LevelLoadResult r = LoadResult(id);
            Assert.IsTrue(r.Ok, $"L{id}: " + string.Join("\n", r.Errors));
            Assert.AreEqual(0, r.Warnings.Count, $"L{id}: " + string.Join("\n", r.Warnings));
            return r.Level;
        }

        // (deck, seed, số mục tiêu, loại, xu)
        private static readonly Dictionary<int, (int deck, uint seed, int goals, string type, int coins)> Table =
            new Dictionary<int, (int, uint, int, string, int)>
            {
                { 41, (32, 41040, 1, "Onboarding", 20) }, // Docs 108: seed 41039 → 41040 (kịch bản bom mới)
                { 42, (42, 42002, 1, "Relief", 20) },
                { 43, (38, 43007, 1, "Relief", 20) },
                { 44, (42, 44001, 1, "Buildup", 40) },
                { 45, (43, 45021, 1, "Peak", 60) },
                { 46, (46, 46001, 1, "Relief", 20) },
                { 47, (42, 47001, 1, "Relief", 20) },
                { 48, (47, 48011, 2, "Relief", 20) },
                { 49, (48, 49027, 2, "Buildup", 40) },
                { 50, (52, 50030, 1, "Peak", 60) },
            };

        [Test]
        public void L41ToL50_LoadClean_AndMatchTable()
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
                Assert.IsFalse(l.Reward.Chest, $"L{e.Key} không còn rương (14/12)");
                Assert.AreEqual(0.2, l.Deck.Random.PairRatio, 1e-9, $"L{e.Key} khối đôi 20 %");
            }
        }

        private static int Count(Board b, Func<Cell, bool> f) => b.AllPositions().Count(p => b[p].Exists && f(b[p]));

        [Test]
        public void Boards_AndGoals_FollowSpec()
        {
            Board b50 = Load(50).CreateBoard();
            Assert.AreEqual(6, b50.Rows);
            Assert.AreEqual(6, b50.Cols);
            Assert.AreEqual(32, Count(b50, c => true), "L50: 6×6 khuyết 4 góc = 32 ô");
            Assert.IsTrue(Count(b50, c => c.HasStone) > 0 && Count(b50, c => c.Card != null && c.Card.FaceDown) > 0
                          && Count(b50, c => c.Card != null && c.Card.IceLayers > 0) > 0 && Count(b50, c => c.Sigil != Suit.None) > 0
                          && Count(b50, c => c.Card != null && c.Card.BombCountdown.HasValue) > 0, "L50: đủ 5 loại vật cản");
            Assert.AreEqual(3, Load(50).Goals[0].Count, "L50 Tạo 3 Át");
            foreach (int id in new[] { 45, 49 })
            {
                Board b = Load(id).CreateBoard();
                Assert.AreEqual(5, b.Rows, $"L{id}: 5 hàng");
                Assert.AreEqual(5, b.Cols, $"L{id}: 5 cột");
            }
            Assert.AreEqual(3, Count(Load(44).CreateBoard(), c => c.Card != null && c.Card.BombCountdown.HasValue), "L44 Gỡ 3 Bom");
            Assert.AreEqual(6, Count(Load(48).CreateBoard(), c => c.Card != null && c.Card.IceLayers > 0));
            Assert.AreEqual(6, Load(48).Goals[0].Count);
            Assert.AreEqual(2, Count(Load(42).CreateBoard(), c => c.Card?.BombCountdown == 11));
            Assert.AreEqual(Rank.King, Load(43).Goals[0].Rank, "L43 giữ mục tiêu K");
            LevelData l49 = Load(49);
            Assert.AreEqual(GoalType.Ace, l49.Goals[0].Type);
            Assert.AreEqual(2, l49.Goals[0].Count);
            Assert.AreEqual(GoalType.SigilTrigger, l49.Goals[1].Type);
            Assert.AreEqual(2, l49.Goals[1].Count);
            Assert.AreEqual(3, Count(l49.CreateBoard(), c => c.Sigil != Suit.None));
            foreach (int id in new[] { 42, 43, 45, 47, 49 })
                Assert.Greater(Count(Load(id).CreateBoard(), c => c.Card != null && c.Card.BombCountdown.HasValue), 0, $"L{id}: có bom (P6 Ticking)");
        }

        [Test]
        public void L50_NoChest_RewardIsLevelCoinsOnly()
        {
            // 14/12 (bạn chốt): bỏ thưởng rương — L50 chỉ còn coin màn (× RẤT KHÓ khi thắng trong game)
            RewardData r = Load(50).Reward;
            Assert.IsFalse(r.BigChest);
            Assert.IsFalse(r.Chest);
            Assert.AreEqual(60, ProgressRules.RewardCoins(r));
            Assert.AreEqual(40, ProgressRules.RewardCoins(new RewardData { Coins = 40, Chest = true }), "cờ rương không cộng coin");
        }

        [Test]
        public void Loader_ChestAcceptsBig_RejectsOtherText()
        {
            string Json(string chest) =>
                "{ \"id\": 99, \"goals\": [ { \"type\": \"SCORE\", \"score\": 100 } ], \"board\": [[\".\"]], " +
                "\"deck\": { \"size\": 5, \"random\": { \"rankRange\": [\"2\", \"4\"], \"seed\": 1 } }, \"reward\": { \"coins\": 10, \"chest\": " + chest + " } }";
            LevelLoadResult big = LevelLoader.Load(Json("\"big\""));
            Assert.IsTrue(big.Ok, string.Join("\n", big.Errors));
            Assert.IsTrue(big.Level.Reward.Chest && big.Level.Reward.BigChest);
            LevelLoadResult plain = LevelLoader.Load(Json("true"));
            Assert.IsTrue(plain.Ok && plain.Level.Reward.Chest && !plain.Level.Reward.BigChest);
            Assert.IsFalse(LevelLoader.Load(Json("\"huge\"")).Ok);
        }

        [Test]
        public void MainList_CoversFirst50_AndMatchesBothScenes()
        {
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string dir = roots.Select(r => Path.Combine(r, "Assets/_Game/Data/Levels")).FirstOrDefault(Directory.Exists);
            if (dir == null) Assert.Inconclusive("Không tìm thấy Data/Levels.");
            int[] ids = Directory.GetFiles(dir, "level_*.json", SearchOption.AllDirectories)
                .Select(p => int.Parse(Path.GetFileNameWithoutExtension(p).Substring(6))).OrderBy(i => i).ToArray();
            Assert.GreaterOrEqual(ids.Length, 50, "Thiếu màn trong bộ 50 màn đầu");
            CollectionAssert.AreEqual(Enumerable.Range(1, ids.Length).ToArray(), ids, "Không trùng, không hở");
            var guids = ids.Select(id => File.ReadLines(Path.Combine(dir, $"level_{id:000}.json.meta"))
                .Single(line => line.StartsWith("guid: ")).Substring(6).Trim()).ToArray();
            foreach (string scene in new[] { "Home", "Game" })
            {
                string path = Path.Combine(dir, "..", "..", "Scenes", scene + ".unity");
                var refs = File.ReadLines(path).SkipWhile(line => line.Trim() != "levelFiles:").Skip(1)
                    .TakeWhile(line => line.TrimStart().StartsWith("- "))
                    .Select(line => System.Text.RegularExpressions.Regex.Match(line, @"guid: ([a-f0-9]+)").Groups[1].Value);
                CollectionAssert.AreEqual(guids, refs.ToArray(), scene + " phải trỏ đúng danh sách màn theo thứ tự");
            }
            Assert.IsFalse(Directory.Exists(Path.Combine(dir, "VatCan")), "level giới thiệu đã vào hết danh sách chính");
        }
    }
}
