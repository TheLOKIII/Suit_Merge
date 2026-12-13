using System;
using System.Collections.Generic;
using System.Linq;
using SuitMerge.App;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>
    /// Level Editor Đợt 3 (bạn chốt): sau khi tạo màn mới, gắn lại mảng <c>levelFiles</c> của HomeController (scene Home) và
    /// GameBootstrap (scene Game) — CHỈ sửa đúng mảng này, không dựng lại scene. Cách lấy danh sách giống
    /// <c>LoadingHomeBuilder.LevelFiles()</c>: mọi level_*.json nằm thẳng trong Data/Levels, xếp theo tên.
    /// Mở scene → gán → lưu → trả lại các scene bạn đang mở.
    /// </summary>
    public static class LevelListSync
    {
        private const string HomePath = "Assets/_Game/Scenes/Home.unity";
        private const string GamePath = "Assets/_Game/Scenes/Game.unity";

        public static List<TextAsset> LevelFiles() =>
            AssetDatabase.FindAssets("level_ t:TextAsset", new[] { LevelFileStore.Folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith(".json"))
                .Where(p => System.IO.Path.GetDirectoryName(p).Replace('\\', '/') == LevelFileStore.Folder)
                .OrderBy(p => p, StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<TextAsset>)
                .Where(t => t != null)
                .ToList();

        /// <summary>Trả false nếu bạn huỷ (scene đang mở có thay đổi chưa lưu) hoặc lỗi; <paramref name="message"/> mô tả kết quả.</summary>
        public static bool Sync(out string message)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                message = "Đang Play — dừng Play rồi thử lại.";
                return false;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                message = "Chưa cập nhật danh sách màn trong scene (bạn huỷ).";
                return false;
            }

            List<TextAsset> files = LevelFiles();
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                int home = Assign<HomeController>(HomePath, files);
                int game = Assign<GameBootstrap>(GamePath, files);
                message = $"Scene Home + Game: danh sách màn = {files.Count} file (Home {home}, Game {game}).";
                return true;
            }
            catch (Exception e)
            {
                message = "Lỗi cập nhật scene: " + e.Message;
                Debug.LogException(e);
                return false;
            }
            finally
            {
                if (setup != null && setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup);
            }
        }

        private static int Assign<T>(string scenePath, List<TextAsset> files) where T : Object
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            T target = Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
            if (target == null) throw new InvalidOperationException($"Scene {scenePath} không có {typeof(T).Name}.");
            var so = new SerializedObject(target);
            SerializedProperty list = so.FindProperty("levelFiles");
            if (list == null || !list.isArray) throw new InvalidOperationException($"{typeof(T).Name} không có mảng levelFiles.");
            list.arraySize = files.Count;
            for (int i = 0; i < files.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = files[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return files.Count;
        }

    }
}
