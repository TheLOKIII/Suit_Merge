using NUnit.Framework;
using SuitMerge.Core.Progress;

namespace SuitMerge.Tests
{
    /// <summary>14/12 ý 5 Vô tận: báo sắp phá kỷ lục.</summary>
    public class NearRecordTests
    {
        [TestCase(8999, 10000, 0)]     // dưới 90 %: chưa báo
        [TestCase(9000, 10000, 1000)]  // đạt 90 %
        [TestCase(9999, 10000, 1)]
        [TestCase(10000, 10000, 0)]    // chạm / vượt: KỶ LỤC MỚI lo
        [TestCase(12000, 10000, 0)]
        [TestCase(950, 999, 0)]        // kỷ lục còn thấp: bỏ qua
        [TestCase(950, 1000, 50)]
        public void InRunGap(int score, int best, int expected) => Assert.AreEqual(expected, NearRecord.InRunGap(score, best));

        [TestCase(7999, 10000, 0)]
        [TestCase(8000, 10000, 2000)]
        [TestCase(9640, 10000, 360)]
        [TestCase(10000, 10000, 0)]
        [TestCase(800, 900, 0)]
        public void LoseGap(int score, int best, int expected) => Assert.AreEqual(expected, NearRecord.LoseGap(score, best));
    }
}
