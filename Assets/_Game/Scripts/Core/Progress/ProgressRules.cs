using System;
using System.Collections.Generic;
using SuitMerge.Core.Level;

namespace SuitMerge.Core.Progress
{
    /// <summary>
    /// Bước K1 (30/11): luật tiến độ người chơi — level nào đang mở, thắng thì mở level kế, thưởng coin.
    /// Không phụ thuộc Unity (App lưu số "level cao nhất đã qua" bằng PlayerPrefs rồi hỏi các hàm ở đây).
    /// <paramref name="sortedIds"/> = id các level chơi được, tăng dần.
    /// </summary>
    public static class ProgressRules
    {
        /// <summary>Level chia hết cho 10 có Chest: +100 coin (spec 7).</summary>
        public const int ChestCoins = 100;

        /// <summary>Bước F4 (bạn chốt 02/12): rương lớn của màn cuối (L50) +300 coin.</summary>
        public const int BigChestCoins = 300;

        /// <summary>Coin nhận khi thắng level (thưởng + Chest / rương lớn).</summary>
        public static int RewardCoins(RewardData reward) => RewardCoins(reward, Hardness.Normal);

        /// <summary>Docs 124 (bạn chốt): màn KHÓ coin thưởng ×2, RẤT KHÓ ×3 — chỉ nhân coin thắng màn, rương giữ nguyên.</summary>
        public static int RewardCoins(RewardData reward, Hardness hardness) =>
            reward == null ? 0
                : Math.Max(0, reward.Coins) * HardnessRules.CoinMultiplier(hardness)
                  + (reward.BigChest ? BigChestCoins : reward.Chest ? ChestCoins : 0);

        /// <summary>
        /// Level người chơi sẽ chơi khi bấm CHƠI: level đầu tiên có id lớn hơn <paramref name="highestCleared"/>.
        /// Đã qua hết → level cuối (chơi lại). Không có level nào → 0.
        /// </summary>
        public static int CurrentLevelId(IReadOnlyList<int> sortedIds, int highestCleared)
        {
            if (sortedIds == null || sortedIds.Count == 0) return 0;
            foreach (int id in sortedIds)
                if (id > highestCleared) return id;
            return sortedIds[sortedIds.Count - 1];
        }

        /// <summary>Level đã mở = đã qua, hoặc là level đang chơi.</summary>
        public static bool IsUnlocked(IReadOnlyList<int> sortedIds, int highestCleared, int levelId) =>
            levelId <= highestCleared || levelId == CurrentLevelId(sortedIds, highestCleared);

        // Docs 116 (05/12, bạn chốt): người chơi mới học đủ 4 chất (♥ Cơ ở L10) rồi mới được tự do.
        /// <summary>Màn mốc: xong màn này mới có VỀ HOME ở popup thắng / thua và mở Vô tận.</summary>
        public const int TutorialLevel = 10;

        /// <summary>Đã qua màn mốc (L10) → popup thắng / thua có VỀ HOME, Vô tận mở.</summary>
        public static bool TutorialDone(int highestCleared) => highestCleared >= TutorialLevel;

        /// <summary>Mở game: người chơi mới hoàn toàn (chưa từng mở, chưa qua màn nào) vào thẳng L1, còn lại vào Home.</summary>
        public static bool LaunchIntoLevel(bool launchedBefore, int highestCleared) => !launchedBefore && highestCleared == 0;

        /// <summary>Khối đôi trong Vô tận: đã bấm ĐÃ HIỂU popup KHỐI ĐÔI, hoặc người chơi cũ đã qua màn khối đôi.</summary>
        public static bool EndlessPairs(bool pairIntroSeen, int highestCleared, int pairUnlockLevel) =>
            pairIntroSeen || highestCleared >= pairUnlockLevel;

        /// <summary>Thắng level <paramref name="levelId"/> → "level cao nhất đã qua" mới (chơi lại level cũ không làm lùi).</summary>
        public static int AfterWin(int highestCleared, int levelId) => Math.Max(highestCleared, levelId);

        /// <summary>Level ngay sau <paramref name="levelId"/>; null nếu là level cuối / không có trong danh sách.</summary>
        public static int? NextLevelId(IReadOnlyList<int> sortedIds, int levelId)
        {
            if (sortedIds == null) return null;
            for (int i = 0; i < sortedIds.Count - 1; i++)
                if (sortedIds[i] == levelId) return sortedIds[i + 1];
            return null;
        }
    }
}
