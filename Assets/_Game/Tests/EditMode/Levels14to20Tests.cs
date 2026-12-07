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
    /// Bước F1 — L14–L20 theo bảng spec 12.3, seed chọn bằng mô phỏng (Docs/69). Lệch spec ghi rõ ở đây:
    /// L16 deck 24 → 26 (bước E1), L17 28 → 31, L19 32 → 38 (bạn chốt: chỉnh ≤ ±6 lá khi lệch mức thắng);
    /// L20 tỉ lệ lá K 5 % (spec không ghi tỉ lệ hạng; K đều 20 % thì Át quá dễ cho màn Peak).
    /// </summary>
    public class Levels14to20Tests
    {
        private static string LevelDir()
        {
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            return roots.Select(r => Path.Combine(r, "Assets/_Game/Data/Levels")).FirstOrDefault(Directory.Exists);
        }

        private static LevelLoadResult Load(int id)
        {
            string dir = LevelDir();
            if (dir == null) Assert.Inconclusive("Không tìm thấy Data/Levels.");
            string path = Path.Combine(dir, $"level_{id:000}.json");
            Assert.IsTrue(File.Exists(path), $"thiếu level_{id:000}.json trong danh sách chính");
            return LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
        }

        private static int Stones(LevelData l) => l.CreateBoard().AllPositions().Count(p => l.CreateBoard()[p].HasStone);

        // (deck, seed, số mục tiêu, loại, xu, rương, số đá)
        private static readonly Dictionary<int, (int deck, uint seed, int goals, string type, int coins, bool chest, int stones)> Table =
            new Dictionary<int, (int, uint, int, string, int, bool, int)>
            {
                { 14, (30, 14071, 1, "Buildup", 20, false, 0) },
                { 15, (28, 15011, 1, "Peak", 40, false, 0) },
                { 16, (32, 16003, 1, "Onboarding", 20, false, 4) },
                { 17, (37, 17012, 1, "Relief", 20, false, 6) },
                { 18, (30, 18036, 1, "Relief", 20, false, 2) },
                { 19, (44, 19010, 2, "Buildup", 20, false, 8) },
                { 20, (32, 20011, 1, "Peak", 40, true, 5) },
            };

        [Test]
        public void L14ToL20_LoadClean_AndMatchTable()
        {
            foreach (var e in Table)
            {
                LevelLoadResult r = Load(e.Key);
                Assert.IsTrue(r.Ok, $"L{e.Key}: " + string.Join("\n", r.Errors));
                Assert.AreEqual(0, r.Warnings.Count, $"L{e.Key}: " + string.Join("\n", r.Warnings));
                LevelData l = r.Level;
                Assert.AreEqual(e.Key, l.Id);
                Assert.AreEqual(e.Value.deck, l.Deck.Size, $"L{e.Key} deck");
                Assert.AreEqual(e.Value.seed, l.Deck.Random.Seed, $"L{e.Key} seed");
                Assert.AreEqual(e.Value.goals, l.Goals.Count, $"L{e.Key} goals");
                Assert.AreEqual(e.Value.type, l.Type.ToString(), $"L{e.Key} loại");
                Assert.AreEqual(e.Value.coins, l.Reward.Coins, $"L{e.Key} xu");
                Assert.AreEqual(e.Value.chest, l.Reward.Chest, $"L{e.Key} rương");
                Assert.AreEqual(e.Value.stones, Stones(l), $"L{e.Key} số đá");
                Assert.AreEqual(0.2, l.Deck.Random.PairRatio, 1e-9, $"L{e.Key} khối đôi 20 %");
                Assert.AreEqual("DCSH", string.Concat(l.EnabledSuitEffects.Select(x => x.ToCode())), $"L{e.Key} chất");
                Assert.AreEqual(e.Key >= 18, l.UnlockedBoosters.Contains(BoosterType.Hammer), $"L{e.Key} Búa mở từ L18");
            }
        }

        [Test]
        public void Goals_FollowSpec()
        {
            Assert.AreEqual(Rank.Queen, Load(14).Level.Goals[0].Rank);
            Assert.AreEqual(GoalType.Ace, Load(15).Level.Goals[0].Type);
            Assert.AreEqual(5, Load(17).Level.Goals[0].Count, "E8: Phá 6 → 5 Đá (luật kề ô ra lá mới)");
            Assert.AreEqual(2, Load(18).Level.Goals[0].Count);
            Assert.AreEqual(Rank.Jack, Load(18).Level.Goals[0].Rank);
            LevelData l19 = Load(19).Level;
            Assert.AreEqual(BlockerType.Stone, l19.Goals[0].Blocker);
            Assert.AreEqual(7, l19.Goals[0].Count, "E8: Phá 8 → 7 Đá");
            Assert.AreEqual(4500, l19.Goals[1].Score, "L19 giữ đúng 4.500 điểm của spec (thêm 6 lá)");
            Assert.AreEqual(GoalType.Ace, Load(20).Level.Goals[0].Type);
        }

        [Test]
        public void MainList_IsContiguous_IntroLevelsAfterIt()
        {
            string dir = LevelDir();
            if (dir == null) Assert.Inconclusive("Không tìm thấy Data/Levels.");
            int[] ids = Directory.GetFiles(dir, "level_*.json", SearchOption.TopDirectoryOnly)
                .Select(p => int.Parse(Path.GetFileNameWithoutExtension(p).Substring(6))).OrderBy(i => i).ToArray();
            Assert.GreaterOrEqual(ids.Length, 20, "F1: có ít nhất L1 → L20");
            CollectionAssert.AreEqual(Enumerable.Range(1, ids.Length).ToArray(), ids, "tiến trình L1 → Ln liền mạch, không hở");
            string vat = Path.Combine(dir, "VatCan");
            int[] intro = Directory.Exists(vat)
                ? Directory.GetFiles(vat, "level_*.json").Select(p => int.Parse(Path.GetFileNameWithoutExtension(p).Substring(6))).ToArray()
                : new int[0];
            Assert.IsTrue(intro.All(i => i > ids.Length), "level giới thiệu còn trong VatCan phải nằm SAU màn cuối của danh sách chính");
            Assert.IsFalse(intro.Contains(16), "L16 đã vào danh sách chính (F1)");
        }
    }
}
