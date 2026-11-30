using System;
using System.Globalization;
using SuitMerge.Core.Level;

namespace SuitMerge.Core.Shop
{
    /// <summary>Trạng thái Gói khởi đầu.</summary>
    public enum StarterState
    {
        /// <summary>Chưa qua level 8.</summary>
        Locked,
        /// <summary>Đủ điều kiện nhưng chưa hiện lần nào (lần về Home kế tiếp sẽ bật popup + bắt đầu đếm 48 giờ).</summary>
        NotStarted,
        /// <summary>Đang bán, còn thời gian.</summary>
        Active,
        /// <summary>Hết 48 giờ mà chưa mua.</summary>
        Expired,
        /// <summary>Đã mua.</summary>
        Bought
    }

    /// <summary>Ví của người chơi: coin + số lượt 4 booster (App đọc / ghi từ dữ liệu lưu).</summary>
    public sealed class Wallet
    {
        private readonly int[] _boosters = new int[4];

        public int Coins { get; set; }

        public int Booster(BoosterType type) => _boosters[(int)type];

        public void SetBooster(BoosterType type, int count) => _boosters[(int)type] = Math.Max(0, count);
    }

    /// <summary>
    /// Bước K2 (30/11): luật Cửa hàng, không phụ thuộc Unity — đủ coin chưa, cộng thưởng, Gói khởi đầu 48 giờ,
    /// Quà mỗi ngày và 3 lượt quảng cáo / ngày (làm mới lúc 0 giờ theo giờ máy). Thời gian do App truyền vào.
    /// </summary>
    public static class ShopRules
    {
        public static bool CanAfford(int coins, int price) => price >= 0 && coins >= price;

        /// <summary>Trừ coin nếu đủ. Trả false (không đổi gì) nếu thiếu.</summary>
        public static bool TrySpend(Wallet wallet, int price)
        {
            if (wallet == null || !CanAfford(wallet.Coins, price)) return false;
            wallet.Coins -= price;
            return true;
        }

        /// <summary>Cộng coin + booster của gói vào ví.</summary>
        public static void Grant(Wallet wallet, ShopReward reward)
        {
            if (wallet == null || reward == null) return;
            wallet.Coins += Math.Max(0, reward.Coins);
            foreach (BoosterType t in (BoosterType[])Enum.GetValues(typeof(BoosterType)))
                wallet.SetBooster(t, wallet.Booster(t) + Math.Max(0, reward.Booster(t)));
        }

        /// <summary>Booster bán trong Shop khi level đang chơi (nút CHƠI) đã tới level mở.</summary>
        public static bool IsBoosterUnlocked(BoosterType type, int currentLevelId) =>
            currentLevelId >= ShopCatalog.BoosterUnlockLevel(type);

        // ------------------------------------------------------------------ Gói khởi đầu

        public static StarterState Starter(int highestCleared, bool bought, DateTime? startUtc, DateTime nowUtc)
        {
            if (bought) return StarterState.Bought;
            if (highestCleared < ShopCatalog.StarterAfterLevel) return StarterState.Locked;
            if (startUtc == null) return StarterState.NotStarted;
            return StarterRemaining(startUtc.Value, nowUtc) > TimeSpan.Zero ? StarterState.Active : StarterState.Expired;
        }

        /// <summary>Thời gian còn lại (0 … 48 giờ; đồng hồ máy bị lùi thì không vượt quá 48 giờ).</summary>
        public static TimeSpan StarterRemaining(DateTime startUtc, DateTime nowUtc)
        {
            TimeSpan total = TimeSpan.FromHours(ShopCatalog.StarterHours);
            TimeSpan left = startUtc + total - nowUtc;
            if (left < TimeSpan.Zero) return TimeSpan.Zero;
            return left > total ? total : left;
        }

        // ------------------------------------------------------------------ Quà miễn phí

        /// <summary>Khoá ngày "yyyy-MM-dd" theo giờ máy.</summary>
        public static string DayKey(DateTime local) => local.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>Quà mỗi ngày nhận được khi ngày nhận gần nhất khác hôm nay.</summary>
        public static bool DailyGiftReady(string lastClaimDay, DateTime nowLocal) => lastClaimDay != DayKey(nowLocal);

        /// <summary>Số lượt xem quảng cáo nhận quà còn lại hôm nay.</summary>
        public static int AdGiftsLeft(string adDay, int adCount, DateTime nowLocal)
        {
            if (adDay != DayKey(nowLocal)) return ShopCatalog.AdGiftsPerDay;
            return Math.Max(0, ShopCatalog.AdGiftsPerDay - Math.Max(0, adCount));
        }

        /// <summary>Số lượt quảng cáo đã xem hôm nay sau khi xem thêm 1 lượt (qua ngày mới thì đếm lại từ 1).</summary>
        public static int AdCountAfterWatch(string adDay, int adCount, DateTime nowLocal) =>
            adDay == DayKey(nowLocal) ? Math.Max(0, adCount) + 1 : 1;

        /// <summary>Thời gian tới 0 giờ hôm sau.</summary>
        public static TimeSpan UntilMidnight(DateTime nowLocal) => nowLocal.Date.AddDays(1) - nowLocal;

        /// <summary>Đồng hồ đếm ngược "47:59:12" (giờ có thể quá 24).</summary>
        public static string Countdown(TimeSpan t)
        {
            if (t < TimeSpan.Zero) t = TimeSpan.Zero;
            long seconds = (long)Math.Ceiling(t.TotalSeconds);
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", seconds / 3600, seconds / 60 % 60, seconds % 60);
        }
    }
}
