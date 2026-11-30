using System;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>Kết quả 1 lần thanh toán (giả lập).</summary>
    public enum StoreOutcome
    {
        Success,
        /// <summary>Figma 57 — người chơi huỷ.</summary>
        Cancelled,
        /// <summary>Figma 58 — cửa hàng báo lỗi.</summary>
        Failed,
        /// <summary>Figma 59 — mất kết nối.</summary>
        Offline
    }

    /// <summary>
    /// Bước K2: cửa hàng giả lập (chưa nối Google Play / App Store). Mặc định luôn mua thành công.
    /// Trong Editor: menu Suit Merge › Cửa hàng (thử) › Kết quả thanh toán ép ra Huỷ / Lỗi / Mất mạng để thử popup 57–59.
    /// Bản build luôn thành công.
    /// </summary>
    public static class FakeStore
    {
        /// <summary>Thời gian "Đang xử lý" (Figma 54).</summary>
        public const float ProcessingSeconds = 1.5f;

        /// <summary>Khoá PlayerPrefs lưu kết quả ép (chỉ đọc trong Editor).</summary>
        public const string DevOutcomeKey = "suitmerge.dev.store_outcome";

        public static StoreOutcome NextOutcome
        {
            get
            {
#if UNITY_EDITOR
                int v = PlayerPrefs.GetInt(DevOutcomeKey, 0);
                return Enum.IsDefined(typeof(StoreOutcome), v) ? (StoreOutcome)v : StoreOutcome.Success;
#else
                return StoreOutcome.Success;
#endif
            }
        }
    }

    /// <summary>
    /// Bước K2: quảng cáo thưởng giả lập — xem là nhận ngay (cùng cách với Hồi sinh bước C1 đã chốt).
    /// Sau này thay phần thân bằng SDK quảng cáo thật; nơi gọi giữ nguyên.
    /// </summary>
    public static class FakeAds
    {
        public static void ShowRewarded(Action<bool> done)
        {
            Debug.Log("[Suit Merge] Quảng cáo thưởng (giả lập): đã xem xong");
            done?.Invoke(true);
        }
    }
}
