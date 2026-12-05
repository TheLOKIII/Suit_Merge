using System;
using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Goals;
using SuitMerge.Core.Model;
using SuitMerge.View.Animation;
using SuitMerge.View.Hud;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Thua level (Figma popup-game-over 178:468): HẾT LÁ! / BÀN ĐẦY! · "Còn thiếu một chút!" · tiến độ mục tiêu ·
    /// CHƠI LẠI (tạm thay chỗ "+5 LÁ" cho tới M7) · BỎ CUỘC.
    /// Bước B3 (Velvet): 1 code cho 2 popup — Figma 21 HẾT BÀI (hàng mục tiêu ✗ / ✓ trong ô lõm, khung co theo số mục tiêu)
    /// và 25 HẾT CHỖ (chỉ chữ, không có hàng mục tiêu). Tiêu đề cố định theo popup; phụ đề "Màn 09 · Chưa hoàn thành".
    /// Các ô Velvet để trống = kiểu cũ.
    /// </summary>
    public class LevelFailPopup : PopupView
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private TextMeshProUGUI titleText;
        [Tooltip("Hàng chứa các mục tiêu chưa xong.")]
        [SerializeField] private RectTransform goalsRoot;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button giveUpButton;

        [Header("Velvet (bước B3, Figma 21 / 25) — để trống = kiểu cũ")]
        [SerializeField] private GoalItemView.Style goalStyle = GoalItemView.Style.Popup;
        [Tooltip("Phụ đề \"Màn 09 · Chưa hoàn thành\".")]
        [SerializeField] private TextMeshProUGUI subtitleText;
        [Tooltip("Ô lõm chứa hàng mục tiêu — cao thêm 1 hàng cho mỗi mục tiêu sau mục tiêu đầu.")]
        [SerializeField] private RectTransform goalsInset;
        [Tooltip("Khối dưới (dải ngăn + nút) — dời xuống theo số hàng mục tiêu.")]
        [SerializeField] private RectTransform lowerBlock;
        [Tooltip("Chiều cao khung khi có 1 mục tiêu.")]
        [SerializeField] private float baseHeight = 473f;

        public event Action RetryClicked;
        public event Action GiveUpClicked;

        private readonly List<GoalItemView> _items = new List<GoalItemView>();
        private Vector2 _lowerHome, _insetSize;
        private bool _homeSaved;

        /// <summary>Animation phần 4: popup thua trượt từ dưới lên.</summary>
        protected override bool SlideIn => true;

        /// <summary>Animation phần 4: hiện xong → các mục tiêu CHƯA đạt lắc nhẹ ("còn thiếu").</summary>
        protected override void OnShown()
        {
            foreach (GoalItemView item in _items)
                if (item != null && !item.IsDone) StartCoroutine(Shake((RectTransform)item.transform));
        }

        private static IEnumerator Shake(RectTransform rt)
        {
            Vector3 home = rt.localPosition;
            yield return Tween.Run(0.35f, k =>
            {
                if (rt != null) rt.localPosition = home + new Vector3(Mathf.Sin(k * Mathf.PI * 6f) * 6f * (1f - k), 0f, 0f);
            }, null, unscaled: true);
            if (rt != null) rt.localPosition = home;
        }

        private void Awake()
        {
            retryButton.onClick.AddListener(() => RetryClicked?.Invoke());
            giveUpButton.onClick.AddListener(() => GiveUpClicked?.Invoke());
        }

        public void Show(LoseReason reason, IReadOnlyList<GoalProgress> goals) => Show(reason, goals, 0);

        /// <summary>Bước B3: <paramref name="levelId"/> = số màn cho phụ đề "Màn 09 · Chưa hoàn thành".</summary>
        public void Show(LoseReason reason, IReadOnlyList<GoalProgress> goals, int levelId) => Show(reason, goals, levelId, true);

        private Vector2? _retryHome;

        /// <summary>Docs 116: <paramref name="homeAllowed"/> = false (người chơi mới chưa qua L10) → chỉ CHƠI LẠI.</summary>
        public void Show(LoseReason reason, IReadOnlyList<GoalProgress> goals, int levelId, bool homeAllowed)
        {
            PopupButtonLayout.SetSecondary(retryButton, giveUpButton, homeAllowed, ref _retryHome);
            if (titleText != null)
                titleText.text = Loc.Get(reason == LoseReason.BoardFull ? "fail.board_full"
                    : reason == LoseReason.NoSpaceForPair ? "fail.no_space_pair" : "fail.out_of_cards");
            if (subtitleText != null) subtitleText.text = Loc.Format("fail.sub", levelId.ToString("00"));
            foreach (GoalItemView item in _items)
                if (item != null) Destroy(item.gameObject);
            _items.Clear();
            if (goalsRoot != null)
            {
                bool rows = goalStyle == GoalItemView.Style.Row;
                foreach (GoalProgress g in goals)
                {
                    GoalItemView item = GoalItemView.Create(goalsRoot, theme, g.Goal, goalStyle);
                    if (rows)
                    {
                        // Hàng xếp dọc từ đỉnh ô chứa, mỗi hàng 56
                        RectTransform rt = item.RectTransform;
                        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
                        rt.anchoredPosition = new Vector2(0f, -GoalItemView.RowHeight * _items.Count);
                    }
                    item.SetProgress(g.Current, animate: false);
                    _items.Add(item);
                }
                if (rows) Resize(Mathf.Max(1, goals.Count));
            }
            Open();
        }

        /// <summary>Khung, ô lõm cao thêm và khối nút dời xuống 1 hàng cho mỗi mục tiêu sau mục tiêu đầu (khung đổi quanh tâm).</summary>
        private void Resize(int rows)
        {
            if (goalsInset == null || lowerBlock == null) return;
            if (!_homeSaved)
            {
                _lowerHome = lowerBlock.anchoredPosition;
                _insetSize = goalsInset.sizeDelta;
                _homeSaved = true;
            }
            float extra = GoalItemView.RowHeight * (rows - 1);
            goalsInset.sizeDelta = _insetSize + new Vector2(0f, extra);
            lowerBlock.anchoredPosition = _lowerHome + new Vector2(0f, -extra);
            if (transform.Find("Panel") is RectTransform panel)
                panel.sizeDelta = new Vector2(panel.sizeDelta.x, baseHeight + extra);
        }
    }
}
