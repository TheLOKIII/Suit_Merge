using SuitMerge.Core.Level;

namespace SuitMerge.Core.Simulation
{
    /// <summary>So tỉ lệ thắng với dải mục tiêu.</summary>
    public enum BandVerdict
    {
        /// <summary>Màn không có dải (loại màn lạ).</summary>
        Unknown,
        /// <summary>Thấp hơn dải → màn khó quá.</summary>
        TooHard,
        Within,
        /// <summary>Cao hơn dải → màn dễ quá.</summary>
        TooEasy
    }

    /// <summary>Dải tỉ lệ thắng mục tiêu của 1 màn (0..1).</summary>
    public readonly struct DifficultyBand
    {
        public double Min { get; }
        public double Max { get; }

        public DifficultyBand(double min, double max)
        {
            Min = min;
            Max = max;
        }

        public BandVerdict Judge(double winRate) =>
            winRate < Min ? BandVerdict.TooHard : winRate > Max ? BandVerdict.TooEasy : BandVerdict.Within;

        public override string ToString() =>
            Max >= 1 ? $"≥ {Min * 100:0}%" : $"{Min * 100:0}–{Max * 100:0}%";
    }

    /// <summary>
    /// Level Editor (13/12): dải tỉ lệ thắng mục tiêu (bot Tham lam, KHÔNG hồi sinh, không booster — bước C3 + Docs 100):
    /// Onboarding ≥ 90 % · Relief ≥ 80 % · Buildup 50–80 % · Peak 30–60 % · độ khó 5 (RẤT KHÓ) 30–45 %.
    /// </summary>
    public static class DifficultyBands
    {
        public const int VeryHardDifficulty = 5;

        /// <summary>Dải của màn; null nếu loại màn không có dải.</summary>
        public static DifficultyBand? For(LevelData level) => level == null ? (DifficultyBand?)null : For(level.Type, level.Difficulty);

        public static DifficultyBand? For(string type, int difficulty)
        {
            if (difficulty >= VeryHardDifficulty) return new DifficultyBand(0.30, 0.45);
            switch (type)
            {
                case "Onboarding": return new DifficultyBand(0.90, 1.0);
                case "Relief": return new DifficultyBand(0.80, 1.0);
                case "Buildup": return new DifficultyBand(0.50, 0.80);
                case "Peak": return new DifficultyBand(0.30, 0.60);
                default: return null;
            }
        }

        public static BandVerdict Judge(LevelData level, double winRate) =>
            For(level) is DifficultyBand band ? band.Judge(winRate) : BandVerdict.Unknown;
    }
}
