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
    public class GameBootstrap : MonoBehaviour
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

        // ------------------------------------------------------------------ Level (bước 4.5)

        /// <summary>Bắt đầu level thứ <paramref name="index"/>. <paramref name="retry"/> = chơi lại → không hiện lại MỞ KHÓA!.</summary>
        private bool _revivedThisRound;

        private void StartLevel(int index, bool retry)
        {
            StopTurn();
            _introPending = true; // Docs 116
            _revivedThisRound = false;
            LevelData level = _levels[index];
            // Bước C2: hướng dẫn "chỉ lần đầu" đã xem → chơi tự do (bỏ cả ô gợi ý trong deck, dãy lá giữ nguyên)
            bool tutorialDone = level.TutorialOnce && SaveData.TutorialSeen(level.Id);
            _tutorialOn = level.Tutorial.Count > 0 && !tutorialDone;
            _tutorialDismissedTurn = -1;
            try
            {
                _session.StartLevel(level, hints: !tutorialDone);
            }
            catch (System.NotSupportedException e)
            {
                Debug.LogError($"[Suit Merge] Level {level.Id} chưa chơi được: {e.Message}");
                GoHome();
                return;
            }
            _levelIndex = index;
            SceneFlow.NoteLevel(level.Id);
            if (!IsDevLevel && !IsTrial)
            {
                AnalyticsService.SetContext("Game", level.Id, SaveData.EquippedTheme, SaveData.NoAds);
                AnalyticsService.LogLevelStart(level.Id, HardnessRules.Of(level).ToString(), retry);
            }
            Debug.Log($"[Suit Merge] Level {level.Id}{(retry ? " (chơi lại)" : "")} — {LevelLoader.Summary(level)}");

            HideAllPopups();
            SetLevelMode(true);
            levelHud.Show(level.Id, _session.Goals, _session.CardsLeftInDeck ?? 0);
            levelHud.SetHardness(HardnessRules.Of(level)); // Docs 124: đầu lâu + màu ô MÀN
            handView.Interactable = true;
            ClearDragFeedback();
            RefreshAll();

            _unlockQueue.Clear();
            _pairUnlockPending = !retry && _levels.NewPairs(index);
            _blockerGuides.Clear();
            foreach (BlockerKind k in LevelBlockers.KindsOn(_session.Board)) // bước E6: lần đầu gặp vật cản (cờ lưu)
                if (!SaveData.BlockerGuideSeen(k)) _blockerGuides.Enqueue(k);
            _boosterUnlocks.Clear();
            if (boosters != null) // bước D3: chỉ 1 lần duy nhất (cờ lưu) → không phụ thuộc chơi lại
                foreach (BoosterType b in boosters.PendingUnlocks(level.Id)) _boosterUnlocks.Enqueue(b);
            if (!retry)
                foreach (Suit s in _levels.NewSuits(index)) _unlockQueue.Enqueue(s);
            StartIntro(level: true); // Animation phần 4: MỞ KHÓA hiện SAU màn vào level
        }

        /// <summary>Docs 116: popup KHỐI ĐÔI đang hiện → đóng (ĐÃ HIỂU, nút duy nhất) = đã học khối đôi → Vô tận mới chia khối đôi.</summary>
        private bool _pairPopupOpen;

        private void ShowNextUnlock()
        {
            if (_pairPopupOpen)
            {
                _pairPopupOpen = false;
                if (!IsDevLevel) SaveData.PairIntroSeen = true;
            }
            int id = CurrentLevel != null ? CurrentLevel.Id : 0;
            if (unlockPopup != null && _unlockQueue.Count > 0)
            {
                unlockPopup.Show(_unlockQueue.Dequeue(), id);
                return;
            }
            if (unlockPopup != null && _pairUnlockPending)
            {
                _pairUnlockPending = false;
                _pairPopupOpen = true;
                unlockPopup.ShowPair(id);
                return;
            }
            if (blockerGuidePopup != null && _blockerGuides.Count > 0) // bước E6 (Figma 41–45)
            {
                handView.Interactable = false;
                ClearDragFeedback();
                blockerGuidePopup.Show(_blockerGuides.Dequeue());
                return;
            }
            if (boosters != null && _boosterUnlocks.Count > 0) // bước D3 (Figma 28)
            {
                handView.Interactable = false;
                ClearDragFeedback();
                boosters.ShowUnlock(_boosterUnlocks.Dequeue(), id);
                return;
            }
        }

        /// <summary>Bước E6: đóng popup giới thiệu vật cản → lưu cờ đã xem → popup kế (nếu còn) / mở tay.</summary>
        private void OnBlockerGuideClosed(BlockerKind kind)
        {
            SaveData.SetBlockerGuideSeen(kind, true);
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null;
            ShowNextUnlock();
        }

        /// <summary>Bước D3: đóng popup MỞ KHÓA booster → popup kế (nếu còn) / mở tay.</summary>
        private void OnBoosterUnlockClosed(BoosterType type, bool tryNow)
        {
            if (_boosterUnlocks.Count > 0)
            {
                ShowNextUnlock();
                return;
            }
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null;
            UpdateHint();
        }

        private void RetryLevel()
        {
            if (IsLevel) AfterInterstitial(() => Transition(() => StartLevel(_levelIndex, retry: true)));
        }

        /// <summary>Bước K1: MÀN TIẾP vào thẳng level kế (hết level → về Home).</summary>
        private void NextLevel()
        {
            if (TryShowFinish()) return; // bước F4: qua màn cuối lần đầu → popup hoàn thành
            if (IsLevel && _levels.HasNext(_levelIndex)) AfterInterstitial(() => Transition(() => StartLevel(_levelIndex + 1, retry: false)));
            else AfterInterstitial(GoHome);
        }

        // ------------------------------------------------------------------ Bước F4: hoàn thành màn cuối

        private bool _pendingFinish;

        /// <summary>VỀ HOME ở popup thắng: qua màn cuối lần đầu thì hiện popup hoàn thành trước.</summary>
        private void OnCompleteHome()
        {
            if (TryShowFinish()) return;
            AfterInterstitial(GoHome);
        }

        private bool TryShowFinish()
        {
            if (!_pendingFinish || finishPopup == null) return false;
            _pendingFinish = false;
            SaveData.FinishSeen = true;
            levelCompletePopup.HideImmediate();
            finishPopup.Show(CurrentLevel?.Id ?? _levels.Count);
            return true;
        }

        private void OnFinishEndless()
        {
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            SceneFlow.PlayEndless();
        }

        /// <summary>Menu thử (Editor): hiện ngay popup hoàn thành.</summary>
        public void DevShowFinish()
        {
            if (finishPopup == null)
            {
                Debug.LogWarning("[Suit Merge] Chưa dựng popup hoàn thành — chạy Velvet › F4 hoặc Dựng lại tất cả.");
                return;
            }
            finishPopup.Show(_levels != null ? _levels.Count : 50);
        }

        private void SetLevelMode(bool level)
        {
            hudView.SetEndlessElementsVisible(!level);
            if (levelHud != null) levelHud.SetVisible(level);
            if (!level)
            {
                boardView.SetHints(null);
                if (hintPointer != null)
                {
                    hintPointer.Hide();
                    hintPointer.SetCaption(null);
                }
            }
        }

        // ------------------------------------------------------------------ Tạm dừng (MENU)

        /// <summary>Mở popup tạm dừng. Bỏ qua khi đang phát animation một lượt hoặc ván đã kết thúc.</summary>
        private void OpenPause()
        {
            if (pausePopup == null || pausePopup.IsShown || !_session.IsStarted) return;
            if (_turnRoutine != null || _introRoutine != null || _session.Status != GameStatus.Playing) return;
            if (screenFader != null && screenFader.IsRunning) return;
            handView.Interactable = false;
            ClearDragFeedback();
            if (hintPointer != null) hintPointer.Hide();
            ShowPausePopup();
        }

        /// <summary>Bước B2: kiểu Level (bàn giữ nguyên) hoặc Endless (điểm / kỷ lục).</summary>
        private void ShowPausePopup() =>
            pausePopup.Show(_session.Score, Mathf.Max(SaveData.EndlessBest, _session.Score), endless: !IsLevel);

        /// <summary>Bước B2: VỀ HOME trong Tạm dừng → hỏi "RỜI VÁN?" trước (không có popup hỏi thì về luôn).</summary>
        private void OnPauseHome()
        {
            if (leavePopup == null)
            {
                HomeFromPause();
                return;
            }
            pausePopup.Hide();
            if (settingsPopup != null) settingsPopup.Hide();
            leavePopup.Show(endless: !IsLevel);
        }

        /// <summary>Ở LẠI → quay về popup Tạm dừng.</summary>
        private void OnLeaveStay()
        {
            leavePopup.Hide();
            if (leavePopup.ForShop) // bước D2: không bỏ ván → chơi tiếp (không quay về Tạm dừng)
            {
                SetBoosterModal(false);
                return;
            }
            ShowPausePopup();
        }

        private void OnLeaveConfirmed()
        {
            leavePopup.Hide();
            if (leavePopup.ForShop)
            {
                LeaveForShop();
                return;
            }
            HomeFromPause();
        }

        private void ClosePause()
        {
            pausePopup.Hide();
            if (settingsPopup != null) settingsPopup.Hide();
            handView.Interactable = _session.Status == GameStatus.Playing;
            UpdateHint();
        }

        /// <summary>Chơi lại từ popup tạm dừng: điểm ván Endless đang chơi VẪN được tính vào kỷ lục (quyết định bước 2.6).</summary>
        private void RestartFromPause()
        {
            if (IsTrial) // bước K3b: chơi thử chỉ 1 ván → CHƠI LẠI cũng là hết lượt thử
            {
                EndTrial();
                return;
            }
            if (IsLevel)
            {
                Transition(() => StartLevel(_levelIndex, retry: true));
                return;
            }
            SubmitEndlessScore("Chơi lại từ MENU");
            Transition(StartNewGame);
        }

        /// <summary>Về Home. Endless: điểm ván đang chơi vẫn tính kỷ lục như Chơi lại.</summary>
        private void HomeFromPause()
        {
            if (IsTrial)
            {
                EndTrial();
                return;
            }
            if (!IsLevel) SubmitEndlessScore("Về màn chính từ MENU");
            GoHome();
        }

        private void OpenSettings()
        {
            if (settingsPopup != null) settingsPopup.Show();
        }

        private void SubmitEndlessScore(string reason)
        {
            int score = _session.Score;
            bool isNewBest = SaveData.SubmitEndlessScore(score);
            Debug.Log($"[Suit Merge] {reason} — điểm {score}, kỷ lục {SaveData.EndlessBest}{(isNewBest ? " (mới!)" : "")}, seed {_session.Seed}");
        }

        private void OnLanguageChanged()
        {
            _shownStep = null; // vẽ lại bong bóng bằng ngôn ngữ mới
            hudView.RefreshLanguage();
            if (!IsLevel || !_session.IsStarted) return;
            levelHud.RefreshLanguage();
            levelHud.Sync(_session.Goals, _session.CardsLeftInDeck ?? 0);
            UpdateHint();
        }

        private void RefreshAll()
        {
            _previewCache.Clear();
            boardView.Render(_session.Board);
            boardView.SetDangerFor(_session.Board, _session.Status == GameStatus.Playing); // Animation phần 3: bàn sắp đầy
            handView.DragTargetSize = boardView.CellSize; // lá kéo co đúng cỡ ô của bàn này
            hudView.SetScore(_session.Score);
            // Kỷ lục chỉ được LƯU khi hết ván; dòng BEST hiển thị số lớn hơn giữa kỷ lục đã lưu và điểm hiện tại
            hudView.SetBest(Mathf.Max(SaveData.EndlessBest, _session.Score));
            hudView.SetNext(_session.NextPiece);
            handView.SetCurrent(_session.CurrentPiece);
            if (IsLevel) levelHud.Sync(_session.Goals, _session.CardsLeftInDeck ?? 0);
            if (_jokerNag && !(_session.CurrentPiece?.First?.IsJoker ?? false)) EndJokerNag(); // bước D4: đã đặt / đổi đi
            else if (_jokerNag) _targetCells = EmptyCells();
            UpdateHint();
            if (boosters != null) boosters.Refresh();
        }

        /// <summary>
        /// Lượt tutorial (Level): viền vàng ô gợi ý + bàn tay chỉ từ lá trên tay tới ô đó + chữ tutorial của lượt.
        /// </summary>
        private void UpdateHint()
        {
            if (!IsLevel || !_session.IsStarted)
            {
                boardView.SetHints(null);
                ShowTutorial(null);
                return;
            }
            Piece piece = _session.CurrentPiece;
            bool playing = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null && !_introPending;
            boardView.SetHints(_targetCells != null ? _targetCells : playing && piece != null && piece.HasHint ? piece.Hint : null);

            TutorialStep step = null;
            if (_tutorialOn)
                foreach (TutorialStep t in CurrentLevel.Tutorial)
                    if (t.Turn == _session.Turn + 1) step = t;
            if (step != null && step.TapToContinue && _tutorialDismissedTurn == _session.Turn) step = null;
            ShowTutorial(playing ? step : null);
            if (hintPointer == null) return;
            // Bước C2: chữ hướng dẫn nằm trong bong bóng; chưa dựng lớp hướng dẫn thì vẫn hiện ở dòng dưới khay như trước
            hintPointer.SetCaption(playing && step != null && tutorialOverlay == null ? step.Text.Get(Loc.Language) : null);

            CellPos? target = piece != null && piece.HasHint ? piece.Hint[0] : step?.HandPointer;
            bool pointing = playing && target.HasValue && handView.Interactable && !handView.IsDragging;
            // Bước D3: không có gợi ý ô bàn → bàn tay chỉ ô booster (DÙNG THỬ NGAY / gợi ý L4)
            BoosterType? booster = boosters != null ? boosters.Pointing : null;
            bool boosterPointing = !pointing && booster.HasValue && playing && handView.Interactable && !handView.IsDragging
                                   && !_boosterModal;
            BoosterType? guiding = boosters != null ? boosters.Guiding : null;
            // Docs 108 (L13): khối đôi tới khác hướng ô gợi ý → bàn tay CHẠM khối trên tay (xoay) trước, đúng hướng mới kéo
            if (pointing && piece != null && piece.IsPair && piece.HasHint && piece.Orientation != piece.HintOrientation)
                hintPointer.ShowTap(handView.HomeCenterWorld);
            else if (pointing) hintPointer.Show(handView.HomeCenterWorld, PointerTargetWorld(piece, target.Value));
            // Docs 104: booster → bàn tay CHẠM ô (trước trượt từ khay lá xuống nên nhìn như kéo lá trên tay)
            else if (boosterPointing) hintPointer.ShowTap(boosters.TileCenterWorld(booster.Value));
            // Docs 104: Búa "dùng thử" → chạm vật cản nên đập (đá trước)
            else if (_hammerMode && guiding == BoosterType.Hammer && _session.SuggestHammerTarget() is CellPos hit)
                hintPointer.ShowTap(boardView.CellCenterWorld(hit));
            // Docs 104: Joker "dùng thử" vừa vào tay → kéo tới ô ghép tốt nhất
            else if (_jokerNag && guiding == BoosterType.Joker && playing && handView.Interactable && !handView.IsDragging && !_boosterModal
                     && _session.SuggestPlacement() is CellPos jokerCell)
                hintPointer.Show(handView.HomeCenterWorld, boardView.CellCenterWorld(jokerCell));
            else hintPointer.Hide();
        }

        /// <summary>
        /// Docs 108 (L12, bạn chốt): sau MỞ KHÓA ĐỔI LÁ, lá KẾ TIẾP là lá hướng dẫn (có ô gợi ý), lá trên tay thì không →
        /// khoá đặt lá trên tay tới khi bấm Đổi (tay chạm ô Đổi), để người chơi thử Đổi rồi kéo lá vừa lên tay vào ô ghép.
        /// </summary>
        private bool SwapGuideLocked =>
            boosters != null && boosters.Guiding == BoosterType.Swap && _session.CurrentPiece != null && !_session.CurrentPiece.HasHint
            && _session.NextPiece != null && _session.NextPiece.HasHint;

        /// <summary>Docs 104: khối đôi có 2 ô gợi ý → kéo tới GIỮA 2 ô (lá cầm ở giữa khối); lá đơn → tâm ô.</summary>
        private Vector3 PointerTargetWorld(Piece piece, CellPos target)
        {
            if (piece != null && piece.IsPair && piece.Hint.Count > 1 && piece.Hint[0] == target)
                return (boardView.CellCenterWorld(piece.Hint[0]) + boardView.CellCenterWorld(piece.Hint[1])) * 0.5f;
            return boardView.CellCenterWorld(target);
        }

        // ------------------------------------------------------------------ Hướng dẫn (bước C2)

        /// <summary>
        /// Hiện / ẩn lớp hướng dẫn cho <paramref name="step"/> (null = ẩn). Vùng sáng trên bàn = khung bao các ô từ FocusFrom tới
        /// FocusTo, lề 8, bo 16 (1 ô: bo 22) như Figma 65–67; khay tay / ô MỤC TIÊU là vùng cố định do bộ dựng đặt.
        /// </summary>
        private void ShowTutorial(TutorialStep step)
        {
            if (tutorialOverlay == null) return;
            if (step == null)
            {
                _shownStep = null;
                if (tutorialOverlay.IsShown) tutorialOverlay.Hide();
                return;
            }
            if (step.TapToContinue) handView.Interactable = false; // "Chạm để chơi tiếp": chưa cho kéo lá
            if (ReferenceEquals(step, _shownStep) && tutorialOverlay.IsShown) return;
            _shownStep = step;
            Canvas.ForceUpdateCanvases(); // Docs 116: bố cục (co giãn theo màn, khay vừa vào chỗ) cập nhật xong rồi mới đo

            var holes = new List<TutorialOverlay.Hole>();
            if (step.FocusFrom.HasValue)
            {
                CellView a = boardView.GetCell(step.FocusFrom.Value);
                CellView b = boardView.GetCell(step.FocusTo ?? step.FocusFrom.Value);
                if (a != null && b != null) holes.Add(TutorialOverlay.Hole.Span(a.RectTransform, b.RectTransform, 8f, a == b ? 22f : 16f));
            }

            Vector3? from = null, to = null;
            CellView target = step.Path && step.HandPointer.HasValue ? boardView.GetCell(step.HandPointer.Value) : null;
            if (target != null)
            {
                // Figma 65: từ mép trên lá trên tay tới mép dưới ô đích
                var corners = new Vector3[4];
                target.RectTransform.GetWorldCorners(corners);
                to = (corners[0] + corners[3]) * 0.5f;
                Vector3 up = handView.transform.TransformVector(new Vector3(0f, handView.CardSize * 0.5f, 0f));
                from = handView.HomeCenterWorld + up;
            }

            int index = 0, count = 0;
            foreach (TutorialStep t in CurrentLevel.Tutorial)
            {
                if (!t.HasSpotlight) continue;
                count++;
                if (ReferenceEquals(t, step)) index = count;
            }
            string counter = step.HasSpotlight && count > 1 ? Loc.Format("tutorial.step", index, count) : null;
            tutorialOverlay.Show(step.Text.Get(Loc.Language), holes, step.FocusHand, step.FocusGoal, from, to, counter, step.TapToContinue);
        }

        /// <summary>"Chạm để chơi tiếp" → tắt bước, mở tay; xong bước cuối của hướng dẫn "chỉ lần đầu" → lưu đã xem.</summary>
        private void OnTutorialContinue()
        {
            if (!IsLevel || !_session.IsStarted) return;
            _tutorialDismissedTurn = _session.Turn;
            LevelData level = CurrentLevel;
            bool later = false;
            foreach (TutorialStep t in level.Tutorial)
                if (t.Turn > _session.Turn + 1) later = true;
            if (level.TutorialOnce && !later)
            {
                SaveData.SetTutorialSeen(level.Id, true);
                AnalyticsService.LogTutorialComplete(level.Id);
                Debug.Log($"[Suit Merge] Đã xem xong hướng dẫn L{level.Id} — lần sau chơi tự do");
            }
            ShowTutorial(null);
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null;
            UpdateHint();
        }

        // ------------------------------------------------------------------ Kéo-thả

        private void OnCardDragged(Vector2 cardCenter)
        {
            if (hintPointer != null) hintPointer.Hide();

            CellView hover = null;
            PlacementPreview preview = null;
            if (_turnRoutine == null
                && _session.Status == GameStatus.Playing
                && boardView.TryGetCellAt(cardCenter, out CellView cell))
            {
                hover = cell;
                preview = GetPreview(cell.Pos);
            }

            if (hover == _hoverCell) return;
            _hoverCell = hover;
            bool valid = preview != null && preview.Valid;
            // M4.5: khối đôi → ô dưới lá ① + ô của lá ② (theo hướng khối) cùng sáng / cùng báo không thả được
            CellView second = SecondCellOf(hover);
            boardView.SetHighlight(valid ? hover : null, valid ? second : null);
            // Bước 4.5: ô không thả được (có lá / khóa / không phải ô gợi ý) → overlay Invalid
            boardView.SetInvalid(hover != null && !valid ? hover : null, hover != null && !valid ? second : null);
            // Xem trước: chỉ làm sáng NHÓM ĐẦU TIÊN sẽ merge với lá đang kéo (quyết định bước 2.5)
            if (!valid) preview = null;
            boardView.SetPreview(preview?.FirstGroupCells);
            // Bước 1.4 — hiệu ứng chất của bước merge đầu: icon chất sáng lên, ♠ tô đỏ 3×3, ♣ tô xanh ô sinh lá
            boardView.SetZones(DangerCells(preview), preview?.ClubSpawnCell);
            // Bước E4: hiệu ứng đến từ ô ấn → ô ấn sáng (icon chất trên tay không sáng vì không phải chất của lá)
            boardView.SetSigilPreview(preview?.SigilCell);
            handView.SetSuitHighlight(preview != null && preview.FirstEffectSuit != Suit.None && !preview.SigilCell.HasValue);
        }

        /// <summary>
        /// Vùng ♠ tô đỏ khi kéo: vùng 3×3 TRỪ các lá của nhóm merge (chúng bị merge chứ không bị ♠ xóa,
        /// giữ viền vàng cho rõ).
        /// </summary>
        private static List<CellPos> DangerCells(PlacementPreview preview)
        {
            if (preview == null || preview.SpadeArea.Count == 0) return null;
            var cells = new List<CellPos>(preview.SpadeArea);
            foreach (CellPos p in preview.FirstGroupCells) cells.Remove(p);
            return cells;
        }

        private PlacementPreview GetPreview(CellPos pos)
        {
            if (!_previewCache.TryGetValue(pos, out PlacementPreview preview))
            {
                preview = _session.PreviewPiece(pos);
                _previewCache[pos] = preview;
            }
            return preview;
        }

        private void OnCardDropped(Vector2 cardCenter)
        {
            ClearDragFeedback();
            if (_turnRoutine != null || _session.Status != GameStatus.Playing) return;
            if (!boardView.TryGetCellAt(cardCenter, out CellView cell)) // thả ngoài bàn → lá bay về tay + lắc (Animation phần 2)
            {
                UpdateHint();
                return;
            }

            if (SwapGuideLocked) // Docs 108 (L12): đang dạy Đổi — lá trên tay chưa được đặt, phải bấm Đổi trước
            {
                AudioService.Play(SfxId.BoosterDenied);
                UpdateHint();
                return;
            }
            TurnResult result = _session.PlacePiece(cell.Pos);
            if (!result.Accepted) // ô có lá / ô khóa / không phải ô gợi ý → lá bay về tay + lắc (Animation phần 2)
            {
                UpdateHint();
                return;
            }
            handView.ClaimDrop(); // Animation phần 2: lá đứng yên chỗ thả → EventPlayer cho trượt vào ô
            if (boosters != null) boosters.OnTurnPlayed(); // bước D3: gợi ý 1 lượt (L4) tắt khi đặt lá
            ShowTutorial(null);   // bước C2: đặt xong → tắt lớp hướng dẫn trong lúc diễn lượt

            if (eventPlayer != null) _turnRoutine = StartCoroutine(PlayTurn(result));
            else
            {
                RefreshAll();
                if (!TryOfferRevive()) AfterTurnEnded();
            }
        }

        /// <summary>Khoá tay → phát animation → vẽ lại từ Core → thắng / thua thì chờ rồi hiện popup, không thì mở khoá.</summary>
        private IEnumerator PlayTurn(TurnResult result)
        {
            handView.Interactable = false;
            boardView.SetHints(null);
            int savedBest = SaveData.EndlessBest;
            yield return eventPlayer.Play(result.Events, savedBest);
            _turnRoutine = null;
            RefreshAll();

            if (_session.Status != GameStatus.Playing)
            {
                yield return new WaitForSeconds(eventPlayer.GameOverDelay);
                if (TryOfferRevive()) yield break; // bước C1: hỏi hồi sinh trước, chưa diễn hiệu ứng thua
                // Animation phần 4: HOÀN THÀNH! + pháo giấy / các lá rung + bàn tối dần — rồi mới hiện popup
                if (_session.Status == GameStatus.Won) yield return eventPlayer.PlayWin();
                else yield return eventPlayer.PlayLose();
                AfterTurnEnded();
            }
            else
            {
                handView.Interactable = true;
                TryUndoHint();
                UpdateHint();
            }
        }

        /// <summary>
        /// Bước D3 — gợi ý Hoàn tác (spec 12.4: L4 lượt 5): lần chơi đầu L4, tới lượt 5 → bong bóng "Đặt nhầm? …" + bàn tay
        /// chỉ ô Hoàn tác (tắt khi đặt lá tiếp / bấm ô). Chỉ khi Hoàn tác đang dùng được.
        /// </summary>
        private void TryUndoHint()
        {
            const BoosterType undo = BoosterType.Undo;
            if (boosters == null || !IsLevel || CurrentLevel.Id != ShopCatalog.BoosterUnlockLevel(undo)) return;
            if (_session.Turn != 4 || SaveData.BoosterHintSeen(undo) || _session.CanUse(undo) != BoosterDenyReason.None) return;
            SaveData.SetBoosterHintSeen(undo, true);
            boosters.ShowHint(undo, Loc.Get("booster.hint_undo"));
        }

        /// <summary>Ván kết thúc sau lượt vừa rồi: Level → popup Hoàn thành / Hết lá; Endless → Game Over như cũ.</summary>
        private void AfterTurnEnded()
        {
            if (_session.Status == GameStatus.Playing) return;
            handView.Interactable = false;
            // M4.5: hết chỗ cho khối đôi → popup HẾT CHỖ! trước (M5 thêm nút Swap / Hammer cứu); bỏ cuộc mới tới popup thua
            if (_session.Status == GameStatus.Lost && _session.LoseReason == LoseReason.NoSpaceForPair && pairNoSpacePopup != null)
            {
                Debug.Log($"[Suit Merge] Hết chỗ cho khối đôi {_session.CurrentPiece} — điểm {_session.Score}");
                pairNoSpacePopup.Show(_session.CurrentPiece);
                return;
            }
            if (!IsLevel)
            {
                AdService.RecordRoundFinished(IsDevLevel || IsTrial, 0);
                HandleGameOver();
                return;
            }

            LevelData level = CurrentLevel;
            AdService.RecordRoundFinished(IsDevLevel || IsTrial, level.Id);
            if (_session.Status == GameStatus.Won)
            {
                // Bước K1: lưu tiến độ (mở level kế) + cộng coin thưởng. Bước E: màn thử vật cản thì không.
                int coins = IsDevLevel ? 0 : ProgressRules.RewardCoins(level.Reward, HardnessRules.Of(level)); // Docs 124: KHÓ ×2, RẤT KHÓ ×3
                if (!IsDevLevel)
                {
                    SaveData.HighestLevelCleared = ProgressRules.AfterWin(SaveData.HighestLevelCleared, level.Id);
                    SaveData.AddCoins(coins);
                }
                hudView.SetCoins(SaveData.Coins);
                if (!IsDevLevel && !IsTrial)
                    AnalyticsService.LogLevelComplete(level.Id, HardnessRules.Of(level).ToString(), _session.Score, _session.Turn, _revivedThisRound);
                Debug.Log($"[Suit Merge] Level {level.Id} THẮNG — điểm {_session.Score}, lượt {_session.Turn}, +{coins} coin (tổng {SaveData.Coins})");
                _pendingFinish = !IsDevLevel && !_levels.HasNext(_levelIndex) && !SaveData.FinishSeen; // bước F4
                // Docs 116: người chơi mới chưa qua L10 → chỉ MÀN TIẾP THEO (vẫn về Home được qua Tạm dừng)
                levelCompletePopup.Show(level.Id, _session.Score, coins, HomeAllowed);
            }
            else
            {
                if (!IsDevLevel && !IsTrial)
                    AnalyticsService.LogLevelFail(level.Id, HardnessRules.Of(level).ToString(), _session.LoseReason.ToString(), _session.Score, _session.Turn, _revivedThisRound);
                Debug.Log($"[Suit Merge] Level {level.Id} THUA ({_session.LoseReason}) — điểm {_session.Score}");
                ShowLevelFail();
            }
        }

        // ------------------------------------------------------------------ Booster (bước D2)

        /// <summary>Level / Vô tận / chơi thử theme (quyết định mở booster).</summary>
        public BoosterContext BoosterContext => IsTrial ? BoosterContext.Trial : IsLevel ? BoosterContext.Level : BoosterContext.Endless;

        /// <summary>Level đang chơi (0 = Vô tận).</summary>
        public int LevelId => CurrentLevel?.Id ?? 0;

        /// <summary>Đang chờ người chơi (không diễn lượt / màn vào / popup / kéo lá) → bấm ô booster được.</summary>
        public bool BoostersIdle =>
            _session.IsStarted && _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null
            && handView.Interactable && !handView.IsDragging && !_boosterModal && !_hammerMode
            && (screenFader == null || !screenFader.IsRunning);

        /// <summary>Popup booster mở / đóng: khoá / mở tay kéo lá.</summary>
        public void SetBoosterModal(bool open)
        {
            _boosterModal = open;
            if (open)
            {
                handView.Interactable = false;
                ClearDragFeedback();
                if (hintPointer != null) hintPointer.Hide();
                return;
            }
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null;
            UpdateHint();
        }

        public void RefreshCoins() => hudView.SetCoins(SaveData.Coins);

        /// <summary>
        /// Dùng booster qua Core (D2: Hoàn tác, Đổi lá) rồi vẽ lại bàn / tay / KẾ TIẾP / HUD / mục tiêu / bộ bài.
        /// Trả false nếu Core từ chối (không trừ lượt). Hiệu ứng riêng của từng booster: bước D3 / D4.
        /// </summary>
        public bool UseBooster(BoosterType type)
        {
            Core.Model.Board boardBefore = _session.Board.Clone();
            Piece handBefore = _session.CurrentPiece?.Clone();
            BoosterUsedEvent used = null;
            switch (type)
            {
                case BoosterType.Undo: used = _session.UseUndo(); break;
                case BoosterType.Swap: used = _session.UseSwap(); break;
                case BoosterType.Joker: used = _session.UseJoker(); break;
            }
            if (used == null) return false;
            AnalyticsService.LogBoosterUse(type.ToString(), LevelId);
            Debug.Log($"[Suit Merge] Booster — {used}");
            ClearDragFeedback();
            _previewCache.Clear();
            if (eventPlayer == null)
            {
                AudioService.Play(type == BoosterType.Undo ? SfxId.BoosterUndo : SfxId.BoosterSwap);
                RefreshAll();
                return true;
            }
            StopTurn();
            _turnRoutine = StartCoroutine(BoosterRoutine(used, boardBefore, handBefore));
            return true;
        }

        /// <summary>Bước D3: khoá tay → hiệu ứng Hoàn tác / Đổi lá → vẽ lại từ Core → mở tay.</summary>
        private IEnumerator BoosterRoutine(BoosterUsedEvent used, Core.Model.Board boardBefore, Piece handBefore)
        {
            handView.Interactable = false;
            if (hintPointer != null) hintPointer.Hide();
            boardView.SetHints(null);
            ShowTutorial(null);
            if (used is UndoEvent undo)
                yield return eventPlayer.PlayUndo(undo, boardBefore, _session.Board, handBefore,
                    _session.CardsLeftInDeck ?? -1, SaveData.EndlessBest);
            else if (used is SwapEvent swap)
                yield return eventPlayer.PlaySwap(swap, handBefore);
            else if (used is JokerEvent joker)
                yield return eventPlayer.PlayJoker(joker);
            else if (used is HammerEvent hammer)
            {
                yield return eventPlayer.PlayHammer(hammer);
                // Bước E2 / E3: Búa lật Lá úp / phá Băng → lật / tan + merge nối tiếp (nếu có) + mục tiêu, phát như 1 lượt
                if (hammer.FollowUp.Count > 0) yield return eventPlayer.Play(hammer.FollowUp, SaveData.EndlessBest);
            }
            _turnRoutine = null;
            if (used is JokerEvent) BeginJokerNag();
            RefreshAll();
            if (used is HammerEvent h && h.Won) // bước E1 / E2: Búa phá viên đá / lật lá úp cuối của mục tiêu → thắng
            {
                handView.Interactable = false;
                yield return new WaitForSeconds(eventPlayer.GameOverDelay);
                yield return eventPlayer.PlayWin();
                AfterTurnEnded();
                yield break;
            }
            handView.Interactable = _session.Status == GameStatus.Playing && !_boosterModal;
            UpdateHint();
        }

        // ------------------------------------------------------------------ Bước D4: Búa chọn mục tiêu · Joker nhắc đặt

        public bool InHammerMode => _hammerMode;

        /// <summary>Vào chế độ chọn mục tiêu Búa (Figma 68). <paramref name="onHit"/> = trừ lượt khi đập trúng.</summary>
        public bool BeginHammer(System.Action onHit)
        {
            if (!BoostersIdle || _session.CanUse(BoosterType.Hammer) != BoosterDenyReason.None) return false;
            _hammerMode = true;
            _onHammerHit = onHit;
            _targetCells = new List<CellPos>();
            foreach (CellPos p in _session.Board.AllPositions())
                if (_session.CanUse(BoosterType.Hammer, p) == BoosterDenyReason.None) _targetCells.Add(p);
            handView.Interactable = false;
            ClearDragFeedback();
            if (hintPointer != null) hintPointer.Hide();
            ShowTutorial(null);
            if (targetOverlay != null) targetOverlay.Show(BoosterType.Hammer, Loc.Get("booster.target_hammer"), choose: true);
            if (boosters != null)
            {
                boosters.SetSelected(BoosterType.Hammer);
                boosters.RaiseAboveOverlay(BoosterType.Hammer); // Docs 106: bấm lại ô Búa (nổi trên lớp tối) = huỷ
            }
            AudioService.Play(SfxId.BoosterHammerReady, vary: false);
            boardView.SetHints(_targetCells);
            UpdateHint(); // Docs 104: đang hướng dẫn Búa → bàn tay chạm ô cần đập
            return true;
        }

        /// <summary>Bấm lại ô Búa → thoát, không trừ lượt. Docs 106: chạm vùng tối / ô không đập được không huỷ nữa.</summary>
        public void CancelHammer()
        {
            if (!_hammerMode) return;
            EndHammer();
            if (boosters != null && boosters.Guiding == BoosterType.Hammer) boosters.PointAt(BoosterType.Hammer, untilUsed: true); // tay quay lại ô Búa
            handView.Interactable = _session.Status == GameStatus.Playing && _turnRoutine == null && _introRoutine == null && !_boosterModal;
            UpdateHint();
        }

        private void EndHammer()
        {
            if (!_hammerMode && (targetOverlay == null || !targetOverlay.IsShown || _jokerNag)) return;
            _hammerMode = false;
            _onHammerHit = null;
            if (!_jokerNag) _targetCells = null;
            if (targetOverlay != null && !_jokerNag) targetOverlay.Hide();
            if (boosters != null)
            {
                boosters.SetSelected(null);
                boosters.RaiseAboveOverlay(null);
            }
            boardView.SetHints(null);
        }

        private void OnHammerTap(Vector2 screenPoint)
        {
            if (!_hammerMode) return;
            if (!boardView.TryGetCellAt(screenPoint, out CellView cell) ||
                _session.CanUse(BoosterType.Hammer, cell.Pos) != BoosterDenyReason.None)
            {
                // Docs 106: chạm ô không đập được → báo nhẹ, vẫn ở chế độ chọn (huỷ = bấm lại ô Búa)
                AudioService.Play(SfxId.BoosterDenied);
                return;
            }
            System.Action onHit = _onHammerHit;
            HammerEvent hit = _session.UseHammer(cell.Pos);
            EndHammer();
            if (hit == null)
            {
                CancelHammer();
                return;
            }
            onHit?.Invoke();
            AnalyticsService.LogBoosterUse(BoosterType.Hammer.ToString(), LevelId);
            if (boosters != null) boosters.EndGuide(BoosterType.Hammer);
            Debug.Log($"[Suit Merge] Booster — {hit}");
            _previewCache.Clear();
            if (eventPlayer == null)
            {
                RefreshAll();
                handView.Interactable = _session.Status == GameStatus.Playing;
                return;
            }
            StopTurn();
            _turnRoutine = StartCoroutine(BoosterRoutine(hit, null, null));
        }

        private List<CellPos> EmptyCells()
        {
            var cells = new List<CellPos>();
            foreach (CellPos p in _session.Board.AllPositions())
                if (_session.Board.IsPlaceable(p)) cells.Add(p);
            return cells;
        }

        /// <summary>Figma 69: băng "Kéo Joker vào một ô trống" + ô trống sáng viền (không chặn chạm) tới khi đặt Joker.</summary>
        private void BeginJokerNag()
        {
            _jokerNag = true;
            _targetCells = EmptyCells();
            if (targetOverlay != null) targetOverlay.Show(BoosterType.Joker, Loc.Get("booster.target_joker"), choose: false);
        }

        private void EndJokerNag()
        {
            if (!_jokerNag) return;
            _jokerNag = false;
            if (boosters != null) boosters.EndGuide(BoosterType.Joker);
            if (!_hammerMode)
            {
                _targetCells = null;
                if (targetOverlay != null) targetOverlay.Hide();
            }
        }

        /// <summary>Popup 29 MUA COIN → hỏi "RỜI VÁN?" (câu hỏi Cửa hàng); không có popup hỏi thì đi luôn.</summary>
        public void AskLeaveForShop()
        {
            if (leavePopup == null)
            {
                LeaveForShop();
                return;
            }
            SetBoosterModal(true);
            leavePopup.Show(endless: !IsLevel, forShop: true);
        }

        /// <summary>Bỏ ván (không tính thua; Vô tận vẫn tính kỷ lục) → Home, Cửa hàng mục Coin.</summary>
        private void LeaveForShop()
        {
            if (!IsLevel) SubmitEndlessScore("Bỏ ván để mua coin");
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            SceneFlow.GoShopCoins();
        }

        // ------------------------------------------------------------------ Hồi sinh (bước C1)

        /// <summary>Ván vừa thua và còn hồi sinh được → mở popup HỒI SINH (trả true). Không thì false (vào màn thua).</summary>
        private bool TryOfferRevive()
        {
            if (revivePopup == null || _session.Status != GameStatus.Lost) return false;
            RevivePlan plan = _session.PlanRevive();
            if (plan == null) return false;
            handView.Interactable = false;
            ClearDragFeedback();
            if (hintPointer != null) hintPointer.Hide();
            Debug.Log($"[Suit Merge] Mời hồi sinh — {plan}");
            revivePopup.Show(plan, endless: !IsLevel);
            return true;
        }

        /// <summary>XEM QUẢNG CÁO → quảng cáo thưởng Unity Ads → xem xong thì hồi sinh; lỗi / mất mạng báo ngay trên popup (Q3-A).</summary>
        private void OnReviveWatch()
        {
            AdService.ShowRewarded(watched =>
            {
                if (this == null) return;
                AnalyticsService.LogRewardedAd("revive", watched);
                if (!watched)
                {
                    if (revivePopup != null) revivePopup.ShowAdUnavailable(Loc.Get("ad.unavailable_body"));
                    return;
                }
                revivePopup.Hide();
                StopTurn();
                _turnRoutine = StartCoroutine(ReviveRoutine(_session.CurrentPiece?.Clone()));
            });
        }

        private IEnumerator ReviveRoutine(Piece before)
        {
            ReviveEvent revive = _session.Revive();
            if (revive == null) // không hồi sinh được nữa (không xảy ra nếu popup mở đúng lúc) → thua như thường
            {
                _turnRoutine = null;
                AfterTurnEnded();
                yield break;
            }
            _revivedThisRound = true;
            Debug.Log($"[Suit Merge] Hồi sinh — {revive}");
            _previewCache.Clear();
            if (eventPlayer != null) yield return eventPlayer.PlayRevive(revive, before);
            _turnRoutine = null;
            RefreshAll();
            if (revive.Won && eventPlayer != null) // bước E5: gỡ bom khi hồi sinh làm xong mục tiêu Gỡ Bom → thắng
            {
                yield return eventPlayer.PlayWin();
                AfterTurnEnded();
                yield break;
            }
            if (_session.Status != GameStatus.Playing) // phòng hờ: vẫn kẹt → thua (đã dùng lượt hồi sinh)
            {
                AfterTurnEnded();
                yield break;
            }
            handView.Interactable = true;
            UpdateHint();
        }

