using System;
using System.Collections;
using SuitMerge.Core.Shop;
using UnityEngine;
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
using Unity.Services.LevelPlay;
#endif

namespace SuitMerge.App
{
    /// <summary>
    /// Đợt A (06/12): dịch vụ quảng cáo thật.
    /// - Q1-B: Unity Ads · Q2-A: Rewarded (Hồi sinh + Quà 30 coin) + Interstitial theo <see cref="AdRules"/> (tắt khi NoAds).
    /// - Q3-A: mất mạng / chưa tải được QC thưởng → trả <c>false</c> để báo người chơi, không cộng thưởng miễn phí.
    /// - Q5-A: Android là chính; Windows Standalone tự bỏ qua an toàn không lỗi biên dịch.
    /// 08/12: đổi SDK từ Advertisement Legacy (<c>com.unity.ads</c> 4.4.2) sang Unity LevelPlay (<c>com.unity.services.levelplay</c>)
    /// vì Unity Ads chỉ còn nhận đấu giá (bidding) từ 31/01/2026 — Unity Ads chạy làm bidder trong LevelPlay.
    /// API công khai, luật quảng cáo và cách báo lỗi giữ nguyên.
    /// </summary>
    public sealed class AdService : MonoBehaviour
    {
        private const float RetryLoadDelay = 10f;
        /// <summary>Đợi tối đa chừng này giây sau khi đóng QC thưởng để nhận sự kiện thưởng (Android đôi khi báo thưởng sau khi đóng).</summary>
        private const float RewardGraceAfterClose = 1f;
        private const string Tag = "[Suit Merge · Ads] ";

        private static AdService _instance;
        private static int _roundsSinceInterstitial;
        private static bool _hasShownInterstitial;
        private static double _lastInterstitialTime = -999d;
        private static double _lastRewardedTime = -999d;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
            _roundsSinceInterstitial = 0;
            _hasShownInterstitial = false;
            _lastInterstitialTime = -999d;
            _lastRewardedTime = -999d;
        }

        public static void EnsureInitialized() => Instance();

        private static AdService Instance()
        {
            if (_instance != null) return _instance;
            var go = new GameObject("SuitMerge.AdService");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<AdService>();
            _instance.Init();
            return _instance;
        }

        /// <summary>Gọi khi 1 màn / ván Vô tận vừa kết thúc (thắng hoặc thua) để đếm tần suất QC xen kẽ.</summary>
        public static void RecordRoundFinished(bool isDevOrTrial, int levelId)
        {
            if (AdRules.CountsTowardInterstitial(SaveData.NoAds, isDevOrTrial, levelId))
                _roundsSinceInterstitial++;
        }

        /// <summary>Hiện QC thưởng (Hồi sinh hoặc Quà 30 coin). Trả <c>true</c> chỉ khi người chơi xem xong.</summary>
        public static void ShowRewarded(Action<bool> done) => Instance().ShowRewardedInternal(done);

        /// <summary>Hiện QC xen kẽ nếu đủ điều kiện (Q2-A) và đã tải sẵn; không thì gọi <paramref name="onClosed"/> ngay.</summary>
        public static void TryShowInterstitial(bool isDevOrTrial, int levelId, Action onClosed) =>
            Instance().TryShowInterstitialInternal(isDevOrTrial, levelId, onClosed);

        /// <summary>Q15-A (06/12): nạp sẵn QC xen kẽ nếu vừa bật lại quảng cáo từ bảng Cheat.</summary>
        public static void ReloadInterstitialIfNeeded()
        {
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
            AdService inst = Instance();
            if (!SaveData.NoAds && inst._initialized) inst.LoadInterstitial();
#endif
        }

        private MonetizationConfig _config;
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
        private bool _initStarted;
        private bool _initialized;
        private LevelPlayRewardedAd _rewarded;
        private LevelPlayInterstitialAd _interstitial;
        private bool _rewardedLoading;
        private bool _interstitialLoading;
        private bool _showing;
        private bool _rewardEarned;
        private bool _rewardedClosed;
        private int _lastInterstitialLevel;
        private Action<bool> _pendingRewarded;
        private Action _pendingInterstitial;
#endif

        private void Init()
        {
            _config = MonetizationConfig.Load();
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
            if (_initStarted) return;
            string appKey = _config.ActiveAppKey();
            if (_config.IsPlaceholderAppKey())
            {
                Debug.LogWarning(Tag + "Chưa có App Key LevelPlay thật. Lấy App Key + Ad Unit ID trên trang LevelPlay (platform.ironsrc.com) rồi lưu vào "
                    + "Assets/_Game/Data/Config/Resources/monetization_config.local.json để tải được QC.");
                return;
            }
            _initStarted = true;
            LevelPlay.OnInitSuccess += OnInitSuccess;
            LevelPlay.OnInitFailed += OnInitFailed;
            Debug.Log($"{Tag}Khởi tạo LevelPlay (testMode={_config.testMode})");
            LevelPlay.Init(appKey);
#else
            Debug.Log(Tag + "Quảng cáo không bật trên nền tảng này.");
#endif
        }

