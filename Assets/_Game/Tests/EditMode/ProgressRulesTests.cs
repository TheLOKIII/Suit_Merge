using NUnit.Framework;
using SuitMerge.Core.Level;
using SuitMerge.Core.Progress;

namespace SuitMerge.Tests
{
    /// <summary>Bước K1 — tiến độ người chơi: level đang chơi, mở level kế khi thắng, thưởng coin.</summary>
    public class ProgressRulesTests
    {
        private static readonly int[] Ids = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        [Test]
        public void NewPlayer_PlaysLevel1()
        {
            Assert.AreEqual(1, ProgressRules.CurrentLevelId(Ids, 0));
        }

        [Test]
        public void AfterClearingLevel8_CurrentIs9()
        {
            Assert.AreEqual(9, ProgressRules.CurrentLevelId(Ids, 8));
        }

        [Test]
        public void AllCleared_StaysOnLastLevel()
        {
            Assert.AreEqual(10, ProgressRules.CurrentLevelId(Ids, 10));
            Assert.AreEqual(10, ProgressRules.CurrentLevelId(Ids, 99));
        }

        [Test]
        public void NoLevels_ReturnsZero()
        {
            Assert.AreEqual(0, ProgressRules.CurrentLevelId(new int[0], 0));
            Assert.AreEqual(0, ProgressRules.CurrentLevelId(null, 3));
        }

        [Test]
        public void GapInIds_SkipsToNextExisting()
        {
            Assert.AreEqual(5, ProgressRules.CurrentLevelId(new[] { 1, 2, 5 }, 2));
        }

        [Test]
        public void ReplayingOldLevel_DoesNotLowerProgress()
        {
            Assert.AreEqual(7, ProgressRules.AfterWin(7, 3));
            Assert.AreEqual(8, ProgressRules.AfterWin(7, 8));
        }

        [Test]
        public void Unlocked_IsClearedOrCurrent()
        {
            Assert.IsTrue(ProgressRules.IsUnlocked(Ids, 4, 3));
            Assert.IsTrue(ProgressRules.IsUnlocked(Ids, 4, 5));
            Assert.IsFalse(ProgressRules.IsUnlocked(Ids, 4, 6));
        }

        [Test]
        public void NextLevel()
        {
            Assert.AreEqual(2, ProgressRules.NextLevelId(Ids, 1));
            Assert.IsNull(ProgressRules.NextLevelId(Ids, 10));
            Assert.IsNull(ProgressRules.NextLevelId(Ids, 42));
        }

        [Test]
        public void RewardCoins_NormalAndChest()
        {
            Assert.AreEqual(20, ProgressRules.RewardCoins(new RewardData { Coins = 20 }));
            Assert.AreEqual(40, ProgressRules.RewardCoins(new RewardData { Coins = 40, Chest = true }), "14/12: rương không cộng coin");
            Assert.AreEqual(0, ProgressRules.RewardCoins(null));
        }
    }
}
