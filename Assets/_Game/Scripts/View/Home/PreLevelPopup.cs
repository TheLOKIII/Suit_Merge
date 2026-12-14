using System;
using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 04 Trước màn): "MÀN 09" · MỤC TIÊU (tối đa 2 hàng) · BOOSTER (4 ô; ô chưa mở hiện khoá + "L12")
    /// · BẮT ĐẦU · ✕. Bấm ô booster chưa làm gì — tới bước D mới chọn mang vào trận.
    /// </summary>
    public class PreLevelPopup : PopupView
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private TextMeshProUGUI titleText;
        [Tooltip("2 hàng mục tiêu theo thứ tự.")]
        [SerializeField] private PreLevelGoalRow[] goalRows;
        [Tooltip("Vị trí y (trong khung) của hàng 1 khi level chỉ có 1 mục tiêu — đặt giữa vùng MỤC TIÊU.")]
        [SerializeField] private float singleGoalY = 188f;

        [Header("Booster: Undo, Swap, Hammer, Joker")]
        [SerializeField] private Image[] boosterTiles;
        [SerializeField] private Image[] boosterIcons;
        [SerializeField] private GameObject[] boosterLocks;
        [SerializeField] private TextMeshProUGUI[] boosterLevelTexts;
        [SerializeField] private Sprite tileNormal;
        [SerializeField] private Sprite tileDisabled;
        [Tooltip("Bước K2: huy hiệu số lượt đang có (Figma 04 \"3\" ở Undo) — hiện khi ô đã mở và có ≥ 1 lượt.")]
        [SerializeField] private GameObject[] boosterCountBadges;
        [SerializeField] private TextMeshProUGUI[] boosterCountTexts;

        [SerializeField] private Button startButton;
        [SerializeField] private Button closeButton;

        private Func<BoosterType, int, bool> _previousUnlock;
        private static readonly BoosterType[] Boosters = { BoosterType.Undo, BoosterType.Swap, BoosterType.Hammer, BoosterType.Joker };

        /// <summary>Bấm BẮT ĐẦU (id level).</summary>
        public event Action<int> StartClicked;

        private LevelData _level;
        private int[] _counts;
        private readonly List<float> _rowHomeY = new List<float>();

        private bool _ready;

        /// <summary>Popup ẩn sẵn → Awake chỉ chạy khi bật lần đầu, mà Show() cần dữ liệu trước khi bật → khởi tạo tại đây.</summary>
        private void Init()
        {
            if (_ready) return;
            _ready = true;
            startButton.onClick.AddListener(() =>
            {
                if (_level != null) StartClicked?.Invoke(_level.Id);
            });
            closeButton.onClick.AddListener(Hide);
            foreach (PreLevelGoalRow row in goalRows) _rowHomeY.Add(((RectTransform)row.transform).anchoredPosition.y);
            Loc.Changed += Refresh;
        }

        private void Awake() => Init();

        private void OnDestroy()
        {
            if (_ready) Loc.Changed -= Refresh;
        }

        /// <param name="boosterCounts">Bước K2: số lượt đang có theo thứ tự Undo, Swap, Hammer, Joker (null = không hiện số).</param>
        public void Show(LevelData level, int[] boosterCounts = null, Func<BoosterType, int, bool> previousUnlock = null)
        {
            Init();
            _previousUnlock = previousUnlock;
            _level = level;
            _counts = boosterCounts;
            Refresh();
            Open();
        }

        private void Refresh()
        {
            if (_level == null) return;
            titleText.text = Loc.Format("home.level", _level.Id.ToString("00"));

            IReadOnlyList<GoalData> goals = _level.Goals;
            for (int i = 0; i < goalRows.Length; i++)
            {
                var rt = (RectTransform)goalRows[i].transform;
                if (i < goals.Count) goalRows[i].Show(theme, goals[i]);
                else goalRows[i].Hide();
                float y = goals.Count == 1 && i == 0 ? -singleGoalY : _rowHomeY[i];
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
            }

            for (int i = 0; i < Boosters.Length && i < boosterTiles.Length; i++)
            {
                int unlockLevel = ShopCatalog.BoosterUnlockLevel(Boosters[i]);
                bool open = Contains(_level.UnlockedBoosters, Boosters[i]) || _level.Id >= unlockLevel
                    || _previousUnlock?.Invoke(Boosters[i], _level.Id) == true;
                boosterTiles[i].sprite = open ? tileNormal : tileDisabled;
                if (i < boosterIcons.Length) boosterIcons[i].color = new Color(1f, 1f, 1f, open ? 1f : 0.5f);
                if (i < boosterLocks.Length) boosterLocks[i].SetActive(!open);
                if (i < boosterLevelTexts.Length)
                {
                    boosterLevelTexts[i].gameObject.SetActive(!open);
                    boosterLevelTexts[i].text = "L" + unlockLevel;
                }
                int count = _counts != null && i < _counts.Length ? _counts[i] : 0;
                bool badge = open && count > 0;
                if (boosterCountBadges != null && i < boosterCountBadges.Length && boosterCountBadges[i] != null)
                    boosterCountBadges[i].SetActive(badge);
                if (badge && boosterCountTexts != null && i < boosterCountTexts.Length && boosterCountTexts[i] != null)
                    boosterCountTexts[i].text = count > 99 ? "99+" : count.ToString();
            }
        }

        private static bool Contains(IReadOnlyList<BoosterType> list, BoosterType type)
        {
            if (list == null) return false;
            foreach (BoosterType t in list)
                if (t == type) return true;
            return false;
        }
    }
}
