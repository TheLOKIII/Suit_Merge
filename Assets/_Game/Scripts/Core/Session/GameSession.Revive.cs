using System;
using System.Collections.Generic;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Session
{
    /// <summary>
    /// Bước C1 (luật đổi 29/11, Figma 72–74): thua → xem quảng cáo → HỒI SINH, 1 lần mỗi level / ván Endless.
    /// Một lần hồi sinh chữa MỌI chỗ đang kẹt (quyết định 30/11 "chữa hết cho chơi tiếp"):
    /// <list type="bullet">
    /// <item>bàn đầy → bỏ <see cref="ReviveRemoveCount"/> lá hạng thấp nhất (bằng hạng: ô trên-trái trước);</item>
    /// <item>hết bài → thêm <see cref="ReviveAddedCards"/> lá ĐƠN vào deck (rút tiếp phần random có seed), rút lá trên tay + UP NEXT;</item>
    /// <item>khối đôi trên tay không còn 2 ô kề nhau → thành lá ① (lá ② bỏ).</item>
    /// </list>
    /// Lá bị bỏ KHÔNG cộng điểm, KHÔNG tính mục tiêu; số lượt giữ nguyên.
    /// </summary>
    public sealed partial class GameSession
    {
        public const int MaxRevives = 1;
        public const int ReviveRemoveCount = 3;
        public const int ReviveAddedCards = 5;

        /// <summary>Số lần đã hồi sinh trong ván.</summary>
        public int RevivesUsed => S.RevivesUsed;

        /// <summary>Ván vừa thua, còn lượt hồi sinh và có cách cứu.</summary>
        public bool CanRevive => _state != null && PlanRevive() != null;

        /// <summary>
        /// Xem trước lần hồi sinh (popup TRƯỚC → SAU) — không đổi gì. null = không hồi sinh được
        /// (chưa thua, đã hồi sinh rồi, hoặc hết bài mà level không có phần random để thêm lá).
        /// </summary>
        public RevivePlan PlanRevive()
        {
            GameState s = S;
            if (s.Status != GameStatus.Lost || s.LoseReason == LoseReason.None || s.RevivesUsed >= MaxRevives) return null;

            Board board = s.Board.Clone();
            var removedCells = new List<CellPos>();
            var removedCards = new List<Card>();
            if (!board.HasPlaceableCell())
                foreach (CellPos p in LowestCards(board, ReviveRemoveCount))
                {
                    removedCells.Add(p);
                    removedCards.Add(board[p].Card.Clone());
                    board[p].Card = null;
                }

            Piece current = s.CurrentPiece;
            int added = 0;
            if (current == null)
            {
                if (!(_pieceSource is IExtendablePieceSource deck) || !deck.CanAddCards) return null;
                added = ReviveAddedCards;
            }

            Card dropped = current != null && current.IsPair && !board.HasPairSlot() ? current.Second.Clone() : null;
            if (removedCells.Count == 0 && added == 0 && dropped == null) return null;
            if (!board.HasPlaceableCell()) return null; // bàn không có lá nào để bỏ (chỉ có ô khoá) → không cứu được

            return new RevivePlan(s.LoseReason, removedCells, removedCards, added, current?.Clone(), dropped);
        }

        /// <summary>
        /// Hồi sinh (sau khi xem quảng cáo xong). Trả null và không đổi gì nếu không hồi sinh được (<see cref="PlanRevive"/>).
        /// </summary>
        public ReviveEvent Revive()
        {
            RevivePlan plan = PlanRevive();
            if (plan == null) return null;

            GameState s = S;
            foreach (CellPos p in plan.RemovedCells) s.Board[p].Card = null;

            if (plan.AddedCards > 0)
            {
                ((IExtendablePieceSource)_pieceSource).AddCards(plan.AddedCards);
                s.CurrentPiece = _pieceSource.Draw(s.Board);
                s.NextPiece = s.CurrentPiece != null ? _pieceSource.Draw(s.Board) : null;
            }

            if (plan.SplitPair) s.CurrentPiece = Piece.Single(s.CurrentPiece.First.Clone());

            s.RevivesUsed++;
            ClearHistory(); // quyết định D1 (30/11): Hoàn tác không lùi qua mốc hồi sinh
            s.Status = GameStatus.Playing;
            s.LoseReason = LoseReason.None;
            CheckLose(null);

            return new ReviveEvent(plan.Reason, plan.RemovedCells, plan.RemovedCards, plan.AddedCards, plan.DroppedCard,
                s.CurrentPiece?.Clone(), s.NextPiece?.Clone());
        }

        /// <summary>
        /// Tối đa <paramref name="count"/> ô có lá, hạng thấp nhất trước; bằng hạng → ô trên-trái trước (row-major).
        /// Lá đặc biệt (Joker, lá úp, băng, bom — M5/M6) chỉ bị chọn khi không còn lá thường.
        /// </summary>
        public static List<CellPos> LowestCards(Board board, int count)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));
            var cells = new List<CellPos>();
            foreach (CellPos p in board.AllPositions())
                if (board.GetCard(p) != null) cells.Add(p);

            cells.Sort((a, b) =>
            {
                Card ca = board.GetCard(a), cb = board.GetCard(b);
                int bySpecial = IsSpecial(ca).CompareTo(IsSpecial(cb));
                if (bySpecial != 0) return bySpecial;
                int byRank = ca.Rank.Value().CompareTo(cb.Rank.Value());
                return byRank != 0 ? byRank : a.CompareTo(b);
            });
            if (cells.Count > count) cells.RemoveRange(count, cells.Count - count);
            return cells;
        }

        private static bool IsSpecial(Card card) =>
            card.IsJoker || card.FaceDown || card.IceLayers > 0 || card.BombCountdown.HasValue;
    }

    /// <summary>Bước C1: lần hồi sinh sắp làm (popup vẽ TRƯỚC → SAU từ đây). Mọi lá là bản sao.</summary>
    public sealed class RevivePlan
    {
        /// <summary>Lý do thua chính.</summary>
        public LoseReason Reason { get; }
        public IReadOnlyList<CellPos> RemovedCells { get; }
        public IReadOnlyList<Card> RemovedCards { get; }
        public int AddedCards { get; }
        /// <summary>Piece trên tay lúc thua (null = hết bài).</summary>
        public Piece PieceBefore { get; }
        /// <summary>Lá ② bị bỏ khi tách khối đôi; null nếu không tách.</summary>
        public Card DroppedCard { get; }
        public bool SplitPair => DroppedCard != null;
        /// <summary>Lá ① còn lại trên tay khi tách khối đôi.</summary>
        public Card KeptCard => SplitPair ? PieceBefore.First : null;

        public RevivePlan(LoseReason reason, IReadOnlyList<CellPos> removedCells, IReadOnlyList<Card> removedCards,
            int addedCards, Piece pieceBefore, Card droppedCard)
        {
            Reason = reason;
            RemovedCells = removedCells;
            RemovedCards = removedCards;
            AddedCards = addedCards;
            PieceBefore = pieceBefore;
            DroppedCard = droppedCard;
        }

        public override string ToString() =>
            $"RevivePlan {Reason} removed=[{string.Join(" ", RemovedCards)}] added={AddedCards} split={SplitPair}";
    }
}
