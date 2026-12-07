using System;
using System.IO;
using System.Text;
using SuitMerge.Core.Config;
using SuitMerge.View.Animation;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước A (01/12) — cân độ to: đo RMS + đỉnh thật của từng file âm trong bảng âm 3 theme, rồi điền bảng
    /// <see cref="SfxTheme.gains"/> để mỗi âm về đúng mức nhóm (UI −24 · thao tác −22 · chính −20 · lớn −18 dBFS RMS,
    /// không để đỉnh vượt trần). Codex giao bộ âm mới → chạy lại menu này là cân xong. Ghi bảng kết quả vào Docs/Playtest.
    /// </summary>
    public static class AudioBalanceMenu
    {
        private static readonly string[] Themes = { "Velvet", "Ink", "Neon" };
        private const string ReportPath = "Assets/_Game/Docs/Playtest/audio-balance.md";

        [MenuItem("Suit Merge/Âm thanh/Cân độ to tự động (3 theme)", priority = 41)]
        public static void BalanceMenu() => Balance(true);

        [MenuItem("Suit Merge/Âm thanh/Đặt lại độ lợi từng âm về 0 dB", priority = 42)]
        public static void ResetGains()
        {
            foreach (string t in Themes)
            {
                SfxTheme theme = Load(t);
                if (theme == null) continue;
                theme.ClearGains();
                EditorUtility.SetDirty(theme);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[Âm thanh] Đã đặt lại độ lợi từng âm về 0 dB (3 theme).");
        }

        private static SfxTheme Load(string t) => AssetDatabase.LoadAssetAtPath<SfxTheme>($"Assets/_Game/Data/Themes/{t}/Audio.asset");

        /// <summary>Đo + điền bảng độ lợi cho 3 theme. Trả về false nếu có lỗi (đã log).</summary>
        public static bool Balance(bool showDialog)
        {
            var log = new StringBuilder("[Âm thanh] Cân độ to tự động:\n");
            var md = new StringBuilder();
            md.AppendLine("# Cân độ to SFX (tự sinh bởi menu Suit Merge › Âm thanh › Cân độ to tự động)");
            md.AppendLine();
            md.AppendLine($"Cập nhật: {DateTime.Now:dd/MM/yyyy HH:mm}. Mức nhóm (RMS cả file): UI −24 · thao tác −22 · chính −20 · lớn −18 dBFS; độ lợi kẹp [{AudioMix.MinGainDb}, +{AudioMix.MaxGainDb}] dB và không để đỉnh vượt trần nhóm.");
            int done = 0, failed = 0;
            try
            {
                foreach (string t in Themes)
                {
                    SfxTheme theme = Load(t);
                    if (theme == null) { log.AppendLine("  ! Không thấy bảng âm " + t); failed++; continue; }
                    md.AppendLine();
                    md.AppendLine($"## {t}");
                    md.AppendLine("| Âm | Nhóm | Dài (s) | RMS (dBFS) | Đỉnh (dBFS) | Độ lợi (dB) | RMS sau cân |");
                    md.AppendLine("|---|---|---|---|---|---|---|");
                    foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
                    {
                        AudioClip clip = theme.Get(id);
                        if (clip == null) { md.AppendLine($"| {id} | — | — | — | — | (thiếu file) | — |"); continue; }
                        if (!TryMeasure(clip, out float rms, out float peak))
                        {
                            log.AppendLine($"  ! {t}/{id}: không đọc được mẫu âm (Load Type phải là Decompress On Load)");
                            failed++;
                            continue;
                        }
                        SfxGroup g = SfxTheme.GroupOf(id);
                        float gain = AudioMix.AutoGainDb(rms, peak, g, SfxTheme.TargetOffsetDb(id)); // bước S6: nhấc / rút lá thấp hơn nhóm 4 dB
                        theme.SetGainDb(id, gain);
                        md.AppendLine($"| {id} | {g} | {clip.length:0.00} | {rms:0.0} | {peak:0.0} | {gain:+0.0;-0.0;0} | {rms + gain:0.0} |");
                        done++;
                    }
                    EditorUtility.SetDirty(theme);
                }
                AssetDatabase.SaveAssets();
                Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
                File.WriteAllText(ReportPath, md.ToString(), new UTF8Encoding(false));
                log.AppendLine($"  = Đã cân {done} âm, lỗi {failed}. Bảng chi tiết: {ReportPath}");
                Debug.Log(log.ToString());
                if (showDialog)
                    EditorUtility.DisplayDialog("Âm thanh", $"Đã cân độ to {done} âm (3 theme){(failed > 0 ? $", {failed} lỗi — xem Console" : "")}.\nChỉnh tay: bảng Audio.asset › Cân độ to từng âm.", "OK");
                return failed == 0;
            }
            catch (Exception e)
            {
                Debug.LogError(log.ToString());
                Debug.LogException(e);
                if (showDialog) EditorUtility.DisplayDialog("Âm thanh", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
                return false;
            }
        }

        private static bool TryMeasure(AudioClip clip, out float rmsDb, out float peakDb)
        {
            rmsDb = peakDb = -120f;
            if (clip.loadState != AudioDataLoadState.Loaded) clip.LoadAudioData();
            var data = new float[clip.samples * clip.channels];
            if (data.Length == 0 || !clip.GetData(data, 0)) return false;
            (rmsDb, peakDb) = AudioMix.Measure(data);
            return true;
        }
    }
}
