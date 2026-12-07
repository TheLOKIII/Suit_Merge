using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Rules;
using SuitMerge.Core.Shop;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước Cheat (02/12, Docs 88): thao tác lên dữ liệu lưu cho popup cheat.
    /// Đặt tiến trình tới level N = như người chơi vừa qua N − 1: booster / vật cản / hướng dẫn mở TRƯỚC N coi như đã xem,
    /// từ N trở đi chưa xem (vào N sẽ hiện popup mở khoá / giới thiệu như thật).
    /// </summary>
    public static class CheatService
    {
        public const int CoinsPerTap = 10000;

        public static void SetProgressTo(int level, IReadOnlyList<int> levelIds)
        {
            level = Mathf.Max(1, level);
            SaveData.HighestLevelCleared = level - 1;
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                bool seen = CheatShortcuts.SeenBefore(ShopCatalog.BoosterUnlockLevel(type), level);
                SaveData.SetBoosterUnlockSeen(type, seen);
                SaveData.SetBoosterGuideSeen(type, seen);
                SaveData.SetBoosterHintSeen(type, seen);
            }
            foreach (BlockerKind k in (BlockerKind[])System.Enum.GetValues(typeof(BlockerKind)))
                SaveData.SetBlockerGuideSeen(k, CheatShortcuts.SeenBefore(LevelBlockers.IntroLevel(k), level));
            if (levelIds != null)
                foreach (int id in levelIds) SaveData.SetTutorialSeen(id, id < level);
            SaveData.FinishSeen = false;
            // Docs 116: khối đôi trong Vô tận theo L13; đặt về Level 1 = như người chơi mới → lần mở game sau vào thẳng L1
            SaveData.PairIntroSeen = CheatShortcuts.SeenBefore(LevelLoader.PairUnlockLevel, level);
            if (level == 1) SaveData.LaunchedBefore = false;
            Debug.Log($"[Suit Merge] Cheat: tiến trình → Level {level} (đã qua {level - 1})");
        }

        public static void AddCoins() => SaveData.AddCoins(CoinsPerTap);

        public static void AddBooster(BoosterType type, int delta) =>
            SaveData.SetBooster(type, Mathf.Max(0, SaveData.GetBooster(type) + delta));

        /// <summary>Xoá mọi cờ "đã xem" (hướng dẫn, mở khoá, giới thiệu vật cản) để xem lại — tiến trình giữ nguyên.</summary>
        public static void ResetSeenFlags(IReadOnlyList<int> levelIds)
        {
            for (int i = 0; i < 4; i++)
            {
                SaveData.SetBoosterUnlockSeen((BoosterType)i, false);
                SaveData.SetBoosterGuideSeen((BoosterType)i, false);
                SaveData.SetBoosterHintSeen((BoosterType)i, false);
            }
            foreach (BlockerKind k in (BlockerKind[])System.Enum.GetValues(typeof(BlockerKind))) SaveData.SetBlockerGuideSeen(k, false);
            SaveData.PairIntroSeen = false; // Docs 116
            if (levelIds != null)
                foreach (int id in levelIds) SaveData.SetTutorialSeen(id, false);
            SaveData.FinishSeen = false;
        }

        /// <summary>Q15-A (06/12): bật/tắt trạng thái Gỡ quảng cáo (SaveData.NoAds) và đồng bộ Cửa hàng + nạp lại QC xen kẽ.</summary>
        public static bool ToggleAds()
        {
            SaveData.NoAds = !SaveData.NoAds;
            bool adsOn = !SaveData.NoAds;
            AnalyticsService.SetNoAdsContext(SaveData.NoAds);
            if (adsOn) AdService.ReloadInterstitialIfNeeded();
            Debug.Log($"[Suit Merge] Cheat: quảng cáo xen kẽ → {(adsOn ? "BẬT" : "TẮT")}");
            return adsOn;
        }
    }
}
