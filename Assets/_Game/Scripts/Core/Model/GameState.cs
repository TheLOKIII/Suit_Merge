using System.Collections.Generic;
using SuitMerge.Core.Goals;

namespace SuitMerge.Core.Model
{
    public enum GameMode
    {
        Endless,
        Level
    }

    public enum GameStatus
    {
        Playing,
        Won,
        Lost
    }

    /// <summary>Lý do thua (spec 7).</summary>
    public enum LoseReason
    {
        None,
        /// <summary>Sau khi resolve không còn ô trống.</summary>
        BoardFull,
        /// <summary>Hết lá (chỉ xảy ra với nguồn lá có giới hạn: Level / test).</summary>
        OutOfCards,
        /// <summary>
        /// Piece hiện tại là khối đôi mà bàn không còn cặp ô trống kề nhau (spec 7 điều kiện 3, <c>NO_SPACE_FOR_PAIR</c>).
        /// Popup cứu bằng Swap / Hammer: M5.
        /// </summary>
        NoSpaceForPair,
        /// <summary>Bước E5 — luật 29/11: một quả Bom đếm về 0 (Figma 75 Hồi sinh · 76 Thua · Bom nổ).</summary>
        BombExploded
    }

    /// <summary>
    /// Toàn bộ trạng thái một ván (spec 2.6). Vị trí deck nằm ở nguồn lá (Snapshot chụp riêng).
    /// Bước D1: lịch sử Hoàn tác nằm ở GameSession (không chụp lồng vào state); kho booster nằm ở SaveData (App).
    /// </summary>
    public sealed class GameState
    {
        public GameMode Mode { get; set; }
        public Board Board { get; set; }
        /// <summary>Piece đang cầm (spec 2.6). null = hết lá.</summary>
        public Piece CurrentPiece { get; set; }
        /// <summary>Piece UP NEXT. null = hết lá để rút.</summary>
        public Piece NextPiece { get; set; }
        public int Score { get; set; }
        public int Turn { get; set; }
        /// <summary>Chất nào đã mở hiệu ứng (spec 4.7). Dùng từ bước 1.4.</summary>
        public HashSet<Suit> EnabledSuitEffects { get; set; } = new HashSet<Suit>();
        /// <summary>Tiến độ mục tiêu của Level (spec 6). Rỗng = không có mục tiêu (Endless).</summary>
        public List<GoalProgress> Goals { get; set; } = new List<GoalProgress>();
        public GameStatus Status { get; set; } = GameStatus.Playing;
        public LoseReason LoseReason { get; set; } = LoseReason.None;
        /// <summary>Bước C1: số lần đã hồi sinh trong ván (tối đa 1 mỗi level / ván Endless).</summary>
        public int RevivesUsed { get; set; }
        /// <summary>
        /// Docs 130 (bạn chốt 06/12): bom nổ → lá bom bị phá thật (ô trống). Lưu ô + lá (bản sao, CD 0) để popup Hồi sinh vẽ TRƯỚC
        /// và hồi sinh tính "Gỡ Bom". Xoá khi hồi sinh.
        /// </summary>
        public List<(CellPos Cell, Card Card)> ExplodedBombs { get; set; } = new List<(CellPos, Card)>();

        public GameState(Board board, GameMode mode = GameMode.Level)
        {
            Board = board;
            Mode = mode;
        }

        public GameState Clone()
        {
            return new GameState(Board.Clone(), Mode)
            {
                CurrentPiece = CurrentPiece?.Clone(),
                NextPiece = NextPiece?.Clone(),
                Score = Score,
                Turn = Turn,
                EnabledSuitEffects = new HashSet<Suit>(EnabledSuitEffects),
                Goals = Goals.ConvertAll(g => g.Clone()),
                Status = Status,
                LoseReason = LoseReason,
                RevivesUsed = RevivesUsed,
                ExplodedBombs = ExplodedBombs.ConvertAll(b => (b.Cell, b.Card.Clone()))
            };
        }
    }
}
