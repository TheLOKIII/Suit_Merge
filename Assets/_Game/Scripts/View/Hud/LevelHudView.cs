using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Goals;
using SuitMerge.Core.Level;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Hud
{
    /// <summary>
    /// HUD chế độ Level (bước 4.5, Figma Level 13 178:539): pill "LEVEL N" (level-title 178:661),
    /// khung MỤC TIÊU (objective-panel 178:663) và ô BỘ BÀI (deck-counter 178:674).
    /// Chỉ hiển thị — số liệu lấy từ GameSession.
    /// </summary>
    public class LevelHudView : MonoBehaviour
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private TextMeshProUGUI levelText;
        [Tooltip("Hàng chứa các mục tiêu (HorizontalLayoutGroup) bên trong khung MỤC TIÊU.")]
        [SerializeField] private RectTransform goalsRoot;
        [SerializeField] private TextMeshProUGUI deckText;

        [Header("Velvet (bước B1) — để trống / mặc định = giao diện cũ")]
        [Tooltip("Ô MÀN: chỉ ghi số 2 chữ số (09).")]
        [SerializeField] private TextMeshProUGUI levelNumberText;
        [Tooltip("Thanh điểm: hiện khi level có mục tiêu ĐIỂM (mức = mục tiêu).")]
        [SerializeField] private ScoreBarView scoreBar;
        [SerializeField] private GoalItemView.Style goalStyle = GoalItemView.Style.Hud;
        [Tooltip("Chỉ hiện ở chế độ Level (nhãn MÀN / MỤC TIÊU, ô BỘ BÀI…), nằm ngoài object này.")]
        [SerializeField] private GameObject[] levelOnly;

        [Header("Docs 124: màn KHÓ / RẤT KHÓ")]
        [Tooltip("3 đầu lâu trên ô MÀN — [1] là cái giữa (KHÓ chỉ hiện cái giữa, RẤT KHÓ hiện cả 3).")]
        [SerializeField] private GameObject[] hardSkulls;
        [Tooltip("Ảnh ô MÀN — tô đỏ (KHÓ) / tím (RẤT KHÓ).")]
        [SerializeField] private Graphic levelChip;
        [SerializeField] private Color hardTint = new Color(1f, 0.62f, 0.58f, 1f);
        [SerializeField] private Color veryHardTint = new Color(0.82f, 0.62f, 1f, 1f);

        private readonly List<GoalItemView> _goals = new List<GoalItemView>();
        /// <summary>Mục tiêu ĐIỂM hiện bằng thanh điểm (ẩn khỏi ô MỤC TIÊU) — −1 = không có.</summary>
        private int _barGoal = -1;
        private int _levelId;
        private int _deck;
        private Coroutine _deckBump;
        private Hardness _hardness;
        private Color? _chipColor;

        // Animation phần 3
        /// <summary>BỘ BÀI còn ≤ số này → số chuyển đỏ, đập nhịp tim.</summary>
        private const int DeckWarnAt = 3;
        private const float HeartbeatPeriod = 0.8f;
        private const float HeartbeatScale = 1.2f;
        private static readonly Color DeckWarnColor = new Color32(0xFF, 0x6B, 0x5E, 0xFF);
        private Color _deckColor;
        private bool _deckColorSaved;
        private Coroutine _heartbeat;
        /// <summary>Mục tiêu đang có bản sao bay tới — Sync (vẽ lại từ Core) chưa được đổi số, để số đổi đúng lúc bản sao tới nơi.</summary>
        private readonly HashSet<int> _held = new HashSet<int>();

        public int Deck => _deck;

        /// <summary>Bước V1: chỗ đứng gốc của khung MÀN / MỤC TIÊU (lưu lúc mở scene) để lưới an toàn trả về.</summary>
        private readonly List<(RectTransform rt, Vector2 pos, Vector3 scale)> _homes = new List<(RectTransform, Vector2, Vector3)>();

        /// <summary>Docs 128: tâm xoay hàng mục tiêu về giữa (không xê dịch) để thu nhỏ quanh tâm ô.</summary>
        private void CenterGoalsPivot()
        {
            if (goalsRoot == null || goalsRoot.pivot == new Vector2(0.5f, 0.5f)) return;
            Vector2 d = new Vector2(0.5f, 0.5f) - goalsRoot.pivot;
            goalsRoot.pivot = new Vector2(0.5f, 0.5f);
            goalsRoot.anchoredPosition += Vector2.Scale(d, goalsRoot.rect.size);
        }

        /// <summary>
        /// Docs 128: hàng mục tiêu rộng hơn ô (vd "12/20" + "0/6") → cả hàng thu nhỏ đều quanh tâm cho vừa (HorizontalLayoutGroup canh giữa
        /// nên phần thừa tràn đều 2 bên, thu nhỏ quanh tâm là vừa khít). Không đụng tỉ lệ từng mục tiêu (hiệu ứng nảy dùng tỉ lệ đó).
        /// </summary>
        public static float GoalsFit(float available, float preferred) =>
            preferred <= available || preferred <= 0f ? 1f : Mathf.Max(0.4f, available / preferred);

        private float _goalsWidth = -1f;

        private void LateUpdate()
        {
            if (goalsRoot == null || _goals.Count == 0) return;
            if (_goalsWidth < 0f) _goalsWidth = goalsRoot.sizeDelta.x; // bề rộng ô thiết kế (140)
            // Hàng hẹp hơn nội dung thì HorizontalLayoutGroup bóp từng mục tiêu (icon méo, chữ đè) → nới hàng bằng đúng nội dung
            // rồi thu cả hàng về vừa bề rộng ô.
            float pref = LayoutUtility.GetPreferredWidth(goalsRoot);
            float w = Mathf.Max(_goalsWidth, pref);
            if (Mathf.Abs(goalsRoot.sizeDelta.x - w) > 0.5f) goalsRoot.sizeDelta = new Vector2(w, goalsRoot.sizeDelta.y);
            float s = GoalsFit(_goalsWidth, pref);
            if (Mathf.Abs(goalsRoot.localScale.x - s) > 1e-3f) goalsRoot.localScale = new Vector3(s, s, 1f);
        }

        private void Awake()
        {
            foreach (RectTransform rt in new[] { TitlePanel, ObjectivePanel })
                if (rt != null) _homes.Add((rt, rt.anchoredPosition, rt.localScale));
        }

        /// <summary>
        /// Bước V1 — lưới an toàn sau màn vào level: khung MÀN / MỤC TIÊU phải hiện rõ, đúng chỗ, đúng cỡ.
        /// Lệch thì đặt lại và ghi cảnh báo (để biết còn chỗ nào làm khung trôi).
        /// </summary>
        public void EnsurePanelsVisible()
        {
            foreach ((RectTransform rt, Vector2 pos, Vector3 scale) in _homes)
            {
                if (rt == null) continue;
                var group = rt.GetComponent<CanvasGroup>();
                bool hidden = group != null && group.alpha < 0.99f;
                bool moved = (rt.anchoredPosition - pos).sqrMagnitude > 1f || (rt.localScale - scale).sqrMagnitude > 1e-4f;
                if (!hidden && !moved) continue;
                if (group != null) group.alpha = 1f;
                rt.anchoredPosition = pos;
                rt.localScale = scale;
                Debug.LogWarning($"[Suit Merge] HUD level {_levelId}: khung \"{rt.name}\" {(hidden ? "bị mờ" : "lệch chỗ")} sau màn vào level — đã đặt lại.");
            }
            if (goalsRoot != null && _goals.Count > 0 && goalsRoot.childCount == 0)
                Debug.LogWarning($"[Suit Merge] HUD level {_levelId}: hàng mục tiêu rỗng.");
        }

        /// <summary>Animation phần 4: khung "LEVEL N" (bay từ giữa màn lên chỗ cũ trong màn vào level).</summary>
        public RectTransform TitlePanel
        {
            get
            {
                TextMeshProUGUI t = levelNumberText != null ? levelNumberText : levelText;
                return t != null ? t.transform.parent as RectTransform : null;
            }
        }

        /// <summary>Animation phần 4: khung MỤC TIÊU (bay từ giữa màn lên chỗ cũ trong màn vào level).</summary>
        public RectTransform ObjectivePanel => goalsRoot != null ? goalsRoot.parent as RectTransform : null;

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible) gameObject.SetActive(visible);
            if (levelOnly != null)
                foreach (GameObject go in levelOnly)
                    if (go != null && go.activeSelf != visible) go.SetActive(visible);
            if (visible) UpdateDeckWarning(); // ô BỘ BÀI nằm ngoài object này → bật lại nhịp tim khi hiện
            else SetHardness(Hardness.Normal); // Vô tận: không đầu lâu, ô MÀN màu gốc
        }

        /// <summary>Docs 124: 1 đầu lâu + ô đỏ (KHÓ) / 3 đầu lâu + ô tím (RẤT KHÓ) / không gì (thường).</summary>
        public void SetHardness(Hardness hardness)
        {
            _hardness = hardness;
            if (hardSkulls != null)
                for (int i = 0; i < hardSkulls.Length; i++)
                    if (hardSkulls[i] != null)
                        hardSkulls[i].SetActive(hardness == Hardness.VeryHard || (hardness == Hardness.Hard && i == hardSkulls.Length / 2));
            if (levelChip != null)
            {
                _chipColor ??= levelChip.color;
                levelChip.color = hardness == Hardness.VeryHard ? veryHardTint : hardness == Hardness.Hard ? hardTint : _chipColor.Value;
            }
        }

        public Hardness Hardness => _hardness;

        /// <summary>Dựng lại HUD cho level mới (mục tiêu theo thứ tự file level).</summary>
        public void Show(int levelId, IReadOnlyList<GoalProgress> goals, int deck)
        {
            SetVisible(true);
            _levelId = levelId;
            _held.Clear();
            foreach (GoalItemView g in _goals)
                if (g != null) Destroy(g.gameObject);
            _goals.Clear();

            // Velvet: mục tiêu ĐIỂM đi kèm mục tiêu khác → chỉ hiện ở thanh điểm (Figma 46: ô MỤC TIÊU = lá 9, thanh = 1.240 / 2.800)
            int scoreIndex = -1;
            bool hasOther = false;
            for (int i = 0; i < goals.Count; i++)
            {
                if (goals[i].Goal.Type == GoalType.Score) { if (scoreIndex < 0) scoreIndex = i; }
                else hasOther = true;
            }
            _barGoal = scoreBar != null && scoreIndex >= 0 && hasOther ? scoreIndex : -1;
            // Docs 128 (bạn chốt): ô MỤC TIÊU (Chip) có từ 2 mục tiêu hiện → bản gọn xếp ngang; vẫn rộng thì cả hàng thu cho vừa (LateUpdate)
            int shownGoals = 0;
            for (int i = 0; i < goals.Count; i++) if (i != _barGoal) shownGoals++;
            bool compact = goalStyle == GoalItemView.Style.Chip && shownGoals >= 2;
            CenterGoalsPivot();

            for (int i = 0; i < goals.Count; i++)
            {
                GoalItemView item = GoalItemView.Create(goalsRoot, theme, goals[i].Goal, goalStyle, compact);
                item.SetProgress(goals[i].Current, animate: false);
                if (i == _barGoal) item.gameObject.SetActive(false);
                _goals.Add(item);
            }
            if (scoreBar != null) scoreBar.SetTarget(scoreIndex >= 0 ? goals[scoreIndex].Goal.Target : 0, isGoal: true);
            RefreshLanguage();
            SetDeck(deck, animate: false);
        }

        /// <summary>Cập nhật toàn bộ tiến độ từ Core (sau mỗi lượt / Undo) — không animation.</summary>
        public void Sync(IReadOnlyList<GoalProgress> goals, int deck)
        {
            for (int i = 0; i < _goals.Count && i < goals.Count; i++)
                if (!_held.Contains(i)) _goals[i].SetProgress(goals[i].Current, animate: false);
            SetDeck(deck, animate: false);
        }

        public void SetGoalProgress(int index, int value, bool animate)
        {
            _held.Remove(index);
            if (index >= 0 && index < _goals.Count) _goals[index].SetProgress(value, animate);
        }

        /// <summary>Animation phần 3: giữ nguyên số của mục tiêu <paramref name="index"/> tới lần <see cref="SetGoalProgress"/> kế tiếp.</summary>
        public void HoldGoal(int index) => _held.Add(index);

        /// <summary>Thả mọi mục tiêu đang giữ (huỷ animation giữa chừng) — lần Sync sau vẽ đúng số từ Core.</summary>
        public void ReleaseGoals() => _held.Clear();

        /// <summary>Mục tiêu thứ <paramref name="index"/> (null nếu không có).</summary>
        public GoalData GoalAt(int index) => index >= 0 && index < _goals.Count && _goals[index] != null ? _goals[index].Goal : null;

        /// <summary>Tâm icon mục tiêu thứ <paramref name="index"/> — đích bay của bản sao từ bàn (null nếu không có).</summary>
        public Vector3? GoalIconWorld(int index)
        {
            if (index == _barGoal && scoreBar != null) return scoreBar.StarWorld;
            return index >= 0 && index < _goals.Count && _goals[index] != null ? _goals[index].IconWorld : (Vector3?)null;
        }

        /// <summary>Mục tiêu vừa hoàn thành: dấu ✓ đóng dấu (mục tiêu ĐIỂM trên thanh: ngôi sao nảy).</summary>
        public void StampGoal(int index)
        {
            if (index == _barGoal && scoreBar != null) { scoreBar.Stamp(); return; }
            if (index >= 0 && index < _goals.Count && _goals[index] != null) _goals[index].StampCheck();
        }

        public void SetDeck(int deck, bool animate)
        {
            _deck = Mathf.Max(0, deck);
            if (deckText != null) deckText.text = _deck.ToString();
            UpdateDeckWarning();
            if (!animate || deckText == null || !isActiveAndEnabled) return;
            if (_deckBump != null) StopCoroutine(_deckBump);
            _deckBump = StartCoroutine(Bump(deckText.transform));
        }

        /// <summary>Lá UP NEXT mới vừa được rút: BỘ BÀI giảm đúng số lá của Piece đó.</summary>
        public void TakeFromDeck(int cards)
        {
            if (cards > 0) SetDeck(_deck - cards, animate: true);
        }

        /// <summary>Tâm ô mục tiêu điểm (đích bay của chữ điểm ♦); null nếu level không có mục tiêu điểm.</summary>
        public Vector3? ScoreGoalWorld
        {
            get
            {
                if (scoreBar != null && scoreBar.Visible) return scoreBar.StarWorld;
                foreach (GoalItemView g in _goals)
                    if (g != null && g.Goal.Type == GoalType.Score)
                        return g.RectTransform.TransformPoint(g.RectTransform.rect.center);
                return null;
            }
        }

        /// <summary>Viết lại chữ phụ thuộc ngôn ngữ (LEVEL N, số có dấu phân cách).</summary>
        public void RefreshLanguage()
        {
            if (levelText != null) levelText.text = Loc.Format("hud.level", _levelId);
            if (levelNumberText != null) levelNumberText.text = _levelId.ToString("00");
            if (scoreBar != null) scoreBar.RefreshLanguage();
        }

        /// <summary>
        /// BỘ BÀI ≤ <see cref="DeckWarnAt"/>: số đỏ + đập nhịp tim 1 ↔ 1,2 mỗi 0,8s (Cài đặt GIẢM BỚT: chỉ đỏ, đứng yên).
        /// </summary>
        /// <summary>Bước G2: bộ UI theo theme (icon mục tiêu). Gọi trước khi dựng mục tiêu của màn.</summary>
        public void SetTheme(UiTheme ui)
        {
            if (ui != null) theme = ui;
        }

        /// <summary>Bước K3b: màu thường của số BỘ BÀI theo theme (còn ≤ 3 lá vẫn đỏ).</summary>
        public void SetDeckBaseColor(Color color)
        {
            _deckColor = color;
            _deckColorSaved = true;
            UpdateDeckWarning();
        }

        private void UpdateDeckWarning()
        {
            if (deckText == null) return;
            if (!_deckColorSaved)
            {
                _deckColor = deckText.color;
                _deckColorSaved = true;
            }
            bool warn = _deck <= DeckWarnAt;
            deckText.color = warn ? DeckWarnColor : _deckColor;
            bool beat = warn && !FxSettings.Reduced && isActiveAndEnabled;
            if (beat && _heartbeat == null) _heartbeat = StartCoroutine(Heartbeat());
            else if (!beat && _heartbeat != null)
            {
                StopCoroutine(_heartbeat);
                _heartbeat = null;
                if (_deckBump == null) deckText.transform.localScale = Vector3.one;
            }
        }

        private IEnumerator Heartbeat()
        {
            float t = 0f;
            while (true)
            {
                // Nhịp tim: 2 nhịp đập nhanh rồi nghỉ trong mỗi chu kỳ
                float k = (t % HeartbeatPeriod) / HeartbeatPeriod;
                float pulse = k < 0.15f ? Mathf.Sin(k / 0.15f * Mathf.PI)
                            : k < 0.35f ? 0.6f * Mathf.Sin((k - 0.15f) / 0.2f * Mathf.PI)
                            : 0f;
                if (_deckBump == null) deckText.transform.localScale = Vector3.one * Mathf.Lerp(1f, HeartbeatScale, pulse);
                t += Time.deltaTime;
                yield return null;
            }
        }

        private void OnDisable()
        {
            _heartbeat = null; // coroutine tự dừng khi tắt; bật lại thì SetDeck / Sync khởi động lại
            if (deckText != null) deckText.transform.localScale = Vector3.one;
        }

        private void OnEnable() => UpdateDeckWarning();

        private IEnumerator Bump(Transform t)
        {
            yield return Tween.Run(0.3f, k =>
            {
                float s = k < 0.3f ? Mathf.Lerp(1f, 1.35f, Ease.OutCubic(k / 0.3f)) : Mathf.Lerp(1.35f, 1f, Ease.OutCubic((k - 0.3f) / 0.7f));
                t.localScale = Vector3.one * s;
            });
            t.localScale = Vector3.one;
            _deckBump = null;
        }
    }
}
