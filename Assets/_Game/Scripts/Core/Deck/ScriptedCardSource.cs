using System;
using System.Collections.Generic;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Deck
{
    /// <summary>
    /// Trả lần lượt các lá cho trước, hết thì trả null.
    /// Dùng cho test và (sau này) đoạn script tutorial của Level. Bước D1: chụp / khôi phục được (Hoàn tác).
    /// </summary>
    public sealed class ScriptedCardSource : IRestorableCardSource
    {
        private readonly List<Card> _cards;
        private int _index;

        public ScriptedCardSource(IEnumerable<Card> cards)
        {
            _cards = new List<Card>(cards);
        }

        /// <summary>Tạo từ token: new ScriptedCardSource("2S", "3H", "10D").</summary>
        public ScriptedCardSource(params string[] tokens)
        {
            _cards = new List<Card>();
            foreach (string token in tokens)
                _cards.Add(Card.Parse(token));
        }

        public int Remaining => _cards.Count - _index;

        public Card Draw(Board board) => _index < _cards.Count ? _cards[_index++].Clone() : null;

        public object CaptureState() => _index;

        public void RestoreState(object state)
        {
            if (!(state is int index)) throw new ArgumentException("Trạng thái không phải của ScriptedCardSource.", nameof(state));
            _index = index;
        }
    }
}
