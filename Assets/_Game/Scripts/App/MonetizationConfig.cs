using System;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Đợt A (06/12, Q6-A): cấu hình quảng cáo đọc từ Resources.
    /// Ưu tiên file local <c>monetization_config.local.json</c> (nằm trong .gitignore, giữ mã thật trên máy bạn);
    /// không có thì dùng file mẫu <c>monetization_config.json</c> (giá trị giả, an toàn cho repo công khai).
    /// 08/12: chuyển sang Unity LevelPlay — Unity Ads chỉ còn nhận đấu giá (bidding) từ 31/01/2026.
    /// <c>androidAppKey</c> / <c>iosAppKey</c> = App Key của LevelPlay; <c>rewarded*</c> / <c>interstitial*</c> = Ad Unit ID của LevelPlay.
    /// Game ID / Placement ID của Unity Ads giờ chỉ khai trên trang LevelPlay (Setup › Instances), game không cần nữa.
    /// </summary>
    [Serializable]
    public sealed class MonetizationConfig
    {
        public string androidAppKey = "";
        public string iosAppKey = "";
        /// <summary>true = gọi kiểm tra tích hợp LevelPlay và ghi log chi tiết (chế độ thử). QC thử bật / tắt trên trang LevelPlay / Unity (Test devices).</summary>
        public bool testMode = true;
        public string rewardedAndroid = "";
        public string interstitialAndroid = "";
        public string rewardedIos = "";
        public string interstitialIos = "";

        public static MonetizationConfig Load()
        {
            var cfg = new MonetizationConfig();
            TextAsset asset = Resources.Load<TextAsset>("monetization_config.local")
                ?? Resources.Load<TextAsset>("monetization_config");
            if (asset != null && !string.IsNullOrWhiteSpace(asset.text))
                JsonUtility.FromJsonOverwrite(asset.text, cfg);
            return cfg;
        }

        public string ActiveAppKey()
        {
#if UNITY_IOS
            return iosAppKey;
#else
            return androidAppKey;
#endif
        }

        public string ActiveRewardedId()
        {
#if UNITY_IOS
            return rewardedIos;
#else
            return rewardedAndroid;
#endif
        }

        public string ActiveInterstitialId()
        {
#if UNITY_IOS
            return interstitialIos;
#else
            return interstitialAndroid;
#endif
        }

        /// <summary>True nếu chưa điền App Key thật (trống hoặc vẫn là chữ mẫu trong file <c>monetization_config.json</c>).</summary>
        public bool IsPlaceholderAppKey()
        {
            string key = ActiveAppKey();
            return string.IsNullOrWhiteSpace(key) || key.StartsWith("YOUR_", StringComparison.Ordinal);
        }
    }
}
