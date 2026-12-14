using System;
using System.Collections.Generic;
using SuitMerge.Core.Config;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Deck
{
    /// <summary>
    /// Sinh lá chế độ Endless (spec 5.2):
    /// H = rank cao nhất đang có trên bàn (bàn trống → endlessStartHighest = 4).
    /// Rank rút đều trong [max(2, H − 4), max(4, H − 1)], chất đều 25%.
    /// Cùng seed + cùng diễn biến bàn → cùng dãy lá. Bước D1: chụp / khôi phục được (Hoàn tác ở Endless).
    /// 14/12 (bạn chốt, ý 3 + 4 — túi rank 8 lá): rank không rút ngẫu nhiên từng lá nữa mà rút từ "túi" trộn sẵn,
    /// mỗi rank trong khoảng có <see cref="BagCopies"/> lá; hết túi mới trộn túi mới → không có chuỗi dài chờ mãi
    /// không ra rank cần (khoảng 4 rank: chờ tối đa 14 lá). Khoảng rank đổi (H tăng / giảm) → bỏ lá ngoài khoảng khỏi túi.
    /// Chất vẫn rút đều 25 %. Trạng thái chụp (Hoàn tác) gồm cả túi.
    /// </summary>
    public sealed class EndlessCardGenerator : IRestorableCardSource
    {
        private readonly SeededRng _rng;
        private readonly GameConfig _config;
        private readonly List<int> _bag = new List<int>();

        /// <summary>Số lá mỗi rank trong 1 túi.</summary>
        public const int BagCopies = 2;

        public EndlessCardGenerator(uint seed, GameConfig config)
        {
            _rng = new SeededRng(seed);
            _config = config ?? GameConfig.Default;
        }

        public Card Draw(Board board)
        {
            (Rank min, Rank max) = GetRankRange(board, _config);
            int lo = (int)min, hi = (int)max;
            _bag.RemoveAll(r => r < lo || r > hi);
            if (_bag.Count == 0) Refill(lo, hi);
            var rank = (Rank)_bag[_bag.Count - 1];
            _bag.RemoveAt(_bag.Count - 1);
            var suit = (Suit)_rng.NextInt((int)Suit.Heart, (int)Suit.Spade + 1);
            return new Card(rank, suit);
        }

        /// <summary>Số lá còn trong túi (test).</summary>
        public int BagCount => _bag.Count;

        private void Refill(int lo, int hi)
        {
            for (int r = lo; r <= hi; r++)
                for (int k = 0; k < BagCopies; k++) _bag.Add(r);
            for (int i = _bag.Count - 1; i > 0; i--) // Fisher–Yates
            {
                int j = _rng.NextInt(0, i + 1);
                (_bag[i], _bag[j]) = (_bag[j], _bag[i]);
            }
        }

        private sealed class State
        {
            public uint Rng;
            public int[] Bag;
        }

        public object CaptureState() => new State { Rng = _rng.State, Bag = _bag.ToArray() };

        public void RestoreState(object state)
        {
            if (!(state is State s)) throw new ArgumentException("Trạng thái không phải của EndlessCardGenerator.", nameof(state));
            _rng.State = s.Rng;
            _bag.Clear();
            _bag.AddRange(s.Bag);
        }

        /// <summary>Khoảng rank (gồm cả 2 đầu) sẽ được rút với bàn hiện tại.</summary>
        public static (Rank min, Rank max) GetRankRange(Board board, GameConfig config)
        {
            int h = HighestRankOnBoard(board) ?? config.endlessStartHighest;
            int lo = Math.Max((int)RankUtil.Lowest, h - config.endlessLowOffset);
            int hi = Math.Max(config.endlessMinHigh, h - config.endlessHighOffset);
            hi = Math.Min(hi, (int)RankUtil.HighestOnBoard);
            lo = Math.Min(lo, hi);
            return ((Rank)lo, (Rank)hi);
        }

        /// <summary>Rank cao nhất của các lá đang trên bàn; null nếu bàn không có lá.</summary>
        public static int? HighestRankOnBoard(Board board)
        {
            int? best = null;
            foreach (CellPos p in board.AllPositions())
            {
                Card card = board.GetCard(p);
                if (card == null || card.IsJoker) continue;
                if (best == null || (int)card.Rank > best.Value) best = (int)card.Rank;
            }
            return best;
        }
    }
}
