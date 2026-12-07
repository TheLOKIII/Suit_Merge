using System;
using System.Collections;
using SuitMerge.Core.Shop;
using UnityEngine;
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
using UnityEngine.Advertisements;
#endif

namespace SuitMerge.App
{
    /// <summary>
    /// Đợt A (06/12): dịch vụ quảng cáo thật qua Unity Ads 4.x (<c>com.unity.ads</c>).
    /// - Q1-B: Unity Ads · Q2-A: Rewarded (Hồi sinh + Quà 30 coin) + Interstitial từ màn 5 trở đi (mỗi 2 ván, tắt khi NoAds).
    /// - Q3-A: mất mạng / chưa tải được QC thưởng → trả <c>false</c> để báo người chơi, không cộng thưởng miễn phí.
    /// - Q5-A: Android là chính; Windows Standalone tự bỏ qua an toàn không lỗi biên dịch.
    /// </summary>
    public sealed class AdService : MonoBehaviour
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
        , IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
#endif
    {
        private const float RetryLoadDelay = 10f;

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
            if (!SaveData.NoAds && Advertisement.isInitialized && !inst._interstitialLoaded)
                inst.LoadUnit(inst._interstitialId);
#endif
        }

        private MonetizationConfig _config;
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
        private string _rewardedId;
        private string _interstitialId;
        private bool _rewardedLoaded;
        private bool _interstitialLoaded;
        private bool _showing;
        private int _lastInterstitialLevel;
        private Action<bool> _pendingRewarded;
        private Action _pendingInterstitial;
#endif

        private void Init()
        {
            _config = MonetizationConfig.Load();
#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
            _rewardedId = _config.ActiveRewardedId();
            _interstitialId = _config.ActiveInterstitialId();
            string gameId = _config.ActiveGameId();
            if (string.IsNullOrEmpty(gameId))
            {
                Debug.LogWarning("[Suit Merge · Ads] Thiếu Unity Ads Game ID trong monetization_config.json.");
                return;
            }
            if (Advertisement.isInitialized)
            {
                LoadAll();
                return;
            }
            if (!Advertisement.isSupported)
            {
                Debug.Log("[Suit Merge · Ads] Nền tảng hiện tại không hỗ trợ Unity Ads.");
                return;
            }
            if (_config.IsPlaceholderGameId())
            {
                Debug.LogWarning("[Suit Merge · Ads] Đang dùng Game ID mẫu (" + gameId
                    + "). Tạo Game ID thật trên Unity Dashboard (cloud.unity.com) rồi lưu vào Assets/_Game/Data/Config/Resources/monetization_config.local.json để tải được QC thật.");
            }
            Debug.Log($"[Suit Merge · Ads] Khởi tạo Unity Ads (gameId={gameId}, testMode={_config.testMode})");
            Advertisement.Initialize(gameId, _config.testMode, this);
#else
            Debug.Log("[Suit Merge · Ads] Unity Ads không bật trên nền tảng này.");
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
                Debug.LogWarning("[Suit Merge · Ads] Không có mạng — từ chối mở QC thưởng.");
                done?.Invoke(false);
                return;
            }
            if (!Advertisement.isInitialized)
            {
                Init();
                done?.Invoke(false);
                return;
            }
            if (!_rewardedLoaded)
            {
                Debug.LogWarning("[Suit Merge · Ads] QC thưởng chưa tải xong — đang tải lại.");
                LoadUnit(_rewardedId);
                done?.Invoke(false);
                return;
            }
            _showing = true;
            _rewardedLoaded = false;
            _pendingRewarded = done;
            AudioListener.pause = true;
            Advertisement.Show(_rewardedId, this);
#else
            Debug.LogWarning("[Suit Merge · Ads] Không có SDK QC trên nền tảng này.");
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
            if (_showing || Application.internetReachability == NetworkReachability.NotReachable || !Advertisement.isInitialized || !_interstitialLoaded)
            {
                if (Advertisement.isInitialized && !_interstitialLoaded) LoadUnit(_interstitialId);
                onClosed?.Invoke();
                return;
            }
            _showing = true;
            _interstitialLoaded = false;
            _roundsSinceInterstitial = 0;
            _hasShownInterstitial = true;
            _lastInterstitialLevel = levelId;
            _lastInterstitialTime = Time.realtimeSinceStartupAsDouble;
            _pendingInterstitial = onClosed;
            AudioListener.pause = true;
            Advertisement.Show(_interstitialId, this);
#else
            onClosed?.Invoke();
#endif
        }

