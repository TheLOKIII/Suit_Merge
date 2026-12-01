using System;

namespace SuitMerge.Core.Config
{
    /// <summary>Ghim ngang: góc trái / giữa / góc phải / tràn ngang / theo tỉ lệ (vd 3 tab chia đều).</summary>
    public enum PinH { Left, Center, Right, Stretch, Proportional }

    /// <summary>Ghim dọc: mép trên / giữa / mép dưới / giãn theo chiều cao.</summary>
    public enum PinV { Top, Middle, Bottom, Stretch }

    /// <summary>
    /// Bước R (01/12): toán bố cục co giãn (không phụ thuộc Unity để kiểm thử được).
    /// Toạ độ dùng gốc dưới-trái như RectTransform; "top / bottom" đo từ mép trên như Figma.
    /// </summary>
    public static class ScreenLayout
    {
        public const float DesignWidth = 500f, DesignHeight = 1080f;

        /// <summary>
        /// Vùng an toàn (pixel màn) → hình chữ nhật trong cha (đơn vị canvas, gốc dưới-trái) + tỉ lệ thu nhỏ đều để khung thiết kế vừa:
        /// vùng an toàn thấp / hẹp hơn thiết kế → thu (scale &lt; 1); rộng / cao hơn → giữ 1 (khung lớn hơn, con ghim theo vùng).
        /// </summary>
        public static (float x, float y, float w, float h, float scale) FitSafeArea(
            float safeX, float safeY, float safeW, float safeH, float screenW, float screenH,
            float parentW, float parentH, float designW = DesignWidth, float designH = DesignHeight)
        {
            if (screenW <= 0f || screenH <= 0f) return (0f, 0f, parentW, parentH, 1f);
            float x = safeX / screenW * parentW, y = safeY / screenH * parentH;
            float w = safeW / screenW * parentW, h = safeH / screenH * parentH;
            float scale = Math.Min(1f, Math.Min(w / designW, h / designH));
            if (scale < 0.01f) scale = 0.01f;
            return (x, y, w, h, scale);
        }

        /// <summary>
        /// Vùng dọc theo toạ độ Figma trong khung cha: đáy (<paramref name="bottomFromTop"/>) ≤ <paramref name="topEnd"/> → mép trên;
        /// đỉnh (<paramref name="topFromTop"/>) ≥ <paramref name="bottomStart"/> → mép dưới; còn lại → giữa.
        /// </summary>
        public static PinV Vertical(float topFromTop, float bottomFromTop, float topEnd, float bottomStart) =>
            bottomFromTop <= topEnd ? PinV.Top : topFromTop >= bottomStart ? PinV.Bottom : PinV.Middle;

        /// <summary>Neo (anchorMin / anchorMax) cho cách ghim; <paramref name="centerRatio"/> = tâm ngang / bề ngang cha (dùng khi theo tỉ lệ).</summary>
        public static (float minX, float minY, float maxX, float maxY) Anchors(PinH h, PinV v, float centerRatio)
        {
            float a, b, c, d;
            switch (h)
            {
                case PinH.Left: a = 0f; b = 0f; break;
                case PinH.Right: a = 1f; b = 1f; break;
                case PinH.Stretch: a = 0f; b = 1f; break;
                case PinH.Proportional: a = b = centerRatio; break;
                default: a = b = 0.5f; break;
            }
            switch (v)
            {
                case PinV.Bottom: c = 0f; d = 0f; break;
                case PinV.Top: c = 1f; d = 1f; break;
                case PinV.Stretch: c = 0f; d = 1f; break;
                default: c = d = 0.5f; break;
            }
            return (a, c, b, d);
        }

        /// <summary>
        /// Đổi neo mà giữ nguyên hình chữ nhật (<paramref name="minX"/>…<paramref name="maxY"/>, trong cha cỡ <paramref name="parentW"/>×<paramref name="parentH"/>):
        /// trả offsetMin / offsetMax mới.
        /// </summary>
        public static (float offMinX, float offMinY, float offMaxX, float offMaxY) Offsets(
            float minX, float minY, float maxX, float maxY, float parentW, float parentH,
            float aMinX, float aMinY, float aMaxX, float aMaxY) =>
            (minX - aMinX * parentW, minY - aMinY * parentH, maxX - aMaxX * parentW, maxY - aMaxY * parentH);

        /// <summary>Hình chữ nhật thật trong cha cỡ <paramref name="parentW"/>×<paramref name="parentH"/> từ neo + offset (như RectTransform).</summary>
        public static (float minX, float minY, float maxX, float maxY) Resolve(
            float aMinX, float aMinY, float aMaxX, float aMaxY, float offMinX, float offMinY, float offMaxX, float offMaxY, float parentW, float parentH) =>
            (aMinX * parentW + offMinX, aMinY * parentH + offMinY, aMaxX * parentW + offMaxX, aMaxY * parentH + offMaxY);
    }
}
