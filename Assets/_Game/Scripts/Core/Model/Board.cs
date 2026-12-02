using System;
using System.Collections.Generic;
using System.Text;

namespace SuitMerge.Core.Model
{
    /// <summary>Lưới ô rows × cols (spec 2.5).</summary>
    public sealed class Board
    {
        private readonly Cell[,] _cells;

        public int Rows { get; }
        public int Cols { get; }

        public Board(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0) throw new ArgumentException("Kích thước bàn phải > 0.");
            Rows = rows;
            Cols = cols;
            _cells = new Cell[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    _cells[r, c] = new Cell();
        }

        public bool InBounds(CellPos p) => p.Row >= 0 && p.Row < Rows && p.Col >= 0 && p.Col < Cols;

        /// <summary>Ô tại p. Ném lỗi nếu p nằm ngoài lưới.</summary>
        public Cell this[CellPos p]
        {
            get
            {
                if (!InBounds(p)) throw new ArgumentOutOfRangeException(nameof(p), p.ToString());
                return _cells[p.Row, p.Col];
            }
        }

        public Cell this[int row, int col] => this[new CellPos(row, col)];

        /// <summary>Lá tại p; null nếu ngoài lưới, ô không tồn tại hoặc ô trống.</summary>
        public Card GetCard(CellPos p)
        {
            if (!InBounds(p)) return null;
            Cell cell = _cells[p.Row, p.Col];
            return cell.Exists ? cell.Card : null;
        }

        public bool IsPlaceable(CellPos p) => InBounds(p) && _cells[p.Row, p.Col].IsPlaceable;

        /// <summary>Mọi tọa độ theo thứ tự row-major.</summary>
        public IEnumerable<CellPos> AllPositions()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    yield return new CellPos(r, c);
        }

        public bool HasPlaceableCell()
        {
            foreach (CellPos p in AllPositions())
                if (_cells[p.Row, p.Col].IsPlaceable) return true;
            return false;
        }

        /// <summary>
        /// Mọi cặp ô trống kề nhau (spec 13.1 <c>findPairSlots</c>, luật hết chỗ của khối đôi): mỗi cặp ghi 1 lần
        /// (ô trên/trái trước), theo row-major, cặp ngang trước cặp dọc ở cùng ô.
        /// </summary>
        public List<(CellPos first, CellPos second)> FindPairSlots()
        {
            var slots = new List<(CellPos, CellPos)>();
            foreach (CellPos p in AllPositions())
            {
                if (!IsPlaceable(p)) continue;
                if (IsPlaceable(p.Right)) slots.Add((p, p.Right));
                if (IsPlaceable(p.Down)) slots.Add((p, p.Down));
            }
            return slots;
        }

        /// <summary>Còn ít nhất 1 cặp ô trống kề nhau (ngang / dọc).</summary>
        public bool HasPairSlot()
        {
            foreach (CellPos p in AllPositions())
                if (IsPlaceable(p) && (IsPlaceable(p.Right) || IsPlaceable(p.Down))) return true;
            return false;
        }

        public Board Clone()
        {
            var copy = new Board(Rows, Cols);
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    copy._cells[r, c] = _cells[r, c].Clone();
            return copy;
        }

        /// <summary>
        /// Dựng bàn từ token (spec 12.1): "." ô trống, "#" ô không tồn tại, "2H"/"10S"/"QD" lá đặt sẵn.
        /// Bước E1: "ST1".."ST3" = Đá HP 1–3. Bước E2: "FD:7S" = Lá úp 7♠. Bước E3: "ICE1:7D" / "ICE2:9S" = lá băng 1 / 2 lớp.
        /// Bước E4: hậu tố "@S" = ô ấn ♠ ("@S" ô trống có ấn, "8C@S" lá 8♣ trên ấn ♠, ghép được với FD: / ICE).
        /// Bước E5: "BOMB8:7C" = lá 7♣ mang bom CD 8.
        /// </summary>
        public static Board FromTokens(string[][] rows)
        {
            if (rows == null || rows.Length == 0) throw new ArgumentException("Bàn rỗng.");
            int cols = rows[0].Length;
            var board = new Board(rows.Length, cols);
            for (int r = 0; r < rows.Length; r++)
            {
                if (rows[r].Length != cols)
                    throw new FormatException($"Hàng {r} có {rows[r].Length} ô, cần {cols}.");
                for (int c = 0; c < cols; c++)
                {
                    string token = rows[r][c];
                    Cell cell = board._cells[r, c];
                    if (TryParseSigil(token, out string rest, out Suit sigil)) // bước E4
                    {
                        cell.Sigil = sigil;
                        token = rest;
                    }
                    if (token == ".") continue;
                    if (token == "#") { cell.Exists = false; continue; }
                    if (Card.TryParse(token, out Card card)) { cell.Card = card; continue; }
                    if (TryParseStone(token, out int hp)) { cell.StoneHp = cell.StoneInitialHp = hp; continue; }
                    if (TryParseFaceDown(token, out Card fd)) { cell.Card = fd; continue; }
                    if (TryParseIce(token, out Card ice)) { cell.Card = ice; continue; }
                    if (TryParseBomb(token, out Card bomb)) { cell.Card = bomb; continue; }
                    throw new FormatException($"Token chưa hỗ trợ tại ({r},{c}): '{token}'");
                }
            }
            return board;
        }

