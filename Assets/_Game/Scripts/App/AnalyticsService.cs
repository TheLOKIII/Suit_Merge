using System;
using System.Collections.Generic;
using System.Text;
using SuitMerge.Core.Shop;
using UnityEngine;
#if SUITMERGE_FIREBASE_ANALYTICS || SUITMERGE_FIREBASE_CRASHLYTICS
using Firebase;
#endif
#if SUITMERGE_FIREBASE_ANALYTICS
using Firebase.Analytics;
#endif
#if SUITMERGE_FIREBASE_CRASHLYTICS
using Firebase.Crashlytics;
#endif

namespace SuitMerge.App
{
    /// <summary>
    /// Đợt B (06/12, Q7-A, Q18-A, Q19-A): lớp bao bọc Firebase Analytics + Firebase Crashlytics.
    /// - Khi chưa import Firebase Unity SDK (hoặc chạy trên Editor/Windows): biên dịch sạch 0 lỗi và ghi log gọn
    ///   <c>[Suit Merge · Firebase]</c> trên Console để kiểm chứng mọi sự kiện bắn đúng thời điểm.
    /// - Khi đã import <c>FirebaseAnalytics.unitypackage</c> + <c>FirebaseCrashlytics.unitypackage</c> và bật cờ qua menu
    ///   <c>Suit Merge › Build › Firebase › Kiểm tra &amp; kích hoạt SDK</c>: tự khởi tạo FirebaseApp, gửi sự kiện thật lên
    ///   Firebase Analytics và gắn ngữ cảnh (scene / màn / theme / NoAds) vào báo cáo lỗi Crashlytics.
    /// </summary>
    public sealed class AnalyticsService : MonoBehaviour
    {
        private readonly struct ParamEntry
        {
            public readonly string Key;
            public readonly string StringValue;
            public readonly long LongValue;
            public readonly bool IsLong;

            public ParamEntry(string key, string value)
            {
                Key = key;
                StringValue = value ?? "";
                LongValue = 0;
                IsLong = false;
            }

            public ParamEntry(string key, long value)
            {
                Key = key;
                StringValue = null;
                LongValue = value;
                IsLong = true;
            }
        }

        private readonly struct PendingEvent
        {
            public readonly string Name;
            public readonly ParamEntry[] Params;

            public PendingEvent(string name, ParamEntry[] parameters)
            {
                Name = name;
                Params = parameters;
            }
        }

        private static AnalyticsService _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _instance = null;

        public static void EnsureInitialized() => Instance();

        private static AnalyticsService Instance()
        {
            if (_instance != null) return _instance;
            var go = new GameObject("SuitMerge.AnalyticsService");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<AnalyticsService>();
            _instance.Init();
            return _instance;
        }

        private readonly Queue<Action> _mainThread = new Queue<Action>();
        private readonly List<PendingEvent> _pendingEvents = new List<PendingEvent>();
        private readonly Dictionary<string, string> _context = new Dictionary<string, string>();
#if SUITMERGE_FIREBASE_ANALYTICS || SUITMERGE_FIREBASE_CRASHLYTICS
        private bool _firebaseReady;
        private bool _firebaseFailed;
#endif

        private void Init()
        {
#if SUITMERGE_FIREBASE_ANALYTICS || SUITMERGE_FIREBASE_CRASHLYTICS
            Debug.Log("[Suit Merge · Firebase] Đang kiểm tra phụ thuộc Firebase SDK...");
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
            {
                DependencyStatus status = task.IsFaulted ? DependencyStatus.UnavailableOther : task.Result;
                lock (_mainThread)
                {
                    _mainThread.Enqueue(() => OnDependenciesChecked(status));
                }
            });
#else
            Debug.Log("[Suit Merge · Firebase] Chạy chế độ ghi log kiểm tra (chưa bật Firebase Unity SDK — mở menu Suit Merge › Build › Firebase › Kiểm tra & kích hoạt SDK sau khi import gói).");
#endif
        }

        private void Update()
        {
            if (_mainThread.Count == 0) return;
            Action next = null;
            lock (_mainThread)
            {
                if (_mainThread.Count > 0) next = _mainThread.Dequeue();
            }
            next?.Invoke();
        }

#if SUITMERGE_FIREBASE_ANALYTICS || SUITMERGE_FIREBASE_CRASHLYTICS
        private void OnDependenciesChecked(DependencyStatus status)
        {
            if (status != DependencyStatus.Available)
            {
                _firebaseFailed = true;
                _pendingEvents.Clear();
                Debug.LogWarning($"[Suit Merge · Firebase] Không khởi tạo được Firebase: {status}");
                return;
            }
            _firebaseReady = true;
#if SUITMERGE_FIREBASE_ANALYTICS
            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
#endif
#if SUITMERGE_FIREBASE_CRASHLYTICS
            Crashlytics.ReportUncaughtExceptionsAsFatal = true;
            foreach (KeyValuePair<string, string> kv in _context)
                Crashlytics.SetCustomKey(kv.Key, kv.Value);
#endif
            Debug.Log("[Suit Merge · Firebase] Firebase Analytics + Crashlytics đã sẵn sàng.");
            for (int i = 0; i < _pendingEvents.Count; i++)
                DispatchToFirebase(_pendingEvents[i].Name, _pendingEvents[i].Params);
            _pendingEvents.Clear();
        }
#endif