        private void ShowRewardedInternal(Action<bool> done)
        {
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
            if (_showing)
            {
                done?.Invoke(false);
                return;
            }
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                Debug.LogWarning(Tag + "Không có mạng — từ chối mở QC thưởng.");
                done?.Invoke(false);
                return;
            }
            if (!_initialized)
            {
                Debug.LogWarning(Tag + "LevelPlay chưa khởi tạo xong — chưa mở được QC thưởng.");
                if (!_initStarted) Init();
                done?.Invoke(false);
                return;
            }
            if (_rewarded == null || !_rewarded.IsAdReady())
            {
                Debug.LogWarning(Tag + "QC thưởng chưa tải xong — đang tải lại.");
                LoadRewarded();
                done?.Invoke(false);
                return;
            }
            _showing = true;
            _rewardEarned = false;
            _rewardedClosed = false;
            _pendingRewarded = done;
            AudioListener.pause = true;
            _rewarded.ShowAd();
#else
            Debug.LogWarning(Tag + "Không có SDK QC trên nền tảng này.");
            done?.Invoke(false);
#endif
        }

        private void TryShowInterstitialInternal(bool isDevOrTrial, int levelId, Action onClosed)
        {
            double now = Time.realtimeSinceStartupAsDouble;
            double sinceInterstitial = now - _lastInterstitialTime;
            double sinceRewarded = now - _lastRewardedTime;
            if (!AdRules.ShouldShowInterstitial(SaveData.NoAds, isDevOrTrial, levelId, _roundsSinceInterstitial, sinceInterstitial, sinceRewarded, _hasShownInterstitial))
            {
                onClosed?.Invoke();
                return;
            }
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
            if (_showing || Application.internetReachability == NetworkReachability.NotReachable || !_initialized
                || _interstitial == null || !_interstitial.IsAdReady())
            {
                if (_initialized) LoadInterstitial();
                onClosed?.Invoke();
                return;
            }
            _showing = true;
            _roundsSinceInterstitial = 0;
            _hasShownInterstitial = true;
            _lastInterstitialLevel = levelId;
            _lastInterstitialTime = Time.realtimeSinceStartupAsDouble;
            _pendingInterstitial = onClosed;
            AudioListener.pause = true;
            _interstitial.ShowAd();
#else
            onClosed?.Invoke();
#endif
        }