        /// <summary>Đá HP tối đa (spec 8.1).</summary>
        public const int MaxStoneHp = 3;

        /// <summary>"ST1".."ST3" → HP.</summary>
        public static bool TryParseStone(string token, out int hp)
        {
            hp = 0;
            if (token == null || token.Length != 3 || !token.StartsWith("ST", StringComparison.Ordinal)) return false;
            hp = token[2] - '0';
            return hp >= 1 && hp <= MaxStoneHp;
        }

        /// <summary>Tiền tố token Lá úp (spec 12: "FD:7S").</summary>
        public const string FaceDownPrefix = "FD:";

        /// <summary>Bước E2: "FD:7S" → Lá úp 7♠ (rank / chất thật, đang úp).</summary>
        public static bool TryParseFaceDown(string token, out Card card)
        {
            card = null;
            if (token == null || !token.StartsWith(FaceDownPrefix, StringComparison.Ordinal)) return false;
            if (!Card.TryParse(token.Substring(FaceDownPrefix.Length), out card)) return false;
            card.FaceDown = true;
            return true;
        }

        /// <summary>Số lớp băng tối đa (spec 8.3).</summary>
        public const int MaxIceLayers = 2;

        /// <summary>Bước E3: "ICE1:7D" / "ICE2:9S" → lá băng 1 / 2 lớp.</summary>
        public static bool TryParseIce(string token, out Card card)
        {
            card = null;
            if (token == null || token.Length < 6 || !token.StartsWith("ICE", StringComparison.Ordinal) || token[4] != ':') return false;
            int layers = token[3] - '0';
            if (layers < 1 || layers > MaxIceLayers) return false;
            if (!Card.TryParse(token.Substring(5), out card)) return false;
            card.IceLayers = layers;
            return true;
        }

        /// <summary>
        /// Bước E4: tách hậu tố ô ấn "@X" (X = H/D/C/S). <paramref name="rest"/> = phần trước "@" ("" → "."), vd "8C@S" → "8C".
        /// </summary>
        public static bool TryParseSigil(string token, out string rest, out Suit sigil)
        {
            rest = token;
            sigil = Suit.None;
            if (token == null || token.Length < 2 || token[token.Length - 2] != '@') return false;
            if (!SuitUtil.TryParseCode(token[token.Length - 1], out sigil) || sigil == Suit.None) return false;
            rest = token.Length == 2 ? "." : token.Substring(0, token.Length - 2);
            return true;
        }

        /// <summary>CD bom tối đa trong file level (spec 8.4: 6–10; nới tới 15 để làm level).</summary>
        public const int MaxBombCountdown = 15;

        /// <summary>Bước E5: "BOMB8:7C" → lá 7♣ mang bom CD 8 (1–15).</summary>
        public static bool TryParseBomb(string token, out Card card)
        {
            card = null;
            if (token == null || !token.StartsWith("BOMB", StringComparison.Ordinal)) return false;
            int colon = token.IndexOf(':');
            if (colon <= 4 || !int.TryParse(token.Substring(4, colon - 4), out int cd) || cd < 1 || cd > MaxBombCountdown) return false;
            if (!Card.TryParse(token.Substring(colon + 1), out card)) return false;
            card.BombCountdown = cd;
            return true;
        }

        /// <summary>Bước E5: các ô có bom đã về 0 (nổ).</summary>
        public List<CellPos> ExplodedBombs()
        {
            var list = new List<CellPos>();
            foreach (CellPos p in AllPositions())
                if (GetCard(p) is Card c && c.BombCountdown.HasValue && c.BombCountdown.Value <= 0) list.Add(p);
            return list;
        }

        /// <summary>Token của lá (kèm tiền tố vật cản) — dùng cho <see cref="ToText"/>.</summary>
        private static string CardToken(Card card) =>
            card.FaceDown ? FaceDownPrefix + card : card.IceLayers > 0 ? "ICE" + card.IceLayers + ":" + card
            : card.BombCountdown.HasValue ? "BOMB" + card.BombCountdown.Value + ":" + card : card.ToString();

        /// <summary>Dựng bàn từ chuỗi nhiều dòng, token cách nhau bởi khoảng trắng. Dòng trống bị bỏ qua.</summary>
        public static Board FromText(string text)
        {
            var rows = new List<string[]>();
            foreach (string line in text.Split('\n'))
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0) continue;
                rows.Add(trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
            }
            return FromTokens(rows.ToArray());
        }

        /// <summary>In bàn ra chữ (cùng định dạng FromText) để debug/log.</summary>
        public string ToText()
        {
            var sb = new StringBuilder();
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    Cell cell = _cells[r, c];
                    string token = !cell.Exists ? "#" : cell.HasStone ? "ST" + cell.StoneHp : cell.Card == null ? "." : CardToken(cell.Card);
                    if (cell.Exists && cell.Sigil != Suit.None) token = (token == "." ? "" : token) + "@" + cell.Sigil.ToCode(); // bước E4
                    sb.Append(token.PadRight(Math.Max(4, token.Length + 1))); // token dài (FD:10H@S…) vẫn cách nhau
                }
                sb.Append('\n');
            }
            return sb.ToString().TrimEnd('\n');
        }
    }
}
