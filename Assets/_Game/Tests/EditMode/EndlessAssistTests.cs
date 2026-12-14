using System.Collections.Generic;
using NUnit.Framework;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Model;

namespace SuitMerge.Tests
{
    /// <summary>14/12 ý 2 Vô tận: trợ giúp nhẹ 25 % khi bàn còn ≤ 6 ô trống.</summary>
    public class EndlessAssistTests
    {
        /// <summary>5 ô trống; đặt 9 vào (3,2) ghép với 9♥ (2,2) + 9♦ (3,3). Khoảng rank 9..Q.</summary>
        private static Board DangerBoard() => Board.FromText(@"
            KS QD JC 10H 9S
            QH JS 10D 9C KD
            JD 10S 9H KC QS
            .  .  .  9D  5D
            .  .  KH QC  JH");

        [Test]
        public void OnlyNine_CanMerge()
        {
            Board b = DangerBoard();
            var empties = new List<CellPos>();
            foreach (CellPos p in b.AllPositions()) if (b.IsPlaceable(p)) empties.Add(p);
            Assert.IsTrue(EndlessCardGenerator.CanMergeSingle(b, empties, Rank.Nine));
            Assert.IsFalse(EndlessCardGenerator.CanMergeSingle(b, empties, Rank.Ten));
            Assert.IsFalse(EndlessCardGenerator.CanMergeSingle(b, empties, Rank.Jack));
            Assert.IsFalse(EndlessCardGenerator.CanMergeSingle(b, empties, Rank.Queen));
        }

        [Test]
        public void DangerBoard_MergeableRankMoreOften_ButNotAlways()
        {
            Board b = DangerBoard();
            int nines = 0, total = 0, maxRun = 0, run = 0;
            for (uint seed = 1; seed <= 20; seed++)
            {
                var gen = new EndlessCardGenerator(seed, GameConfig.Default);
                for (int i = 0; i < 200; i++, total++)
                {
                    bool nine = gen.Draw(b).Rank == Rank.Nine;
                    if (nine) nines++;
                    run = nine ? run + 1 : 0;
                    if (run > maxRun) maxRun = run;
                }
                run = 0;
            }
            double share = (double)nines / total;
            Assert.That(share, Is.InRange(0.28, 0.45), $"tỉ lệ 9 = {share:P0}"); // không trợ giúp: 25 %
            Assert.Less(maxRun, 6);
        }

        [Test]
        public void RoomyBoard_NoAssist_BagStaysPure()
        {
            // 7 ô trống (> 6) — không trợ giúp: mỗi túi 8 lá vẫn đúng 2 lá / rank.
            Board b = Board.FromText(@"
                KS QD JC 10H 9S
                QH JS 10D 9C KD
                JD 10S 9H KC QS
                .  .  .  9D  .
                .  .  .  QC  JH");
            var gen = new EndlessCardGenerator(4, GameConfig.Default);
            for (int bag = 0; bag < 20; bag++)
            {
                var count = new Dictionary<Rank, int>();
                for (int i = 0; i < 8; i++)
                {
                    Rank r = gen.Draw(b).Rank;
                    count[r] = count.TryGetValue(r, out int n) ? n + 1 : 1;
                }
                foreach (int n in count.Values) Assert.AreEqual(EndlessCardGenerator.BagCopies, n);
            }
        }

        [Test]
        public void CaptureRestore_InDanger_ReplaysSameCards()
        {
            Board b = DangerBoard();
            var gen = new EndlessCardGenerator(17, GameConfig.Default);
            for (int i = 0; i < 7; i++) gen.Draw(b);
            object saved = gen.CaptureState();
            var first = new List<string>();
            for (int i = 0; i < 40; i++) first.Add(gen.Draw(b).ToString());
            gen.RestoreState(saved);
            for (int i = 0; i < 40; i++) Assert.AreEqual(first[i], gen.Draw(b).ToString(), $"lá {i}");
        }
    }
}
