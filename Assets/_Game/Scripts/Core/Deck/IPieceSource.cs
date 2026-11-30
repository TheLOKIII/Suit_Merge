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
    /// Endless có khối đôi (spec 4.9, 5.2): mỗi lượt rút, xác suất <c>pairRatio</c> ra khối đôi [A B] ngang;
    /// 2 lá rút lần lượt từ cùng bộ sinh lá (cùng khoảng rank theo bàn hiện tại).
    /// Số ngẫu nhiên "ra khối đôi?" dùng dãy riêng (seed tách từ seed ván) → không xen vào dãy sinh lá.
    /// Bước D1: chụp / khôi phục được (Hoàn tác) khi bộ sinh lá chụp được.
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

        public Piece Draw(Board board)
        {
            bool pair = _pairRng.NextDouble() < _pairRatio;
            Card a = _cards.Draw(board);
            if (a == null) return null;
            if (!pair) return Piece.Single(a);
            Card b = _cards.Draw(board);
            return b != null ? Piece.Pair(a, b) : Piece.Single(a);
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
