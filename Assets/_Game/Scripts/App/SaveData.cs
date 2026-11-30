using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Dữ liệu lưu giữa các lần chơi (PlayerPrefs).
    /// Xoá để thử lại: Edit → Clear All PlayerPrefs (trong Unity Editor).
    /// Bước K1: thêm tiến độ level (level cao nhất đã qua), avatar, tên người chơi.
    /// </summary>
    public static class SaveData
    {
        private const string EndlessBestKey = "suitmerge.endless.best";
        private const string CoinsKey = "suitmerge.coins";
        private const string HighestLevelKey = "suitmerge.level.highest_cleared";
        private const string AvatarKey = "suitmerge.profile.avatar";
        private const string NameKey = "suitmerge.profile.name";

        /// <summary>Số avatar có sẵn (Figma 70: 6 ảnh Common/Avatar).</summary>
        public const int AvatarCount = 6;
        /// <summary>Tên dài nhất cho phép.</summary>
        public const int MaxNameLength = 16;

        public static int EndlessBest
        {
            get => PlayerPrefs.GetInt(EndlessBestKey, 0);
            private set
            {
                PlayerPrefs.SetInt(EndlessBestKey, value);
                PlayerPrefs.Save();
            }
        }

        public static int Coins
        {
            get => PlayerPrefs.GetInt(CoinsKey, 0);
            set
            {
                PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        /// <summary>Id level cao nhất đã thắng (0 = chưa qua level nào).</summary>
        public static int HighestLevelCleared
        {
            get => PlayerPrefs.GetInt(HighestLevelKey, 0);
            set
            {
                PlayerPrefs.SetInt(HighestLevelKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        /// <summary>Avatar đang chọn, 0 … <see cref="AvatarCount"/> − 1 (mặc định ảnh 2 như Figma).</summary>
        public static int AvatarIndex
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(AvatarKey, 1), 0, AvatarCount - 1);
            set
            {
                PlayerPrefs.SetInt(AvatarKey, Mathf.Clamp(value, 0, AvatarCount - 1));
                PlayerPrefs.Save();
            }
        }

        /// <summary>Tên người chơi; rỗng = chưa đặt (giao diện hiện "Người chơi" theo ngôn ngữ).</summary>
        public static string PlayerName
        {
            get => PlayerPrefs.GetString(NameKey, "");
            set
            {
                string v = (value ?? "").Trim();
                if (v.Length > MaxNameLength) v = v.Substring(0, MaxNameLength);
                PlayerPrefs.SetString(NameKey, v);
                PlayerPrefs.Save();
            }
        }

        public static void AddCoins(int amount)
        {
            if (amount != 0) Coins += amount;
        }

        /// <summary>Ghi điểm ván Endless vừa kết thúc. Trả true nếu là kỷ lục mới.</summary>
        public static bool SubmitEndlessScore(int score)
        {
            if (score <= EndlessBest) return false;
            EndlessBest = score;
            return true;
        }
    }
}
