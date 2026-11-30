using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SuitMerge.Core.Config;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;
using SuitMerge.Core.Shop;

namespace SuitMerge.Core.Simulation
{
    /// <summary>Bước D4 (gộp D5): kết quả 1 ván bot Tham lam CÓ booster.</summary>
    public sealed class BoosterRunStats
    {
        public bool Won { get; }
        public int Turns { get; }
        public LoseReason LoseReason { get; }
        /// <summary>Số lượt đã dùng mỗi booster (theo thứ tự <see cref="BoosterType"/>).</summary>
        public IReadOnlyList<int> Used { get; }

        public BoosterRunStats(bool won, int turns, LoseReason loseReason, int[] used)
        {
            Won = won;
            Turns = turns;
            LoseReason = loseReason;
            Used = used;
        }
    }

    /// <summary>Tổng hợp nhiều ván bot có booster trên 1 level.</summary>
    public sealed class BoosterSimulationResult
    {
        public LevelData Level { get; }
        /// <summary>Kho booster bot mang vào mỗi ván.</summary>
        public IReadOnlyList<int> Budget { get; }
        public IReadOnlyList<BoosterRunStats> Runs { get; }

        public BoosterSimulationResult(LevelData level, int[] budget, IReadOnlyList<BoosterRunStats> runs)
        {
            Level = level;
            Budget = budget;
            Runs = runs;
        }

        public int Games => Runs.Count;
        public double WinRate => Games == 0 ? 0 : Runs.Count(r => r.Won) / (double)Games;
        /// <summary>Trung bình số lượt dùng booster <paramref name="type"/> mỗi ván.</summary>
        public double AverageUsed(BoosterType type) => Games == 0 ? 0 : Runs.Average(r => r.Used[(int)type]);
    }

    /// <summary>
    /// Bước D4 (gộp D5) — bot Tham lam BIẾT DÙNG booster, để đo độ khó khi người chơi có booster. Chỉ dùng GameSession.
    /// Kho mỗi ván = quà mở khoá của các booster đã mở ở level đó (Hoàn tác ×3, Đổi lá / Búa / Joker ×1) — mặc định;
    /// truyền <c>budget</c> để thử kho khác. Cách dùng (mỗi lượt tối đa 1 lần mỗi loại):
    /// <list type="bullet">
    /// <item><b>Búa</b>: bàn còn ≤ 2 ô trống → đập lá hạng thấp nhất (trước khi đi).</item>
    /// <item><b>Đổi lá</b>: lá trên tay không ghép được (điểm 0) mà lá KẾ TIẾP ghép được → đổi.</item>
    /// <item><b>Joker</b>: lá đơn trên tay không ghép được mà Joker ghép được → biến Joker.</item>
    /// <item><b>Hoàn tác</b>: đi xong bàn còn ≤ 1 ô trống → lùi, thử hết các ô, chọn ô để lại nhiều ô trống nhất (rồi điểm).</item>
    /// </list>
    /// Không hồi sinh (đo riêng tác dụng booster). Cùng level + seed bot → cùng kết quả.
    /// </summary>
    public static class BoosterBot
    {
        public static int[] DefaultBudget(LevelData level)
        {
            var budget = new int[4];
            for (int i = 0; i < 4; i++)
            {
                var t = (BoosterType)i;
                if (BoosterRules.IsUnlocked(t, BoosterContext.Level, level.Id)) budget[i] = BoosterRules.UnlockGift(t);
            }
            return budget;
        }

        public static BoosterSimulationResult Run(LevelData level, int games, GameConfig config, int[] budget = null)
        {
            budget ??= DefaultBudget(level);
            var runs = new List<BoosterRunStats>(games);
            for (int i = 0; i < games; i++) runs.Add(PlayOne(level, (uint)(i + 1), config, budget));
            return new BoosterSimulationResult(level, (int[])budget.Clone(), runs);
        }

        public static BoosterRunStats PlayOne(LevelData level, uint botSeed, GameConfig config, int[] budget)
        {
            var session = new GameSession(config);
            session.StartLevel(level);
            var rng = new SeededRng(botSeed ^ 0x9E3779B9u);
            int[] left = (int[])budget.Clone();
            var used = new int[4];

            while (session.Turn < LevelSimulator.MaxTurns && session.Status == GameStatus.Playing)
            {
                // Búa: bàn sắp đầy
                if (Has(left, BoosterType.Hammer) && EmptyCount(session) <= 2)
                {
                    List<CellPos> lowest = GameSession.LowestCards(session.Board, 1);
                    if (lowest.Count == 1 && session.UseHammer(lowest[0]) != null) Spend(left, used, BoosterType.Hammer);
                }

                if (!session.CurrentPiece.IsPair)
                {
                    int now = BestSingleScore(session);
                    // Đổi lá: lá này vô dụng, lá kế tiếp ghép được
                    if (now == 0 && Has(left, BoosterType.Swap) && session.CanUse(BoosterType.Swap) == BoosterDenyReason.None)
                    {
                        session.UseSwap();
                        bool better = !session.CurrentPiece.IsPair && BestSingleScore(session) > 0;
                        if (better) Spend(left, used, BoosterType.Swap);
                        else session.UseSwap(); // đổi lại (thử không tốn lượt)
                    }
                    // Joker: vẫn vô dụng → thử Joker
                    if (!session.CurrentPiece.IsPair && BestSingleScore(session) == 0 && Has(left, BoosterType.Joker)
                        && session.CanUse(BoosterType.Joker) == BoosterDenyReason.None)
                    {
                        GameSession.Snapshot before = session.CaptureSnapshot();
                        session.UseJoker();
                        if (BestSingleScore(session) > 0) Spend(left, used, BoosterType.Joker);
                        else session.RestoreSnapshot(before);
                    }
                }

                if (!PlayGreedy(session, rng)) break;

                // Hoàn tác: nước vừa đi làm bàn gần đầy → lùi và đi lại nước tốt nhất (thử hết các ô)
                if (session.Status == GameStatus.Playing && EmptyCount(session) <= 1 && Has(left, BoosterType.Undo)
                    && session.UseUndo() != null)
                {
                    Spend(left, used, BoosterType.Undo);
                    if (!PlayLookahead(session)) break;
                }
            }
            return new BoosterRunStats(session.IsWon, session.Turn, session.LoseReason, used);
        }

