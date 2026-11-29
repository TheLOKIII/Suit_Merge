using System;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Popup tạm dừng (nút MENU): PAUSED · SCORE · BEST · RESUME / RESTART.
    /// Endless không có đồng hồ → tạm dừng = popup chặn chạm xuống màn chơi.
    /// Bước 4.5 (Figma popup-pause 178:517): TẠM DỪNG · TIẾP TỤC · CHƠI LẠI · CÀI ĐẶT · VỀ MÀN CHÍNH · nút X.
    /// Ô điểm / kỷ lục và các nút mới đều không bắt buộc (bỏ trống = không có).
    /// Animation phần 1: dùng chung <see cref="PopupView"/> (hiện / đóng có animation) thay cho code hiện riêng trước đây.
    /// Bước B2 (Velvet, Figma 19 / 48): 1 popup cho cả Level ("Bàn chơi được giữ nguyên.") và Endless ("Vô tận" + điểm / kỷ lục):
    /// khung cao 503 / 575, khối nút dời xuống 72 ở Endless; tâm khung giữ nguyên.
    /// </summary>
    public class PausePopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI scoreShadowText;
        [SerializeField] private TextMeshProUGUI bestText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [Header("Bước 4.5")]
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button closeButton;

        [Header("Velvet (bước B2) — để trống = 1 kiểu cho mọi chế độ")]
        [SerializeField] private GameObject[] levelOnly;
        [SerializeField] private GameObject[] endlessOnly;
        [Tooltip("Khối dưới (dải ngăn + nút) — Endless dời xuống endlessShift.")]
        [SerializeField] private RectTransform lowerBlock;
        [SerializeField] private float levelHeight = 503f;
        [SerializeField] private float endlessHeight = 575f;
        [SerializeField] private float endlessShift = 72f;

        public event Action ResumeClicked;
        public event Action RestartClicked;
        public event Action SettingsClicked;
        public event Action HomeClicked;

        private Vector2 _lowerHome;
        private bool _lowerSaved;

        private void Awake()
        {
            resumeButton.onClick.AddListener(() => ResumeClicked?.Invoke());
            restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
            if (settingsButton != null) settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            if (homeButton != null) homeButton.onClick.AddListener(() => HomeClicked?.Invoke());
            if (closeButton != null) closeButton.onClick.AddListener(() => ResumeClicked?.Invoke());
        }

        public void Show(int score, int best) => Show(score, best, endless: true);

        /// <summary>Bước B2: <paramref name="endless"/> = kiểu Endless (điểm / kỷ lục), ngược lại kiểu Level.</summary>
        public void Show(int score, int best, bool endless)
        {
            string s = Loc.Number(score);
            if (scoreText != null) scoreText.text = s;
            if (scoreShadowText != null) scoreShadowText.text = s;
            if (bestText != null) bestText.text = Loc.Number(best);
            ApplyMode(endless);
            Open();
        }

        private void ApplyMode(bool endless)
        {
            SetAll(levelOnly, !endless);
            SetAll(endlessOnly, endless);
            if (lowerBlock != null)
            {
                if (!_lowerSaved)
                {
                    _lowerHome = lowerBlock.anchoredPosition;
                    _lowerSaved = true;
                }
                lowerBlock.anchoredPosition = _lowerHome + new Vector2(0f, endless ? -endlessShift : 0f);
                // Khung (= Panel) đổi chiều cao quanh tâm → đỉnh khung, ruy băng và hình minh hoạ đi theo
                if (transform.Find("Panel") is RectTransform panel)
                    panel.sizeDelta = new Vector2(panel.sizeDelta.x, endless ? endlessHeight : levelHeight);
            }
        }

        private static void SetAll(GameObject[] items, bool on)
        {
            if (items == null) return;
            foreach (GameObject go in items)
                if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
