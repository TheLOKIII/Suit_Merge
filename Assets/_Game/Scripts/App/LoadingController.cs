using System.Collections;
using SuitMerge.Core.Progress;
using SuitMerge.View.Animation;
using SuitMerge.View.Home;
using SuitMerge.View.Skins;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước K1 (Figma 01): scene đầu tiên khi mở game. Nạp scene Home ở nền; thanh tiến độ chạy theo việc nạp
    /// nhưng hiện ít nhất <see cref="minDuration"/> giây để logo kịp hiện; xong thì chuyển sang Home.
    /// </summary>
    public class LoadingController : MonoBehaviour
    {
        [SerializeField] private LoadingView view;
        [Tooltip("Thời gian hiện tối thiểu (giây).")]
        [SerializeField] private float minDuration = 1.2f;

        private IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            AudioService.GameplayMusic = false;
            AdService.EnsureInitialized();
            StoreService.EnsureInitialized();
            AnalyticsService.EnsureInitialized();
            AnalyticsService.SetContext("Loading", SaveData.HighestLevelCleared + 1, SaveData.EquippedTheme, SaveData.NoAds);
            AppSkinSwap.Apply(ThemeRegistry.Get(SaveData.EquippedTheme)); // bước H: Loading theo theme đang dùng
            yield return null; // vẽ khung đầu (logo, thanh 0%) trước khi nạp
            ThemeMemoryLog.Log("sau Loading"); // Docs 110 · T2.5: so RAM ảnh trước / sau T2

            // Docs 116 (bạn chốt): lần đầu mở game (người chơi mới) vào thẳng L1, các lần sau vào Home
            bool intoLevel = ProgressRules.LaunchIntoLevel(SaveData.LaunchedBefore, SaveData.HighestLevelCleared);
            SaveData.LaunchedBefore = true;
            if (intoLevel) SceneFlow.NoteFirstLaunch();
            string scene = intoLevel ? SceneFlow.GameScene : SceneFlow.HomeScene;
            if (intoLevel) Debug.Log("[Suit Merge] Người chơi mới → vào thẳng Level 1");

            AsyncOperation op = SceneManager.LoadSceneAsync(scene);
            if (op == null)
            {
                Debug.LogError($"[Suit Merge] Chưa có scene {scene} trong Build Settings — chạy menu Suit Merge › Khung › K1.");
                yield break;
            }
            op.allowSceneActivation = false;

            float t = 0f;
            while (true)
            {
                t += Time.unscaledDeltaTime;
                float loaded = Mathf.Clamp01(op.progress / 0.9f); // Unity dừng ở 0.9 khi chờ cho phép kích hoạt
                float shown = Mathf.Min(loaded, minDuration > 0f ? t / minDuration : 1f);
                if (view != null) view.SetProgress(shown);
                if (loaded >= 1f && t >= minDuration) break;
                yield return null;
            }
            if (view != null) view.SetProgress(1f);
            yield return null;
            op.allowSceneActivation = true;
        }
    }
}
