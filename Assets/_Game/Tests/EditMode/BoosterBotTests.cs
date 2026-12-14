using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Simulation;

namespace SuitMerge.Tests
{
    /// <summary>Bước D4 (gộp D5) — bot mô phỏng biết dùng booster.</summary>
    public class BoosterBotTests
    {
        private static LevelData Load(int id)
        {
            string relative = $"Assets/_Game/Data/Levels/level_{id:000}.json";
            var roots = new List<string> { Directory.GetCurrentDirectory() };
            string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            if (!string.IsNullOrEmpty(env)) roots.Add(env);
            string path = roots.Select(r => Path.Combine(r, relative)).FirstOrDefault(File.Exists);
            if (path == null) Assert.Inconclusive($"Không tìm thấy level_{id:000}.json (chạy từ thư mục project Unity).");
            LevelLoadResult r = LevelLoader.Load(File.ReadAllText(path), Path.GetFileNameWithoutExtension(path));
            Assert.IsTrue(r.Ok, string.Join("\n", r.Errors));
            return r.Level;
        }

        [Test]
        public void DefaultBudget_IsUnlockGiftsOfUnlockedBoosters()
        {
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0 }, BoosterBot.DefaultBudget(Load(3)));
            CollectionAssert.AreEqual(new[] { 3, 0, 0, 0 }, BoosterBot.DefaultBudget(Load(4)), "L4: Hoàn tác ×3");
            CollectionAssert.AreEqual(new[] { 3, 0, 0, 0 }, BoosterBot.DefaultBudget(Load(13)));
            CollectionAssert.AreEqual(new[] { 3, 0, 1, 0 }, BoosterBot.DefaultBudget(Load(18)));
            CollectionAssert.AreEqual(new[] { 3, 1, 1, 0 }, BoosterBot.DefaultBudget(Load(23)));
            CollectionAssert.AreEqual(new[] { 3, 1, 1, 1 }, BoosterBot.DefaultBudget(Load(28)));
        }

        [Test]
        public void NoBudget_PlaysExactlyLikeGreedyBot()
        {
            LevelData l5 = Load(5);
            for (uint seed = 1; seed <= 5; seed++)
            {
                LevelRunStats plain = LevelSimulator.PlayOne(l5, BotKind.Greedy, seed, GameConfig.Default);
                BoosterRunStats none = BoosterBot.PlayOne(l5, seed, GameConfig.Default, new[] { 0, 0, 0, 0 });
                Assert.AreEqual(plain.Won, none.Won, $"seed {seed}");
                Assert.AreEqual(plain.Turns, none.Turns, $"seed {seed}");
            }
        }

        [Test]
        public void UsesAtMostBudget_AllFourBoosters()
        {
            LevelData l10 = Load(10);
            int[] budget = { 3, 1, 1, 1 };
            BoosterSimulationResult r = BoosterBot.Run(l10, 10, GameConfig.Default, budget);
            foreach (BoosterRunStats run in r.Runs)
                for (int i = 0; i < 4; i++)
                    Assert.LessOrEqual(run.Used[i], budget[i], $"{(BoosterType)i} vượt kho");
        }
    }
}
