using System;
using SuitMerge.App;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước K2: công cụ thử Cửa hàng (chỉ trong Editor, chạy được cả lúc đang Play).
    /// Ép kết quả thanh toán giả lập để xem popup 57 / 58 / 59, đặt lại quà / Gói khởi đầu, cho Gói khởi đầu hết hạn ngay.
    /// </summary>
    public static class ShopDevMenu
    {
        private const string Root = "Suit Merge/Cửa hàng (thử)/";
        private const string Outcome = Root + "Kết quả thanh toán/";

        [MenuItem(Outcome + "Thành công (mặc định)", priority = 1)]
        private static void Success() => SetOutcome(StoreOutcome.Success);

        [MenuItem(Outcome + "Huỷ (popup 57)", priority = 2)]
        private static void Cancel() => SetOutcome(StoreOutcome.Cancelled);

        [MenuItem(Outcome + "Lỗi (popup 58)", priority = 3)]
        private static void Fail() => SetOutcome(StoreOutcome.Failed);

        [MenuItem(Outcome + "Mất mạng (popup 59)", priority = 4)]
        private static void Offline() => SetOutcome(StoreOutcome.Offline);

        [MenuItem(Outcome + "Thành công (mặc định)", true)]
        private static bool SuccessCheck() => Check(Outcome + "Thành công (mặc định)", StoreOutcome.Success);

        [MenuItem(Outcome + "Huỷ (popup 57)", true)]
        private static bool CancelCheck() => Check(Outcome + "Huỷ (popup 57)", StoreOutcome.Cancelled);

        [MenuItem(Outcome + "Lỗi (popup 58)", true)]
        private static bool FailCheck() => Check(Outcome + "Lỗi (popup 58)", StoreOutcome.Failed);

        [MenuItem(Outcome + "Mất mạng (popup 59)", true)]
        private static bool OfflineCheck() => Check(Outcome + "Mất mạng (popup 59)", StoreOutcome.Offline);

        private static void SetOutcome(StoreOutcome outcome)
        {
            PlayerPrefs.SetInt(FakeStore.DevOutcomeKey, (int)outcome);
            PlayerPrefs.Save();
            Debug.Log("[Cửa hàng (thử)] Lần mua tiếp theo: " + outcome);
        }

        private static bool Check(string path, StoreOutcome outcome)
        {
            Menu.SetChecked(path, FakeStore.NextOutcome == outcome);
            return true;
        }

        [MenuItem(Root + "Đặt lại Quà mỗi ngày + 3 lượt quảng cáo", priority = 20)]
        private static void ResetGifts()
        {
            SaveData.ResetGifts();
            Debug.Log("[Cửa hàng (thử)] Quà mỗi ngày và 3 lượt quảng cáo nhận lại được ngay.");
        }

        [MenuItem(Root + "Coi như đã qua L8 (để thử Gói khởi đầu)", priority = 21)]
        private static void ClearToLevel8()
        {
            SaveData.HighestLevelCleared = Math.Max(SaveData.HighestLevelCleared, 8);
            Debug.Log("[Cửa hàng (thử)] Tiến độ: đã qua L" + SaveData.HighestLevelCleared + ". Về Home (vào lại scene Home) để thấy popup Ưu đãi khởi đầu.");
        }

        [MenuItem(Root + "Đặt lại Gói khởi đầu (chưa hiện, chưa mua)", priority = 22)]
        private static void ResetStarter()
        {
            SaveData.ResetStarter();
            Debug.Log("[Cửa hàng (thử)] Gói khởi đầu về như mới. Lần vào Home kế tiếp (nếu đã qua L8) sẽ bật popup.");
        }

        [MenuItem(Root + "Cho Gói khởi đầu hết hạn ngay", priority = 23)]
        private static void ExpireStarter()
        {
            SaveData.StarterStartUtc = DateTime.UtcNow.AddHours(-49);
            SaveData.StarterExpiredShown = false;
            Debug.Log("[Cửa hàng (thử)] Gói khởi đầu đã hết hạn. Mở tab Cửa hàng để thấy popup Ưu đãi kết thúc.");
        }

        [MenuItem(Root + "Cộng 1.000 coin", priority = 40)]
        private static void AddCoins()
        {
            SaveData.AddCoins(1000);
            Debug.Log("[Cửa hàng (thử)] +1.000 coin → " + SaveData.Coins);
        }

        [MenuItem(Root + "Bỏ Gỡ quảng cáo (để mua lại)", priority = 41)]
        private static void ResetNoAds()
        {
            SaveData.NoAds = false;
            Debug.Log("[Cửa hàng (thử)] Đã bỏ trạng thái Gỡ quảng cáo.");
        }
    }
}
