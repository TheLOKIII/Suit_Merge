using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.Core.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>
    /// Level Editor Đợt 3: "Chơi thử ▶" — ghi màn đang sửa vào <see cref="SceneFlow.EditorPlaytestFile"/>, bật cờ, rồi Play từ Loading.
    /// Loading đọc cờ và vào thẳng màn thử (đường DevLevel: không ghi tiến trình, không cộng coin, không QC).
    /// Booster dùng trong lúc chơi thử vẫn bị trừ theo code màn chơi, nên trước khi Play tool chụp lại các khoá lưu
    /// (coin, booster, tiến trình, cờ "đã xem") và TRẢ LẠI nguyên vẹn khi bạn dừng Play — chơi thử không đụng tiến trình (bạn chốt).
    /// </summary>
    [InitializeOnLoad]
    public static class LevelPlaytest
    {
        private const string SnapshotKey = "SuitMerge.LevelEditor.PrefsSnapshot";
        private const string LoadingPath = "Assets/_Game/Scenes/Loading.unity";

        static LevelPlaytest()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        public static void Start(LevelData level)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            File.WriteAllText(SceneFlow.EditorPlaytestFile, LevelWriter.Write(level), new UTF8Encoding(false));
            SessionState.SetString(SnapshotKey, Snapshot(level.Id));
            SessionState.SetBool(SceneFlow.EditorPlaytestFlag, true);

            // Play luôn bắt đầu từ Loading để dịch vụ / theme / âm thanh khởi động như game thật.
            var loading = AssetDatabase.LoadAssetAtPath<SceneAsset>(LoadingPath);
            if (loading == null)
            {
                SessionState.EraseBool(SceneFlow.EditorPlaytestFlag);
                EditorUtility.DisplayDialog("Level Editor", "Không thấy scene Loading: " + LoadingPath, "OK");
                return;
            }
            if (EditorSceneManager.GetActiveScene().path != LoadingPath)
                EditorSceneManager.OpenScene(LoadingPath, OpenSceneMode.Single);
            EditorSceneManager.playModeStartScene = loading;
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode) return;
            SessionState.EraseBool(SceneFlow.EditorPlaytestFlag);
            string snapshot = SessionState.GetString(SnapshotKey, null);
            if (string.IsNullOrEmpty(snapshot)) return;
            SessionState.EraseString(SnapshotKey);
            Restore(snapshot);
            Debug.Log("[Suit Merge] Level Editor: đã trả lại coin / booster / tiến trình như trước khi chơi thử.");
        }

        // ---------- Chụp / trả lại khoá lưu ----------

        /// <summary>Các khoá lưu (PlayerPrefs, số nguyên) có thể đổi trong 1 ván — theo App/SaveData.cs.</summary>
        public static IEnumerable<string> TrackedKeys(int levelId)
        {
            yield return "suitmerge.coins";
            yield return "suitmerge.level.highest_cleared";
            yield return "suitmerge.endless.best";
            yield return "game.launched";
            yield return "game.pair_intro_seen";
            yield return "game.finish_seen";
            yield return "suitmerge.tutorial.seen." + levelId;
            foreach (string b in new[] { "undo", "swap", "hammer", "joker" })
            {
                yield return "suitmerge.booster." + b;
                yield return "suitmerge.booster.unlock_seen." + b;
                yield return "suitmerge.booster.guide_seen." + b;
                yield return "suitmerge.booster.hint_seen." + b;
            }
            foreach (BlockerKind kind in Enum.GetValues(typeof(BlockerKind)))
                yield return "blocker.guide_seen." + kind.ToString().ToLowerInvariant();
        }

        /// <summary>"khoá=giá trị" mỗi dòng; khoá chưa có ghi "khoá=" (trả lại = xoá khoá).</summary>
        private static string Snapshot(int levelId)
        {
            var sb = new StringBuilder();
            foreach (string key in TrackedKeys(levelId))
                sb.Append(key).Append('=').Append(PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key).ToString() : "").Append('\n');
            return sb.ToString();
        }

        private static void Restore(string snapshot)
        {
            foreach (string line in snapshot.Split('\n').Where(l => l.Length > 0))
            {
                int eq = line.LastIndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq), value = line.Substring(eq + 1);
                if (value.Length == 0) PlayerPrefs.DeleteKey(key);
                else if (int.TryParse(value, out int v)) PlayerPrefs.SetInt(key, v);
            }
            PlayerPrefs.Save();
        }
    }
}
