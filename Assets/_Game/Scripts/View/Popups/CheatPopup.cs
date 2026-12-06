using System;
using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước Cheat (02/12, Docs 88): bảng CHEAT mở từ nút ActiveCheat ở Home.
    /// · Level: ô số level + ĐẶT LEVEL / CHƠI NGAY · nút chọn nhanh "màn có cái mới" (sinh lúc chạy từ <see cref="quickTemplate"/>)
    /// · +10.000 vàng · 4 hàng booster (số hiện có, −1 / +1 / +10) · Xem lại hướng dẫn · Khoá cheat máy này · ✕.
    /// Chỉ phát sự kiện; HomeController đổi dữ liệu lưu.
    /// </summary>
    public class CheatPopup : PopupView
    {
        [Header("Level")]
        [SerializeField] private TMP_InputField levelInput;
        [SerializeField] private Button setLevelButton;
        [SerializeField] private Button playLevelButton;
        [SerializeField] private RectTransform quickGrid;
        [Tooltip("Nút mẫu (ẩn) — mỗi mục chọn nhanh nhân bản 1 cái.")]
        [SerializeField] private Button quickTemplate;

        [Header("Tài nguyên")]
        [SerializeField] private Button coinsButton;
        [Tooltip("Số hiện có của 4 booster: Hoàn tác, Đổi lá, Búa, Joker.")]
        [SerializeField] private TextMeshProUGUI[] boosterCounts = new TextMeshProUGUI[4];
        [Tooltip("12 nút theo thứ tự booster × (−1, +1, +10).")]
        [SerializeField] private Button[] boosterButtons = new Button[12];

        [Header("Khác")]
        [SerializeField] private Button adsToggleButton;
        [SerializeField] private TextMeshProUGUI adsToggleLabel;
        [SerializeField] private Button resetFlagsButton;
        [SerializeField] private Button lockButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI statusText;

        private static readonly int[] Deltas = { -1, 1, 10 };

        public event Action<int> SetLevelClicked;
        public event Action<int> PlayLevelClicked;
        public event Action CoinsClicked;
        public event Action<BoosterType, int> BoosterChanged;
        public event Action ToggleAdsClicked;
        public event Action ResetFlagsClicked;
        public event Action LockClicked;

        private readonly List<GameObject> _quick = new List<GameObject>();

        private void Awake()
        {
            setLevelButton.onClick.AddListener(() => { if (TryLevel(out int l)) SetLevelClicked?.Invoke(l); });
            playLevelButton.onClick.AddListener(() => { if (TryLevel(out int l)) PlayLevelClicked?.Invoke(l); });
            coinsButton.onClick.AddListener(() => CoinsClicked?.Invoke());
            for (int i = 0; i < boosterButtons.Length; i++)
            {
                if (boosterButtons[i] == null) continue;
                var type = (BoosterType)(i / Deltas.Length);
                int delta = Deltas[i % Deltas.Length];
                boosterButtons[i].onClick.AddListener(() => BoosterChanged?.Invoke(type, delta));
            }
            if (adsToggleButton != null) adsToggleButton.onClick.AddListener(() => ToggleAdsClicked?.Invoke());
            resetFlagsButton.onClick.AddListener(() => ResetFlagsClicked?.Invoke());
            lockButton.onClick.AddListener(() => LockClicked?.Invoke());
            closeButton.onClick.AddListener(Hide);
            if (quickTemplate != null) quickTemplate.gameObject.SetActive(false);
        }

        /// <summary>Mở bảng; <paramref name="currentLevel"/> điền sẵn vào ô số level.</summary>
        public void Show(int currentLevel, int[] boosters, bool adsEnabled = true)
        {
            if (levelInput != null) levelInput.text = currentLevel.ToString();
            SetBoosters(boosters);
            SetAdsEnabled(adsEnabled);
            SetStatus("");
            Open();
        }

        /// <summary>Q15-A (06/12): cập nhật chữ nút bật/tắt quảng cáo theo trạng thái hiện tại.</summary>
        public void SetAdsEnabled(bool enabled)
        {
            if (adsToggleLabel != null)
                adsToggleLabel.text = Loc.Get(enabled ? "cheat.ads.on" : "cheat.ads.off");
        }

        /// <summary>Dựng nút chọn nhanh: chữ (đã dịch) + level.</summary>
        public void SetQuickLevels(IReadOnlyList<(string label, int level)> items)
        {
            if (quickTemplate == null || quickGrid == null) return;
            foreach (GameObject go in _quick) Destroy(go);
            _quick.Clear();
            foreach ((string label, int level) in items)
            {
                Button b = Instantiate(quickTemplate, quickGrid);
                b.gameObject.SetActive(true);
                b.name = "L" + level;
                var t = b.GetComponentInChildren<TextMeshProUGUI>();
                if (t != null) t.text = label + " · L" + level;
                int chosen = level;
                b.onClick.AddListener(() => PlayLevelClicked?.Invoke(chosen));
                _quick.Add(b.gameObject);
            }
        }

        public void SetBoosters(int[] counts)
        {
            for (int i = 0; i < boosterCounts.Length && counts != null && i < counts.Length; i++)
                if (boosterCounts[i] != null) boosterCounts[i].text = counts[i].ToString();
        }

        public void SetStatus(string text)
        {
            if (statusText != null) statusText.text = text;
        }

        private bool TryLevel(out int level)
        {
            level = 0;
            if (levelInput != null && int.TryParse(levelInput.text.Trim(), out level) && level >= 1) return true;
            SetStatus(Loc.Get("cheat.level.bad"));
            return false;
        }
    }
}
