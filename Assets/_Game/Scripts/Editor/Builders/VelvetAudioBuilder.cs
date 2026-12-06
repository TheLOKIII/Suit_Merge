using System;
using System.IO;
using System.Text;
using SuitMerge.View.Animation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước Âm thanh (29/11): nối bảng âm v2 Velvet (<c>ArtV4/Data/Velvet/Audio.asset</c>) vào scene Game, kiểm tra bảng âm đủ ô
    /// và cách nhập file âm (hiệu ứng: giải nén sẵn + nạp sẵn; nhạc nền: Streaming). Chạy lại nhiều lần không sao.
    /// </summary>
    public static class VelvetAudioBuilder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string AudioRoot = "Assets/_Game/ArtV4/Audio";
        private const string Title = "Âm thanh v2";
        /// <summary>Bảng âm mặc định của game (bộ v2 Velvet).</summary>
        internal const string AudioThemePath = "Assets/_Game/ArtV4/Data/Velvet/Audio.asset";

        [MenuItem("Suit Merge/Âm thanh/Gắn âm thanh v2 (scene Game)", priority = 40)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog(Title, "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            var log = new StringBuilder("[Âm thanh v2] Gắn âm thanh:\n");
            try
            {
                var player = Object.FindAnyObjectByType<EventPlayer>(FindObjectsInactive.Include);
                if (player == null) throw new Exception("Không tìm thấy EventPlayer trong scene Game.");
                EnsureAudio(player, log);

                AssignSlots(log); // Docs 132: gán mọi ô âm từ file trước khi kiểm thiếu
                var theme = AssetDatabase.LoadAssetAtPath<SfxTheme>(AudioThemePath);
                if (theme == null) throw new Exception("Không thấy " + AudioThemePath);
                int missing = 0;
                foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
                {
                    if (theme.Get(id) != null) continue;
                    missing++;
                    log.AppendLine("  ! Bảng âm thiếu ô " + id + " (âm này sẽ im)");
                }
                if (theme.music == null) { missing++; log.AppendLine("  ! Bảng âm thiếu nhạc nền"); }
                if (missing == 0) log.AppendLine($"  = Bảng âm đủ {Enum.GetValues(typeof(SfxId)).Length} âm + nhạc nền");

                FixImport(log);
                AssignVariants(log);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(log.ToString());
                if (!VelvetPopupKit.Batch)
                    EditorUtility.DisplayDialog(Title, "Đã gắn bộ âm thanh v2 Velvet vào scene Game.\nBấm Play để nghe. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog(Title, "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        /// <summary>Nối bảng âm Velvet v2 vào EventPlayer.</summary>
        internal static void EnsureAudio(EventPlayer player, StringBuilder log)
        {
            var theme = AssetDatabase.LoadAssetAtPath<SfxTheme>(AudioThemePath);
            if (theme == null)
            {
                log.AppendLine("  ! Không thấy " + AudioThemePath + " — game sẽ không có âm thanh");
                return;
            }
            var so = new SerializedObject(player);
            SerializedProperty prop = so.FindProperty("sfxTheme");
            if (prop.objectReferenceValue == theme)
            {
                log.AppendLine("  = Bảng âm Velvet v2 đã nối vào EventPlayer");
                return;
            }
            prop.objectReferenceValue = theme;
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine("  + Nối bảng âm Velvet v2 vào EventPlayer");
        }

        /// <summary>
        /// Docs 132: gán MỌI ô âm của bảng âm 3 theme từ file <c>ArtV4/Audio/&lt;Theme&gt;/&lt;Tên SfxId&gt;.ogg</c> (HeartStep = Heart.ogg).
        /// Trước đây 7 âm vật cản (bom, băng, lá úp, ô ấn) chỉ được gán ở menu "Art v4 › Build asset pack" — không nằm trong
        /// Dựng lại tất cả → ô trống, game phát âm tạm. Không có file thì giữ nguyên ô (không xoá).
        /// </summary>
        internal static void AssignSlots(StringBuilder log)
        {
            foreach (string theme in new[] { "Velvet", "Ink", "Neon" })
            {
                var table = AssetDatabase.LoadAssetAtPath<SfxTheme>("Assets/_Game/ArtV4/Data/" + theme + "/Audio.asset");
                if (table == null) continue;
                int set = 0;
                foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
                {
                    string name = id.ToString();
                    string file = id == SfxId.HeartStep ? "Heart" : name;
                    var field = typeof(SfxTheme).GetField(char.ToLowerInvariant(name[0]) + name.Substring(1));
                    var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioRoot}/{theme}/{file}.ogg");
                    if (field == null || clip == null || ReferenceEquals(field.GetValue(table), clip)) continue;
                    field.SetValue(table, clip);
                    set++;
                }
                if (set > 0) EditorUtility.SetDirty(table);
                log.AppendLine(set > 0 ? $"  + {theme}: gán {set} ô âm từ file" : $"  = {theme}: ô âm đủ");
            }
        }

        /// <summary>
        /// Bước S6: gán biến thể cho bảng âm 3 theme — với mỗi âm, file <c>ArtV4/Audio/&lt;Theme&gt;/&lt;Tên&gt;_2.ogg</c>, <c>_3</c>… (tối đa _9)
        /// thành danh sách biến thể (phát luân phiên ngẫu nhiên). Không có file biến thể = xoá danh sách (giữ 1 bản như cũ).
        /// </summary>
        internal static void AssignVariants(StringBuilder log)
        {
            foreach (string theme in new[] { "Velvet", "Ink", "Neon" })
            {
                var table = AssetDatabase.LoadAssetAtPath<SfxTheme>("Assets/_Game/ArtV4/Data/" + theme + "/Audio.asset");
                if (table == null) continue;
                int sounds = 0, files = 0;
                foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
                {
                    string file = id == SfxId.HeartStep ? "Heart" : id.ToString();
                    var clips = new System.Collections.Generic.List<AudioClip>();
                    for (int k = 2; k <= 9; k++)
                    {
                        var c = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioRoot}/{theme}/{file}_{k}.ogg");
                        if (c != null) clips.Add(c);
                    }
                    table.SetVariants(id, clips.ToArray());
                    if (clips.Count > 0) { sounds++; files += clips.Count; }
                }
                EditorUtility.SetDirty(table);
                log.AppendLine(sounds > 0 ? $"  + {theme}: biến thể cho {sounds} âm ({files} file thêm)" : $"  = {theme}: chưa có biến thể");
            }
        }

        /// <summary>Âm hiệu ứng: Decompress On Load + nạp sẵn (hết trễ lần phát đầu). Nhạc nền (Music.ogg): Streaming.</summary>
        private static void FixImport(StringBuilder log)
        {
            int fixedCount = 0, total = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioRoot }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) continue;
                total++;
                bool music = Path.GetFileNameWithoutExtension(path) == "Music";
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                AudioClipLoadType load = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                bool preload = !music;
                if (settings.loadType == load && settings.preloadAudioData == preload) continue;
                settings.loadType = load;
                settings.preloadAudioData = preload;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
                fixedCount++;
            }
            log.AppendLine(fixedCount == 0
                ? $"  = Cách nhập {total} file âm đã đúng (hiệu ứng nạp sẵn, nhạc nền Streaming)"
                : $"  + Sửa cách nhập {fixedCount}/{total} file âm");
        }
    }
}
