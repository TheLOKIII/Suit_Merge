using System;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Deck
{
    /// <summary>
    /// Nguồn Piece cho một ván (spec 3.1 bước 6: <c>nextPiece = deck.drawPiece()</c>).
    /// </summary>
    public interface IPieceSource
    {
        /// <summary>Rút Piece kế tiếp dựa trên bàn hiện tại. Trả null khi hết lá.</summary>
        Piece Draw(Board board);
    }

    /// <summary>Nguồn có giới hạn số lá (Level): đếm số lá CHƯA rút (không tính Piece hiện tại / Next).</summary>
    public interface ICountedPieceSource : IPieceSource
    {
        int CardsLeft { get; }
    }

    /// <summary>Nguồn chụp / khôi phục được vị trí rút (để Undo trả lại đúng lá).</summary>
    public interface IRestorablePieceSource : IPieceSource
    {
        /// <summary>
        /// Trạng thái hiện tại (bất biến — chụp bao nhiêu lần cũng được). null = lúc này không chụp được
        /// (nguồn lá bên trong không hỗ trợ) → ván không ghi lịch sử Hoàn tác.
        /// </summary>
        object CaptureState();
        void RestoreState(object state);
    }

    /// <summary>Bước C1: nguồn thêm được lá đơn khi hồi sinh vì hết bài (Level).</summary>
    public interface IExtendablePieceSource : ICountedPieceSource
    {
        /// <summary>Có cách sinh thêm lá không (Level phải có phần "random").</summary>
        bool CanAddCards { get; }
        /// <summary>Thêm <paramref name="count"/> lá ĐƠN vào cuối deck (rút tiếp từ phần random có seed).</summary>
        void AddCards(int count);
    }

    /// <summary>
    /// Gói mỗi lá của một <see cref="ICardSource"/> thành Piece 1 lá.
    /// Không gọi thêm số ngẫu nhiên nào → cùng seed vẫn ra đúng dãy lá như trước.
    /// Bước D1: chụp được khi nguồn lá bên trong chụp được (<see cref="IRestorableCardSource"/>); không thì
    /// <see cref="CaptureState"/> trả null (ván không có lịch sử Hoàn tác — vd Sandbox).
    /// </summary>
    public sealed class SinglePieceSource : IRestorablePieceSource
    {
        public ICardSource Cards { get; }

        public SinglePieceSource(ICardSource cards)
        {
            Cards = cards ?? throw new ArgumentNullException(nameof(cards));
        }

        public Piece Draw(Board board)
        {
            Card card = Cards.Draw(board);
            return card != null ? Piece.Single(card) : null;
        }

        public object CaptureState() => (Cards as IRestorableCardSource)?.CaptureState();

        public void RestoreState(object state)
        {
            if (state != null) ((IRestorableCardSource)Cards).RestoreState(state);
        }
    }

    /// <summary>
    /// Endless có khối đôi (spec 4.9, 5.2): mỗi lượt rút có thể ra khối đôi [A B] ngang;
    /// 2 lá rút lần lượt từ cùng bộ sinh lá (cùng khoảng rank theo bàn hiện tại).
    /// Số ngẫu nhiên "ra khối đôi?" dùng dãy riêng (seed tách từ seed ván) → không xen vào dãy sinh lá.
    /// Bước D1: chụp / khôi phục được (Hoàn tác) khi bộ sinh lá chụp được.
    /// 14/12 (bạn chốt) — khối đôi biết nhìn bàn, để thua là do đặt sai chứ không do lá sinh ra:
    /// · bàn còn dưới <see cref="MinPairSlots"/> cặp ô trống kề nhau → không ra khối đôi;
    /// · bàn càng đầy, tỉ lệ khối đôi càng giảm: <c>pairRatio</c> khi còn ≥ <see cref="FullRatioEmpty"/> ô trống,
    ///   giảm dần tới <c>pairRatio</c> × <see cref="DangerRatioFactor"/> khi còn ≤ <see cref="DangerEmpty"/> ô trống;
    /// · bàn sắp bí (≤ <see cref="DangerEmpty"/> ô trống): khối đôi đưa ra phải có ít nhất 1 chỗ đặt mà ghép được
    ///   (thử rút lại tối đa <see cref="MaxMergeRetries"/> lần; không được thì đưa lá đơn).
    /// Khối đôi được rút làm lá KẾ TIẾP (người chơi thấy trước) theo bàn sau lượt vừa đi, nên người chơi còn
    /// 1 lượt để giữ chỗ cho nó.
    /// </summary>
    public sealed class EndlessPieceSource : IRestorablePieceSource
    {
        private readonly ICardSource _cards;
        private readonly double _pairRatio;
        private readonly SeededRng _pairRng;

        public EndlessPieceSource(ICardSource cards, double pairRatio, uint seed)
        {
            _cards = cards ?? throw new ArgumentNullException(nameof(cards));
            _pairRatio = pairRatio;
            _pairRng = new SeededRng(seed ^ 0x5A17D0B1u);
        }

        /// <summary>Số cặp ô trống kề nhau tối thiểu để được ra khối đôi.</summary>
        public const int MinPairSlots = 2;
        /// <summary>Còn từ chừng này ô trống trở lên: tỉ lệ khối đôi đầy đủ.</summary>
        public const int FullRatioEmpty = 13;
        /// <summary>Còn chừng này ô trống trở xuống: bàn "sắp bí".</summary>
        public const int DangerEmpty = 6;
        /// <summary>Tỉ lệ khối đôi lúc bàn sắp bí = pairRatio × hệ số này (30 % → 10 %).</summary>
        public const double DangerRatioFactor = 1.0 / 3.0;
        /// <summary>Số lần rút lại để có khối đôi ghép được lúc bàn sắp bí.</summary>
        public const int MaxMergeRetries = 6;

        public Piece Draw(Board board)
        {
            bool pair = _pairRng.NextDouble() < PairChance(board, _pairRatio);
            Card a = _cards.Draw(board);
            if (a == null) return null;
            if (!pair) return Piece.Single(a);
            Card b = _cards.Draw(board);
            if (b == null) return Piece.Single(a);
            if (board == null || EmptyCount(board) > DangerEmpty) return Piece.Pair(a, b);

            for (int attempt = 0; ; attempt++)
            {
                if (PairCanMerge(board, a, b)) return Piece.Pair(a, b);
                if (attempt >= MaxMergeRetries) return Piece.Single(a);
                a = _cards.Draw(board);
                b = a != null ? _cards.Draw(board) : null;
                if (a == null) return null;
                if (b == null) return Piece.Single(a);
            }
        }

        /// <summary>Xác suất ra khối đôi với bàn hiện tại (xem mô tả lớp).</summary>
        public static double PairChance(Board board, double pairRatio)
        {
            if (board == null || pairRatio <= 0) return pairRatio;
            if (board.FindPairSlots().Count < MinPairSlots) return 0;
            int empty = EmptyCount(board);
            if (empty >= FullRatioEmpty) return pairRatio;
            double low = pairRatio * DangerRatioFactor;
            if (empty <= DangerEmpty) return low;
            double k = (double)(empty - DangerEmpty) / (FullRatioEmpty - DangerEmpty);
            return low + (pairRatio - low) * k;
        }

        /// <summary>Có cách đặt khối đôi [a b] (ngang / dọc, 2 thứ tự) vào 1 cặp ô trống mà ít nhất 1 lá tạo nhóm ghép (≥ 3).</summary>
        public static bool PairCanMerge(Board board, Card a, Card b)
        {
            foreach ((CellPos p, CellPos q) in board.FindPairSlots())
            {
                if (Merges(board, p, a, q, b) || Merges(board, p, b, q, a)) return true;
            }
            return false;
        }

        private static bool Merges(Board board, CellPos p, Card cp, CellPos q, Card cq)
        {
            Board test = board.Clone();
            test[p].Card = cp;
            test[q].Card = cq;
            return Rules.GroupFinder.FindGroup(test, p).Count >= 3 || Rules.GroupFinder.FindGroup(test, q).Count >= 3;
        }

        private static int EmptyCount(Board board)
        {
            int n = 0;
            foreach (CellPos p in board.AllPositions())
                if (board.IsPlaceable(p)) n++;
            return n;
        }

        private sealed class State
        {
            public readonly object Cards;
            public readonly uint PairRng;

            public State(object cards, uint pairRng)
            {
                Cards = cards;
                PairRng = pairRng;
            }
        }

        public object CaptureState()
        {
            object cards = (_cards as IRestorableCardSource)?.CaptureState();
            return cards != null ? new State(cards, _pairRng.State) : null;
        }

        public void RestoreState(object state)
        {
            if (state == null) return;
            if (!(state is State s)) throw new ArgumentException("Trạng thái không phải của EndlessPieceSource.", nameof(state));
            ((IRestorableCardSource)_cards).RestoreState(s.Cards);
            _pairRng.State = s.PairRng;
        }
    }
}
