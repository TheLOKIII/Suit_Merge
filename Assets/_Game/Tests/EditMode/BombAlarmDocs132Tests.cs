using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 132 (bạn chốt 06/12): âm vật cản (bom, băng, lá úp, ô ấn) được gắn vào bảng âm 3 theme và Dựng lại tất cả gán lại;
    /// bom còn ≤ 2 → tích tắc liên tục khớp nhịp huy hiệu; còn 1 → viền màn hình đỏ + lá rung.
    /// </summary>
    public class BombAlarmDocs132Tests
    {
        private static string Dir
        {
            get
            {
                if (Directory.Exists("Assets/_Game")) return "Assets/_Game/";
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (string.IsNullOrEmpty(env)) Assert.Inconclusive("Không thấy Assets/_Game.");
                return env.TrimEnd('/', '\\') + "/Assets/_Game/";
            }
        }

        private static string Src(string rel) => File.ReadAllText(Dir + rel).Replace("\r\n", "\n");

        [Test]
        public void ObstacleSounds_AssignedInAllThemes()
        {
            foreach (string theme in new[] { "Velvet", "Ink", "Neon" })
            {
                string asset = Src("ArtV4/Data/" + theme + "/Audio.asset");
                foreach (string clip in new[] { "CardFlip", "IceCrack", "IceBreak", "BombTick", "BombDefuse", "BombExplode", "SigilTrigger", "HardLevel", "VeryHardLevel" })
                {
                    string meta = Dir + "ArtV4/Audio/" + theme + "/" + clip + ".ogg.meta";
                    Assert.IsTrue(File.Exists(meta), meta);
                    string guid = Regex.Match(File.ReadAllText(meta), "guid: ([0-9a-f]{32})").Groups[1].Value;
                    string field = char.ToLower(clip[0]) + clip.Substring(1);
                    StringAssert.Contains("  " + field + ": {fileID: 8300000, guid: " + guid + ", type: 3}", asset, theme + " " + field);
                }
            }
        }

        [Test]
        public void RebuildAll_AssignsEverySlotFromFiles()
        {
            string b = Src("Scripts/Editor/Builders/VelvetAudioBuilder.cs");
            StringAssert.Contains("AssignSlots(log); // Docs 132", b);
            StringAssert.Contains("foreach (SfxId id in Enum.GetValues(typeof(SfxId)))", b);
            StringAssert.Contains("(\"Âm thanh v2\", VelvetAudioBuilder.Apply)", Src("Scripts/Editor/Builders/VelvetAllBuilder.cs"));
        }

        [Test]
        public void Alarm_TicksWithBadgeBeat()
        {
            string a = Src("Scripts/View/Hud/BombAlarm.cs");
            StringAssert.Contains("public const int TickAt = 2;", a);
            StringAssert.Contains("RateWarn = 1.6f, RateCritical = 2.6f", a, "khớp nhịp BombPulse");
            StringAssert.Contains("AudioService.OpenPopupCount == 0", a, "tạm dừng / popup → im");
            StringAssert.Contains("AudioService.DuckMusic(", a, "nhạc nền nhỏ đi");
            StringAssert.Contains("v.ShownBombCountdown", a);
            StringAssert.Contains("HardLevelBanner.FitToCanvas(vignette)", a, "viền phủ cả màn hình");
            StringAssert.Contains("eventPlayer.IsPlaying", a, "không rung lá khi đang chạy hoạt ảnh lượt");
            string pulse = Src("Scripts/View/Cards/BombPulse.cs");
            StringAssert.Contains("CD ≤ 3: 1,6; CD 1: 2,6", pulse);

            string b1 = Src("Scripts/Editor/Builders/VelvetB1Builder.cs");
            StringAssert.Contains("BuildBombAlarm(frame); // Docs 132", b1);
            Assert.Less(b1.IndexOf("BuildBombAlarm(frame);", StringComparison.Ordinal), b1.IndexOf("BuildHardBanner(frame);", StringComparison.Ordinal),
                "báo bom nằm dưới màn vào màn khó");
            StringAssert.Contains("public static void DuckMusic(float seconds, float db)", Src("Scripts/View/Animation/AudioService.cs"));
        }
    }
}
