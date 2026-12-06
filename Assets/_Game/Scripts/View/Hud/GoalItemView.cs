using System.Collections;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Hud
{
    /// <summary>
    /// 1 mục tiêu (Figma goal-item 177:869): icon + tiến độ "0/2"; xong → chữ teal + dấu ✓.
    /// Mục tiêu điểm trên HUD hiện chữ "ĐIỂM 0/1.500" (Figma objective-panel 178:663).
    /// Dựng bằng code từ <see cref="UiTheme"/> — dùng cho khung MỤC TIÊU và popup Hết lá.
    /// </summary>
    public class GoalItemView : MonoBehaviour
    {
        public enum Style
        {
            /// <summary>Khung MỤC TIÊU trên HUD: icon 40, chữ trắng 20.</summary>
            Hud,
            /// <summary>Popup Hết lá: icon 51, chữ đậm 34.</summary>
            Popup,
            /// <summary>
            /// Bước B1 (Velvet, Figma 46 ô MỤC TIÊU): icon 38 + "0 / 1" kem 25, không nhãn chữ.
            /// Mục tiêu ĐIỂM: ngôi sao + mức điểm cần đạt (tiến độ hiện ở thanh điểm).
            /// </summary>
            Chip,
            /// <summary>
            /// Bước B3 (Velvet, Figma 21 HẾT BÀI): 1 hàng 368×56 trong ô lõm — icon 44 · tên "Tạo lá 9" / "Đạt 2.800 điểm" ·
            /// tiến độ "0 / 1" (mục tiêu ĐIỂM: điểm đang có) · dấu ✗ (chưa đạt) / ✓ (đã đạt) cuối hàng.
            /// </summary>
            Row
        }

        /// <summary>Bước B3: chiều cao 1 hàng <see cref="Style.Row"/>.</summary>
        public const float RowHeight = 56f;
        public const float RowWidth = 368f;

        /// <summary>Màu chữ kem của Velvet (Figma #FFF4D6).</summary>
        public static readonly Color ChipCream = new Color32(0xFF, 0xF4, 0xD6, 0xFF);

        private GoalData _goal;
        private Style _style;
        /// <summary>Docs 128: ô MỤC TIÊU có từ 2 mục tiêu → bản gọn (icon 28, "0/4" cỡ 19).</summary>
        private bool _compact;
        private UiTheme _theme;
        private TextMeshProUGUI _value;
        private TextMeshProUGUI _label;
        private Image _check;
        private RectTransform _icon;
        private int _current;
        private Coroutine _bump;
        private Coroutine _stamp;

        public GoalData Goal => _goal;
        public RectTransform RectTransform => (RectTransform)transform;

        /// <summary>Đã đạt mục tiêu (tiến độ ≥ mức cần).</summary>
        public bool IsDone => _goal != null && _current >= _goal.Target;

        /// <summary>Animation phần 3: tâm icon mục tiêu (mục tiêu ĐIỂM: tâm con số) — đích bay của bản sao từ bàn.</summary>
        public Vector3 IconWorld
        {
            get
            {
                RectTransform rt = _icon != null ? _icon : _value != null ? _value.rectTransform : RectTransform;
                return rt.TransformPoint(rt.rect.center);
            }
        }

        /// <summary>
        /// Animation phần 3: mục tiêu vừa hoàn thành → dấu ✓ đóng dấu 0 → 1,4 → 1 (mục tiêu ĐIỂM không có dấu ✓: con số nảy).
        /// </summary>
        public void StampCheck()
        {
            if (!isActiveAndEnabled) return;
            Transform t = _check != null && _check.gameObject.activeSelf ? _check.transform : _value != null ? _value.transform : null;
            if (t == null) return;
            if (_stamp != null) StopCoroutine(_stamp);
            _stamp = StartCoroutine(Stamp(t));
        }

        private IEnumerator Stamp(Transform t)
        {
            yield return Tween.Run(0.35f, k =>
            {
                float s = k < 0.45f ? Mathf.Lerp(0f, 1.4f, Ease.OutCubic(k / 0.45f)) : Mathf.Lerp(1.4f, 1f, Ease.OutBack((k - 0.45f) / 0.55f));
                t.localScale = Vector3.one * s;
            });
            t.localScale = Vector3.one;
            _stamp = null;
        }

        /// <summary>Docs 128 (bạn chốt): khối gọn khi ô MỤC TIÊU chứa từ 2 mục tiêu.</summary>
        public const float CompactIcon = 28f, CompactText = 19f;

        public static GoalItemView Create(Transform parent, UiTheme theme, GoalData goal, Style style, bool compact = false)
        {
            var go = new GameObject("Goal " + goal.Type, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var view = go.AddComponent<GoalItemView>();
            view._compact = compact && style == Style.Chip;
            view.Build(theme, goal, style);
            return view;
        }

        private void Build(UiTheme theme, GoalData goal, Style style)
        {
            _goal = goal;
            _style = style;
            _theme = theme;
            if (style == Style.Chip)
            {
                BuildChip(theme, goal);
                return;
            }
            if (style == Style.Row)
            {
                BuildRow(theme, goal);
                return;
            }
            bool hud = style == Style.Hud;
            float icon = hud ? 40f : 51.2f;

            var layout = gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = hud ? (goal.Type == GoalType.Score ? 6f : 8f) : 10f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            // Cỡ do hàng chứa (HorizontalLayoutGroup của khung MỤC TIÊU / popup) quyết định theo cỡ ưu tiên

            if (goal.Type == GoalType.Score && hud)
            {
                // Figma: "ĐIỂM" vàng 16 + "0/1.500" trắng 18
                _label = AddText(theme, Loc.Get("goal.score"), 16f, UiTheme.TextGold);
                _value = AddText(theme, "0", 18f, Color.white);
            }
            else
            {
                // "TẠO LÁ" cho icon lá số (icon không có chất nên cần chữ để người chơi hiểu).
                // HUD: đứng trước icon. Popup: nằm trên icon, vì đứng ngang thì L9 (2 mục tiêu) tràn khung 380.
                Transform iconParent = transform;
                if (goal.Type == GoalType.CreateRank)
                {
                    if (hud)
                    {
                        _label = AddText(theme, Loc.Get("goal.rank"), 16f, UiTheme.TextGold);
                    }
                    else
                    {
                        RectTransform block = NewChild("RankBlock", transform);
                        var v = block.gameObject.AddComponent<VerticalLayoutGroup>();
                        v.childAlignment = TextAnchor.MiddleCenter;
                        v.childControlWidth = v.childControlHeight = true;
                        v.childForceExpandWidth = v.childForceExpandHeight = false;
                        _label = NewText("Label", block, theme, Loc.Get("goal.rank"), 16f, UiTheme.TextMuted);
                        _label.alignment = TextAlignmentOptions.Center;
                        iconParent = block;
                    }
                }

                RectTransform iconRoot = NewChild("Icon", iconParent);
                _icon = iconRoot;
                var le = iconRoot.gameObject.AddComponent<LayoutElement>();
                le.preferredWidth = le.preferredHeight = icon;
                BuildIcon(iconRoot, theme, goal, icon);

                _check = NewImage("Check", iconRoot, theme.goalCheck);
                RectTransform c = _check.rectTransform;
                c.anchorMin = c.anchorMax = new Vector2(0f, 1f);
                c.pivot = new Vector2(0f, 1f);
                float cs = icon * 0.6f;
                c.sizeDelta = new Vector2(cs, cs);
                c.anchoredPosition = new Vector2(icon * 0.55f, -icon * 0.55f); // Figma (22, 22) trên icon 40
                _check.gameObject.SetActive(false);

                _value = AddText(theme, "0", hud ? 20f : 34f, hud ? Color.white : UiTheme.TextDark);
            }
        }

        /// <summary>Bước B1: icon 38 + chữ kem 25 (Figma 46: icon ở x 348, chữ "0 / 1" căn giữa quanh x 418).</summary>
        private void BuildChip(UiTheme theme, GoalData goal)
        {
            float icon = _compact ? CompactIcon : 38f;
            var layout = gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = _compact ? 2f : 4f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            RectTransform iconRoot = NewChild("Icon", transform);
            _icon = iconRoot;
            var le = iconRoot.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = le.preferredHeight = icon;
            BuildIcon(iconRoot, theme, goal, icon, chip: true);

            _check = NewImage("Check", iconRoot, theme.goalCheck);
            RectTransform c = _check.rectTransform;
            c.anchorMin = c.anchorMax = new Vector2(0f, 1f);
            c.pivot = new Vector2(0f, 1f);
            c.sizeDelta = new Vector2(icon * 0.6f, icon * 0.6f);
            c.anchoredPosition = new Vector2(icon * 0.55f, -icon * 0.55f);
            _check.gameObject.SetActive(false);

            _value = AddText(theme, "0", _compact ? CompactText : 25f, ChipCream);
        }

        /// <summary>
        /// Bước B3: hàng mục tiêu màn thua (toạ độ trong hàng 368×56, gốc trên-trái — Figma 21: icon x 20, tên x 74,
        /// số canh phải tới x 304, dấu 36 ở x 314).
        /// </summary>
        private void BuildRow(UiTheme theme, GoalData goal)
        {
            var rt = RectTransform;
            rt.sizeDelta = new Vector2(RowWidth, RowHeight);

            RectTransform iconRoot = NewChild("Icon", transform);
            _icon = iconRoot;
            float icon = goal.Type == GoalType.Score ? 48f : 44f;
            PlaceTopLeft(iconRoot, 42f - icon / 2f, 28f - icon / 2f, icon, icon);
            BuildIcon(iconRoot, theme, goal, icon, chip: true); // bản sửa B3: cùng tỉ lệ lá nhỏ như ô MỤC TIÊU

            _label = NewText("Tên", transform, theme, RowName(goal), 19f, RowText);
            PlaceTopLeft(_label.rectTransform, 74f, 0f, 160f, RowHeight);
            _label.alignment = TextAlignmentOptions.MidlineLeft;
            _label.enableAutoSizing = true;
            _label.fontSizeMin = 14f;
            _label.fontSizeMax = 19f;

            _value = NewText("Tiến độ", transform, theme, "0", 21f, Color.white);
            PlaceTopLeft(_value.rectTransform, 214f, 0f, 90f, RowHeight);
            _value.alignment = TextAlignmentOptions.MidlineRight;

            _check = NewImage("Dấu", transform, null);
            PlaceTopLeft(_check.rectTransform, 314f, 10f, 36f, 36f);
        }

        /// <summary>Màu chữ nội dung popup Velvet (Figma #FFF3E0).</summary>
        private static readonly Color RowText = new Color32(0xFF, 0xF3, 0xE0, 0xFF);

        /// <summary>Bước B3: tên mục tiêu trên hàng màn thua.</summary>
        internal static string RowName(GoalData goal)
        {
            switch (goal.Type)
            {
                case GoalType.CreateRank: return Loc.Format("goal.row_rank", goal.Rank.ToLabel());
                case GoalType.Ace: return Loc.Get("goal.row_ace");
                case GoalType.Score: return Loc.Format("goal.row_score", Loc.Number(goal.Score));
                case GoalType.SuitTrigger: return Loc.Get($"unlock.{goal.Suit.ToCode()}.name");
                default: return Loc.Get("goal.row_other");
            }
        }

        private static void PlaceTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        /// <summary>Icon theo loại mục tiêu: lá trống chỉ ghi rank X · Ace · vòng tròn chất · ngôi sao (điểm / M6).</summary>
        /// <param name="chip">Bản sửa B3: ô MỤC TIÊU / hàng màn thua Velvet (Figma 46: lá 30,875 trong ô 38, số 19) — lá nhỏ hơn để không sát chữ MỤC TIÊU.</param>
        internal static void BuildIcon(RectTransform root, UiTheme theme, GoalData goal, float size, bool chip = false)
        {
            float inner = size * 60f / 64f; // Figma: lá 60 trong ô 64
            float card = chip ? size * 30.875f / 38f : inner; // icon lá bài (Tạo lá / Ace)
            float rankScale = chip ? 19f / 30.875f : 0.7f;
            switch (goal.Type)
            {
                case GoalType.CreateRank when theme.cardBlank != null && goal.Rank >= RankUtil.Lowest && goal.Rank <= RankUtil.HighestOnBoard:
                {
                    // Mục tiêu tính lá rank X thuộc chất nào cũng được → không vẽ chất để khỏi hiểu nhầm (Figma vẽ 9♠)
                    Image bg = NewImage("Card", root, theme.cardBlank);
                    Center(bg.rectTransform, card);
                    string label = goal.Rank.ToLabel();
                    TextMeshProUGUI r = NewText("Rank", root, theme, label, card * rankScale * (label.Length > 1 ? 0.86f : 1f), UiTheme.TextDark);
                    if (theme.rankFont != null) r.font = theme.rankFont;
                    Center(r.rectTransform, card);
                    r.alignment = TextAlignmentOptions.Center;
                    break;
                }
                case GoalType.Ace:
                {
                    Image bg = NewImage("Card", root, theme.cardBlank);
                    Center(bg.rectTransform, card);
                    TextMeshProUGUI a = NewText("A", root, theme, "A", card * (chip ? 0.62f : 0.75f), UiTheme.TextAcePurple);
                    if (theme.rankFont != null) a.font = theme.rankFont;
                    Center(a.rectTransform, card);
                    a.alignment = TextAlignmentOptions.Center;
                    break;
                }
                case GoalType.SuitTrigger:
                    Center(NewImage("Suit", root, theme.SuitCircle(goal.Suit)).rectTransform, size);
                    break;
                case GoalType.SigilTrigger when goal.Suit == Suit.None && theme.goalSigilAny != null:
                    // Docs 106 (04/12): ô ấn chất bất kỳ — 1 icon to như icon mục tiêu khác (lưới 2×2 cũ bé và tràn khung)
                    Center(NewImage("Sigil", root, theme.goalSigilAny).rectTransform, size);
                    break;
                case GoalType.SigilTrigger when goal.Suit == Suit.None && theme.SigilIcon(Suit.Heart) != null: // bước E4 (theme chưa có icon chung)
                {
                    Suit[] four = { Suit.Heart, Suit.Diamond, Suit.Club, Suit.Spade };
                    float q = size * 0.5f;
                    for (int i = 0; i < 4; i++)
                    {
                        RectTransform rt = NewImage("Sigil" + i, root, theme.SigilIcon(four[i])).rectTransform;
                        Center(rt, q * 0.94f);
                        rt.anchoredPosition += new Vector2((i % 2 == 0 ? -1f : 1f) * q * 0.5f, (i < 2 ? 1f : -1f) * q * 0.5f);
                    }
                    break;
                }
                case GoalType.SigilTrigger when theme.SigilIcon(goal.Suit) != null:
                    Center(NewImage("Sigil", root, theme.SigilIcon(goal.Suit)).rectTransform, size);
                    break;
                case GoalType.ClearBlocker when theme.BlockerIcon(goal.Blocker) != null:
                    Center(NewImage("Blocker", root, theme.BlockerIcon(goal.Blocker)).rectTransform, size);
                    break;
                default:
                    Center(NewImage("Star", root, theme.goalScore).rectTransform, inner);
                    break;
            }
        }

        /// <summary>Tiến độ (cắt ở mức cần đạt khi hiển thị). <paramref name="animate"/> = nảy khi tăng.</summary>
        public void SetProgress(int current, bool animate)
        {
            bool increased = current > _current;
            _current = current;
            int target = _goal.Target;
            bool done = current >= target;
            int shown = Mathf.Min(current, target);
            if (_style == Style.Row)
            {
                // Mục tiêu ĐIỂM: điểm đang có (Figma "2.100"); còn lại "0 / 1"
                _value.text = _goal.Type == GoalType.Score ? Loc.Number(current) : Loc.Number(shown) + " / " + Loc.Number(target);
                Sprite mark = done ? (_theme.goalRowDone != null ? _theme.goalRowDone : _theme.goalCheck) : _theme.goalRowMissed;
                _check.sprite = mark;
                _check.enabled = mark != null;
                _label.text = RowName(_goal);
                return;
            }
            if (_style == Style.Chip)
            {
                // Velvet: "0 / 1"; mục tiêu ĐIỂM chỉ ghi mức cần đạt (tiến độ ở thanh điểm)
                _value.text = _goal.Type == GoalType.Score ? Loc.Number(target)
                    : Loc.Number(shown) + (_compact ? "/" : " / ") + Loc.Number(target);
                _value.color = done ? UiTheme.TextTeal : ChipCream;
            }
            else
            {
                _value.text = Loc.Number(shown) + "/" + Loc.Number(target);
                _value.color = done ? UiTheme.TextTeal : (_style == Style.Hud ? Color.white : UiTheme.TextDark);
            }
            if (_check != null) _check.gameObject.SetActive(done);
            if (_label != null) _label.text = Loc.Get(_goal.Type == GoalType.CreateRank ? "goal.rank" : "goal.score");
            if (animate && increased && isActiveAndEnabled)
            {
                if (_bump != null) StopCoroutine(_bump);
                _bump = StartCoroutine(Bump(done ? 1.45f : 1.3f));
            }
        }

        private IEnumerator Bump(float peak)
        {
            Transform t = transform;
            yield return Tween.Run(0.35f, k =>
            {
                float s = k < 0.3f ? Mathf.Lerp(1f, peak, Ease.OutCubic(k / 0.3f)) : Mathf.Lerp(peak, 1f, Ease.OutCubic((k - 0.3f) / 0.7f));
                t.localScale = Vector3.one * s;
            });
            t.localScale = Vector3.one;
            _bump = null;
        }

        private void OnDisable()
        {
            transform.localScale = Vector3.one;
            if (_check != null) _check.transform.localScale = Vector3.one;
            if (_value != null) _value.transform.localScale = Vector3.one;
        }

        // ------------------------------------------------------------------ Dựng UI

        private TextMeshProUGUI AddText(UiTheme theme, string text, float size, Color color) =>
            NewText("Text", transform, theme, text, size, color);

        private static RectTransform NewChild(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        private static Image NewImage(string name, Transform parent, Sprite sprite)
        {
            var img = NewChild(name, parent).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            img.preserveAspect = true;
            return img;
        }

        private static TextMeshProUGUI NewText(string name, Transform parent, UiTheme theme, string text, float size, Color color)
        {
            var t = NewChild(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            if (theme.font != null) t.font = theme.font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAlignmentOptions.Left;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private static void Center(RectTransform rt, float size)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = Vector2.zero;
        }
    }
}
