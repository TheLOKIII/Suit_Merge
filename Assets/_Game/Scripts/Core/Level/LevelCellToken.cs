using System;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Level
{
    /// <summary>Loại nội dung chính của 1 ô bàn trong file level (Level Editor 13/12).</summary>
    public enum LevelCellKind
    {
        /// <summary>"." ô trống chơi được.</summary>
        Empty,
        /// <summary>"#" ô khuyết (không có ô).</summary>
        Hole,
        /// <summary>"7H" lá thường.</summary>
        Card,
        /// <summary>"ST1".."ST3" đá.</summary>
        Stone,
        /// <summary>"FD:7S" lá úp.</summary>
        FaceDown,
        /// <summary>"ICE1:7D" / "ICE2:7D" lá băng.</summary>
        Ice,
        /// <summary>"BOMB8:7C" lá mang bom.</summary>
        Bomb
    }

    /// <summary>
    /// Level Editor (13/12): 1 ô bàn dạng có cấu trúc ↔ token chuỗi trong file level (spec 12.1, bước E1–E5).
    /// Chỉ chuyển đổi — không chứa luật. <see cref="Value"/>: HP đá, số lớp băng hoặc CD bom tuỳ <see cref="Kind"/>.
    /// Hậu tố ô ấn "@X" (<see cref="Sigil"/>) đi được với mọi loại trừ ô khuyết.
    /// </summary>
    public readonly struct LevelCellToken : IEquatable<LevelCellToken>
    {
        public LevelCellKind Kind { get; }
        public Rank Rank { get; }
        public Suit Suit { get; }
        public int Value { get; }
        public Suit Sigil { get; }

        public LevelCellToken(LevelCellKind kind, Rank rank = Rank.Two, Suit suit = Suit.None, int value = 0, Suit sigil = Suit.None)
        {
            Kind = kind;
            Rank = rank;
            Suit = suit;
            Value = value;
            Sigil = kind == LevelCellKind.Hole ? Suit.None : sigil;
        }

        public static LevelCellToken Empty => new LevelCellToken(LevelCellKind.Empty);
        public static LevelCellToken Hole => new LevelCellToken(LevelCellKind.Hole);

        /// <summary>Loại có lá bài kèm theo (lá thường / úp / băng / bom).</summary>
        public bool HasCard => Kind == LevelCellKind.Card || Kind == LevelCellKind.FaceDown || Kind == LevelCellKind.Ice || Kind == LevelCellKind.Bomb;

        public LevelCellToken WithSigil(Suit sigil) => new LevelCellToken(Kind, Rank, Suit, Value, sigil);

        /// <summary>Đọc token; sai cú pháp → false (dùng thông báo lỗi của <see cref="LevelLoader"/> để giải thích).</summary>
        public static bool TryParse(string token, out LevelCellToken cell)
        {
            cell = Empty;
            if (string.IsNullOrEmpty(token)) return false;
            Suit sigil = Suit.None;
            if (token.IndexOf('@') >= 0)
            {
                if (!Board.TryParseSigil(token, out string rest, out sigil) || rest == "#" || rest.IndexOf('@') >= 0) return false;
                token = rest;
            }
            if (token == ".") { cell = new LevelCellToken(LevelCellKind.Empty, sigil: sigil); return true; }
            if (token == "#") { cell = sigil == Suit.None ? Hole : Empty; return sigil == Suit.None; }
            if (Card.TryParse(token, out Card card))
            {
                cell = new LevelCellToken(LevelCellKind.Card, card.Rank, card.Suit, 0, sigil);
                return true;
            }
            if (Board.TryParseStone(token, out int hp))
            {
                cell = new LevelCellToken(LevelCellKind.Stone, value: hp, sigil: sigil);
                return true;
            }
            if (Board.TryParseFaceDown(token, out Card fd))
            {
                cell = new LevelCellToken(LevelCellKind.FaceDown, fd.Rank, fd.Suit, 0, sigil);
                return true;
            }
            if (Board.TryParseIce(token, out Card ice))
            {
                cell = new LevelCellToken(LevelCellKind.Ice, ice.Rank, ice.Suit, ice.IceLayers, sigil);
                return true;
            }
            if (Board.TryParseBomb(token, out Card bomb))
            {
                cell = new LevelCellToken(LevelCellKind.Bomb, bomb.Rank, bomb.Suit, bomb.BombCountdown ?? 0, sigil);
                return true;
            }
            return false;
        }

        /// <summary>Token để ghi vào file (vd "ICE2:9S@D").</summary>
        public string ToToken()
        {
            string card = HasCard && Suit != Suit.None ? Rank.ToLabel() + Suit.ToCode() : "?";
            string body;
            switch (Kind)
            {
                case LevelCellKind.Hole: return "#";
                case LevelCellKind.Card: body = card; break;
                case LevelCellKind.Stone: body = "ST" + Value; break;
                case LevelCellKind.FaceDown: body = Board.FaceDownPrefix + card; break;
                case LevelCellKind.Ice: body = "ICE" + Value + ":" + card; break;
                case LevelCellKind.Bomb: body = "BOMB" + Value + ":" + card; break;
                default: body = "."; break;
            }
            if (Sigil == Suit.None) return body;
            return (body == "." ? "" : body) + "@" + Sigil.ToCode();
        }

        public override string ToString() => ToToken();

        public bool Equals(LevelCellToken other) =>
            Kind == other.Kind && Sigil == other.Sigil && Value == other.Value &&
            (!HasCard || (Rank == other.Rank && Suit == other.Suit));

        public override bool Equals(object obj) => obj is LevelCellToken other && Equals(other);

        public override int GetHashCode() => ToToken().GetHashCode();
    }
}
