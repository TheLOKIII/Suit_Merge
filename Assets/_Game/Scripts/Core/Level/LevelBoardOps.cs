using System;
using System.Collections.Generic;

namespace SuitMerge.Core.Level
{
    /// <summary>
    /// Level Editor (13/12): thao tác trên lưới token bàn của file level. Mọi hàm trả về lưới MỚI, không sửa lưới cũ.
    /// Chỉ đổi chữ token — không chứa luật chơi.
    /// </summary>
    public static class LevelBoardOps
    {
        public const string EmptyToken = ".";

        /// <summary>Lưới rows×cols toàn ô trống.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> CreateEmpty(int rows, int cols)
        {
            var result = new List<IReadOnlyList<string>>(rows);
            for (int r = 0; r < rows; r++)
            {
                var row = new string[cols];
                for (int c = 0; c < cols; c++) row[c] = EmptyToken;
                result.Add(row);
            }
            return result;
        }

        /// <summary>Đổi cỡ: giữ góc trên-trái, ô mới là ô trống, ô thừa bị cắt.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> Resize(IReadOnlyList<IReadOnlyList<string>> board, int rows, int cols)
        {
            if (rows < 1 || cols < 1) throw new ArgumentOutOfRangeException(nameof(rows), "Cỡ bàn phải từ 1 trở lên.");
            var result = new List<IReadOnlyList<string>>(rows);
            for (int r = 0; r < rows; r++)
            {
                var row = new string[cols];
                for (int c = 0; c < cols; c++)
                    row[c] = r < board.Count && c < board[r].Count ? board[r][c] : EmptyToken;
                result.Add(row);
            }
            return result;
        }

        /// <summary>Đặt 1 ô; ngoài bàn → trả lại bản sao không đổi.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> SetCell(IReadOnlyList<IReadOnlyList<string>> board, int row, int col, string token)
        {
            var result = new List<IReadOnlyList<string>>(board.Count);
            for (int r = 0; r < board.Count; r++)
            {
                var copy = new string[board[r].Count];
                for (int c = 0; c < copy.Length; c++) copy[c] = r == row && c == col ? token : board[r][c];
                result.Add(copy);
            }
            return result;
        }

        /// <summary>Lật trái ↔ phải.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> FlipHorizontal(IReadOnlyList<IReadOnlyList<string>> board)
        {
            var result = new List<IReadOnlyList<string>>(board.Count);
            foreach (IReadOnlyList<string> row in board)
            {
                var copy = new string[row.Count];
                for (int c = 0; c < copy.Length; c++) copy[c] = row[row.Count - 1 - c];
                result.Add(copy);
            }
            return result;
        }

        /// <summary>Lật trên ↔ dưới.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> FlipVertical(IReadOnlyList<IReadOnlyList<string>> board)
        {
            var result = new List<IReadOnlyList<string>>(board.Count);
            for (int r = board.Count - 1; r >= 0; r--) result.Add(new List<string>(board[r]).ToArray());
            return result;
        }

        /// <summary>Xoay 90° theo chiều kim đồng hồ: bàn R×C thành C×R.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> RotateClockwise(IReadOnlyList<IReadOnlyList<string>> board)
        {
            int rows = board.Count, cols = rows > 0 ? board[0].Count : 0;
            var result = new List<IReadOnlyList<string>>(cols);
            for (int r = 0; r < cols; r++)
            {
                var row = new string[rows];
                for (int c = 0; c < rows; c++) row[c] = board[rows - 1 - c][r];
                result.Add(row);
            }
            return result;
        }

        /// <summary>
        /// Màn có dữ liệu trỏ vào ô cố định (hướng dẫn, ô gợi ý của lá kịch bản, ô đặt sẵn) — lật / xoay bàn sẽ làm
        /// chúng chỉ sai chỗ, nên Level Editor khoá lật / xoay với màn này.
        /// </summary>
        public static bool HasCellReferences(LevelData level)
        {
            if (level.Tutorial.Count > 0 || level.Opening.HasValue) return true;
            foreach (DeckScriptEntry e in level.Deck.Script)
                if (e.Hint.Count > 0) return true;
            return false;
        }

        /// <summary>Đếm ô theo loại (token sai cú pháp không được đếm).</summary>
        public static int Count(IReadOnlyList<IReadOnlyList<string>> board, LevelCellKind kind)
        {
            int n = 0;
            foreach (IReadOnlyList<string> row in board)
                foreach (string token in row)
                    if (LevelCellToken.TryParse(token, out LevelCellToken cell) && cell.Kind == kind) n++;
            return n;
        }
    }
}
