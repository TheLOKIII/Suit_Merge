using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bản sửa UI (01/12): bấm Play trong Editor = vào game thật — luôn bắt đầu từ màn Loading (Loading → Home → …),
    /// khi scene đang mở là Loading / Home / Game. Scene khác (Sandbox, scene thử) vẫn Play thẳng như cũ.
    /// Tắt / bật: menu Suit Merge › Play luôn từ Loading (mặc định bật, nhớ theo máy).
    /// </summary>
    [InitializeOnLoad]
    public static class PlayFromLoading
    {
        private const string MenuPath = "Suit Merge/Play luôn từ Loading";
        private const string PrefKey = "SuitMerge.PlayFromLoading";
        private const string LoadingPath = "Assets/_Game/Scenes/Loading.unity";
        private static readonly string[] GameScenes = { "Loading", "Home", "Game" };

        static PlayFromLoading()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefKey, true);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        [MenuItem(MenuPath, priority = 0)]
        private static void Toggle() => Enabled = !Enabled;

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return !EditorApplication.isPlaying;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            EditorSceneManager.playModeStartScene = null;
            if (!Enabled) return;
            Scene active = SceneManager.GetActiveScene();
            if (System.Array.IndexOf(GameScenes, active.name) < 0) return;
            var loading = AssetDatabase.LoadAssetAtPath<SceneAsset>(LoadingPath);
            if (loading != null) EditorSceneManager.playModeStartScene = loading;
        }
    }
}
