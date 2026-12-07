using System;

namespace SuitMerge.Core.Progress
{
    /// <summary>
    /// 07/12 (Q20-A, Q21-A): luật nhịp chạy thanh Loading và mốc chữ trạng thái — thuần C#, có unit test.
    /// - Tổng thời lượng tối thiểu ~2,4 s; kẹp bước thời gian mỗi khung hình ≤ 0,05 s để không nhảy cóc từ 0%.
    /// - Nhịp 3 đoạn tự nhiên (0→35% nhanh · 35→75% chậm đều có độ chững nhẹ · 75→100% lướt mượt) + giữ 100% 0,25 s.
    /// - 4 mốc chữ trạng thái: dữ liệu → giao diện &amp; âm thanh → chuẩn bị bàn chơi → Sẵn sàng!
    /// </summary>
    public static class LoadingPacing
    {
        public const float DefaultMinDuration = 2.4f;
        public const float HoldAtFullSeconds = 0.25f;
        public const float MaxStepDelta = 0.05f;

        public const string KeyData = "loading.data";
        public const string KeyAssets = "loading.assets";
        public const string KeyTable = "loading.status";
        public const string KeyReady = "loading.ready";

        /// <summary>
        /// Đổi thời gian chuẩn hoá <paramref name="normalizedTime"/> (0..1) thành tiến độ hiển thị (0..1)
        /// theo nhịp tải có độ chững nhẹ tự nhiên, luôn tăng đơn điệu.
        /// </summary>
        public static float Evaluate(float normalizedTime)
        {
            if (normalizedTime <= 0f) return 0f;
            if (normalizedTime >= 1f) return 1f;

            // Đoạn 1 (0..0.28 thời gian → 0..0.35 thanh): tăng nhanh lúc mới mở game (ease-out)
            if (normalizedTime < 0.28f)
            {
                float u = normalizedTime / 0.28f;
                float eased = 1f - (1f - u) * (1f - u);
                return 0.35f * eased;
            }

            // Đoạn 2 (0.28..0.72 thời gian → 0.35..0.75 thanh): chậm đều, có độ chững nhẹ quanh giữa
            if (normalizedTime < 0.72f)
            {
                float u = (normalizedTime - 0.28f) / 0.44f;
                // Pha trộn tuyến tính + sin nhẹ để nhịp hơi chậm giữa đoạn mà vẫn tăng đơn điệu
                float shaped = u - 0.06f * (float)Math.Sin(u * Math.PI * 2.0);
                return 0.35f + 0.40f * shaped;
            }

            // Đoạn 3 (0.72..1.00 thời gian → 0.75..1.00 thanh): lướt mượt lên 100% (smoothstep)
            {
                float u = (normalizedTime - 0.72f) / 0.28f;
                float smooth = u * u * (3f - 2f * u);
                return 0.75f + 0.25f * smooth;
            }
        }

        /// <summary>Khoá chuỗi trạng thái tương ứng với tiến độ hiển thị (0..1) theo Q21-A.</summary>
        public static string StatusKey(float progress)
        {
            if (progress >= 0.995f) return KeyReady;
            if (progress >= 0.75f) return KeyTable;
            if (progress >= 0.35f) return KeyAssets;
            return KeyData;
        }
    }
}
