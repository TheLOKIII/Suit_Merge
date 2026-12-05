using System;
using System.Collections.Generic;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Goals;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Session
{
    /// <summary>Bước D1: lý do không dùng được booster (View làm nút mờ / báo "không dùng được").</summary>
    public enum BoosterDenyReason
    {
        None,
        /// <summary>Ván đã thắng / thua (quyết định 30/11: lúc thua chỉ có popup Hồi sinh).</summary>
        NotPlaying,
        /// <summary>Hoàn tác: chưa có lượt nào để lùi (đầu ván, vừa hồi sinh, hoặc nguồn lá không chụp được).</summary>
        NothingToUndo,
        /// <summary>Không có Piece trên tay.</summary>
        NoCurrentPiece,
        /// <summary>Đổi lá: không có UP NEXT.</summary>
        NoNextPiece,
        /// <summary>Đổi lá / Joker: Piece trên tay hoặc UP NEXT là Piece hướng dẫn (có ô gợi ý).</summary>
        TutorialPiece,
        /// <summary>Đổi lá: khối đôi đổi lên tay sẽ không còn 2 ô trống kề nhau (đổi xong là thua ngay).</summary>
        PairNoSpace,
        /// <summary>Joker: Piece trên tay là khối đôi (spec 9 — nút mờ).</summary>
        PairPiece,
        /// <summary>Joker: lá trên tay đã là Joker.</summary>
        AlreadyJoker,
        /// <summary>Búa: bàn không có lá nào để đập.</summary>
        NoCardOnBoard,
        /// <summary>Búa: ô ngoài bàn / ô khóa.</summary>
        InvalidCell,
        /// <summary>Búa: ô trống.</summary>
        EmptyCell,
        /// <summary>Búa: không dùng lên Bom (spec 9 — bước E).</summary>
        Bomb
    }

    /// <summary>
    /// Bước D1 — luật 4 booster (spec 9). Booster KHÔNG phải 1 lượt (không đổi số lượt, không tính mục tiêu).
    /// Chỉ dùng được khi ván đang chơi. Kho booster / giá coin / mở khóa theo level do App lo (D2).
    /// <list type="bullet">
    /// <item><b>Hoàn tác</b>: mỗi lần đặt lá thành công ghi 1 ảnh chụp ván (sau các booster đã dùng trong lượt đó) vào
    /// ngăn xếp; mỗi lần dùng lùi 1 lượt, lùi liên tiếp được. Hồi sinh / bắt đầu ván xóa lịch sử.</item>
    /// <item><b>Đổi lá</b>: Piece trên tay ↔ UP NEXT.</item>
    /// <item><b>Búa</b>: xóa 1 lá trên bàn; phá Đá (E1); lật Lá úp (E2), phá hết Băng (E3) — lật / tan xong có thể merge.</item>
    /// <item><b>Joker</b>: lá đơn trên tay → Joker.</item>
    /// </list>
    /// </summary>
    public sealed partial class GameSession
    {
        /// <summary>Số ảnh chụp tối đa giữ lại (ván Endless dài) — bỏ ảnh cũ nhất khi vượt.</summary>
        public const int MaxUndoHistory = 100;

        /// <summary>Ảnh chụp trước mỗi lượt + ô đã đặt lá ở lượt đó (bước D3: lá bay ngược từ đúng ô về tay).</summary>
        private readonly List<(Snapshot snap, CellPos[] placed)> _history = new List<(Snapshot, CellPos[])>();

        /// <summary>Số lượt còn lùi được bằng Hoàn tác.</summary>
        public int UndoSteps => _history.Count;

        /// <summary>Dùng được booster <paramref name="type"/> lúc này không (Búa: <paramref name="cell"/> = ô định đập;
        /// bỏ trống = "có ô nào đập được không").</summary>
        public BoosterDenyReason CanUse(BoosterType type, CellPos? cell = null)
        {
            GameState s = S;
            if (s.Status != GameStatus.Playing) return BoosterDenyReason.NotPlaying;
            switch (type)
            {
                case BoosterType.Undo:
                    return _history.Count > 0 ? BoosterDenyReason.None : BoosterDenyReason.NothingToUndo;

                case BoosterType.Swap:
                    if (s.CurrentPiece == null) return BoosterDenyReason.NoCurrentPiece;
                    if (s.NextPiece == null) return BoosterDenyReason.NoNextPiece;
                    // Docs 108 (05/12, bạn chốt): chỉ chặn khi lá TRÊN TAY là lá hướng dẫn. Lá KẾ TIẾP có gợi ý thì Đổi được —
                    // L12 dạy Đổi: KẾ TIẾP là lá cần (có ô gợi ý), Đổi để đưa nó lên tay. (Trước: spec 9 chặn cả UP NEXT.)
                    if (s.CurrentPiece.HasHint) return BoosterDenyReason.TutorialPiece;
                    if (s.NextPiece.IsPair && !s.Board.HasPairSlot()) return BoosterDenyReason.PairNoSpace;
                    return BoosterDenyReason.None;

                case BoosterType.Hammer:
                    return cell.HasValue ? CheckHammerCell(s.Board, cell.Value) : AnyHammerTarget(s.Board);

                case BoosterType.Joker:
                    if (s.CurrentPiece == null) return BoosterDenyReason.NoCurrentPiece;
                    if (s.CurrentPiece.IsPair) return BoosterDenyReason.PairPiece;
                    if (s.CurrentPiece.First.IsJoker) return BoosterDenyReason.AlreadyJoker;
                    if (s.CurrentPiece.HasHint) return BoosterDenyReason.TutorialPiece;
                    return BoosterDenyReason.None;

                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        /// <summary>Hoàn tác 1 lượt. null (không đổi gì) nếu <see cref="CanUse"/> từ chối.</summary>
        public UndoEvent UseUndo()
        {
            if (CanUse(BoosterType.Undo) != BoosterDenyReason.None) return null;
            int turnBefore = S.Turn, scoreBefore = S.Score;
            (Snapshot snap, CellPos[] placed) = _history[_history.Count - 1];
            _history.RemoveAt(_history.Count - 1);
            ApplySnapshot(snap);
            GameState s = S;
            return new UndoEvent(turnBefore, s.Turn, scoreBefore, s.Score, s.CurrentPiece?.Clone(), s.NextPiece?.Clone(),
                _history.Count, placed);
        }

        /// <summary>Đổi Piece trên tay với UP NEXT. null (không đổi gì) nếu <see cref="CanUse"/> từ chối.</summary>
        public SwapEvent UseSwap()
        {
            if (CanUse(BoosterType.Swap) != BoosterDenyReason.None) return null;
            GameState s = S;
            Piece current = s.CurrentPiece;
            s.CurrentPiece = s.NextPiece;
            s.NextPiece = current.Upright(); // Docs 114: khối đã xoay dọc về KẾ TIẾP nằm ngang gốc (không tràn khung)
            return new SwapEvent(s.CurrentPiece.Clone(), s.NextPiece.Clone());
        }

        /// <summary>Đập lá ở <paramref name="cell"/>. null (không đổi gì) nếu <see cref="CanUse"/> từ chối.</summary>
        public HammerEvent UseHammer(CellPos cell)
        {
            if (CanUse(BoosterType.Hammer, cell) != BoosterDenyReason.None) return null;
            Cell target = S.Board[cell];
            if (target.HasStone)
            {
                // Bước E1: Búa phá đá ngay (spec 8.1), không cộng điểm, tính mục tiêu "Phá Đá" (bạn chốt 01/12)
                int hp = target.StoneHp, initial = target.StoneInitialHp > 0 ? target.StoneInitialHp : hp;
                target.ClearStone();
                var broken = new List<GameEvent> { new StoneBrokenEvent(cell, initial, hp, 0, false) };
                List<GoalProgressEvent> changes = GoalTracker.ApplyBooster(S.Goals, broken);
                bool won = false;
                if (S.Goals.Count > 0 && S.Goals.TrueForAll(g => g.IsDone))
                {
                    S.Status = GameStatus.Won;
                    won = true;
                }
                return new HammerEvent(cell, null, hp, changes, won);
            }
            if (target.Card.IceLayers > 0 && !target.Card.FaceDown)
            {
                // Bước E3: Búa phá HẾT băng, giữ lá (spec 8.3) — tan xong có nhóm ≥ 3 thì merge, điểm như thường; 0 điểm cho
                // cú phá, mục tiêu "Phá Băng" +1, không tốn lượt (bạn chốt 01/12, giống Lá úp)
                int layers = target.Card.IceLayers;
                target.Card.IceLayers = 0;
                var events = new List<GameEvent> { new IceThawedEvent(cell, target.Card.Clone(), layers, true) };
                TurnResult turn = _turnResolver.ResolveFrom(S, cell, events);
                UpdateGoals(turn, events);
                return new HammerEvent(cell, null, won: S.Status == GameStatus.Won, followUp: events, thawed: true);
            }
            if (target.Card.FaceDown)
            {
                // Bước E2: Búa lật Lá úp ngay (spec 8.2) — lá ở lại; lật xong có nhóm ≥ 3 thì merge, điểm merge như thường
                // (không phải lượt: không tăng lượt, không rút lá). Mục tiêu "Lật Lá úp" +1 (bạn chốt 01/12).
                target.Card.FaceDown = false;
                var events = new List<GameEvent> { new CardFlippedEvent(cell, target.Card.Clone(), true) };
                TurnResult turn = _turnResolver.ResolveFrom(S, cell, events);
                UpdateGoals(turn, events);
                return new HammerEvent(cell, null, won: S.Status == GameStatus.Won, flipped: true, followUp: events);
            }
            Card card = target.Card;
            target.Card = null;
            return new HammerEvent(cell, card);
        }

        /// <summary>Biến lá đơn trên tay thành Joker. null (không đổi gì) nếu <see cref="CanUse"/> từ chối.</summary>
        public JokerEvent UseJoker()
        {
            if (CanUse(BoosterType.Joker) != BoosterDenyReason.None) return null;
            GameState s = S;
            Card replaced = s.CurrentPiece.First;
            s.CurrentPiece = Piece.Single(Card.CreateJoker());
            return new JokerEvent(replaced.Clone(), s.CurrentPiece.Clone());
        }

        // ------------------------------------------------------------------ nội bộ

        private static BoosterDenyReason CheckHammerCell(Board board, CellPos cell)
        {
            if (!board.InBounds(cell) || !board[cell].Exists) return BoosterDenyReason.InvalidCell;
            if (board[cell].HasStone) return BoosterDenyReason.None; // bước E1: Búa phá đá
            Card card = board[cell].Card;
            if (card == null) return BoosterDenyReason.EmptyCell;
            if (card.BombCountdown.HasValue) return BoosterDenyReason.Bomb;
            return BoosterDenyReason.None;
        }

        private static BoosterDenyReason AnyHammerTarget(Board board)
        {
            foreach (CellPos p in board.AllPositions())
                if (CheckHammerCell(board, p) == BoosterDenyReason.None) return BoosterDenyReason.None;
            return BoosterDenyReason.NoCardOnBoard;
        }

        /// <summary>
        /// Ảnh chụp TRƯỚC lần đặt lá (gọi ngay trước khi resolve). null nếu nguồn lá không chụp được vị trí rút
        /// (khi đó Hoàn tác sẽ rút sai lá → không ghi lịch sử).
        /// </summary>
        private Snapshot CaptureForUndo()
        {
            if (!(_pieceSource is IRestorablePieceSource deck)) return null;
            object deckState = deck.CaptureState();
            return deckState != null ? new Snapshot(S.Clone(), Seed, deckState) : null;
        }

        /// <param name="placed">Ô lá ① (và ô lá ② của khối đôi) vừa đặt.</param>
        private void PushHistory(Snapshot snap, CellPos first, CellPos? second)
        {
            if (snap == null) return;
            _history.Add((snap, second.HasValue ? new[] { first, second.Value } : new[] { first }));
            if (_history.Count > MaxUndoHistory) _history.RemoveAt(0);
        }

        private void ClearHistory() => _history.Clear();
    }
}
