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
    /// 14/12 (bạn chốt, ý 2 — trợ giúp nhẹ 25 %): bàn còn ≤ <see cref="AssistEmpty"/> ô trống → xác suất
    /// <see cref="AssistChance"/> lá rút ra có rank đặt vào bàn là ghép ngay (nhóm ≥ 3); ưu tiên rank còn trong túi
    /// (lấy bớt 1 lá khỏi túi để túi vẫn cân). Không trợ giúp 2 lá liền nhau.
    /// </summary>
    public sealed class EndlessCardGenerator : IRestorableCardSource
    {
        private readonly SeededRng _rng;
        private readonly GameConfig _config;
        private readonly List<int> _bag = new List<int>();

        /// <summary>Số lá mỗi rank trong 1 túi.</summary>
        public const int BagCopies = 2;
        /// <summary>Còn chừng này ô trống trở xuống thì có trợ giúp.</summary>
        public const int AssistEmpty = 6;
        /// <summary>Xác suất 1 lá được trợ giúp khi bàn gần đầy.</summary>
        public const double AssistChance = 0.25;

        private bool _lastAssisted;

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
            Rank rank;
            int assisted = _lastAssisted ? -1 : TryAssist(board, lo, hi);
            if (assisted >= 0)
            {
                rank = (Rank)assisted;
                _bag.Remove(assisted); // không có trong túi thì thôi
                _lastAssisted = true;
            }
            else
            {
                rank = (Rank)_bag[_bag.Count - 1];
                _bag.RemoveAt(_bag.Count - 1);
                _lastAssisted = false;
            }
            var suit = (Suit)_rng.NextInt((int)Suit.Heart, (int)Suit.Spade + 1);
            return new Card(rank, suit);
        }

        /// <summary>Số lá còn trong túi (test).</summary>
        public int BagCount => _bag.Count;

        /// <summary>Rank trợ giúp (≥ 0) nếu bàn gần đầy và trúng xác suất, ngược lại −1.</summary>
        private int TryAssist(Board board, int lo, int hi)
        {
            if (board == null) return -1;
            var empties = new List<CellPos>();
            foreach (CellPos p in board.AllPositions())
                if (board.IsPlaceable(p)) empties.Add(p);
            if (empties.Count == 0 || empties.Count > AssistEmpty) return -1;
            if (_rng.NextDouble() >= AssistChance) return -1;

            var inBag = new List<int>();
            var other = new List<int>();
            for (int r = lo; r <= hi; r++)
            {
                if (!CanMergeSingle(board, empties, (Rank)r)) continue;
                (_bag.Contains(r) ? inBag : other).Add(r);
            }
            List<int> pick = inBag.Count > 0 ? inBag : other;
            return pick.Count == 0 ? -1 : pick[_rng.NextInt(0, pick.Count)];
        }

        /// <summary>Lá rank <paramref name="rank"/> đặt vào 1 ô trống nào đó tạo được nhóm ghép (≥ 3).</summary>
        public static bool CanMergeSingle(Board board, IEnumerable<CellPos> empties, Rank rank)
        {
            foreach (CellPos p in empties)
            {
                Board test = board.Clone();
                test[p].Card = new Card(rank, Suit.Heart);
                if (Rules.GroupFinder.FindGroup(test, p).Count >= 3) return true;
            }
            return false;
        }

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
            public bool LastAssisted;
        }

        public object CaptureState() => new State { Rng = _rng.State, Bag = _bag.ToArray(), LastAssisted = _lastAssisted };

        public void RestoreState(object state)
        {
            if (!(state is State s)) throw new ArgumentException("Trạng thái không phải của EndlessCardGenerator.", nameof(state));
            _rng.State = s.Rng;
            _bag.Clear();
            _bag.AddRange(s.Bag);
            _lastAssisted = s.LastAssisted;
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
