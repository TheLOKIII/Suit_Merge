using System;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Đợt A (06/12, Q6-A): cấu hình Unity Ads đọc từ Resources.
    /// Ưu tiên file local <c>monetization_config.local.json</c> (nằm trong .gitignore, giữ Game ID thật trên máy bạn);
    /// không có thì dùng file mẫu <c>monetization_config.json</c> (testMode = true, an toàn cho repo công khai).
    /// </summary>
    [Serializable]
    public sealed class MonetizationConfig
    {
        public string androidGameId = "5000000";
        public string iosGameId = "5000001";
        public bool testMode = true;
        public string rewardedAndroid = "Rewarded_Android";
        public string interstitialAndroid = "Interstitial_Android";
        public string rewardedIos = "Rewarded_iOS";
        public string interstitialIos = "Interstitial_iOS";

        public static MonetizationConfig Load()
        {
            var cfg = new MonetizationConfig();
            TextAsset asset = Resources.Load<TextAsset>("monetization_config.local")
                ?? Resources.Load<TextAsset>("monetization_config");
            if (asset != null && !string.IsNullOrWhiteSpace(asset.text))
                JsonUtility.FromJsonOverwrite(asset.text, cfg);
            return cfg;
        }

        public string ActiveGameId()
        {
#if UNITY_IOS
            return iosGameId;
#else
            return androidGameId;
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

        /// <summary>True nếu vẫn đang dùng mã Game ID mẫu ("5000000" / "5000001") chứ chưa điền Game ID thật của dự án.</summary>
        public bool IsPlaceholderGameId()
        {
            string id = ActiveGameId();
            return string.IsNullOrWhiteSpace(id) || id == "5000000" || id == "5000001";
        }
    }
}
