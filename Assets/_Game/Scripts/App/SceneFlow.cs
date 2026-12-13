using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SuitMerge.App
{
    /// <summary>Vào màn chơi để làm gì: chơi level hay Endless.</summary>
    public enum LaunchMode
    {
        Level,
        Endless
    }

    /// <summary>
    /// Bước K1 (30/11): chuyển giữa 3 scene Loading → Home → Game, có màn tối mờ dần.
    /// Ghi nhớ yêu cầu "vào level N / Endless" cho scene Game đọc lúc khởi động.
    /// Bấm Play thẳng ở scene Game (chưa có yêu cầu) → vào level đang chơi theo tiến độ.
    /// Lớp chạy sống suốt game (DontDestroyOnLoad) tự tạo khi cần — không phải đặt vào scene nào.
    /// </summary>
    public static class SceneFlow
    {
        public const string LoadingScene = "Loading";
        public const string HomeScene = "Home";
        public const string GameScene = "Game";

        /// <summary>Thời gian tối dần / sáng lại (giây thực).</summary>
        private const float FadeTime = 0.25f;

        public static LaunchMode Mode { get; private set; } = LaunchMode.Level;
        /// <summary>Level được yêu cầu; 0 = level đang chơi theo tiến độ.</summary>
        public static int LevelId { get; private set; }

        private static Host _host;

        /// <summary>Đang chuyển scene (các nút nên bỏ qua lần bấm thứ hai).</summary>
        public static bool IsBusy => _host != null && _host.Busy;

        public static void PlayLevel(int levelId)
        {
            Mode = LaunchMode.Level;
            LevelId = levelId;
            TrialTheme = null;
            DevLevel = null;
            Load(GameScene);
        }

        /// <summary>Docs 116: Loading vào thẳng màn chơi (người chơi mới) — chỉ ghi yêu cầu "level theo tiến độ", Loading tự nạp scene.</summary>
        public static void NoteFirstLaunch()
        {
            Mode = LaunchMode.Level;
            LevelId = 0;
            TrialTheme = null;
            DevLevel = null;
        }

        public static void PlayEndless()
        {
            Mode = LaunchMode.Endless;
            LevelId = 0;
            TrialTheme = null;
            DevLevel = null;
            Load(GameScene);
        }

        public static void GoHome()
        {
            DevLevel = null;
            Load(HomeScene);
        }

        /// <summary>
        /// Bước E: level thử vật cản (menu Suit Merge › Vật cản (thử)) — chưa nằm trong danh sách level chính (bước F),
        /// không ghi tiến trình, không cộng coin. null = không phải màn thử.
        /// </summary>
        public static SuitMerge.Core.Level.LevelData DevLevel { get; private set; }

        public static void PlayDevLevel(SuitMerge.Core.Level.LevelData level)
        {
            Mode = LaunchMode.Level;
            LevelId = level.Id;
            TrialTheme = null;
            DevLevel = level;
            Load(GameScene);
        }

#if UNITY_EDITOR
        // ------------------------------------------------------------------ Level Editor Đợt 3: chơi thử màn đang sửa

        /// <summary>Cờ do Level Editor bật trước khi Play (SessionState sống qua lần nạp lại script khi vào Play).</summary>
        public const string EditorPlaytestFlag = "SuitMerge.LevelEditor.PlaytestPending";
        /// <summary>File màn đang sửa, Level Editor ghi trước khi Play (trong Library — không vào Assets, không vào git).</summary>
        public const string EditorPlaytestFile = "Library/SuitMerge_LevelTest.json";

        /// <summary>
        /// Chỉ trong Editor: Level Editor vừa bấm "Chơi thử" → nạp màn từ <see cref="EditorPlaytestFile"/> làm màn thử
        /// (đường DevLevel có sẵn: không ghi tiến trình, không cộng coin, không QC). Đọc 1 lần rồi xoá cờ.
        /// Trả true nếu có màn thử — Loading sẽ vào thẳng scene Game.
        /// </summary>
        public static bool TryStartEditorPlaytest()
        {
            if (!UnityEditor.SessionState.GetBool(EditorPlaytestFlag, false)) return false;
            UnityEditor.SessionState.EraseBool(EditorPlaytestFlag);
            if (!System.IO.File.Exists(EditorPlaytestFile)) return false;
            var result = SuitMerge.Core.Level.LevelLoader.Load(System.IO.File.ReadAllText(EditorPlaytestFile), "level_test");
            if (!result.Ok)
            {
                Debug.LogError("[Suit Merge] Chơi thử: màn lỗi — " + string.Join("; ", result.Errors));
                return false;
            }
            Mode = LaunchMode.Level;
            LevelId = result.Level.Id;
            TrialTheme = null;
            DevLevel = result.Level;
            Debug.Log($"[Suit Merge] Chơi thử màn {result.Level.Id} từ Level Editor (không ghi tiến trình).");
            return true;
        }
#endif

        // ------------------------------------------------------------------ Bước K3b: chơi thử theme

        /// <summary>Theme đang chơi thử (1 ván Vô tận, không thưởng, không kỷ lục); null = không chơi thử.</summary>
        public static string TrialTheme { get; private set; }

        /// <summary>Ván chơi thử vừa xong → Home mở Cửa hàng + popup "THÍCH THEME NÀY?" cho theme này (đọc 1 lần).</summary>
        private static string _trialEnded;

        public static void PlayTrial(string themeId)
        {
            Mode = LaunchMode.Endless;
            LevelId = 0;
            TrialTheme = themeId;
            Load(GameScene);
        }

        /// <summary>Hết ván chơi thử (thua / rời ván) → về Home.</summary>
        public static void EndTrial()
        {
            _trialEnded = TrialTheme;
            TrialTheme = null;
            Load(HomeScene);
        }

        /// <summary>Home đọc: vừa chơi thử theme nào (null = không) — đọc xong thì xoá.</summary>
        public static string ConsumeTrialEnded()
        {
            string id = _trialEnded;
            _trialEnded = null;
            return id;
        }

        // ------------------------------------------------------------------ Bước D2: thiếu coin mua booster → Cửa hàng

        private static bool _shopCoinsRequested;

        /// <summary>Bỏ ván để mua coin (popup 29 MUA COIN) → Home mở tab Cửa hàng, cuộn tới mục Coin.</summary>
        public static void GoShopCoins()
        {
            _shopCoinsRequested = true;
            Load(HomeScene);
        }

        /// <summary>Home đọc: vừa bỏ ván để mua coin không — đọc xong thì xoá.</summary>
        public static bool ConsumeShopCoins()
        {
            bool requested = _shopCoinsRequested;
            _shopCoinsRequested = false;
            return requested;
        }

        /// <summary>Scene Game ghi lại level đang chơi (MÀN TIẾP chạy trong scene, không qua Home).</summary>
        public static void NoteLevel(int levelId)
        {
            Mode = LaunchMode.Level;
            LevelId = levelId;
        }

        public static void NoteEndless()
        {
            Mode = LaunchMode.Endless;
            LevelId = 0;
        }

        private static void Load(string scene)
        {
            if (IsBusy) return;
            EnsureHost().Load(scene);
        }

        private static Host EnsureHost()
        {
            if (_host != null) return _host;
            var go = new GameObject("SceneFlow");
            Object.DontDestroyOnLoad(go);
            _host = go.AddComponent<Host>();
            _host.Build();
            return _host;
        }

        /// <summary>Canvas riêng nằm trên mọi thứ: tấm đen mờ dần + chặn chạm trong lúc chuyển.</summary>
        private sealed class Host : MonoBehaviour
        {
            private CanvasGroup _group;
            public bool Busy { get; private set; }

            public void Build()
            {
                var canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 1000;
                gameObject.AddComponent<GraphicRaycaster>();
                _group = gameObject.AddComponent<CanvasGroup>();
                _group.alpha = 0f;
                _group.blocksRaycasts = false;

                var black = new GameObject("Đen", typeof(RectTransform));
                black.transform.SetParent(transform, false);
                var rt = (RectTransform)black.transform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                var img = black.AddComponent<Image>();
                img.color = new Color32(0x14, 0x06, 0x22, 0xFF); // tím đen như nền Velvet
            }

            public void Load(string scene) => StartCoroutine(Run(scene));

            private IEnumerator Run(string scene)
            {
                Busy = true;
                _group.blocksRaycasts = true;
                yield return Fade(0f, 1f);
                AsyncOperation op = SceneManager.LoadSceneAsync(scene);
                if (op == null) Debug.LogError($"[Suit Merge] Không nạp được scene \"{scene}\" — kiểm tra Build Settings (menu K1 tự thêm).");
                else while (!op.isDone) yield return null;
                yield return null; // để scene mới chạy Start + dựng giao diện trước khi sáng lại
                yield return Fade(1f, 0f);
                _group.blocksRaycasts = false;
                Busy = false;
            }

            private IEnumerator Fade(float from, float to)
            {
                for (float t = 0f; t < FadeTime; t += Time.unscaledDeltaTime)
                {
                    _group.alpha = Mathf.Lerp(from, to, t / FadeTime);
                    yield return null;
                }
                _group.alpha = to;
            }
        }
    }
}