#if UNITY_EDITOR
        /// <summary>
        /// Bước C1 — chỉ Editor (menu Suit Merge › Hồi sinh (thử)): ép thua ngay để thử popup HỒI SINH.
        /// Bàn đầy: lấp mọi ô trống bằng lá 2–5 · Hết bài (Level): bỏ lá trên tay + UP NEXT (deck còn lá thì +5 cộng thêm vào số còn lại) ·
        /// Khối đôi: lấp ô trống xen kẽ (không còn 2 ô kề nhau) + đưa khối đôi lên tay.
        /// </summary>
        public void DevForceLose(LoseReason reason)
        {
            if (!_session.IsStarted || _session.Status != GameStatus.Playing || _turnRoutine != null || _introRoutine != null)
            {
                Debug.LogWarning("[Suit Merge] Thử hồi sinh: chờ ván đang chơi (không có animation / popup) rồi bấm lại.");
                return;
            }
            var rng = new System.Random();
            Suit[] suits = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };
            Card Low() => new Card((Rank)rng.Next(2, 6), suits[rng.Next(suits.Length)]);
            Board board = _session.Board;
            switch (reason)
            {
                case LoseReason.BoardFull:
                    foreach (CellPos p in board.AllPositions())
                        if (board.IsPlaceable(p)) _session.SetCell(p, Low());
                    break;
                case LoseReason.OutOfCards:
                    if (!IsLevel)
                    {
                        Debug.LogWarning("[Suit Merge] Thử hồi sinh: Endless không bao giờ hết bài — hãy vào 1 level.");
                        return;
                    }
                    _session.SetHand((Piece)null, null);
                    break;
                default:
                    foreach (CellPos p in board.AllPositions())
                        if (board.IsPlaceable(p) && (p.Row + p.Col) % 2 == 1) _session.SetCell(p, Low());
                    _session.SetHand(Piece.Pair(Low(), Low()), _session.NextPiece);
                    break;
            }
            Debug.Log($"[Suit Merge] Thử hồi sinh: ép thua {_session.LoseReason}");
            RefreshAll();
            if (_session.Status == GameStatus.Playing) return;
            if (!TryOfferRevive()) AfterTurnEnded();
        }
