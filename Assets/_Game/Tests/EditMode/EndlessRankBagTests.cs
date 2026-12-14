using System.Collections.Generic;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Model;

namespace SuitMerge.Tests
{
    /// <summary>14/12 ý 3 + 4 Vô tận: túi rank 8 lá — không có chuỗi dài chờ mãi không ra rank cần.</summary>
    public class EndlessRankBagTests
    {
        /// <summary>Bàn có 8♠ → khoảng rank 4..7 (4 rank, túi 8 lá).</summary>
        private static Board BoardWithEight()
        {
            var b = new Board(5, 5);
            b[new CellPos(0, 0)].Card = Card.Parse("8S");
            return b;
        }

        [Test]
        public void EveryRank_AppearsWithinFourteenDraws()
        {
            Board b = BoardWithEight();
            for (uint seed = 1; seed <= 50; seed++)
            {
                var gen = new EndlessCardGenerator(seed, GameConfig.Default);
                var last = new Dictionary<Rank, int>();
                for (int i = 0; i < 400; i++)
                {
                    Rank r = gen.Draw(b).Rank;
                    Assert.That((int)r, Is.InRange(4, 7));
                    if (last.TryGetValue(r, out int prev)) Assert.LessOrEqual(i - prev, 14, $"seed {seed}: {r} chờ {i - prev} lá");
                    last[r] = i;
                }
            }
        }

        [Test]
        public void EachBag_HasTwoOfEachRank()
        {
            Board b = BoardWithEight();
            var gen = new EndlessCardGenerator(9, GameConfig.Default);
            for (int bag = 0; bag < 20; bag++)
            {
                var count = new Dictionary<Rank, int>();
                for (int i = 0; i < 8; i++)
                {
                    Rank r = gen.Draw(b).Rank;
                    count[r] = count.TryGetValue(r, out int n) ? n + 1 : 1;
                }
                Assert.AreEqual(4, count.Count);
                foreach (int n in count.Values) Assert.AreEqual(EndlessCardGenerator.BagCopies, n);
            }
        }

        [Test]
        public void RangeChange_DropsOutOfRangeRanks()
        {
            var gen = new EndlessCardGenerator(3, GameConfig.Default);
            gen.Draw(new Board(5, 5)); // túi 2..4
            Board b = BoardWithEight();  // khoảng 4..7: 2, 3 bị bỏ
            for (int i = 0; i < 50; i++) Assert.That((int)gen.Draw(b).Rank, Is.InRange(4, 7));
        }

        [Test]
        public void CaptureRestore_ReplaysSameCards()
        {
            Board b = BoardWithEight();
            var gen = new EndlessCardGenerator(21, GameConfig.Default);
            for (int i = 0; i < 5; i++) gen.Draw(b); // đang giữa túi
            object saved = gen.CaptureState();
            var first = new List<string>();
            for (int i = 0; i < 20; i++) first.Add(gen.Draw(b).ToString());
            gen.RestoreState(saved);
            for (int i = 0; i < 20; i++) Assert.AreEqual(first[i], gen.Draw(b).ToString(), $"lá {i}");
        }
    }
}
