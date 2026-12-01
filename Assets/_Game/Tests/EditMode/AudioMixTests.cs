using NUnit.Framework;
using SuitMerge.Core.Config;

namespace SuitMerge.Tests
{
    /// <summary>Bước A (01/12) — toán cân độ to.</summary>
    public class AudioMixTests
    {
        [Test]
        public void DbLinear_RoundTrip()
        {
            Assert.AreEqual(1f, AudioMix.DbToLinear(0f), 1e-5f);
            Assert.AreEqual(0.5012f, AudioMix.DbToLinear(-6f), 1e-3f);
            Assert.AreEqual(-6f, AudioMix.LinearToDb(AudioMix.DbToLinear(-6f)), 1e-3f);
            Assert.AreEqual(-120f, AudioMix.LinearToDb(0f));
        }

        [Test]
        public void TargetRms_OrderedByGroup()
        {
            Assert.Less(AudioMix.TargetRmsDb(SfxGroup.Ui), AudioMix.TargetRmsDb(SfxGroup.Action));
            Assert.Less(AudioMix.TargetRmsDb(SfxGroup.Action), AudioMix.TargetRmsDb(SfxGroup.Main));
            Assert.Less(AudioMix.TargetRmsDb(SfxGroup.Main), AudioMix.TargetRmsDb(SfxGroup.Big));
        }

        [Test]
        public void AutoGain_ReachesTarget_WhenPeakAllows()
        {
            // Velvet Ace đo được RMS −17,7 / đỉnh −3,0 → nhóm lớn −18: hạ 0,3 dB
            Assert.AreEqual(-0.3f, AudioMix.AutoGainDb(-17.7f, -3.0f, SfxGroup.Big), 1e-4f);
            // Button RMS −23,9 / đỉnh −3,2 → UI −24 nhưng trần đỉnh −6 → hạ 2,8 dB (đỉnh quyết định)
            Assert.AreEqual(-2.8f, AudioMix.AutoGainDb(-23.9f, -3.2f, SfxGroup.Ui), 1e-4f);
        }

        [Test]
        public void AutoGain_IsClamped_AndSilentIsZero()
        {
            Assert.AreEqual(AudioMix.MaxGainDb, AudioMix.AutoGainDb(-60f, -50f, SfxGroup.Main));
            Assert.AreEqual(AudioMix.MinGainDb, AudioMix.AutoGainDb(0f, 0f, SfxGroup.Ui));
            Assert.AreEqual(0f, AudioMix.AutoGainDb(-120f, -120f, SfxGroup.Main));
        }

        [Test]
        public void StackScale_IsInverseSqrt()
        {
            Assert.AreEqual(1f, AudioMix.StackScale(0));
            Assert.AreEqual(1f, AudioMix.StackScale(1));
            Assert.AreEqual(0.7071f, AudioMix.StackScale(2), 1e-3f);
            Assert.AreEqual(0.5f, AudioMix.StackScale(4), 1e-5f);
        }

        [Test]
        public void Measure_SquareWave()
        {
            var (rms, peak) = AudioMix.Measure(new[] { 0.5f, -0.5f, 0.5f, -0.5f });
            Assert.AreEqual(-6.02f, rms, 0.01f);
            Assert.AreEqual(-6.02f, peak, 0.01f);
            Assert.AreEqual((-120f, -120f), AudioMix.Measure(new float[0]));
        }

        [Test]
        public void AutoGain_OffsetLowersTarget()
        {
            // Nhấc / rút lá (nhóm thao tác −22) mục tiêu thấp hơn 4 dB → âm đang −26 không bị nâng lên
            Assert.AreEqual(0f, AudioMix.AutoGainDb(-26f, -12f, SfxGroup.Action, -4f), 1e-4f);
            Assert.AreEqual(4f, AudioMix.AutoGainDb(-26f, -12f, SfxGroup.Action), 1e-4f);
            Assert.AreEqual(-2f, AudioMix.AutoGainDb(-24f, -12f, SfxGroup.Action, -4f), 1e-4f);
        }

        // ---- Bước S6: biến thể luân phiên

        [Test]
        public void PickVariant_SingleOrNone_AlwaysZero()
        {
            Assert.AreEqual(0, AudioMix.PickVariant(1, -1, 0.7));
            Assert.AreEqual(0, AudioMix.PickVariant(1, 0, 0.99));
            Assert.AreEqual(0, AudioMix.PickVariant(0, -1, 0.5));
        }

        [Test]
        public void PickVariant_NeverRepeatsLast()
        {
            for (int count = 2; count <= 5; count++)
                for (int last = 0; last < count; last++)
                    for (double r = 0; r < 1; r += 0.01)
                    {
                        int i = AudioMix.PickVariant(count, last, r);
                        Assert.That(i, Is.InRange(0, count - 1));
                        Assert.AreNotEqual(last, i, $"count {count} last {last} r {r}");
                    }
        }

        [Test]
        public void PickVariant_CoversAllOthersEvenly()
        {
            // 3 biến thể, vừa phát bản 1 → chỉ còn 0 và 2, chia đều theo số ngẫu nhiên
            Assert.AreEqual(0, AudioMix.PickVariant(3, 1, 0.0));
            Assert.AreEqual(0, AudioMix.PickVariant(3, 1, 0.49));
            Assert.AreEqual(2, AudioMix.PickVariant(3, 1, 0.5));
            Assert.AreEqual(2, AudioMix.PickVariant(3, 1, 0.999));
            // Chưa phát lần nào → cả 3 đều có thể ra; số ngẫu nhiên ngoài khoảng bị kẹp
            Assert.AreEqual(0, AudioMix.PickVariant(3, -1, 0.1));
            Assert.AreEqual(1, AudioMix.PickVariant(3, -1, 0.5));
            Assert.AreEqual(2, AudioMix.PickVariant(3, -1, 0.9));
            Assert.AreEqual(2, AudioMix.PickVariant(3, -1, 1.5));
            Assert.AreEqual(0, AudioMix.PickVariant(3, -1, -2));
        }

        [Test]
        public void PickVariant_LongRun_NoBackToBack()
        {
            var rng = new System.Random(5);
            int last = -1; var seen = new int[3];
            for (int k = 0; k < 3000; k++)
            {
                int i = AudioMix.PickVariant(3, last, rng.NextDouble());
                Assert.AreNotEqual(last, i);
                seen[i]++; last = i;
            }
            foreach (int c in seen) Assert.Greater(c, 800, "mỗi bản phát khoảng 1/3 số lần");
        }

        // ---- Bước S9: âm có đoạn mở đầu (♠ gom lực)

        [Test]
        public void LeadSkip_NormalSpeed_PlaysFromStart_FastForward_SkipsLead()
        {
            Assert.AreEqual(0f, AudioMix.LeadSkip(0.16f, 1f));       // đúng tốc độ: phát lúc tụ lực, từ đầu file
            Assert.AreEqual(0f, AudioMix.LeadSkip(0.16f, 1.005f));   // sai số nhỏ vẫn tính là đúng tốc độ
            Assert.AreEqual(0.16f, AudioMix.LeadSkip(0.16f, 3f));    // tua nhanh ×3: phát lúc nổ, bỏ 0,16 s đầu
            Assert.AreEqual(0f, AudioMix.LeadSkip(-1f, 3f));         // đoạn mở đầu âm → 0
        }
    }
}