#endif

        /// <summary>BỎ QUA → hiệu ứng thua (lá rung, bàn tối) → màn thua như trước bước C1.</summary>
        private void OnReviveSkip()
        {
            revivePopup.Hide();
            StopTurn();
            _turnRoutine = StartCoroutine(SkipReviveRoutine());
        }

        private IEnumerator SkipReviveRoutine()
        {
            if (eventPlayer != null) yield return eventPlayer.PlayLose();
            _turnRoutine = null;
            AfterTurnEnded();
        }

        /// <summary>Ô của lá ② khi lá ① nằm ở <paramref name="first"/> (lá đơn / ngoài bàn: null).</summary>
        private CellView SecondCellOf(CellView first)
        {
            Piece piece = _session.IsStarted ? _session.CurrentPiece : null;
            return first != null && piece != null && piece.IsPair ? boardView.GetCell(piece.SecondCell(first.Pos)) : null;
        }

        /// <summary>M4.5: chạm vào khối đôi trên tay → xoay 90° (không tốn lượt).</summary>
        private void OnHandTapped()
        {
            if (_turnRoutine != null || !handView.Interactable || !_session.IsStarted || _session.Status != GameStatus.Playing) return;
            PieceRotatedEvent rotated = _session.RotateCurrentPiece();
            if (rotated == null) return;
            ClearDragFeedback();
            _previewCache.Clear();
            handView.ShowRotation(rotated.Piece);
            UpdateHint();
        }

        /// <summary>Bỏ cuộc ở popup HẾT CHỖ! của khối đôi → popup thua như thường (Level: Hết lá · Endless: Game Over).</summary>
        private void OnPairGiveUp()
        {
            pairNoSpacePopup.Hide();
            if (IsLevel) ShowLevelFail();
            else HandleGameOver();
        }

        private void ClearDragFeedback()
        {
            _hoverCell = null;
            boardView.SetHighlight(null);
            boardView.SetInvalid(null);
            boardView.SetPreview(null);
            boardView.SetZones(null, null);
            boardView.SetSigilPreview(null);
            handView.SetSuitHighlight(false);
        }

        private void StopTurn()
        {
            if (_turnRoutine != null) StopCoroutine(_turnRoutine);
            _turnRoutine = null;
            if (_introRoutine != null) StopCoroutine(_introRoutine);
            _introRoutine = null;
            if (eventPlayer != null) eventPlayer.StopAll();
        }

        /// <summary>
        /// Popup thua Level. Bước B3: hết lá → 21 HẾT BÀI (levelFailPopup, có hàng mục tiêu);
        /// bàn đầy / khối đôi hết chỗ → 25 HẾT CHỖ (levelNoSpacePopup, nếu có).
        /// </summary>
        private void ShowLevelFail()
        {
            LoseReason reason = _session.LoseReason;
            LevelFailPopup popup = reason == LoseReason.BombExploded && levelBombPopup != null ? levelBombPopup // bước E5 (Figma 76)
                : reason != LoseReason.OutOfCards && levelNoSpacePopup != null ? levelNoSpacePopup : levelFailPopup;
            popup.Show(reason, _session.Goals, CurrentLevel?.Id ?? 0, HomeAllowed); // Docs 116: trước L10 chỉ CHƠI LẠI
        }

        /// <summary>Tắt NGAY mọi popup, không animation (chơi lại / đổi level — Animation phần 1).</summary>
        private void HideAllPopups()
        {
            gameOverPopup.HideImmediate();
            if (pausePopup != null) pausePopup.HideImmediate();
            if (finishPopup != null) finishPopup.HideImmediate();
            if (levelCompletePopup != null) levelCompletePopup.HideImmediate();
            if (levelFailPopup != null) levelFailPopup.HideImmediate();
            if (unlockPopup != null) unlockPopup.HideImmediate();
            if (blockerGuidePopup != null) blockerGuidePopup.HideImmediate();
            if (settingsPopup != null) settingsPopup.HideImmediate();
            if (pairNoSpacePopup != null) pairNoSpacePopup.HideImmediate();
            if (leavePopup != null) leavePopup.HideImmediate();
            if (levelNoSpacePopup != null) levelNoSpacePopup.HideImmediate();
            if (levelBombPopup != null) levelBombPopup.HideImmediate();
            if (newBestPopup != null) newBestPopup.HideImmediate();
            if (revivePopup != null) revivePopup.HideImmediate();
            if (boosters != null) boosters.HideAll();
            _boosterModal = false;
            EndHammer();
            EndJokerNag();
            ShowTutorial(null);
        }

        /// <summary>Bước K3b: hết ván chơi thử → về Cửa hàng + popup "THÍCH THEME NÀY?" (không kỷ lục, không màn KẾT THÚC).</summary>
        private void EndTrial()
        {
            StopTurn();
            handView.Interactable = false;
            ClearDragFeedback();
            Debug.Log($"[Suit Merge] Hết ván chơi thử {SceneFlow.TrialTheme} — điểm {_session.Score} (không tính kỷ lục)");
            SceneFlow.EndTrial();
        }

        private void HandleGameOver()
        {
            if (IsTrial)
            {
                EndTrial();
                return;
            }
            handView.Interactable = false;
            int score = _session.Score;
            int previousBest = SaveData.EndlessBest; // bước B3: popup 23 hiện "Kỷ lục cũ"
            bool isNewBest = SaveData.SubmitEndlessScore(score);
            AnalyticsService.LogEndlessEnd(score, isNewBest);
            Debug.Log($"[Suit Merge] Hết chỗ — điểm {score}, kỷ lục {SaveData.EndlessBest}{(isNewBest ? " (mới!)" : "")}, seed {_session.Seed}");
            GameOverPopup popup = isNewBest && newBestPopup != null ? newBestPopup : gameOverPopup;
            popup.Show(score, SaveData.EndlessBest, isNewBest, previousBest);
        }

        private GameConfig LoadConfig()
        {
            var config = new GameConfig();
            if (configJson != null) JsonUtility.FromJsonOverwrite(configJson.text, config);
            else Debug.LogWarning("[Suit Merge] Chưa gán game_config.json cho GameBootstrap — dùng giá trị mặc định.");
            return config;
        }
    }
}
