using System;
using System.IO;
using NUnit.Framework;
using SuitMerge.Core.Config;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 112 (05/12): nhạc nền dịu trong màn chơi (−3 dB, lọc ≈ 9 kHz), có popup thì nhỏ + trầm (−8 dB, lọc ≈ 1 kHz).
    /// </summary>
    public class MusicShapeDocs112Tests
    {
        [Test]
        public void Home_NoPopup_Unchanged()
        {
            (float gain, float cut) = AudioMix.MusicShape(0f, 0f);
            Assert.AreEqual(1f, gain, 1e-4f, "Home giữ mức nhạc như cũ");
            Assert.AreEqual(AudioMix.OpenCutoffHz, cut, 1f, "không lọc");
        }

        [Test]
        public void Gameplay_Minus3dB_Softer()
        {
            (float gain, float cut) = AudioMix.MusicShape(1f, 0f);
            Assert.AreEqual(-3f, AudioMix.LinearToDb(gain), 0.01f);
            Assert.AreEqual(9000f, cut, 1f);
        }

        [Test]
        public void Popup_Minus8dB_Muffled_OnTopOfGameplay()
        {
            (float gain, float cut) = AudioMix.MusicShape(1f, 1f);
            Assert.AreEqual(-11f, AudioMix.LinearToDb(gain), 0.01f, "màn chơi −3 + popup −8");
            Assert.AreEqual(1000f, cut, 1f);
            (float homeGain, float homeCut) = AudioMix.MusicShape(0f, 1f);
            Assert.AreEqual(-8f, AudioMix.LinearToDb(homeGain), 0.01f, "popup ở Home cũng trầm");
            Assert.AreEqual(1000f, homeCut, 1f);
        }

        [Test]
        public void Shape_Monotonic_WhilePopupFades()
        {
            float lastGain = 2f, lastCut = 1e9f;
            for (int i = 0; i <= 10; i++)
            {
                (float g, float c) = AudioMix.MusicShape(1f, i / 10f);
                Assert.Less(g, lastGain);
                Assert.Less(c, lastCut);
                lastGain = g;
                lastCut = c;
            }
            Assert.AreEqual(AudioMix.MusicShape(1f, 1f), AudioMix.MusicShape(1f, 3f), "kẹp 0..1");
        }

        [Test]
        public void Wiring_PopupsAndScenes()
        {
            string root = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
            string dir = Directory.Exists("Assets/_Game") ? "Assets/_Game/" : root == null ? null : root.TrimEnd('/', '\\') + "/Assets/_Game/";
            if (dir == null) Assert.Inconclusive("Không thấy Assets/_Game.");
            string popup = File.ReadAllText(dir + "Scripts/View/Popups/PopupView.cs");
            StringAssert.Contains("AudioService.SetPopupOpen(this, true)", popup);
            StringAssert.Contains("AudioService.SetPopupOpen(this, false)", popup);
            string audio = File.ReadAllText(dir + "Scripts/View/Animation/AudioService.cs");
            StringAssert.Contains("new GameObject(\"Music\")", audio, "bộ lọc chỉ gắn với nhạc, không lọc SFX");
            StringAssert.Contains("AddComponent<AudioLowPassFilter>", audio);
            StringAssert.Contains("RemoveWhere(Gone)", audio, "popup bị huỷ khi đổi scene không kẹt nhạc trầm");
            StringAssert.Contains("GameplayMusic = true", File.ReadAllText(dir + "Scripts/App/GameBootstrap.cs"));
            StringAssert.Contains("GameplayMusic = false", File.ReadAllText(dir + "Scripts/App/HomeController.cs"));
        }
    }
}