#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
        // ---------- Khởi tạo ----------

        private void OnInitSuccess(LevelPlayConfiguration configuration)
        {
            _initialized = true;
            Debug.Log(Tag + "LevelPlay khởi tạo xong — đang nạp sẵn QC.");
            if (_config.testMode) LevelPlay.ValidateIntegration();
            CreateAds();
            LoadRewarded();
            if (!SaveData.NoAds) LoadInterstitial();
        }

        private void OnInitFailed(LevelPlayInitError error)
        {
            _initStarted = false;
            Debug.LogWarning($"{Tag}Khởi tạo LevelPlay thất bại: {error}");
        }

        private void CreateAds()
        {
            string rewardedId = _config.ActiveRewardedId();
            if (!string.IsNullOrEmpty(rewardedId) && _rewarded == null)
            {
                _rewarded = new LevelPlayRewardedAd(rewardedId);
                _rewarded.OnAdLoaded += OnRewardedLoaded;
                _rewarded.OnAdLoadFailed += OnRewardedLoadFailed;
                _rewarded.OnAdDisplayed += OnAdDisplayed;
                _rewarded.OnAdDisplayFailed += OnRewardedDisplayFailed;
                _rewarded.OnAdRewarded += OnRewardedEarned;
                _rewarded.OnAdClosed += OnRewardedClosed;
            }
            else if (string.IsNullOrEmpty(rewardedId))
                Debug.LogWarning(Tag + "Thiếu Ad Unit ID QC thưởng trong monetization_config.");

            string interstitialId = _config.ActiveInterstitialId();
            if (!string.IsNullOrEmpty(interstitialId) && _interstitial == null)
            {
                _interstitial = new LevelPlayInterstitialAd(interstitialId);
                _interstitial.OnAdLoaded += OnInterstitialLoaded;
                _interstitial.OnAdLoadFailed += OnInterstitialLoadFailed;
                _interstitial.OnAdDisplayed += OnAdDisplayed;
                _interstitial.OnAdDisplayFailed += OnInterstitialDisplayFailed;
                _interstitial.OnAdClosed += OnInterstitialClosed;
            }
            else if (string.IsNullOrEmpty(interstitialId))
                Debug.LogWarning(Tag + "Thiếu Ad Unit ID QC xen kẽ trong monetization_config.");
        }

        // ---------- Nạp ----------

        private void LoadRewarded()
        {
            if (!_initialized || _rewarded == null || _rewardedLoading || _rewarded.IsAdReady()) return;
            _rewardedLoading = true;
            _rewarded.LoadAd();
        }

        private void LoadInterstitial()
        {
            if (!_initialized || _interstitial == null || _interstitialLoading || _interstitial.IsAdReady()) return;
            _interstitialLoading = true;
            _interstitial.LoadAd();
        }

        private IEnumerator RetryLoad(bool rewarded)
        {
            yield return new WaitForSecondsRealtime(RetryLoadDelay);
            if (rewarded) LoadRewarded();
            else if (!SaveData.NoAds) LoadInterstitial();
        }

        private void OnRewardedLoaded(LevelPlayAdInfo info)
        {
            _rewardedLoading = false;
            Debug.Log($"{Tag}Đã nạp sẵn QC thưởng ({info?.AdNetwork})");
        }

        private void OnRewardedLoadFailed(LevelPlayAdError error)
        {
            _rewardedLoading = false;
            Debug.LogWarning($"{Tag}Nạp QC thưởng thất bại: {error}");
            if (isActiveAndEnabled) StartCoroutine(RetryLoad(true));
        }

        private void OnInterstitialLoaded(LevelPlayAdInfo info)
        {
            _interstitialLoading = false;
            Debug.Log($"{Tag}Đã nạp sẵn QC xen kẽ ({info?.AdNetwork})");
        }

        private void OnInterstitialLoadFailed(LevelPlayAdError error)
        {
            _interstitialLoading = false;
            Debug.LogWarning($"{Tag}Nạp QC xen kẽ thất bại: {error}");
            if (isActiveAndEnabled) StartCoroutine(RetryLoad(false));
        }

        // ---------- Chiếu ----------

        private void OnAdDisplayed(LevelPlayAdInfo info) => Debug.Log($"{Tag}Bắt đầu chiếu: {info?.AdFormat} ({info?.AdNetwork})");

        private void OnRewardedEarned(LevelPlayAdInfo info, LevelPlayReward reward)
        {
            _rewardEarned = true;
            Debug.Log(Tag + "Người chơi đã xem xong QC thưởng.");
            // Android đôi khi báo thưởng sau khi đóng QC → nếu đã đóng thì trả kết quả ngay.
            if (_rewardedClosed) FinishRewarded();
        }

        private void OnRewardedClosed(LevelPlayAdInfo info)
        {
            AudioListener.pause = false;
            _rewardedClosed = true;
            Debug.Log($"{Tag}Đóng QC thưởng (đã nhận thưởng: {_rewardEarned})");
            if (_rewardEarned || !isActiveAndEnabled) FinishRewarded();
            else StartCoroutine(FinishRewardedAfterGrace());
        }

        private IEnumerator FinishRewardedAfterGrace()
        {
            yield return new WaitForSecondsRealtime(RewardGraceAfterClose);
            FinishRewarded();
        }

        private void FinishRewarded()
        {
            if (_pendingRewarded == null && !_showing) return;
            bool completed = _rewardEarned;
            _showing = false;
            // Q12-A: vừa xem xong QC thưởng → miễn QC xen kẽ thêm 60 giây
            if (completed) _lastRewardedTime = Time.realtimeSinceStartupAsDouble;
            Action<bool> cb = _pendingRewarded;
            _pendingRewarded = null;
            LoadRewarded();
            cb?.Invoke(completed);
        }

        private void OnRewardedDisplayFailed(LevelPlayAdInfo info, LevelPlayAdError error)
        {
            AudioListener.pause = false;
            _showing = false;
            Debug.LogWarning($"{Tag}Chiếu QC thưởng lỗi: {error}");
            Action<bool> cb = _pendingRewarded;
            _pendingRewarded = null;
            LoadRewarded();
            cb?.Invoke(false);
        }

        private void OnInterstitialClosed(LevelPlayAdInfo info)
        {
            AudioListener.pause = false;
            _showing = false;
            Debug.Log(Tag + "Đóng QC xen kẽ.");
            AnalyticsService.LogInterstitialAd(_lastInterstitialLevel);
            Action cb = _pendingInterstitial;
            _pendingInterstitial = null;
            if (!SaveData.NoAds) LoadInterstitial();
            cb?.Invoke();
        }

        private void OnInterstitialDisplayFailed(LevelPlayAdInfo info, LevelPlayAdError error)
        {
            AudioListener.pause = false;
            _showing = false;
            Debug.LogWarning($"{Tag}Chiếu QC xen kẽ lỗi: {error}");
            Action cb = _pendingInterstitial;
            _pendingInterstitial = null;
            if (!SaveData.NoAds) LoadInterstitial();
            cb?.Invoke();
        }

        private void OnDestroy()
        {
            LevelPlay.OnInitSuccess -= OnInitSuccess;
            LevelPlay.OnInitFailed -= OnInitFailed;
            _rewarded?.DestroyAd();
            _interstitial?.DestroyAd();
        }
#endif
    }
}
