using System.Collections.Generic;
using System.Linq;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Level
{
    /// <summary>Kết quả <see cref="LevelLint"/>: lỗi (màn không chơi xong được) + cảnh báo (có thể nhầm).</summary>
    public sealed class LevelLintResult
    {
        public List<string> Errors { get; } = new List<string>();
        public List<string> Warnings { get; } = new List<string>();
        public bool Ok => Errors.Count == 0;
    }

    /// <summary>
    /// Level Editor (13/12): kiểm tra THÊM cho người làm màn, bổ sung cho lỗi cú pháp của <see cref="LevelLoader"/>.
    /// Chỉ chạy trên dữ liệu đã đọc được (không đọc file). Không sửa gì.
    /// </summary>
    public static class LevelLint
    {
        /// <summary>Cỡ bàn công cụ hỗ trợ (bạn chốt 13/12: 4×4 đến 6×6 — vừa màn hình điện thoại).</summary>
        public const int MinBoardSize = 4, MaxBoardSize = 6;

        /// <summary>HUD hiện tối đa 2 mục tiêu (Docs 129).</summary>
        public const int MaxGoals = 2;

        public const int MinDifficulty = 1, MaxDifficulty = 5;

        /// <summary>Các loại màn theo LDD đang dùng.</summary>
        public static readonly string[] KnownTypes = { "Onboarding", "Relief", "Buildup", "Peak" };

        public static LevelLintResult Check(LevelData level)
        {
            var result = new LevelLintResult();
            if (level == null || level.Rows == 0)
            {
                result.Errors.Add("Màn chưa có bàn chơi.");
                return result;
            }

            if (level.Rows < MinBoardSize || level.Rows > MaxBoardSize || level.Cols < MinBoardSize || level.Cols > MaxBoardSize)
                result.Warnings.Add($"Bàn {level.Cols}×{level.Rows} ngoài cỡ hỗ trợ {MinBoardSize}×{MinBoardSize} – {MaxBoardSize}×{MaxBoardSize}: ô có thể quá to / quá nhỏ trên điện thoại.");
            if (level.Rows != level.Cols)
                result.Warnings.Add($"Bàn {level.Rows} hàng × {level.Cols} cột sẽ dư lề trong khung vuông.");
            if (!KnownTypes.Contains(level.Type))
                result.Warnings.Add($"Loại màn \"{level.Type}\" không thuộc {string.Join(" / ", KnownTypes)} — mô phỏng sẽ không có dải độ khó để so.");
            if (level.Difficulty < MinDifficulty || level.Difficulty > MaxDifficulty)
                result.Warnings.Add($"Độ khó {level.Difficulty} ngoài 1–5.");
            if (level.Goals.Count == 0)
                result.Errors.Add("Màn chưa có mục tiêu nào.");
            if (level.Goals.Count > MaxGoals)
                result.Warnings.Add($"Có {level.Goals.Count} mục tiêu — ô MỤC TIÊU chỉ hiện tối đa {MaxGoals}.");

            Board board;
            try
            {
                board = level.CreateBoard();
            }
            catch (System.Exception e)
            {
                result.Errors.Add("Bàn chơi lỗi: " + e.Message);
                return result;
            }

            CheckGoals(level, board, result);
            CheckBlockerIntro(level, board, result);
            return result;
        }

        private static void CheckGoals(LevelData level, Board board, LevelLintResult result)
        {
            int stones = 0, faceDown = 0, ice = 0, bombs = 0;
            var sigils = new List<Suit>();
            foreach (CellPos p in board.AllPositions())
            {
                Cell cell = board[p];
                if (!cell.Exists) continue;
                if (cell.HasStone) stones++;
                if (cell.Sigil != Suit.None) sigils.Add(cell.Sigil);
                Card card = cell.Card;
                if (card == null) continue;
                if (card.FaceDown) faceDown++;
                if (card.IceLayers > 0) ice++;
                if (card.BombCountdown.HasValue) bombs++;
            }

            for (int i = 0; i < level.Goals.Count; i++)
            {
                GoalData g = level.Goals[i];
                string name = $"Mục tiêu {i + 1} ({LevelLoader.Describe(g)})";
                switch (g.Type)
                {
                    case GoalType.ClearBlocker:
                        int have = g.Blocker == BlockerType.Stone ? stones
                            : g.Blocker == BlockerType.FaceDown ? faceDown
                            : g.Blocker == BlockerType.Ice ? ice
                            : g.Blocker == BlockerType.Bomb ? bombs : 0;
                        if (have == 0) result.Errors.Add($"{name}: bàn không có {BlockerName(g.Blocker)} nào.");
                        else if (have < g.Count) result.Errors.Add($"{name}: bàn chỉ có {have} {BlockerName(g.Blocker)}, cần phá {g.Count}.");
                        else if (have > g.Count) result.Warnings.Add($"{name}: bàn có {have} {BlockerName(g.Blocker)}. Có thể thắng khi còn {have - g.Count} trên bàn.");
                        break;
                    case GoalType.SigilTrigger:
                        if (sigils.Count == 0) result.Errors.Add($"{name}: bàn không có Ô ấn nào.");
                        else if (g.Suit != Suit.None && !sigils.Contains(g.Suit))
                            result.Errors.Add($"{name}: bàn không có Ô ấn chất {g.Suit.ToCode()}.");
                        break;
                    case GoalType.SuitTrigger:
                        if (!level.EnabledSuitEffects.Contains(g.Suit))
                            result.Errors.Add($"{name}: chất này chưa bật trong \"Chất bật\".");
                        break;
                }
            }
        }

        /// <summary>Vật cản xuất hiện trước màn giới thiệu của nó (Đá 16, Lá úp 21, Băng 26, Ô ấn 31, Bom 41).</summary>
        private static void CheckBlockerIntro(LevelData level, Board board, LevelLintResult result)
        {
            foreach (BlockerKind kind in LevelBlockers.KindsOn(board))
            {
                int intro = LevelBlockers.IntroLevel(kind);
                if (level.Id < intro)
                    result.Warnings.Add($"{KindName(kind)} được giới thiệu ở màn {intro} — màn {level.Id} dùng sớm hơn nên người chơi chưa thấy popup hướng dẫn.");
            }
        }

        private static string BlockerName(BlockerType b)
        {
            switch (b)
            {
                case BlockerType.Stone: return "Đá";
                case BlockerType.FaceDown: return "Lá úp";
                case BlockerType.Ice: return "lá Băng";
                case BlockerType.Bomb: return "Bom";
                default: return "vật cản";
            }
        }

        private static string KindName(BlockerKind k)
        {
            switch (k)
            {
                case BlockerKind.Stone: return "Đá";
                case BlockerKind.FaceDown: return "Lá úp";
                case BlockerKind.Ice: return "Băng";
                case BlockerKind.Sigil: return "Ô ấn";
                default: return "Bom";
            }
        }
    }
}
