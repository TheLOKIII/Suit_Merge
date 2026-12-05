using System;
using System.Collections.Generic;
using SuitMerge.Core.Deck;
using SuitMerge.Core.Goals;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Session
{
    /// <summary>Chế độ Level (M4): bắt đầu ván từ dữ liệu level + đếm lá còn lại trong deck.</summary>
    public sealed partial class GameSession
    {
        /// <summary>Level đang chơi; null với Endless / ván dựng tay.</summary>
        public LevelData CurrentLevel { get; private set; }

        /// <summary>Số lá chưa rút (HUD "BỘ BÀI", không tính Piece hiện tại / Next); null = deck vô hạn (Endless).</summary>
        public int? CardsLeftInDeck => (_pieceSource as ICountedPieceSource)?.CardsLeft;

        /// <summary>Tiến độ mục tiêu (cùng thứ tự file level); rỗng với Endless. View chỉ được ĐỌC.</summary>
        public IReadOnlyList<GoalProgress> Goals => S.Goals;

        /// <summary>Đã thắng level (mọi mục tiêu xong).</summary>
        public bool IsWon => S.Status == GameStatus.Won;

        /// <summary>
        /// Ván Level mới: bàn dựng mới từ file, deck = script rồi random có seed, mở đúng các chất của level.
        /// Gọi lại để chơi lại từ đầu (cùng dãy lá).
        /// </summary>
        /// <param name="hints">Bước C2: false = bỏ ô gợi ý trong deck (thả vào ô nào cũng được) — dãy lá giữ nguyên.</param>
        public void StartLevel(LevelData level, bool hints = true)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            Start(level.CreateBoard(), new LevelDeck(level.Deck, hints), GameMode.Level, level.EnabledSuitEffects);
            CurrentLevel = level;
            foreach (GoalData goal in level.Goals) _state.Goals.Add(new GoalProgress(goal));
            if (level.Opening.HasValue) ApplyOpening(level.Opening.Value);
        }

        /// <summary>
        /// Docs 104 (04/12): đặt sẵn lá đang cầm (lá đầu deck.script) vào <paramref name="cell"/> bằng luật thật — lượt 1 đã chơi,
        /// lá UP NEXT lên tay. Lịch sử Hoàn tác giữ bản CÓ gợi ý của lá này → Hoàn tác trả lá về tay kèm ô gợi ý (đặt lại đúng chỗ).
        /// </summary>
        private void ApplyOpening(CellPos cell)
        {
            GameState s = S;
            Snapshot withHint = CaptureForUndo();
            s.CurrentPiece = Piece.Single(s.CurrentPiece.First); // bỏ khoá ô gợi ý để đặt vào ô mở đầu
            TurnResult result = PlacePiece(cell);
            if (!result.Accepted)
                throw new InvalidOperationException($"Level {CurrentLevel?.Id}: không đặt được lá mở đầu vào {cell} ({result.RejectReason}).");
            if (withHint != null && _history.Count > 0) _history[_history.Count - 1] = (withHint, _history[_history.Count - 1].placed);
        }

        /// <summary>
        /// Xem trước tối đa <paramref name="count"/> Piece sẽ rút SAU lá UP NEXT, không làm thay đổi deck (Sandbox).
        /// Rỗng nếu nguồn lá không đếm / không khôi phục được (Endless).
        /// </summary>
        public IReadOnlyList<Piece> PeekUpcoming(int count)
        {
            var pieces = new List<Piece>();
            if (!(_pieceSource is IRestorablePieceSource deck) || !(_pieceSource is ICountedPieceSource)) return pieces;
            object saved = deck.CaptureState();
            try
            {
                Piece p;
                while (pieces.Count < count && (p = _pieceSource.Draw(S.Board)) != null) pieces.Add(p);
            }
            finally
            {
                deck.RestoreState(saved);
            }
            return pieces;
        }
    }
}
