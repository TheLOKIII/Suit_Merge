using System.Collections.Generic;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Level
{
    /// <summary>Bước E6: 5 loại vật cản có popup giới thiệu (Figma 41–45), theo thứ tự mở trong spec 12.3.</summary>
    public enum BlockerKind
    {
        Stone,
        FaceDown,
        Ice,
        Sigil,
        Bomb
    }

    /// <summary>Bước E6: vật cản có trên bàn của level — để hiện popup giới thiệu lần đầu gặp.</summary>
    public static class LevelBlockers
    {
        /// <summary>Màn mở từng vật cản (spec 12.3): Đá 16, Lá úp 21, Băng 26, Ô ấn 31, Bom 41.</summary>
        public static int IntroLevel(BlockerKind kind)
        {
            switch (kind)
            {
                case BlockerKind.Stone: return 16;
                case BlockerKind.FaceDown: return 21;
                case BlockerKind.Ice: return 26;
                case BlockerKind.Sigil: return 31;
                default: return 41;
            }
        }

        /// <summary>Các loại vật cản có trên <paramref name="board"/>, theo thứ tự <see cref="BlockerKind"/>, không trùng.</summary>
        public static List<BlockerKind> KindsOn(Board board)
        {
            var found = new bool[5];
            if (board != null)
                foreach (CellPos p in board.AllPositions())
                {
                    Cell cell = board[p];
                    if (!cell.Exists) continue;
                    if (cell.HasStone) found[(int)BlockerKind.Stone] = true;
                    if (cell.Sigil != Suit.None) found[(int)BlockerKind.Sigil] = true;
                    Card card = cell.Card;
                    if (card == null) continue;
                    if (card.FaceDown) found[(int)BlockerKind.FaceDown] = true;
                    if (card.IceLayers > 0) found[(int)BlockerKind.Ice] = true;
                    if (card.BombCountdown.HasValue) found[(int)BlockerKind.Bomb] = true;
                }
            var list = new List<BlockerKind>();
            for (int i = 0; i < found.Length; i++)
                if (found[i]) list.Add((BlockerKind)i);
            return list;
        }
    }
}