#if SUITMERGE_UNITY_ADS && (UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR)
        private void LoadAll()
        {
            LoadUnit(_rewardedId);
            if (!SaveData.NoAds) LoadUnit(_interstitialId);
        }

        private void LoadUnit(string adUnitId)
        {
            if (string.IsNullOrEmpty(adUnitId) || !Advertisement.isInitialized) return;
            Advertisement.Load(adUnitId, this);
        }

        private IEnumerator RetryLoad(string adUnitId)
        {
            yield return new WaitForSecondsRealtime(RetryLoadDelay);
            LoadUnit(adUnitId);
        }

        public void OnInitializationComplete()
        {
            Debug.Log("[Suit Merge · Ads] Unity Ads khởi tạo xong — đang nạp sẵn QC.");
            LoadAll();
        }

        public void OnInitializationFailed(UnityAdsInitializationError error, string message)
        {
            Debug.LogWarning($"[Suit Merge · Ads] Khởi tạo Unity Ads thất bại: {error} — {message}");
        }

        public void OnUnityAdsAdLoaded(string adUnitId)
        {
            if (adUnitId == _rewardedId) _rewardedLoaded = true;
            else if (adUnitId == _interstitialId) _interstitialLoaded = true;
            Debug.Log($"[Suit Merge · Ads] Đã nạp sẵn: {adUnitId}");
        }

        public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
        {
            if (adUnitId == _rewardedId) _rewardedLoaded = false;
            else if (adUnitId == _interstitialId) _interstitialLoaded = false;
            Debug.LogWarning($"[Suit Merge · Ads] Nạp thất bại {adUnitId}: {error} — {message}");
            if (isActiveAndEnabled) StartCoroutine(RetryLoad(adUnitId));
        }

        public void OnUnityAdsShowStart(string adUnitId) => Debug.Log($"[Suit Merge · Ads] Bắt đầu chiếu: {adUnitId}");
        public void OnUnityAdsShowClick(string adUnitId) { }

        public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
        {
            AudioListener.pause = false;
            _showing = false;
            bool completed = showCompletionState == UnityAdsShowCompletionState.COMPLETED;
            Debug.Log($"[Suit Merge · Ads] Đóng QC {adUnitId} ({showCompletionState})");
            LoadUnit(adUnitId);

            if (adUnitId == _rewardedId)
            {
                // Q12-A: vừa xem xong QC thưởng → miễn QC xen kẽ thêm 60 giây
                if (completed) _lastRewardedTime = Time.realtimeSinceStartupAsDouble;
                Action<bool> cb = _pendingRewarded;
                _pendingRewarded = null;
                cb?.Invoke(completed);
            }
            else if (adUnitId == _interstitialId)
            {
                AnalyticsService.LogInterstitialAd(_lastInterstitialLevel);
                Action cb = _pendingInterstitial;
                _pendingInterstitial = null;
                cb?.Invoke();
            }
        }

        public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
        {
            AudioListener.pause = false;
            _showing = false;
            Debug.LogWarning($"[Suit Merge · Ads] Chiếu QC lỗi {adUnitId}: {error} — {message}");
            LoadUnit(adUnitId);

            if (adUnitId == _rewardedId)
            {
                Action<bool> cb = _pendingRewarded;
                _pendingRewarded = null;
                cb?.Invoke(false);
            }
            else if (adUnitId == _interstitialId)
            {
                Action cb = _pendingInterstitial;
                _pendingInterstitial = null;
                cb?.Invoke();
            }
        }
#endif
    }
}
