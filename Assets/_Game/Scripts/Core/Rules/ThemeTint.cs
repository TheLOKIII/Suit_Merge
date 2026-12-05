using System;
using System.Collections.Generic;

namespace SuitMerge.Core.Rules
{
    /// <summary>
    /// Docs 90 · T1 (03/12): đổi màu chữ tím Velvet sang tông của theme — giữ độ bão hoà + độ sáng (HSV), chỉ thay sắc độ (hue).
    /// Nhờ giữ S / V nên các màu Velvet khác nhau vẫn ra màu khác nhau → quy ngược về Velvet được khi đổi theme qua lại.
    /// Màu dạng số 0xRRGGBB.
    /// </summary>
    public static class ThemeTint
    {
        /// <summary>Màu có thuộc họ tím Velvet không (sắc độ 250°–335°, bão hoà ≥ <paramref name="minSat"/>).</summary>
        public static bool IsPurple(int rgb, float minSat)
        {
            ToHsv(rgb, out float h, out float s, out _);
            return h >= 250f && h <= 335f && s >= minSat;
        }

        /// <summary>Màu sáng (chữ phụ) hay tối (bóng / viền / chữ trên nền sáng).</summary>
        public static bool IsLight(int rgb)
        {
            ToHsv(rgb, out _, out _, out float v);
            return v > 0.55f;
        }

        /// <summary>Thay sắc độ của <paramref name="rgb"/> bằng <paramref name="hueDeg"/>, giữ bão hoà + độ sáng.</summary>
        public static int Shift(int rgb, float hueDeg)
        {
            ToHsv(rgb, out _, out float s, out float v);
            return FromHsv(hueDeg, s, v);
        }

        /// <summary>
        /// Bảng đổi màu: mỗi màu Velvet → màu theme (sáng dùng <paramref name="lightHue"/>, tối dùng <paramref name="darkHue"/>).
        /// Màu kết quả trùng nhau hoặc trùng một màu Velvet trong bảng → nhích kênh xanh 1 nấc cho tới khi khác (quy ngược được).
        /// </summary>
        public static int[] Table(IReadOnlyList<int> velvet, float lightHue, float darkHue)
        {
            var used = new HashSet<int>(velvet);
            var result = new int[velvet.Count];
            for (int i = 0; i < velvet.Count; i++)
            {
                int c = Shift(velvet[i], IsLight(velvet[i]) ? lightHue : darkHue);
                int step = (c & 0xFF) >= 0x80 ? -1 : 1;
                while (used.Contains(c)) c = (c & 0xFFFF00) | ((c & 0xFF) + step);
                used.Add(c);
                result[i] = c;
            }
            return result;
        }

        public static void ToHsv(int rgb, out float h, out float s, out float v)
        {
            float r = ((rgb >> 16) & 0xFF) / 255f, g = ((rgb >> 8) & 0xFF) / 255f, b = (rgb & 0xFF) / 255f;
            float max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min;
            v = max;
            s = max <= 0f ? 0f : d / max;
            if (d <= 0f) { h = 0f; return; }
            if (max == r) h = 60f * (((g - b) / d) % 6f);
            else if (max == g) h = 60f * ((b - r) / d + 2f);
            else h = 60f * ((r - g) / d + 4f);
            if (h < 0f) h += 360f;
        }

        public static int FromHsv(float h, float s, float v)
        {
            h = ((h % 360f) + 360f) % 360f;
            float c = v * s, x = c * (1f - Math.Abs(h / 60f % 2f - 1f)), m = v - c;
            float r, g, b;
            if (h < 60f) { r = c; g = x; b = 0f; }
            else if (h < 120f) { r = x; g = c; b = 0f; }
            else if (h < 180f) { r = 0f; g = c; b = x; }
            else if (h < 240f) { r = 0f; g = x; b = c; }
            else if (h < 300f) { r = x; g = 0f; b = c; }
            else { r = c; g = 0f; b = x; }
            return (To255(r + m) << 16) | (To255(g + m) << 8) | To255(b + m);
        }

        private static int To255(float f) => Math.Max(0, Math.Min(255, (int)Math.Round(f * 255f)));
    }
}