        // ------------------------------------------------------------------ Ngữ cảnh Crashlytics

        public static void SetContext(string scene, int levelId, string theme, bool noAds)
        {
            AnalyticsService inst = Instance();
            inst.SetKeyInternal(TelemetryCatalog.KeyScene, scene ?? "");
            inst.SetKeyInternal(TelemetryCatalog.KeyLevel, levelId <= 0 ? "endless" : levelId.ToString());
            inst.SetKeyInternal(TelemetryCatalog.KeyTheme, theme ?? "velvet");
            inst.SetKeyInternal(TelemetryCatalog.KeyNoAds, noAds ? "true" : "false");
        }

        public static void SetThemeContext(string theme) =>
            Instance().SetKeyInternal(TelemetryCatalog.KeyTheme, theme ?? "velvet");

        public static void SetNoAdsContext(bool noAds) =>
            Instance().SetKeyInternal(TelemetryCatalog.KeyNoAds, noAds ? "true" : "false");

        public static void RecordNonFatal(Exception ex, string note = null)
        {
            if (ex == null) return;
            AnalyticsService inst = Instance();
            if (!string.IsNullOrEmpty(note))
                Debug.LogWarning($"[Suit Merge · Firebase] Lỗi không nghiêm trọng ({note}): {ex.Message}");
#if SUITMERGE_FIREBASE_CRASHLYTICS
            if (inst._firebaseReady)
            {
                if (!string.IsNullOrEmpty(note)) Crashlytics.Log(note);
                Crashlytics.LogException(ex);
            }
#endif
        }

        // ------------------------------------------------------------------ Nhóm 1: Tiến trình màn chơi

        public static void LogLevelStart(int levelId, string hardness, bool retry) =>
            Instance().LogEvent(TelemetryCatalog.EventLevelStart,
                new ParamEntry(TelemetryCatalog.ParamLevel, levelId),
                new ParamEntry(TelemetryCatalog.ParamHardness, TelemetryCatalog.NormalizeToken(hardness)),
                new ParamEntry(TelemetryCatalog.ParamRetry, retry ? 1L : 0L));

        public static void LogLevelComplete(int levelId, string hardness, int score, int turns, bool revived) =>
            Instance().LogEvent(TelemetryCatalog.EventLevelComplete,
                new ParamEntry(TelemetryCatalog.ParamLevel, levelId),
                new ParamEntry(TelemetryCatalog.ParamHardness, TelemetryCatalog.NormalizeToken(hardness)),
                new ParamEntry(TelemetryCatalog.ParamScore, score),
                new ParamEntry(TelemetryCatalog.ParamTurns, turns),
                new ParamEntry(TelemetryCatalog.ParamRevived, revived ? 1L : 0L));

        public static void LogLevelFail(int levelId, string hardness, string reason, int score, int turns, bool revived) =>
            Instance().LogEvent(TelemetryCatalog.EventLevelFail,
                new ParamEntry(TelemetryCatalog.ParamLevel, levelId),
                new ParamEntry(TelemetryCatalog.ParamHardness, TelemetryCatalog.NormalizeToken(hardness)),
                new ParamEntry(TelemetryCatalog.ParamReason, TelemetryCatalog.NormalizeToken(reason)),
                new ParamEntry(TelemetryCatalog.ParamScore, score),
                new ParamEntry(TelemetryCatalog.ParamTurns, turns),
                new ParamEntry(TelemetryCatalog.ParamRevived, revived ? 1L : 0L));

        public static void LogEndlessStart() =>
            Instance().LogEvent(TelemetryCatalog.EventEndlessStart);

        public static void LogEndlessEnd(int score, bool isNewBest) =>
            Instance().LogEvent(TelemetryCatalog.EventEndlessEnd,
                new ParamEntry(TelemetryCatalog.ParamScore, score),
                new ParamEntry(TelemetryCatalog.ParamNewBest, isNewBest ? 1L : 0L));

        // ------------------------------------------------------------------ Nhóm 2: Quảng cáo (IAA)

