using System;
using System.Globalization;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Dữ liệu lưu giữa các lần chơi (PlayerPrefs).
    /// Xoá để thử lại: Edit → Clear All PlayerPrefs (trong Unity Editor).
    /// Bước K1: thêm tiến độ level (level cao nhất đã qua), avatar, tên người chơi.
    /// Bước K2: kho 4 booster, Gỡ quảng cáo, Gói khởi đầu (48 giờ), quà mỗi ngày, lượt quảng cáo trong ngày.
    /// </summary>
    public static class SaveData
    {
        private const string EndlessBestKey = "suitmerge.endless.best";
        private const string CoinsKey = "suitmerge.coins";
        private const string HighestLevelKey = "suitmerge.level.highest_cleared";
        private const string AvatarKey = "suitmerge.profile.avatar";
        private const string NameKey = "suitmerge.profile.name";
        private const string BoosterKeyPrefix = "suitmerge.booster.";
        private const string NoAdsKey = "suitmerge.shop.no_ads";
        private const string StarterBoughtKey = "suitmerge.shop.starter_bought";
        private const string StarterStartKey = "suitmerge.shop.starter_start_utc";
        private const string StarterExpiredShownKey = "suitmerge.shop.starter_expired_shown";
        private const string DailyGiftDayKey = "suitmerge.shop.daily_day";
        private const string AdGiftDayKey = "suitmerge.shop.ad_day";
        private const string AdGiftCountKey = "suitmerge.shop.ad_count";
        private const string OwnedThemesKey = "suitmerge.theme.owned";
        private const string EquippedThemeKey = "suitmerge.theme.equipped";

        /// <summary>Bước K2: coin, booster hoặc trạng thái Cửa hàng vừa đổi (ví ở Home / Cửa hàng cập nhật theo).</summary>
        public static event Action Changed;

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
                Changed?.Invoke();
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

        // ------------------------------------------------------------------ Bước K2: kho booster + Cửa hàng

        private static string BoosterKey(BoosterType type) => BoosterKeyPrefix + type.ToString().ToLowerInvariant();

        /// <summary>Số lượt booster đang có (mua ở Cửa hàng; bước D dùng trong trận).</summary>
        public static int GetBooster(BoosterType type) => Mathf.Max(0, PlayerPrefs.GetInt(BoosterKey(type), 0));

        public static void SetBooster(BoosterType type, int count)
        {
            PlayerPrefs.SetInt(BoosterKey(type), Mathf.Max(0, count));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        // ------------------------------------------------------------------ Bước D3: mở khoá + hướng dẫn booster

        private static string UnlockSeenKey(BoosterType type) => BoosterKeyPrefix + "unlock_seen." + type.ToString().ToLowerInvariant();
        private static string GuideSeenKey(BoosterType type) => BoosterKeyPrefix + "guide_seen." + type.ToString().ToLowerInvariant();

        /// <summary>Đã hiện popup MỞ KHÓA (Figma 28) + nhận quà của booster này (chỉ 1 lần).</summary>
        public static bool BoosterUnlockSeen(BoosterType type) => PlayerPrefs.GetInt(UnlockSeenKey(type), 0) > 0;

        // Existing saves wrote 1. New unlocks use 2 so replaying an earlier level
        // does not grant the old schedule to a new player.
        public static bool HasPreviousUnlock(BoosterType type, int level) =>
            ((type == BoosterType.Swap && level >= 12) || (type == BoosterType.Joker && level >= 23))
            && PlayerPrefs.GetInt(UnlockSeenKey(type), 0) == 1;

        public static void SetBoosterUnlockSeen(BoosterType type, bool seen)
        {
            PlayerPrefs.SetInt(UnlockSeenKey(type), seen ? 2 : 0);
            PlayerPrefs.Save();
        }

        private static string HintSeenKey(BoosterType type) => BoosterKeyPrefix + "hint_seen." + type.ToString().ToLowerInvariant();

        /// <summary>Đã hiện gợi ý trong màn của booster này (L4 lượt 5: Hoàn tác) — chỉ lần chơi đầu.</summary>
        public static bool BoosterHintSeen(BoosterType type) => PlayerPrefs.GetInt(HintSeenKey(type), 0) == 1;

        public static void SetBoosterHintSeen(BoosterType type, bool seen)
        {
            PlayerPrefs.SetInt(HintSeenKey(type), seen ? 1 : 0);
            PlayerPrefs.Save();
        }

        // ------------------------------------------------------------------ Bước F4: popup hoàn thành màn cuối

        /// <summary>Docs 116: đã từng mở game (lần đầu mở vào thẳng L1, các lần sau vào Home).</summary>
        public static bool LaunchedBefore
        {
            get => PlayerPrefs.GetInt("game.launched", 0) == 1;
            set
            {
                PlayerPrefs.SetInt("game.launched", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Docs 116: đã bấm ĐÃ HIỂU popup KHỐI ĐÔI (L13) → Vô tận mới chia khối đôi.</summary>
        public static bool PairIntroSeen
        {
            get => PlayerPrefs.GetInt("game.pair_intro_seen", 0) == 1;
            set
            {
                PlayerPrefs.SetInt("game.pair_intro_seen", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Đã xem popup "HOÀN THÀNH 50 MÀN!" (chỉ hiện lần đầu qua màn cuối).</summary>
        public static bool FinishSeen
        {
            get => PlayerPrefs.GetInt("game.finish_seen", 0) == 1;
            set
            {
                PlayerPrefs.SetInt("game.finish_seen", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        // ------------------------------------------------------------------ Bước Cheat (02/12, Docs 88)

        /// <summary>Đã nhập đúng mật mã cheat trên máy này → Home hiện nút ActiveCheat (tới khi "Khoá cheat máy này").</summary>
        public static bool CheatUnlocked
        {
            get => PlayerPrefs.GetInt("suitmerge.cheat.unlocked", 0) == 1;
            set
            {
                PlayerPrefs.SetInt("suitmerge.cheat.unlocked", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        // ------------------------------------------------------------------ Bước E6: giới thiệu vật cản (Figma 41–45)

        private static string BlockerGuideKey(Core.Level.BlockerKind kind) => "blocker.guide_seen." + kind.ToString().ToLowerInvariant();

        /// <summary>Đã xem popup giới thiệu vật cản này (chỉ hiện 1 lần — bạn chốt 02/12).</summary>
        public static bool BlockerGuideSeen(Core.Level.BlockerKind kind) => PlayerPrefs.GetInt(BlockerGuideKey(kind), 0) == 1;

        public static void SetBlockerGuideSeen(Core.Level.BlockerKind kind, bool seen)
        {
            PlayerPrefs.SetInt(BlockerGuideKey(kind), seen ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Đã xem popup hướng dẫn (Figma 37–40) của booster này — lần đầu bấm ô mới hiện.</summary>
        public static bool BoosterGuideSeen(BoosterType type) => PlayerPrefs.GetInt(GuideSeenKey(type), 0) == 1;

        public static void SetBoosterGuideSeen(BoosterType type, bool seen)
        {
            PlayerPrefs.SetInt(GuideSeenKey(type), seen ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Số lượt 4 booster theo thứ tự <see cref="BoosterType"/> (Undo, Swap, Hammer, Joker).</summary>
        public static int[] BoosterCounts()
        {
            var counts = new int[4];
            for (int i = 0; i < counts.Length; i++) counts[i] = GetBooster((BoosterType)i);
            return counts;
        }

        /// <summary>Ví (coin + booster) để Core tính toán.</summary>
        public static Wallet LoadWallet()
        {
            var w = new Wallet { Coins = Coins };
            for (int i = 0; i < 4; i++) w.SetBooster((BoosterType)i, GetBooster((BoosterType)i));
            return w;
        }

        /// <summary>Ghi lại ví sau khi Core đã cộng / trừ (báo <see cref="Changed"/> 1 lần).</summary>
        public static void StoreWallet(Wallet w)
        {
            PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, w.Coins));
            for (int i = 0; i < 4; i++) PlayerPrefs.SetInt(BoosterKey((BoosterType)i), w.Booster((BoosterType)i));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static bool NoAds
        {
            get => PlayerPrefs.GetInt(NoAdsKey, 0) == 1;
            set => SetFlag(NoAdsKey, value);
        }

        public static bool StarterBought
        {
            get => PlayerPrefs.GetInt(StarterBoughtKey, 0) == 1;
            set => SetFlag(StarterBoughtKey, value);
        }

        /// <summary>Lúc Gói khởi đầu hiện lần đầu (giờ UTC); null = chưa hiện.</summary>
        public static DateTime? StarterStartUtc
        {
            get
            {
                string s = PlayerPrefs.GetString(StarterStartKey, "");
                return long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ticks)
                    ? new DateTime(ticks, DateTimeKind.Utc)
                    : (DateTime?)null;
            }
            set
            {
                if (value == null) PlayerPrefs.DeleteKey(StarterStartKey);
                else PlayerPrefs.SetString(StarterStartKey, value.Value.Ticks.ToString(CultureInfo.InvariantCulture));
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        /// <summary>Đã báo "Ưu đãi kết thúc" (Figma 63) chưa — chỉ báo 1 lần.</summary>
        public static bool StarterExpiredShown
        {
            get => PlayerPrefs.GetInt(StarterExpiredShownKey, 0) == 1;
            set => SetFlag(StarterExpiredShownKey, value);
        }

        /// <summary>Ngày nhận Quà mỗi ngày gần nhất ("yyyy-MM-dd" giờ máy; rỗng = chưa nhận).</summary>
        public static string DailyGiftDay
        {
            get => PlayerPrefs.GetString(DailyGiftDayKey, "");
            set
            {
                PlayerPrefs.SetString(DailyGiftDayKey, value ?? "");
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        /// <summary>Ngày của bộ đếm lượt quảng cáo.</summary>
        public static string AdGiftDay => PlayerPrefs.GetString(AdGiftDayKey, "");

        /// <summary>Số lượt quảng cáo đã xem trong ngày <see cref="AdGiftDay"/>.</summary>
        public static int AdGiftCount => PlayerPrefs.GetInt(AdGiftCountKey, 0);

        public static void SetAdGifts(string day, int count)
        {
            PlayerPrefs.SetString(AdGiftDayKey, day ?? "");
            PlayerPrefs.SetInt(AdGiftCountKey, Mathf.Max(0, count));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Công cụ thử (Editor): Quà mỗi ngày + 3 lượt quảng cáo nhận lại được ngay.</summary>
        public static void ResetGifts()
        {
            PlayerPrefs.DeleteKey(DailyGiftDayKey);
            PlayerPrefs.DeleteKey(AdGiftDayKey);
            PlayerPrefs.DeleteKey(AdGiftCountKey);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Công cụ thử (Editor): Gói khởi đầu về như chưa từng hiện / chưa mua.</summary>
        public static void ResetStarter()
        {
            PlayerPrefs.DeleteKey(StarterBoughtKey);
            PlayerPrefs.DeleteKey(StarterStartKey);
            PlayerPrefs.DeleteKey(StarterExpiredShownKey);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        // ------------------------------------------------------------------ Bước K3: theme

        /// <summary>Theme đã mua (không gồm Velvet — Velvet luôn có). Lưu dạng "ink,neon".</summary>
        public static System.Collections.Generic.List<string> OwnedThemes
        {
            get
            {
                var list = new System.Collections.Generic.List<string>();
                foreach (string s in PlayerPrefs.GetString(OwnedThemesKey, "").Split(','))
                    if (!string.IsNullOrWhiteSpace(s) && !list.Contains(s.Trim())) list.Add(s.Trim());
                return list;
            }
        }

        /// <summary>Bước K3b (menu thử): xoá mọi theme đã mua, dùng lại Velvet.</summary>
        public static void ResetThemes()
        {
            PlayerPrefs.DeleteKey(OwnedThemesKey);
            PlayerPrefs.DeleteKey(EquippedThemeKey);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void AddOwnedTheme(string id)
        {
            var list = OwnedThemes;
            if (string.IsNullOrEmpty(id) || list.Contains(id)) return;
            list.Add(id);
            PlayerPrefs.SetString(OwnedThemesKey, string.Join(",", list));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Theme đang dùng (đã kiểm: chưa mở bán / chưa có → Velvet).</summary>
        public static string EquippedTheme
        {
            get => ThemeRules.Effective(PlayerPrefs.GetString(EquippedThemeKey, ThemeCatalog.VelvetId), OwnedThemes);
            set
            {
                PlayerPrefs.SetString(EquippedThemeKey, value ?? ThemeCatalog.VelvetId);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        // ------------------------------------------------------------------ Bước C2: hướng dẫn lần đầu

        private const string TutorialKeyPrefix = "suitmerge.tutorial.seen.";

        /// <summary>Đã xem xong hướng dẫn "chỉ lần đầu" của level <paramref name="levelId"/> (L1: 3 bước Figma 65–67).</summary>
        public static bool TutorialSeen(int levelId) => PlayerPrefs.GetInt(TutorialKeyPrefix + levelId, 0) == 1;

        public static void SetTutorialSeen(int levelId, bool seen)
        {
            PlayerPrefs.SetInt(TutorialKeyPrefix + levelId, seen ? 1 : 0);
            PlayerPrefs.Save();
        }

        private static void SetFlag(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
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
