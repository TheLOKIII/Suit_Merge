using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using SuitMerge.View.Skins;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>
    /// Level Editor Đợt 2b (13/12, bạn chốt): vẽ ô bàn bằng ảnh thật của theme Velvet — nền ô, mặt lá theo bậc,
    /// lưng lá úp, lớp băng, huy hiệu bom, đá theo HP, sàn ô ấn / huy hiệu ấn — giống màn chơi.
    /// Thiếu ảnh nào thì lùi về ô màu + chữ, tool vẫn dùng được.
    /// </summary>
    public static class LevelEditorArt
    {
        private const string SkinPath = "Assets/_Game/Data/Themes/Resources/Skins/velvet.asset";
        private const float BadgeSize = 0.4f;
        private static readonly Color BadgeInner = new Color32(0x1C, 0x14, 0x28, 0xEB);

        private static GameSkin _skin;
        private static bool _loaded;
        private static GUIStyle _rank, _small, _fallback;

        public static GameSkin Skin
        {
            get
            {
                if (!_loaded || _skin == null)
                {
                    _loaded = true;
                    _skin = AssetDatabase.LoadAssetAtPath<GameSkin>(SkinPath);
                }
                return _skin;
            }
        }

        private static CardTheme Cards => Skin != null ? Skin.cards : null;

        // ---------- Vẽ 1 ô ----------

        /// <summary>Vẽ ô theo token (sai cú pháp → ô đỏ kèm chữ).</summary>
        public static void DrawCell(Rect rect, string token)
        {
            EnsureStyles();
            if (!LevelCellToken.TryParse(token, out LevelCellToken cell))
            {
                EditorGUI.DrawRect(rect, new Color(0.9f, 0.25f, 0.25f));
                _fallback.normal.textColor = Color.white;
                GUI.Label(rect, token, _fallback);
                return;
            }
            DrawCell(rect, cell, showHiddenCard: true);
        }

        public static void DrawCell(Rect rect, LevelCellToken cell, bool showHiddenCard)
        {
            EnsureStyles();
            GameSkin skin = Skin;

            if (cell.Kind == LevelCellKind.Hole)
            {
                Sprite voidSprite = skin != null ? skin.Get(GameSkinSlot.CellVoid) : null;
                EditorGUI.DrawRect(rect, new Color(0.08f, 0.06f, 0.1f));
                if (voidSprite != null) DrawSprite(rect, voidSprite, new Color(1, 1, 1, 0.5f), preserveAspect: false);
                return;
            }

            Sprite empty = skin != null ? skin.Get(GameSkinSlot.CellEmpty) : null;
            if (empty != null) DrawSprite(rect, empty, Color.white, preserveAspect: false);
            else EditorGUI.DrawRect(rect, new Color(0.3f, 0.22f, 0.36f));

            // Sàn ô ấn (dưới mọi thứ).
            if (cell.Sigil != Suit.None && !cell.HasCard && cell.Kind != LevelCellKind.Stone) DrawSigilFloor(rect, cell.Sigil);

            Rect cardRect = CardRect(rect);
            switch (cell.Kind)
            {
                case LevelCellKind.Card:
                    DrawCard(cardRect, cell.Rank, cell.Suit);
                    break;
                case LevelCellKind.FaceDown:
                {
                    Sprite back = Cards != null ? Cards.GetBack(cell.Suit) : null;
                    if (back != null) DrawSprite(cardRect, back, Color.white, preserveAspect: false);
                    else EditorGUI.DrawRect(cardRect, new Color(0.35f, 0.4f, 0.75f));
                    if (showHiddenCard) Tag(cardRect, cell.Rank.ToLabel() + cell.Suit.ToSymbol(), cell.Suit.IsRed());
                    break;
                }
                case LevelCellKind.Ice:
                {
                    DrawCard(cardRect, cell.Rank, cell.Suit);
                    Sprite ice = Cards != null ? Cards.GetIce(cell.Value) : null;
                    if (ice != null) DrawSprite(cardRect, ice, Color.white, preserveAspect: false);
                    else EditorGUI.DrawRect(cardRect, new Color(0.6f, 0.9f, 1f, 0.45f));
                    Tag(cardRect, cell.Value + " lớp", false);
                    break;
                }
                case LevelCellKind.Bomb:
                    DrawCard(cardRect, cell.Rank, cell.Suit);
                    DrawBomb(cardRect, cell.Value);
                    break;
                case LevelCellKind.Stone:
                {
                    Sprite stone = skin != null && skin.stones != null && cell.Value >= 1 && cell.Value <= skin.stones.Length ? skin.stones[cell.Value - 1] : null;
                    if (stone != null) DrawSprite(Inset(rect, 0.04f), stone, Color.white, preserveAspect: true);
                    else EditorGUI.DrawRect(Inset(rect, 0.1f), new Color(0.5f, 0.46f, 0.42f));
                    Tag(Inset(rect, 0.06f), "Máu " + cell.Value, false);
                    if (cell.Sigil != Suit.None) DrawSigilBadge(Inset(rect, 0.06f), cell.Sigil);
                    break;
                }
            }

            if (cell.HasCard && cell.Sigil != Suit.None) DrawSigilBadge(cardRect, cell.Sigil);
        }

        /// <summary>Mặt lá theo bậc + số hạng + icon chất.</summary>
        public static void DrawCard(Rect card, Rank rank, Suit suit)
        {
            EnsureStyles();
            CardTheme theme = Cards;
            Sprite face = theme != null ? theme.GetFace(rank) : null;
            if (face != null) DrawSprite(card, face, Color.white, preserveAspect: false);
            else EditorGUI.DrawRect(card, new Color(0.97f, 0.95f, 0.9f));

            Color rankColor = theme != null ? theme.GetRankColor(suit) : (suit.IsRed() ? new Color(0.78f, 0.18f, 0.15f) : new Color(0.16f, 0.16f, 0.16f));
            _rank.fontSize = Mathf.Max(8, (int)(card.height * 0.36f));
            _rank.normal.textColor = rankColor;
            GUI.Label(new Rect(card.x, card.y + card.height * 0.06f, card.width, card.height * 0.48f), rank.ToLabel(), _rank);

            Sprite suitSprite = theme != null ? theme.GetSuitSprite(suit) : null;
            float s = card.height * 0.34f;
            var suitRect = new Rect(card.center.x - s / 2f, card.y + card.height * 0.56f, s, s);
            if (suitSprite != null) DrawSprite(suitRect, suitSprite, Color.white, preserveAspect: true);
            else
            {
                _rank.fontSize = Mathf.Max(8, (int)(s * 0.9f));
                GUI.Label(suitRect, suit.ToSymbol(), _rank);
            }
        }

        private static void DrawBomb(Rect card, int countdown)
        {
            CardTheme theme = Cards;
            Sprite bomb = theme != null ? theme.GetBomb(countdown) : null;
            Vector4 box = theme != null ? theme.bombRect : new Vector4(0.575f, 0.53f, 0.9875f, 0.9875f);
            Vector4 textBox = theme != null ? theme.bombTextBox : new Vector4(0.64f, 0.56f, 0.94f, 0.86f);
            Rect r = FromNormalized(card, box);
            if (bomb != null) DrawSprite(r, bomb, Color.white, preserveAspect: true);
            else EditorGUI.DrawRect(r, countdown <= CardTheme.BombDangerAt ? new Color(0.9f, 0.2f, 0.2f) : new Color(0.25f, 0.2f, 0.3f));
            _rank.fontSize = Mathf.Max(7, (int)(r.height * 0.42f));
            _rank.normal.textColor = theme != null ? theme.bombTextColor : Color.white;
            GUI.Label(FromNormalized(card, textBox), countdown.ToString(), _rank);
        }

        private static void DrawSigilFloor(Rect cell, Suit suit)
        {
            GameSkin skin = Skin;
            int i = SuitIndex(suit);
            Sprite floor = skin != null && skin.sigils != null && i >= 0 && i < skin.sigils.Length ? skin.sigils[i] : null;
            if (floor != null) DrawSprite(cell, floor, Color.white, preserveAspect: true);
            Sprite glyph = Glyph(suit);
            Rect g = Inset(cell, 0.3f);
            if (glyph != null) DrawSprite(g, glyph, CellView.SigilColor(suit), preserveAspect: true);
            else
            {
                _rank.fontSize = Mathf.Max(8, (int)(g.height * 0.8f));
                _rank.normal.textColor = CellView.SigilColor(suit);
                GUI.Label(g, suit.ToSymbol(), _rank);
            }
        }

        /// <summary>Huy hiệu tròn góc dưới-trái khi lá / đá nằm trên ô ấn.</summary>
        private static void DrawSigilBadge(Rect host, Suit suit)
        {
            float size = host.width * BadgeSize;
            var badge = new Rect(host.x - host.width * 0.02f, host.yMax - size + host.height * 0.02f, size, size);
            Color col = CellView.SigilColor(suit);
            Sprite disc = Skin != null ? Skin.sigilDisc : null;
            if (disc != null)
            {
                DrawSprite(badge, disc, col, preserveAspect: true);
                DrawSprite(Inset(badge, 0.09f), disc, BadgeInner, preserveAspect: true);
            }
            else EditorGUI.DrawRect(badge, BadgeInner);
            Sprite glyph = Glyph(suit);
            Rect g = Inset(badge, 0.21f);
            if (glyph != null) DrawSprite(g, glyph, col, preserveAspect: true);
            else
            {
                _rank.fontSize = Mathf.Max(7, (int)(g.height * 0.9f));
                _rank.normal.textColor = col;
                GUI.Label(g, suit.ToSymbol(), _rank);
            }
        }

        private static Sprite Glyph(Suit suit)
        {
            GameSkin skin = Skin;
            int i = SuitIndex(suit);
            return skin != null && skin.sigilGlyphs != null && i >= 0 && i < skin.sigilGlyphs.Length ? skin.sigilGlyphs[i] : null;
        }

        /// <summary>Icon chất (dùng cho nút chọn chất).</summary>
        public static Sprite SuitIcon(Suit suit) => Cards != null ? Cards.GetSuitSprite(suit) : null;

        // ---------- Tiện ích vẽ ----------

        /// <summary>Nhãn nhỏ nền tối ở góc dưới-phải.</summary>
        private static void Tag(Rect host, string text, bool red)
        {
            _small.fontSize = Mathf.Clamp((int)(host.height * 0.16f), 8, 13);
            Vector2 size = _small.CalcSize(new GUIContent(text));
            var r = new Rect(host.xMax - size.x - 4, host.yMax - size.y - 2, size.x + 2, size.y);
            EditorGUI.DrawRect(r, new Color(0.08f, 0.06f, 0.12f, 0.82f));
            _small.normal.textColor = red ? new Color(1f, 0.55f, 0.6f) : Color.white;
            GUI.Label(r, text, _small);
        }

        public static void DrawSprite(Rect rect, Sprite sprite, Color tint, bool preserveAspect)
        {
            Texture2D tex = UnityEditor.Sprites.SpriteUtility.GetSpriteTexture(sprite, false);
            if (tex == null) return;
            Rect sr = sprite.rect;
            var uv = new Rect(sr.x / tex.width, sr.y / tex.height, sr.width / tex.width, sr.height / tex.height);
            Rect target = rect;
            if (preserveAspect && sr.height > 0)
            {
                float aspect = sr.width / sr.height;
                if (rect.width / rect.height > aspect)
                {
                    float w = rect.height * aspect;
                    target = new Rect(rect.center.x - w / 2f, rect.y, w, rect.height);
                }
                else
                {
                    float h = rect.width / aspect;
                    target = new Rect(rect.x, rect.center.y - h / 2f, rect.width, h);
                }
            }
            Color old = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(target, tex, uv, true);
            GUI.color = old;
        }

        /// <summary>Khung lá trong ô (tỉ lệ ~ 5:6 như lá trên bàn).</summary>
        private static Rect CardRect(Rect cell)
        {
            float h = cell.height * 0.9f;
            float w = Mathf.Min(cell.width * 0.86f, h * 0.84f);
            return new Rect(cell.center.x - w / 2f, cell.center.y - h / 2f, w, h);
        }

        private static Rect Inset(Rect r, float k) =>
            new Rect(r.x + r.width * k, r.y + r.height * k, r.width * (1 - 2 * k), r.height * (1 - 2 * k));

        /// <summary>Khung chuẩn hoá (gốc dưới-trái, như CardTheme) → Rect GUI (gốc trên-trái).</summary>
        private static Rect FromNormalized(Rect host, Vector4 n) =>
            new Rect(host.x + n.x * host.width, host.y + (1 - n.w) * host.height, (n.z - n.x) * host.width, (n.w - n.y) * host.height);

        private static int SuitIndex(Suit suit) =>
            suit == Suit.Heart ? 0 : suit == Suit.Diamond ? 1 : suit == Suit.Club ? 2 : suit == Suit.Spade ? 3 : -1;

        private static void EnsureStyles()
        {
            if (_rank != null) return;
            _rank = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Overflow };
            _small = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(1, 1, 0, 0) };
            _fallback = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
        }
    }
}
