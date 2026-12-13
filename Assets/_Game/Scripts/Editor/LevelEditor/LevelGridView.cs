using System;
using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>Công cụ vẽ ô của Level Editor.</summary>
    public enum PaintTool
    {
        Empty,
        Hole,
        Card,
        Stone,
        FaceDown,
        Ice,
        Bomb,
        Sigil
    }

    /// <summary>
    /// Level Editor (13/12): bảng công cụ + lưới vẽ ô. Chuột trái (giữ để vẽ liền) đặt ô theo công cụ đang chọn,
    /// chuột phải xoá về ô trống, Alt + chuột trái lấy mẫu ô vào công cụ.
    /// </summary>
    [Serializable]
    public sealed class LevelGridView
    {
        public PaintTool tool = PaintTool.Card;
        public Rank rank = Rank.Seven;
        public Suit suit = Suit.Heart;
        public int stoneHp = 1;
        public int iceLayers = 1;
        public int bombCountdown = 8;
        public Suit sigil = Suit.Heart;

        private bool _dragging;
        private int _dragButton;
        private Vector2Int _lastCell = new Vector2Int(-1, -1);

        private static readonly string[] ToolNames = { "Ô trống", "Ô khuyết", "Lá bài", "Đá", "Lá úp", "Băng", "Bom", "Ô ấn" };
        private static readonly string[] ToolTips =
        {
            "Ô trống: người chơi đặt lá vào được.",
            "Ô khuyết: không có ô, không đặt được lá.",
            "Lá bài có sẵn trên bàn lúc vào màn.",
            "Đá: chặn ô; ghép lá cạnh đá để trừ máu, hết máu thì đá vỡ.",
            "Lá úp: lá nằm úp, ghép cạnh để lật lên.",
            "Băng: lá bị đóng băng, không ghép được cho tới khi phá hết lớp băng.",
            "Bom: lá mang bom đếm ngược, phải ghép mất lá trước khi về 0.",
            "Ô ấn: ghép lá đúng chất lên ô để kích hoạt ấn."
        };
        private static readonly Rank[] CardRanks = { Rank.Two, Rank.Three, Rank.Four, Rank.Five, Rank.Six, Rank.Seven, Rank.Eight, Rank.Nine, Rank.Ten, Rank.Jack, Rank.Queen, Rank.King };
        private static readonly string[] CardRankNames = Array.ConvertAll(CardRanks, r => r.ToLabel());
        private static readonly Suit[] Suits = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };
        private static readonly string[] SuitNames = { "♥ Cơ", "♦ Rô", "♣ Chuồn", "♠ Bích" };

        /// <summary>Bảng công cụ (cột trái của lưới): mỗi công cụ là 1 ô ảnh như trên bàn.</summary>
        public void DrawToolbox(float width)
        {
            EditorGUILayout.LabelField("Công cụ vẽ", EditorStyles.boldLabel);
            const int perRow = 2;
            float tile = Mathf.Floor((width - 14f) / perRow) - 4f;
            for (int i = 0; i < ToolNames.Length; i += perRow)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int k = i; k < Mathf.Min(i + perRow, ToolNames.Length); k++)
                    {
                        Rect r = GUILayoutUtility.GetRect(tile, tile + 16, GUILayout.Width(tile), GUILayout.Height(tile + 16));
                        DrawToolTile(r, (PaintTool)k);
                    }
                }
            }
            EditorGUILayout.Space(6);

            bool needsCard = tool == PaintTool.Card || tool == PaintTool.FaceDown || tool == PaintTool.Ice || tool == PaintTool.Bomb;
            if (needsCard)
            {
                EditorGUILayout.LabelField(new GUIContent("Lá", "Lá bài nằm trong ô (Lá úp: lá thật bên dưới; Băng / Bom: lá bị khoá)."), EditorStyles.miniBoldLabel);
                int ri = Mathf.Max(0, Array.IndexOf(CardRanks, rank));
                rank = CardRanks[EditorGUILayout.Popup(ri, CardRankNames)];
                suit = SuitButtons(suit, Suits);
            }
            switch (tool)
            {
                case PaintTool.Stone:
                    EditorGUILayout.LabelField(new GUIContent("Máu đá", "Số lần cần ghép cạnh đá để phá (1–3)."), EditorStyles.miniBoldLabel);
                    stoneHp = EditorGUILayout.IntSlider(stoneHp, 1, 3);
                    break;
                case PaintTool.Ice:
                    EditorGUILayout.LabelField(new GUIContent("Số lớp băng", "Số lần ghép cạnh để phá hết băng (1–2)."), EditorStyles.miniBoldLabel);
                    iceLayers = EditorGUILayout.IntSlider(iceLayers, 1, 2);
                    break;
                case PaintTool.Bomb:
                    EditorGUILayout.LabelField(new GUIContent("Đếm ngược", "Số lượt trước khi bom nổ (thua). Từ 3 trở xuống bom đỏ."), EditorStyles.miniBoldLabel);
                    bombCountdown = EditorGUILayout.IntSlider(bombCountdown, 1, 15);
                    break;
                case PaintTool.Sigil:
                    EditorGUILayout.LabelField(new GUIContent("Chất của ấn", "Ghép lá đúng chất lên ô ấn để kích hoạt ấn."), EditorStyles.miniBoldLabel);
                    sigil = SuitButtons(sigil, Suits);
                    if (GUILayout.Toggle(sigil == Suit.None, "Gỡ ấn khỏi ô", "Button")) sigil = Suit.None;
                    else if (sigil == Suit.None) sigil = Suit.Heart;
                    EditorGUILayout.HelpBox("Ấn được thêm lên ô có sẵn, giữ nguyên nội dung ô.", MessageType.None);
                    break;
            }
            EditorGUILayout.Space(6);
            EditorGUILayout.HelpBox("Chuột trái: vẽ (giữ để vẽ liền)\nChuột phải: xoá về ô trống\nAlt + chuột trái: lấy mẫu ô", MessageType.None);
        }

        private void DrawToolTile(Rect r, PaintTool t)
        {
            var art = new Rect(r.x + 2, r.y + 2, r.width - 4, r.width - 4);
            LevelEditorArt.DrawCell(art, Sample(t), showHiddenCard: false);
            bool selected = tool == t;
            if (selected) Border(new Rect(r.x, r.y, r.width, r.width), new Color(1f, 0.82f, 0.25f), 3f);
            var label = new GUIStyle(selected ? EditorStyles.miniBoldLabel : EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(r.x, r.y + r.width, r.width, 16), ToolNames[(int)t], label);
            if (GUI.Button(r, new GUIContent("", ToolTips[(int)t]), GUIStyle.none)) tool = t;
        }

        /// <summary>Ô mẫu của công cụ (theo lá / máu / lớp / CD đang chọn).</summary>
        private LevelCellToken Sample(PaintTool t)
        {
            switch (t)
            {
                case PaintTool.Hole: return LevelCellToken.Hole;
                case PaintTool.Card: return new LevelCellToken(LevelCellKind.Card, rank, suit);
                case PaintTool.Stone: return new LevelCellToken(LevelCellKind.Stone, value: stoneHp);
                case PaintTool.FaceDown: return new LevelCellToken(LevelCellKind.FaceDown, rank, suit);
                case PaintTool.Ice: return new LevelCellToken(LevelCellKind.Ice, rank, suit, iceLayers);
                case PaintTool.Bomb: return new LevelCellToken(LevelCellKind.Bomb, rank, suit, bombCountdown);
                case PaintTool.Sigil: return new LevelCellToken(LevelCellKind.Empty, sigil: sigil == Suit.None ? Suit.Heart : sigil);
                default: return LevelCellToken.Empty;
            }
        }

        /// <summary>4 nút icon chất; nút đang chọn sáng, nút khác mờ.</summary>
        public static Suit SuitButtons(Suit current, Suit[] suits)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                foreach (Suit s in suits)
                {
                    Rect r = GUILayoutUtility.GetRect(28, 28, GUILayout.Width(28), GUILayout.Height(28));
                    bool on = s == current;
                    EditorGUI.DrawRect(r, on ? new Color(1f, 0.82f, 0.25f, 0.9f) : new Color(0f, 0f, 0f, 0.25f));
                    Sprite icon = LevelEditorArt.SuitIcon(s);
                    var inner = new Rect(r.x + 4, r.y + 4, r.width - 8, r.height - 8);
                    if (icon != null) LevelEditorArt.DrawSprite(inner, icon, on ? Color.white : new Color(1, 1, 1, 0.45f), true);
                    else GUI.Label(r, s.ToSymbol());
                    if (GUI.Button(r, new GUIContent("", SuitNames[Array.IndexOf(Suits, s)]), GUIStyle.none)) current = s;
                }
            }
            return current;
        }

        /// <summary>Vẽ lưới vào <paramref name="area"/>. Gọi <paramref name="setCell"/> khi người dùng đổi 1 ô.</summary>
        public void DrawGrid(Rect area, LevelData level, Action<int, int, string> setCell, Action beginStroke)
        {
            int rows = level.Rows, cols = level.Cols;
            if (rows == 0 || cols == 0) return;
            float size = Mathf.Floor(Mathf.Min(area.width / cols, area.height / rows, 84f));
            var origin = new Vector2(area.x + (area.width - size * cols) / 2f, area.y + 4f);
            Event e = Event.current;

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    var rect = new Rect(origin.x + c * size + 2, origin.y + r * size + 2, size - 4, size - 4);
                    DrawCell(rect, level.BoardTokens[r][c], level.Opening.HasValue && level.Opening.Value.Row == r && level.Opening.Value.Col == c);
                }

            var gridRect = new Rect(origin.x, origin.y, size * cols, size * rows);
            Vector2Int hit = new Vector2Int(-1, -1);
            if (gridRect.Contains(e.mousePosition))
                hit = new Vector2Int(Mathf.Clamp((int)((e.mousePosition.y - origin.y) / size), 0, rows - 1),
                                     Mathf.Clamp((int)((e.mousePosition.x - origin.x) / size), 0, cols - 1));

            switch (e.type)
            {
                case EventType.MouseDown when hit.x >= 0 && (e.button == 0 || e.button == 1):
                    if (e.button == 0 && e.alt)
                    {
                        Pick(level.BoardTokens[hit.x][hit.y]);
                        e.Use();
                        break;
                    }
                    beginStroke();
                    _dragging = true;
                    _dragButton = e.button;
                    _lastCell = new Vector2Int(-1, -1);
                    Paint(level, hit, setCell);
                    e.Use();
                    break;
                case EventType.MouseDrag when _dragging && hit.x >= 0:
                    Paint(level, hit, setCell);
                    e.Use();
                    break;
                case EventType.MouseUp when _dragging:
                    _dragging = false;
                    e.Use();
                    break;
            }
        }

        private void Paint(LevelData level, Vector2Int cell, Action<int, int, string> setCell)
        {
            if (cell == _lastCell) return;
            _lastCell = cell;
            string old = level.BoardTokens[cell.x][cell.y];
            string token = _dragButton == 1 ? LevelBoardOps.EmptyToken : Apply(old);
            if (token != null && token != old) setCell(cell.x, cell.y, token);
        }

        /// <summary>Token mới khi áp công cụ lên ô <paramref name="old"/>; null = không đổi.</summary>
        public string Apply(string old)
        {
            LevelCellToken.TryParse(old, out LevelCellToken current);
            Suit keepSigil = current.Kind == LevelCellKind.Hole ? Suit.None : current.Sigil;
            switch (tool)
            {
                case PaintTool.Empty: return LevelBoardOps.EmptyToken;
                case PaintTool.Hole: return "#";
                case PaintTool.Card: return new LevelCellToken(LevelCellKind.Card, rank, suit, 0, keepSigil).ToToken();
                case PaintTool.Stone: return new LevelCellToken(LevelCellKind.Stone, value: stoneHp, sigil: keepSigil).ToToken();
                case PaintTool.FaceDown: return new LevelCellToken(LevelCellKind.FaceDown, rank, suit, 0, keepSigil).ToToken();
                case PaintTool.Ice: return new LevelCellToken(LevelCellKind.Ice, rank, suit, iceLayers, keepSigil).ToToken();
                case PaintTool.Bomb: return new LevelCellToken(LevelCellKind.Bomb, rank, suit, bombCountdown, keepSigil).ToToken();
                case PaintTool.Sigil:
                    if (current.Kind == LevelCellKind.Hole) return null;
                    return current.WithSigil(sigil).ToToken();
                default: return null;
            }
        }

        private void Pick(string token)
        {
            if (!LevelCellToken.TryParse(token, out LevelCellToken cell)) return;
            switch (cell.Kind)
            {
                case LevelCellKind.Empty: tool = cell.Sigil != Suit.None ? PaintTool.Sigil : PaintTool.Empty; break;
                case LevelCellKind.Hole: tool = PaintTool.Hole; break;
                case LevelCellKind.Card: tool = PaintTool.Card; break;
                case LevelCellKind.Stone: tool = PaintTool.Stone; stoneHp = Mathf.Clamp(cell.Value, 1, 3); break;
                case LevelCellKind.FaceDown: tool = PaintTool.FaceDown; break;
                case LevelCellKind.Ice: tool = PaintTool.Ice; iceLayers = Mathf.Clamp(cell.Value, 1, 2); break;
                case LevelCellKind.Bomb: tool = PaintTool.Bomb; bombCountdown = Mathf.Clamp(cell.Value, 1, 15); break;
            }
            if (cell.HasCard && cell.Suit != Suit.None && Array.IndexOf(CardRanks, cell.Rank) >= 0)
            {
                rank = cell.Rank;
                suit = cell.Suit;
            }
            if (cell.Sigil != Suit.None) sigil = cell.Sigil;
        }

        // ---------- Vẽ 1 ô ----------

        private static void DrawCell(Rect rect, string token, bool isOpening)
        {
            LevelEditorArt.DrawCell(rect, token);
            if (isOpening)
            {
                Border(rect, new Color(0.2f, 0.85f, 0.35f), 3f);
                var style = new GUIStyle(EditorStyles.miniBoldLabel) { normal = { textColor = new Color(0.3f, 1f, 0.45f) } };
                GUI.Label(new Rect(rect.x + 4, rect.y + 2, rect.width, 16), new GUIContent("Mở đầu", "Lá đầu tiên của bộ bài được đặt sẵn vào ô này lúc vào màn."), style);
            }
        }

        private static void Border(Rect r, Color c, float w)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, w), c);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - w, r.width, w), c);
            EditorGUI.DrawRect(new Rect(r.x, r.y, w, r.height), c);
            EditorGUI.DrawRect(new Rect(r.xMax - w, r.y, w, r.height), c);
        }
    }
}