        public static void LogRewardedAd(string placement, bool completed) =>
            Instance().LogEvent(TelemetryCatalog.EventAdRewarded,
                new ParamEntry(TelemetryCatalog.ParamPlacement, TelemetryCatalog.NormalizeToken(placement)),
                new ParamEntry(TelemetryCatalog.ParamCompleted, completed ? 1L : 0L));

        public static void LogInterstitialAd(int levelId) =>
            Instance().LogEvent(TelemetryCatalog.EventAdInterstitial,
                new ParamEntry(TelemetryCatalog.ParamLevel, levelId));

        // ------------------------------------------------------------------ Nhóm 3: Cửa hàng, Booster & Theme

        public static void LogIapAttempt(string productId, int priceVnd) =>
            Instance().LogEvent(TelemetryCatalog.EventIapAttempt,
                new ParamEntry(TelemetryCatalog.ParamProductId, productId ?? ""),
                new ParamEntry(TelemetryCatalog.ParamPriceVnd, priceVnd));

        public static void LogIapSuccess(string productId, int priceVnd) =>
            Instance().LogEvent(TelemetryCatalog.EventIapSuccess,
                new ParamEntry(TelemetryCatalog.ParamProductId, productId ?? ""),
                new ParamEntry(TelemetryCatalog.ParamPriceVnd, priceVnd));

        public static void LogIapFail(string productId, string reason) =>
            Instance().LogEvent(TelemetryCatalog.EventIapFail,
                new ParamEntry(TelemetryCatalog.ParamProductId, productId ?? ""),
                new ParamEntry(TelemetryCatalog.ParamReason, TelemetryCatalog.NormalizeToken(reason)));

        public static void LogBoosterUse(string booster, int levelId) =>
            Instance().LogEvent(TelemetryCatalog.EventBoosterUse,
                new ParamEntry(TelemetryCatalog.ParamBooster, TelemetryCatalog.NormalizeToken(booster)),
                new ParamEntry(TelemetryCatalog.ParamLevel, levelId));

        public static void LogThemeEquip(string themeId) =>
            Instance().LogEvent(TelemetryCatalog.EventThemeEquip,
                new ParamEntry(TelemetryCatalog.ParamTheme, TelemetryCatalog.NormalizeToken(themeId)));

        // ------------------------------------------------------------------ Nhóm 4: Hướng dẫn

        public static void LogTutorialComplete(int levelId) =>
            Instance().LogEvent(TelemetryCatalog.EventTutorialComplete,
                new ParamEntry(TelemetryCatalog.ParamLevel, levelId));

        // ------------------------------------------------------------------ Gửi & ghi log nội bộ

        private void SetKeyInternal(string key, string value)
        {
            _context[key] = value ?? "";
#if SUITMERGE_FIREBASE_CRASHLYTICS
            if (_firebaseReady) Crashlytics.SetCustomKey(key, value ?? "");
#endif
        }

        private void LogEvent(string eventName, params ParamEntry[] parameters)
        {
            if (string.IsNullOrEmpty(eventName)) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log(FormatLog(eventName, parameters));
#endif
#if SUITMERGE_FIREBASE_CRASHLYTICS
            if (_firebaseReady) Crashlytics.Log(eventName);
#endif
#if SUITMERGE_FIREBASE_ANALYTICS
            if (_firebaseFailed) return;
            if (!_firebaseReady)
            {
                if (_pendingEvents.Count < 32) _pendingEvents.Add(new PendingEvent(eventName, parameters));
                return;
            }
            DispatchToFirebase(eventName, parameters);
#endif
        }

#if SUITMERGE_FIREBASE_ANALYTICS || SUITMERGE_FIREBASE_CRASHLYTICS
        private static void DispatchToFirebase(string eventName, ParamEntry[] parameters)
        {
#if SUITMERGE_FIREBASE_ANALYTICS
            if (parameters == null || parameters.Length == 0)
            {
                FirebaseAnalytics.LogEvent(eventName);
                return;
            }
            var fbParams = new Parameter[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                ParamEntry p = parameters[i];
                fbParams[i] = p.IsLong ? new Parameter(p.Key, p.LongValue) : new Parameter(p.Key, p.StringValue);
            }
            FirebaseAnalytics.LogEvent(eventName, fbParams);
#endif
        }
#endif

        private static string FormatLog(string eventName, ParamEntry[] parameters)
        {
            if (parameters == null || parameters.Length == 0)
                return $"[Suit Merge · Firebase] {eventName}";
            var sb = new StringBuilder();
            sb.Append("[Suit Merge · Firebase] ").Append(eventName).Append(" (");
            for (int i = 0; i < parameters.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                ParamEntry p = parameters[i];
                sb.Append(p.Key).Append('=').Append(p.IsLong ? p.LongValue.ToString() : p.StringValue);
            }
            sb.Append(')');
            return sb.ToString();
        }
    }
}
