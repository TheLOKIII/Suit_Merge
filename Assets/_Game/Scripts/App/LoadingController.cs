using System.Collections;
using SuitMerge.Core.Progress;
using SuitMerge.View.Animation;
using SuitMerge.View.Home;
using SuitMerge.View.Localization;
using SuitMerge.View.Skins;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước K1 (Figma 01): scene đầu tiên khi mở game. Nạp scene Home ở nền; thanh tiến độ chạy theo nhịp tải tự nhiên
    /// (<see cref="LoadingPacing"/>, tối thiểu <see cref="minDuration"/> giây + giữ 100% ngắn) rồi chuyển sang Home / L1.
    /// </summary>
    public class LoadingController : MonoBehaviour
    {
        [SerializeField] private LoadingView view;
        [Tooltip("Thời gian hiện tối thiểu (giây).")]
        [SerializeField] private float minDuration = LoadingPacing.DefaultMinDuration;

        private IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            AudioService.GameplayMusic = false;
            AdService.EnsureInitialized();
            StoreService.EnsureInitialized();
            AnalyticsService.EnsureInitialized();
            AnalyticsService.SetContext("Loading", SaveData.HighestLevelCleared + 1, SaveData.EquippedTheme, SaveData.NoAds);
            GameSkin themeSkin = ThemeRegistry.Get(SaveData.EquippedTheme);
            AppSkinSwap.Apply(themeSkin); // bước H: Loading theo theme đang dùng
            if (view != null && themeSkin != null) view.ApplyTextColor(themeSkin.loadingTextColor); // 08/12: chữ Loading Thủy Mặc nâu mực
            string lastStatusKey = LoadingPacing.StatusKey(0f);
            if (view != null)
            {
                view.SetProgress(0f);
                view.SetStatus(Loc.Get(lastStatusKey));
            }
            yield return null; // vẽ khung đầu (logo, thanh 0%) trước khi nạp
            ThemeMemoryLog.Log("sau Loading"); // Docs 110 · T2.5: so RAM ảnh trước / sau T2

            // Docs 116 (bạn chốt): lần đầu mở game (người chơi mới) vào thẳng L1, các lần sau vào Home
            bool editorPlaytest = false;
#if UNITY_EDITOR
            editorPlaytest = SceneFlow.TryStartEditorPlaytest(); // Level Editor Đợt 3: chơi thử màn đang sửa
#endif
            bool intoLevel = !editorPlaytest && ProgressRules.LaunchIntoLevel(SaveData.LaunchedBefore, SaveData.HighestLevelCleared);
            if (!editorPlaytest) SaveData.LaunchedBefore = true;
            if (intoLevel) SceneFlow.NoteFirstLaunch();
            string scene = intoLevel || editorPlaytest ? SceneFlow.GameScene : SceneFlow.HomeScene;
            if (intoLevel) Debug.Log("[Suit Merge] Người chơi mới → vào thẳng Level 1");

            AsyncOperation op = SceneManager.LoadSceneAsync(scene);
            if (op == null)
            {
                Debug.LogError($"[Suit Merge] Chưa có scene {scene} trong Build Settings — chạy menu Suit Merge › Dựng scene › Dựng lại tất cả.");
                yield break;
            }
            op.allowSceneActivation = false;

            float duration = Mathf.Max(minDuration, LoadingPacing.DefaultMinDuration);
            float t = 0f;
            while (true)
            {
                // Kẹp dt mỗi khung hình để khung đầu lúc khởi tạo không làm thanh nhảy cóc từ 0% lên 25–30%
                t += Mathf.Min(Time.unscaledDeltaTime, LoadingPacing.MaxStepDelta);
                float loaded = Mathf.Clamp01(op.progress / 0.9f); // Unity dừng ở 0.9 khi chờ cho phép kích hoạt
                float paced = LoadingPacing.Evaluate(duration > 0f ? t / duration : 1f);
                float shown = Mathf.Min(loaded, paced);
                if (view != null)
                {
                    view.SetProgress(shown);
                    string key = LoadingPacing.StatusKey(shown);
                    if (key != lastStatusKey)
                    {
                        lastStatusKey = key;
                        view.SetStatus(Loc.Get(key));
                    }
                }
                if (loaded >= 1f && t >= duration) break;
                yield return null;
            }
            if (view != null)
            {
                view.SetProgress(1f);
                view.SetStatus(Loc.Get(LoadingPacing.KeyReady));
            }
            yield return new WaitForSecondsRealtime(LoadingPacing.HoldAtFullSeconds);
            op.allowSceneActivation = true;
        }
    }
}