        private static bool Has(int[] left, BoosterType t) => left[(int)t] > 0;

        private static void Spend(int[] left, int[] used, BoosterType t)
        {
            left[(int)t]--;
            used[(int)t]++;
        }

        private static int EmptyCount(GameSession s) => s.Board.AllPositions().Count(p => s.Board.IsPlaceable(p));

        private static List<CellPos> ValidCells(GameSession s) => LevelSimulator.ValidCells(s);

        private static int BestSingleScore(GameSession s)
        {
            int best = 0;
            foreach (CellPos p in ValidCells(s)) best = Math.Max(best, s.PreviewPiece(p).ScoreGain);
            return best;
        }

        /// <summary>1 lượt bot Tham lam (đúng cách chọn của LevelSimulator). false = không đi được.</summary>
        private static bool PlayGreedy(GameSession s, SeededRng rng)
        {
            if (s.CurrentPiece.IsPair)
            {
                List<PairBot.Move> moves = PairBot.ValidMoves(s);
                if (moves.Count == 0) return false;
                return PairBot.Play(s, PairBot.ChooseGreedy(moves, rng)).Accepted;
            }
            List<CellPos> cells = LevelSimulator.ValidCells(s);
            if (cells.Count == 0) return false;
            return s.PlacePiece(LevelSimulator.ChooseGreedy(s, cells, rng)).Accepted;
        }

        /// <summary>Thử hết các ô (lá đơn) / nước (khối đôi): không thua → nhiều ô trống nhất → nhiều điểm nhất.</summary>
        private static bool PlayLookahead(GameSession s)
        {
            GameSession.Snapshot start = s.CaptureSnapshot();
            var options = new List<Action>();
            if (s.CurrentPiece.IsPair)
                foreach (PairBot.Move m in PairBot.ValidMoves(s)) options.Add(() => PairBot.Play(s, m));
            else
                foreach (CellPos p in ValidCells(s)) options.Add(() => s.PlacePiece(p));
            if (options.Count == 0) return false;

            int bestIndex = 0;
            (int alive, int empty, int score) bestKey = (-1, -1, -1);
            for (int i = 0; i < options.Count; i++)
            {
                options[i]();
                var key = (s.Status == GameStatus.Lost ? 0 : 1, EmptyCount(s), s.Score);
                if (key.CompareTo(bestKey) > 0)
                {
                    bestKey = key;
                    bestIndex = i;
                }
                s.RestoreSnapshot(start);
            }
            options[bestIndex]();
            return true;
        }

        // ------------------------------------------------------------------ Báo cáo

        /// <summary>Bảng markdown: bot Tham lam không booster / có booster (kho mặc định).</summary>
        public static string ToMarkdown(IReadOnlyList<LevelSimulationResult> plain, IReadOnlyList<BoosterSimulationResult> boosted)
        {
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.AppendLine("| Lv | Kho booster | Tham lam: thắng | + booster | Hoàn tác / ván | Đổi lá | Búa | Joker |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|");
            foreach (BoosterSimulationResult b in boosted)
            {
                LevelSimulationResult p = plain.FirstOrDefault(r => r.Level.Id == b.Level.Id);
                string kho = string.Join(" ", Enumerable.Range(0, 4).Where(i => b.Budget[i] > 0)
                    .Select(i => new[] { "HT", "ĐL", "Búa", "JK" }[i] + "×" + b.Budget[i]));
                sb.AppendLine(string.Format(ci, "| {0} | {1} | {2:0}% | {3:0}% | {4:0.0} | {5:0.0} | {6:0.0} | {7:0.0} |",
                    b.Level.Id, kho.Length == 0 ? "—" : kho, (p?.WinRate ?? 0) * 100, b.WinRate * 100,
                    b.AverageUsed(BoosterType.Undo), b.AverageUsed(BoosterType.Swap), b.AverageUsed(BoosterType.Hammer),
                    b.AverageUsed(BoosterType.Joker)));
            }
            return sb.ToString();
        }
    }
}
