namespace SuitMerge.Core.Level
{
    /// <summary>Docs 124: mức báo hiệu của 1 màn (nút CHƠI, ô Level, băng chữ, hệ số coin).</summary>
    public enum Hardness
    {
        Normal = 0,
        Hard = 1,
        VeryHard = 2,
    }

    /// <summary>
    /// Docs 124 (06/12, bạn chốt): phân loại theo "difficulty" trong file level —
    /// 4 = KHÓ (10, 15, 25, 35, 45), 5 = RẤT KHÓ (20, 30, 40, 50), còn lại thường (14/12: bạn chốt lại danh sách).
    /// Thắng màn KHÓ nhận coin thưởng ×2, RẤT KHÓ ×3 (rương giữ nguyên).
    /// </summary>
    public static class HardnessRules
    {
        public const int HardDifficulty = 4;
        public const int VeryHardDifficulty = 5;

        public static Hardness Of(int difficulty) =>
            difficulty >= VeryHardDifficulty ? Hardness.VeryHard : difficulty >= HardDifficulty ? Hardness.Hard : Hardness.Normal;

        public static Hardness Of(LevelData level) => level == null ? Hardness.Normal : Of(level.Difficulty);

        /// <summary>Hệ số coin thưởng khi thắng (huy hiệu ×2 / ×3 trên nút CHƠI).</summary>
        public static int CoinMultiplier(Hardness h) => h == Hardness.VeryHard ? 3 : h == Hardness.Hard ? 2 : 1;

        /// <summary>Số đầu lâu trên ô Level / băng chữ: KHÓ 1, RẤT KHÓ 3.</summary>
        public static int Skulls(Hardness h) => h == Hardness.VeryHard ? 3 : h == Hardness.Hard ? 1 : 0;
    }
}
