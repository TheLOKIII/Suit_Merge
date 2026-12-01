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
    }
}
