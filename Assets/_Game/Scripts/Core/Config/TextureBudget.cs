using System;

namespace SuitMerge.Core.Config
{
    /// <summary>
    /// Docs 99 · T1 / T3 (bạn chốt 03/12): luật nén ảnh Art theo nền tảng.
    ///   · Ui    — nút, khung, lá, icon, chữ vẽ: Android ASTC 4×4 (8 bit / điểm ảnh, giữ viền sắc), Windows BC7.
    ///   · Large — nền, hero, tia sáng, splash: Android ASTC 6×6, Windows BC7.
    ///   · Raw   — icon app (Player Settings tự lấy ảnh gốc): giữ không nén.
    /// Editor vẫn dùng bản gốc không nén (chỉ thêm ghi đè cho Android / Standalone).
    /// </summary>
    public static class TextureBudget
    {
        public enum Kind { Ui, Large, Raw }

        public const string Root = "Assets/_Game/Art/Images/";

        /// <summary>Ảnh có cạnh dài ≤ số này (và thuộc nhóm Ui) được gộp vào Sprite Atlas của theme (T3).</summary>
        public const int AtlasMaxSide = 256;

        /// <summary>Cỡ mỗi trang atlas (an toàn cho máy yếu).</summary>
        public const int AtlasPageSize = 2048;

        public static bool InScope(string path) =>
            path != null && path.Replace('\\', '/').StartsWith(Root, StringComparison.Ordinal) &&
            path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);

        public static Kind Classify(string path)
        {
            string p = path.Replace('\\', '/');
            string file = p.Substring(p.LastIndexOf('/') + 1);
            if (p.Contains("/Images/App/") && file.StartsWith("AppIcon", StringComparison.Ordinal)) return Kind.Raw;
            if (p.IndexOf("background", StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.Contains("/Hero/") || file.Contains("Hero") || file.Contains("Rays") || file.StartsWith("Splash", StringComparison.Ordinal))
                return Kind.Large;
            return Kind.Ui;
        }

        /// <summary>Nhóm atlas của ảnh: thư mục theme ngay dưới Images (Velvet / Ink / Neon / Common…); null = không gộp.</summary>
        public static string AtlasGroup(string path, int width, int height)
        {
            if (!InScope(path) || Classify(path) != Kind.Ui || Math.Max(width, height) > AtlasMaxSide) return null;
            string rest = path.Replace('\\', '/').Substring(Root.Length);
            int slash = rest.IndexOf('/');
            return slash > 0 ? rest.Substring(0, slash) : null;
        }

        /// <summary>
        /// Có ghi đè nén cho ảnh gốc không (T1). Ảnh đã gói vào Sprite Atlas (<see cref="AtlasGroup"/> ≠ null) để KHÔNG nén:
        /// atlas tự nén ASTC / BC7 một lần (bản build chỉ chứa trang atlas) — nén cả ảnh gốc là nén 2 lần, ảnh mờ / lệch màu
        /// và Unity cảnh báo "Source Texture … is using compressed format" (Claude 08/12, Đợt 3a). Icon app (Raw) cũng giữ gốc.
        /// </summary>
        public static bool CompressSource(string path, int width, int height) =>
            Classify(path) != Kind.Raw && AtlasGroup(path, width, height) == null;

        /// <summary>Byte bộ nhớ ước tính: không nén 4 B/điểm, ASTC 4×4 / BC7 1 B, ASTC 6×6 ≈ 0,45 B.</summary>
        public static long EstimateBytes(int width, int height, Kind kind, bool compressed)
        {
            long px = (long)width * height;
            if (!compressed || kind == Kind.Raw) return px * 4;
            return kind == Kind.Large ? (long)(px * 0.445) : px;
        }
    }
}
