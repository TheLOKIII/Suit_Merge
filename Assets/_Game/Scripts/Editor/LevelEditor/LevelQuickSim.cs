using System.Collections.Generic;
using System.IO;
using SuitMerge.Core.Config;
using SuitMerge.Core.Level;
using SuitMerge.Core.Simulation;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>Kết quả mô phỏng nhanh 1 màn (lưu trong phiên, theo số màn).</summary>
    public sealed class QuickSimResult
    {
        public int Id;
        /// <summary>Nội dung màn lúc đo — khác nội dung hiện tại → kết quả đã cũ.</summary>
        public string Json;
        public int GreedyGames, RandomGames;
        public double Greedy, GreedyRevive, Random, AverageTurns;
        public DifficultyBand? Band;
        public BandVerdict Verdict;
        public bool HasTutorial;
    }

    /// <summary>
    /// Level Editor Đợt 3: mô phỏng nhanh (kế hoạch đã chốt) — bot Tham lam 50 ván + bot Ngẫu nhiên 200 ván, KHÔNG hồi sinh,
    /// so tỉ lệ thắng của bot Tham lam với dải độ khó (<see cref="DifficultyBands"/>). Có nút "Đo kỹ" 300 ván Tham lam
    /// (giống cách đo trong Docs/LevelDesign). Thanh tiến độ bấm Huỷ được.
    /// </summary>
    public static class LevelQuickSim
    {
        public const int GreedyGames = 50, RandomGames = 200, PreciseGames = 300;
        private const string ConfigPath = "Assets/_Game/Data/Config/game_config.json";

        public static readonly Dictionary<int, QuickSimResult> Results = new Dictionary<int, QuickSimResult>();

        /// <summary>null = bạn huỷ.</summary>
        public static QuickSimResult Run(LevelData level, string json, bool precise)
        {
            GameConfig config = LoadConfig();
            int greedyGames = precise ? PreciseGames : GreedyGames;
            int randomGames = precise ? 0 : RandomGames;
            int total = greedyGames + randomGames;
            var greedy = new List<LevelRunStats>(greedyGames);
            var random = new List<LevelRunStats>(randomGames);
            try
            {
                for (int i = 0; i < total; i++)
                {
                    if (i % 5 == 0 && EditorUtility.DisplayCancelableProgressBar("Mô phỏng nhanh",
                            $"Màn {level.Id}: {(i < greedyGames ? "bot Tham lam" : "bot Ngẫu nhiên")} — ván {i + 1}/{total}", i / (float)total))
                        return null;
                    if (i < greedyGames) greedy.Add(LevelSimulator.PlayOne(level, BotKind.Greedy, (uint)(i + 1), config));
                    else random.Add(LevelSimulator.PlayOne(level, BotKind.Random, (uint)(i - greedyGames + 1), config));
                }
                // Hồi sinh: chạy lại cùng ván Tham lam có hồi sinh (chỉ để tham khảo).
                var revive = new List<LevelRunStats>(greedyGames);
                for (int i = 0; i < greedyGames; i++)
                {
                    if (i % 5 == 0 && EditorUtility.DisplayCancelableProgressBar("Mô phỏng nhanh", $"Màn {level.Id}: có hồi sinh — ván {i + 1}/{greedyGames}", i / (float)greedyGames))
                        return null;
                    revive.Add(LevelSimulator.PlayOne(level, BotKind.Greedy, (uint)(i + 1), config, revive: true));
                }

                uint seed = level.Deck.Random?.Seed ?? 0;
                var g = new LevelSimulationResult(level, BotKind.Greedy, seed, greedy);
                var gr = new LevelSimulationResult(level, BotKind.Greedy, seed, revive);
                var r = new LevelSimulationResult(level, BotKind.Random, seed, random);
                var result = new QuickSimResult
                {
                    Id = level.Id,
                    Json = json,
                    GreedyGames = greedyGames,
                    RandomGames = randomGames,
                    Greedy = g.WinRate,
                    GreedyRevive = gr.WinRateWithRevive,
                    Random = randomGames > 0 ? r.WinRate : double.NaN,
                    AverageTurns = g.AverageTurns,
                    Band = DifficultyBands.For(level),
                    Verdict = DifficultyBands.Judge(level, g.WinRate),
                    HasTutorial = level.Tutorial.Count > 0
                };
                Results[level.Id] = result;
                return result;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static GameConfig LoadConfig()
        {
            var config = new GameConfig();
            if (File.Exists(ConfigPath)) JsonUtility.FromJsonOverwrite(File.ReadAllText(ConfigPath), config);
            return config;
        }

        /// <summary>Màu theo kết luận: xanh đạt, đỏ khó quá, cam dễ quá, xám chưa rõ.</summary>
        public static Color VerdictColor(QuickSimResult r)
        {
            if (r.HasTutorial) return new Color(0.6f, 0.75f, 0.9f);
            switch (r.Verdict)
            {
                case BandVerdict.Within: return new Color(0.35f, 0.85f, 0.4f);
                case BandVerdict.TooHard: return new Color(1f, 0.4f, 0.35f);
                case BandVerdict.TooEasy: return new Color(1f, 0.7f, 0.25f);
                default: return Color.gray;
            }
        }

        public static string VerdictText(QuickSimResult r)
        {
            if (r.HasTutorial) return "Màn có hướng dẫn — bot thường thắng gần 100 %, không so dải.";
            switch (r.Verdict)
            {
                case BandVerdict.Within: return $"ĐẠT — nằm trong dải {r.Band}.";
                case BandVerdict.TooHard: return $"KHÓ QUÁ — thấp hơn dải {r.Band}.";
                case BandVerdict.TooEasy: return $"DỄ QUÁ — cao hơn dải {r.Band}.";
                default: return "Loại màn lạ — không có dải để so.";
            }
        }
    }
}
