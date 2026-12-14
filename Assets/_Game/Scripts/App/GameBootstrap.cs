using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Progress;
using SuitMerge.Core.Session;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Board;
using SuitMerge.View.Boosters;
using SuitMerge.View.Hand;
using SuitMerge.View.Hud;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using SuitMerge.View.Skins;
using SuitMerge.View.Tutorial;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.App
{
    /// <summary>
    /// Điều phối màn chơi: nạp config → tạo GameSession → nhận lượt thả từ HandView → gọi Core
    /// → phát animation (EventPlayer) → vẽ lại View từ Core.
    /// Bước 4.5: chơi Endless HOẶC Level; HUD đổi theo chế độ.
    /// Bước K1 (30/11): vào scene Game từ Home (SceneFlow: level N / Endless); về Home = chuyển scene Home;
    /// thắng level → lưu tiến độ + cộng coin; MÀN TIẾP vào thẳng level kế. Bảng chọn level đã chuyển sang Home (chỉ Editor).
    /// Bước C1 (30/11): thua → popup HỒI SINH (1 lần mỗi level / ván Endless) TRƯỚC hiệu ứng thua; xem quảng cáo (giả lập)
    /// → hồi sinh chơi tiếp; BỎ QUA → hiệu ứng thua → màn thua như cũ.
    /// Bước K3b (30/11): màn chơi đổi ảnh + lá + âm theo theme đang dùng; chơi thử theme = 1 ván Vô tận, không kỷ lục,
    /// hết ván (thua / rời ván) → về Cửa hàng + popup "THÍCH THEME NÀY?".
    /// Bước C2 (30/11): hướng dẫn L1 3 bước (Figma 65–67) — lớp tối + vùng sáng + bong bóng, chỉ lần đầu; chơi lại L1 = chơi tự do.
    /// Bước D2 (30/11): thanh booster dùng thật (BoosterController) — Hoàn tác / Đổi lá vẽ lại bàn ngay (hiệu ứng ở D3).
    /// Bước D3 (30/11): hiệu ứng Hoàn tác / Đổi lá; popup MỞ KHÓA booster (sau mở chất / khối đôi) + quà; bàn tay chỉ ô
    /// booster (DÙNG THỬ NGAY, gợi ý L4 lượt 5).
    /// Bước D4 (30/11): Búa = chế độ chọn mục tiêu (Figma 68: băng gợi ý + lớp tối + ô sáng viền, chạm lá → đập); Joker = lá
    /// trên tay thành Joker + băng nhắc "Kéo Joker vào một ô trống" (Figma 69) tới khi đặt.
    /// KHÔNG chứa luật chơi — mọi luật nằm trong Core (GameSession).
    /// </summary>
    public partial class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private TextAsset configJson;
        [SerializeField] private BoardView boardView;
        [SerializeField] private HudView hudView;
        [SerializeField] private HandView handView;
        [SerializeField] private GameOverPopup gameOverPopup;
        [Tooltip("Bỏ trống = không có animation (bàn đổi ngay như bước 2.4).")]
        [SerializeField] private EventPlayer eventPlayer;
        [Tooltip("Nút MENU trên HUD → mở popup tạm dừng.")]
        [SerializeField] private Button menuButton;
        [SerializeField] private PausePopup pausePopup;

        [Header("Level (bước 4.5) — bỏ trống = chỉ chơi Endless như trước")]
        [Tooltip("Data/Levels/level_0xx.json theo thứ tự.")]
        [SerializeField] private TextAsset[] levelFiles;
        [SerializeField] private LevelHudView levelHud;
        [Tooltip("Docs 124: băng chữ MÀN KHÓ! / MÀN RẤT KHÓ! sau màn vào level.")]
        [SerializeField] private HardLevelBanner hardLevelBanner;
        [SerializeField] private HintPointerView hintPointer;
        [SerializeField] private LevelCompletePopup levelCompletePopup;
        [Tooltip("Bước F4: popup HOÀN THÀNH 50 MÀN! sau màn cuối (1 lần).")]
        [SerializeField] private FinishPopup finishPopup;
        [SerializeField] private LevelFailPopup levelFailPopup;
        [SerializeField] private UnlockPopup unlockPopup;
        [Tooltip("Bước E6 — Figma 41–45: giới thiệu vật cản lần đầu gặp.")]
        [SerializeField] private BlockerGuidePopup blockerGuidePopup;
        [SerializeField] private SettingsPopup settingsPopup;
        [Tooltip("Bước B2 (Figma 20): hỏi \"RỜI VÁN?\" khi bấm VỀ HOME trong Tạm dừng. Bỏ trống = về luôn như trước.")]
        [SerializeField] private LeaveConfirmPopup leavePopup;

        [Header("Màn kết quả Velvet (bước B3) — bỏ trống = dùng popup ở trên")]
        [Tooltip("Figma 25 HẾT CHỖ: Level thua vì bàn đầy / khối đôi hết chỗ. Bỏ trống = popup thua chung (levelFailPopup).")]
        [SerializeField] private LevelFailPopup levelNoSpacePopup;
        [Tooltip("Bước E5 — Figma 76 BOM NỔ: Level thua vì bom đếm về 0. Bỏ trống = popup HẾT CHỖ.")]
        [SerializeField] private LevelFailPopup levelBombPopup;
        [Tooltip("Figma 23 KỶ LỤC MỚI!: Endless kết thúc với điểm vượt kỷ lục. Bỏ trống = gameOverPopup.")]
        [SerializeField] private GameOverPopup newBestPopup;

        [Header("Hồi sinh (bước C1, Figma 72–74) — bỏ trống = thua là vào thẳng màn thua như trước")]
        [SerializeField] private RevivePopup revivePopup;

        [Header("Theme màn chơi (bước K3b) — bỏ trống = luôn Velvet như trước")]
        [SerializeField] private GameSkinApplier skinApplier;

        [Header("Hướng dẫn (bước C2, Figma 65–67) — bỏ trống = chữ hướng dẫn hiện ở dòng dưới khay như trước")]
        [SerializeField] private TutorialOverlay tutorialOverlay;

        [Header("Booster (bước D2, Figma 46 / 26 / 27 / 29) — bỏ trống = thanh booster khoá như B1")]
        [SerializeField] private BoosterController boosters;
        [Tooltip("Bước D4 (Figma 68 / 69): băng gợi ý + lớp tối khi chọn mục tiêu Búa / nhắc đặt Joker.")]
        [SerializeField] private BoosterTargetOverlay targetOverlay;

        [Header("Khối đôi (M4.5)")]
        [Tooltip("Popup Figma \"HẾT CHỖ!\" khi khối đôi không còn 2 ô trống kề nhau. Bỏ trống = vào thẳng popup thua.")]
        [SerializeField] private PairNoSpacePopup pairNoSpacePopup;

        [Header("Animation phần 4")]
        [Tooltip("Màn đen chuyển màn (chơi lại / level kế / về bảng chọn). Bỏ trống = đổi màn tức thì như trước.")]
        [SerializeField] private ScreenFader screenFader;

        /// <summary>Android mặc định 30 FPS → animation giật; khoá 60 FPS.</summary>
        private const int TargetFrameRate = 60;

        private GameSession _session;
        private LevelFlow _levels;
        private int _levelIndex = -1; // -1 = Endless
        private Coroutine _turnRoutine;
        private Coroutine _introRoutine; // Animation phần 4: màn vào level / ván Endless
        /// <summary>
        /// Docs 116: đã dựng ván mới nhưng màn vào level CHƯA chạy (StartLevel gọi RefreshAll trước StartIntro) → chưa hiện
        /// lớp hướng dẫn: lúc đó khay tay / HUD còn ở vị trí đầu animation, đo vào là đường kẻ + ô sáng lệch (lỗi L1).
        /// </summary>
        private bool _introPending;
        private CellView _hoverCell;
        private readonly Dictionary<CellPos, PlacementPreview> _previewCache = new Dictionary<CellPos, PlacementPreview>();
        private readonly Queue<Suit> _unlockQueue = new Queue<Suit>();
        private bool _pairUnlockPending; // bước C3: level đầu tiên có Khối đôi → MỞ KHÓA sau các chất
        private readonly Queue<BlockerKind> _blockerGuides = new Queue<BlockerKind>(); // bước E6
        private readonly Queue<BoosterType> _boosterUnlocks = new Queue<BoosterType>(); // bước D3: MỞ KHÓA booster sau cùng
        private bool _boosterModal;              // bước D2: đang mở popup booster (26 / 27 / 29)
        private bool _hammerMode;                // bước D4: đang chọn mục tiêu Búa
        private System.Action _onHammerHit;      // bước D4: trừ lượt Búa khi đập trúng
        private bool _jokerNag;                  // bước D4: lá trên tay là Joker vừa biến → nhắc đặt vào ô trống
        private List<CellPos> _targetCells;      // bước D4: ô sáng viền (mục tiêu Búa / ô trống cho Joker)
        private bool _tutorialOn;                // bước C2: level này còn hiện hướng dẫn
        private int _tutorialDismissedTurn = -1; // lượt đã bấm "Chạm để chơi tiếp"
        private TutorialStep _shownStep;         // bước đang hiện trên lớp hướng dẫn

        public GameSession Session => _session;
        private bool IsLevel => _levelIndex >= 0;
        /// <summary>Bước E: đang chơi màn thử vật cản (menu) — không ghi tiến trình, không cộng coin.</summary>
        private bool IsDevLevel => IsLevel && SceneFlow.DevLevel != null && CurrentLevel.Id == SceneFlow.DevLevel.Id;
        /// <summary>Bước K3b: ván Vô tận chơi thử theme chưa mua.</summary>
        /// <summary>Docs 116: popup thắng / thua có VỀ HOME khi đã qua màn mốc L10 (màn thử vật cản luôn có).</summary>
        private bool HomeAllowed => IsDevLevel || ProgressRules.TutorialDone(SaveData.HighestLevelCleared);

        private static bool IsTrial => SceneFlow.TrialTheme != null;
        private LevelData CurrentLevel => IsLevel ? _levels[_levelIndex] : null;

        private void Awake()
        {
            Application.targetFrameRate = TargetFrameRate;
            _session = new GameSession(LoadConfig());
            _levels = new LevelFlow(levelFiles);
        }

        private void OnEnable()
        {
            handView.CardDragged += OnCardDragged;
            handView.CardDropped += OnCardDropped;
            handView.CardTapped += OnHandTapped;
            if (pairNoSpacePopup != null) pairNoSpacePopup.GiveUpClicked += OnPairGiveUp;
            gameOverPopup.PlayAgainClicked += OnPlayAgain;
            gameOverPopup.HomeClicked += OnHome;
            if (newBestPopup != null)
            {
                newBestPopup.PlayAgainClicked += OnPlayAgain;
                newBestPopup.HomeClicked += OnHome;
            }
            if (menuButton != null) menuButton.onClick.AddListener(OpenPause);
            if (pausePopup != null)
            {
                pausePopup.ResumeClicked += ClosePause;
                pausePopup.RestartClicked += RestartFromPause;
                pausePopup.SettingsClicked += OpenSettings;
                pausePopup.HomeClicked += OnPauseHome;
            }
            if (leavePopup != null)
            {
                leavePopup.StayClicked += OnLeaveStay;
                leavePopup.LeaveClicked += OnLeaveConfirmed;
            }
            if (levelCompletePopup != null)
            {
                levelCompletePopup.ContinueClicked += NextLevel;
                levelCompletePopup.HomeClicked += OnCompleteHome;
            }
            if (finishPopup != null) // bước F4
            {
                finishPopup.EndlessClicked += OnFinishEndless;
                finishPopup.HomeClicked += OnHome;
            }
            if (levelFailPopup != null)
            {
                levelFailPopup.RetryClicked += RetryLevel;
                levelFailPopup.GiveUpClicked += OnHome;
            }
            if (levelBombPopup != null)
            {
                levelBombPopup.RetryClicked += RetryLevel;
                levelBombPopup.GiveUpClicked += OnHome;
            }
            if (levelNoSpacePopup != null)
            {
                levelNoSpacePopup.RetryClicked += RetryLevel;
                levelNoSpacePopup.GiveUpClicked += OnHome;
            }
            if (unlockPopup != null) unlockPopup.Closed += ShowNextUnlock;
            if (blockerGuidePopup != null) blockerGuidePopup.Closed += OnBlockerGuideClosed;
            if (tutorialOverlay != null) tutorialOverlay.Continued += OnTutorialContinue;
            if (revivePopup != null)
            {
                revivePopup.WatchClicked += OnReviveWatch;
                revivePopup.SkipClicked += OnReviveSkip;
            }
            Loc.Changed += OnLanguageChanged;
            if (boosters != null)
            {
                boosters.UnlockClosed += OnBoosterUnlockClosed;
                boosters.PointingChanged += UpdateHint;
            }
            if (targetOverlay != null)
            {
                targetOverlay.BoardTapped += OnHammerTap;
                targetOverlay.Cancelled += CancelHammer;
            }
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            EndMeasurement();
#endif
            handView.CardDragged -= OnCardDragged;
            handView.CardDropped -= OnCardDropped;
            handView.CardTapped -= OnHandTapped;
            if (pairNoSpacePopup != null) pairNoSpacePopup.GiveUpClicked -= OnPairGiveUp;
            gameOverPopup.PlayAgainClicked -= OnPlayAgain;
            gameOverPopup.HomeClicked -= OnHome;
            if (newBestPopup != null)
            {
                newBestPopup.PlayAgainClicked -= OnPlayAgain;
                newBestPopup.HomeClicked -= OnHome;
            }
            if (menuButton != null) menuButton.onClick.RemoveListener(OpenPause);
            if (pausePopup != null)
            {
                pausePopup.ResumeClicked -= ClosePause;
                pausePopup.RestartClicked -= RestartFromPause;
                pausePopup.SettingsClicked -= OpenSettings;
                pausePopup.HomeClicked -= OnPauseHome;
            }
            if (leavePopup != null)
            {
                leavePopup.StayClicked -= OnLeaveStay;
                leavePopup.LeaveClicked -= OnLeaveConfirmed;
            }
            if (levelCompletePopup != null)
            {
                levelCompletePopup.ContinueClicked -= NextLevel;
                levelCompletePopup.HomeClicked -= OnCompleteHome;
            }
            if (finishPopup != null)
            {
                finishPopup.EndlessClicked -= OnFinishEndless;
                finishPopup.HomeClicked -= OnHome;
            }
            if (levelFailPopup != null)
            {
                levelFailPopup.RetryClicked -= RetryLevel;
                levelFailPopup.GiveUpClicked -= OnHome;
            }
            if (levelBombPopup != null)
            {
                levelBombPopup.RetryClicked -= RetryLevel;
                levelBombPopup.GiveUpClicked -= OnHome;
            }
            if (levelNoSpacePopup != null)
            {
                levelNoSpacePopup.RetryClicked -= RetryLevel;
                levelNoSpacePopup.GiveUpClicked -= OnHome;
            }
            if (unlockPopup != null) unlockPopup.Closed -= ShowNextUnlock;
            if (blockerGuidePopup != null) blockerGuidePopup.Closed -= OnBlockerGuideClosed;
            if (tutorialOverlay != null) tutorialOverlay.Continued -= OnTutorialContinue;
            if (revivePopup != null)
            {
                revivePopup.WatchClicked -= OnReviveWatch;
                revivePopup.SkipClicked -= OnReviveSkip;
            }
            Loc.Changed -= OnLanguageChanged;
            if (boosters != null)
            {
                boosters.UnlockClosed -= OnBoosterUnlockClosed;
                boosters.PointingChanged -= UpdateHint;
            }
            if (targetOverlay != null)
            {
                targetOverlay.BoardTapped -= OnHammerTap;
                targetOverlay.Cancelled -= CancelHammer;
            }
            if (screenFader != null) screenFader.Cancel(); // không để màn đen kẹt lại
        }

        private void Start()
        {
            AudioService.GameplayMusic = true; // Docs 112: trong màn chơi nhạc dịu hơn Home (−3 dB, bớt chói)
            hudView.SetCoins(SaveData.Coins);
            // Bước K3b: ảnh + lá + âm theo theme đang dùng (hoặc theme đang chơi thử) — trước khi vẽ bàn / phát nhạc
            GameSkin skin = ThemeRegistry.Get(SceneFlow.TrialTheme ?? SaveData.EquippedTheme);
            if (skinApplier != null) skinApplier.Apply(skin);
            AppSkinSwap.Apply(skin); // bước H: popup + nút trong màn chơi theo theme
            if (boosters != null) boosters.ApplySkin(skin); // bước D2: ô booster đổi ảnh theo trạng thái → tự giữ bộ ảnh theme
            if (targetOverlay != null && skin != null) targetOverlay.SetIcons(skin.boosterIcons); // bước G2: icon băng chọn mục tiêu
            if (IsTrial)
            {
                Debug.Log($"[Suit Merge] Chơi thử theme {SceneFlow.TrialTheme}: 1 ván Vô tận, không tính kỷ lục");
                ThemeMemoryLog.ReleaseAndLog("chơi thử theme"); // Docs 110 · T2.4: nhả theme đang dùng trong lúc chơi thử
            }
            AudioService.PlayMusic(); // Animation phần 5: nhạc nền (Cài đặt NHẠC: TẮT → im)
            // Bước K1: vào theo yêu cầu từ Home. Bấm Play thẳng ở scene Game → level đang chơi theo tiến độ.
            if (SceneFlow.Mode == LaunchMode.Endless || _levels.Count == 0)
            {
                StartNewGame();
                return;
            }
            int id = SceneFlow.LevelId > 0 ? SceneFlow.LevelId : ProgressRules.CurrentLevelId(_levels.Ids, SaveData.HighestLevelCleared);
            int index = SceneFlow.DevLevel != null ? _levels.AddExtra(SceneFlow.DevLevel) : _levels.IndexOf(id); // bước E: màn thử vật cản
            StartLevel(index >= 0 ? index : 0, retry: false);
        }

        // ------------------------------------------------------------------ Endless

        /// <summary>Ván Endless mới với seed ngẫu nhiên (ghi ra Console để tái hiện khi có lỗi).</summary>
        public void StartNewGame()
        {
#if UNITY_EDITOR
            EndMeasurement("Chuyển Vô tận");
#endif
            StopTurn();
            _introPending = true; // Docs 116
            _revivedThisRound = false;
            _levelIndex = -1;
            _tutorialOn = false;

            var seed = (uint)System.Environment.TickCount;
            // Docs 116: khối đôi trong Vô tận chỉ khi đã bấm ĐÃ HIỂU popup KHỐI ĐÔI (L13); chơi thử theme luôn đủ
            bool pairs = IsTrial || ProgressRules.EndlessPairs(SaveData.PairIntroSeen, SaveData.HighestLevelCleared, LevelLoader.PairUnlockLevel);
            _session.StartEndless(seed, pairs);
            SceneFlow.NoteEndless();
            if (!IsTrial)
            {
                AnalyticsService.SetContext("Game", 0, SaveData.EquippedTheme, SaveData.NoAds);
                AnalyticsService.LogEndlessStart();
            }
            Debug.Log($"[Suit Merge] Ván Endless mới — seed {seed}");

            HideAllPopups();
            SetLevelMode(false);
            hudView.BeginEndlessRun(SaveData.EndlessBest); // bước V3: phá kỷ lục → ô KỶ LỤC nháy + "KỶ LỤC MỚI!"
            handView.Interactable = true;
            ClearDragFeedback();
            RefreshAll();
            StartIntro(level: false);
        }

        // ------------------------------------------------------------------ Chuyển màn + màn vào level (Animation phần 4)

        /// <summary>Đổi màn qua màn đen (tối dần → đổi → sáng lại). Chưa có màn đen / đang chuyển → đổi ngay / bỏ qua.</summary>
        private void Transition(System.Action change)
        {
            if (screenFader == null || !isActiveAndEnabled)
            {
                change();
                return;
            }
            if (screenFader.IsRunning) return;
            handView.Interactable = false;
            ClearDragFeedback();
            screenFader.Run(change, this);
        }

        private void OnPlayAgain() => AfterInterstitial(() => Transition(StartNewGame));

        /// <summary>Bước K1: về màn Home (chuyển scene, có màn tối mờ dần).</summary>
        private void OnHome() => AfterInterstitial(GoHome);

        private void AfterInterstitial(System.Action action)
        {
            AdService.TryShowInterstitial(IsDevLevel || IsTrial, IsLevel ? (CurrentLevel?.Id ?? 0) : 0, () =>
            {
                if (this != null) action?.Invoke();
            });
        }

        private void GoHome()
        {
#if UNITY_EDITOR
            EndMeasurement("Về Home");
#endif
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            SceneFlow.GoHome();
        }

        /// <summary>
        /// Màn vào level / ván Endless: khoá tay → EventPlayer diễn (chạm để bỏ qua) → MỞ KHÓA (nếu có) → mở tay + gợi ý.
        /// </summary>
        private void StartIntro(bool level)
        {
            if (_introRoutine != null) StopCoroutine(_introRoutine);
            _introRoutine = null;
            _introPending = false;
            if (eventPlayer == null)
            {
                ShowNextUnlock();
                return;
            }
            _introRoutine = StartCoroutine(IntroRoutine(level));
        }

        private IEnumerator IntroRoutine(bool level)
        {
            handView.Interactable = false;
            if (hintPointer != null) hintPointer.Hide();
            boardView.SetHints(null);
            ShowTutorial(null); // Docs 116: bỏ lớp hướng dẫn cũ (nếu có) — hiện lại SAU màn vào, đo vị trí mới
            yield return eventPlayer.PlayIntro(level);
            // Docs 124: màn KHÓ / RẤT KHÓ → băng chữ cảnh báo trước khi cho chơi
            if (level && hardLevelBanner != null && CurrentLevel != null)
                yield return hardLevelBanner.Play(HardnessRules.Of(CurrentLevel));
            _introRoutine = null;
            if (level && levelHud != null) levelHud.EnsurePanelsVisible(); // bước V1: lưới an toàn khung MÀN / MỤC TIÊU
            handView.Interactable = _session.Status == GameStatus.Playing;
            UpdateHint();
            ShowNextUnlock();
        }

    }
}
