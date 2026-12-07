using System.Collections.Generic;

namespace SuitMerge.Core.Shop
{
    /// <summary>
    /// Đợt B (06/12, Q7-A, Q18-A): danh mục chuẩn hoá toàn bộ tên sự kiện & tham số gửi lên Firebase Analytics
    /// và các khoá ngữ cảnh cho Firebase Crashlytics — thuần C#, có unit test kiểm chuẩn đặt tên của Firebase.
    /// </summary>
    public static class TelemetryCatalog
    {
        // Nhóm 1: Tiến trình màn chơi (Level Funnel & Endless)
        public const string EventLevelStart = "level_start";
        public const string EventLevelComplete = "level_complete";
        public const string EventLevelFail = "level_fail";
        public const string EventEndlessStart = "endless_start";
        public const string EventEndlessEnd = "endless_end";

        // Nhóm 2: Quảng cáo (IAA)
        public const string EventAdRewarded = "ad_rewarded";
        public const string EventAdInterstitial = "ad_interstitial";

        // Nhóm 3: Cửa hàng & lối chơi (IAP / Booster / Theme)
        public const string EventIapAttempt = "iap_attempt";
        public const string EventIapSuccess = "iap_success";
        public const string EventIapFail = "iap_fail";
        public const string EventBoosterUse = "booster_use";
        public const string EventThemeEquip = "theme_equip";

        // Nhóm 4: Hướng dẫn người chơi mới
        public const string EventTutorialComplete = "tutorial_complete";

        // Tham số sự kiện
        public const string ParamLevel = "level";
        public const string ParamHardness = "hardness";
        public const string ParamRetry = "retry";
        public const string ParamScore = "score";
        public const string ParamTurns = "turns";
        public const string ParamRevived = "revived";
        public const string ParamReason = "reason";
        public const string ParamNewBest = "new_best";
        public const string ParamPlacement = "placement";
        public const string ParamCompleted = "completed";
        public const string ParamProductId = "product_id";
        public const string ParamPriceVnd = "price_vnd";
        public const string ParamBooster = "booster";
        public const string ParamTheme = "theme";

        // Khoá ngữ cảnh Crashlytics
        public const string KeyScene = "current_scene";
        public const string KeyLevel = "current_level";
        public const string KeyTheme = "current_theme";
        public const string KeyNoAds = "no_ads";

        public static IReadOnlyList<string> AllEventNames() => new[]
        {
            EventLevelStart, EventLevelComplete, EventLevelFail, EventEndlessStart, EventEndlessEnd,
            EventAdRewarded, EventAdInterstitial,
            EventIapAttempt, EventIapSuccess, EventIapFail, EventBoosterUse, EventThemeEquip,
            EventTutorialComplete,
        };

        public static IReadOnlyList<string> AllParamNames() => new[]
        {
            ParamLevel, ParamHardness, ParamRetry, ParamScore, ParamTurns, ParamRevived,
            ParamReason, ParamNewBest, ParamPlacement, ParamCompleted,
            ParamProductId, ParamPriceVnd, ParamBooster, ParamTheme,
        };

        public static IReadOnlyList<string> AllCrashlyticsKeys() => new[]
        {
            KeyScene, KeyLevel, KeyTheme, KeyNoAds,
        };

        /// <summary>
        /// Kiểm tra tên sự kiện / tham số theo chuẩn chính thức của Firebase Analytics:
        /// 1–40 ký tự, bắt đầu bằng chữ cái thường, chỉ gồm [a-z0-9_], không dùng tiền tố dành riêng của Google/Firebase.
        /// </summary>
        public static bool IsValidFirebaseName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length > 40) return false;
            if (name[0] < 'a' || name[0] > 'z') return false;
            if (name.StartsWith("firebase_") || name.StartsWith("google_") || name.StartsWith("ga_")) return false;
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';
                if (!ok) return false;
            }
            return true;
        }

        /// <summary>Chuyển chuỗi bất kỳ (vd tên enum C#) thành mã ngắn gọn snake_case cho tham số Firebase.</summary>
        public static string NormalizeToken(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "unknown";
            var chars = new char[raw.Length * 2];
            int n = 0;
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c >= 'A' && c <= 'Z')
                {
                    if (n > 0 && chars[n - 1] != '_') chars[n++] = '_';
                    chars[n++] = (char)(c - 'A' + 'a');
                }
                else if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    chars[n++] = c;
                }
                else if (n > 0 && chars[n - 1] != '_')
                {
                    chars[n++] = '_';
                }
            }
            while (n > 0 && chars[n - 1] == '_') n--;
            return n > 0 ? new string(chars, 0, n) : "unknown";
        }
    }
}
