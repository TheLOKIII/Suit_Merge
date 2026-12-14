using System;
using SuitMerge.Core.Progress;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Popup thua (bàn đầy): NO MORE SPACE! · SCORE · BEST · New best! · nút PLAY AGAIN.
    /// Nền tối mờ phủ toàn màn hình và chặn chạm xuống màn chơi.
    /// Khi hiện: nền mờ dần lên, khung bật nhẹ (0.85 → 1).
    /// Bước 4.5: khung Figma "HẾT CHỖ!" · ĐIỂM · KỶ LỤC · Kỷ lục mới! · CHƠI LẠI · VỀ MÀN CHÍNH (nút này không bắt buộc).
    /// Animation phần 1: dùng chung <see cref="PopupView"/> (hiện / đóng có animation) thay cho code hiện riêng trước đây.
    /// Bước B3 (Velvet): 1 code cho 2 popup — Figma 22 KẾT THÚC (Điểm / Kỷ lục) và 23 KỶ LỤC MỚI! (Điểm / Kỷ lục cũ,
    /// bật <c>showPreviousBest</c>). Nhãn "Kỷ lục mới!" không bắt buộc.
    /// </summary>
    public class GameOverPopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI scoreShadowText;
        [SerializeField] private TextMeshProUGUI bestText;
        [SerializeField] private GameObject newBestLabel;
        [SerializeField] private Button playAgainButton;
        [Header("Bước 4.5")]
        [SerializeField] private Button homeButton;
        [Header("Velvet (bước B3)")]
        [Tooltip("Bật = ô kỷ lục hiện KỶ LỤC CŨ (popup 23 KỶ LỤC MỚI!). Tắt = kỷ lục hiện tại.")]
        [SerializeField] private bool showPreviousBest;
        [Tooltip("Popup 23 bật tại chỗ như popup thắng thay vì trượt lên như popup thua.")]
        [SerializeField] private bool celebrate;

        /// <summary>Người chơi bấm PLAY AGAIN.</summary>
        public event Action PlayAgainClicked;
        /// <summary>Người chơi bấm VỀ MÀN CHÍNH.</summary>
        public event Action HomeClicked;

        /// <summary>Animation phần 4: popup thua trượt từ dưới lên.</summary>
        protected override bool SlideIn => !celebrate;

        private void Awake()
        {
            playAgainButton.onClick.AddListener(() => PlayAgainClicked?.Invoke());
            if (homeButton != null) homeButton.onClick.AddListener(() => HomeClicked?.Invoke());
        }

        public void Show(int score, int best, bool isNewBest) => Show(score, best, isNewBest, best);

        /// <summary>Bước B3: <paramref name="previousBest"/> = kỷ lục trước ván này (popup 23 hiện "Kỷ lục cũ").</summary>
        public void Show(int score, int best, bool isNewBest, int previousBest)
        {
            string s = Loc.Number(score);
            scoreText.text = s;
            if (scoreShadowText != null) scoreShadowText.text = s;
            bestText.text = Loc.Number(showPreviousBest ? previousBest : best);
            if (newBestLabel != null) newBestLabel.SetActive(isNewBest);
            ShowNearMiss(isNewBest ? 0 : NearRecord.LoseGap(score, previousBest));
            Open();
        }

        private LocalizedLabel _subLabel;
        private bool _subSearched;

        /// <summary>
        /// 14/12 ý 5: thua sát kỷ lục → dòng phụ "Chỉ thiếu X điểm nữa là kỷ lục!" (thay "Không còn ô để đặt bài").
        /// Dòng phụ là chữ có <see cref="LocalizedLabel"/> key <c>gameover.sub</c> (ResultScreenBuilder) — không cần dựng lại scene.
        /// </summary>
        private void ShowNearMiss(int gap)
        {
            if (!_subSearched)
            {
                _subSearched = true;
                foreach (LocalizedLabel l in GetComponentsInChildren<LocalizedLabel>(true))
                    if (l.Key == "gameover.sub") { _subLabel = l; break; }
            }
            if (_subLabel == null) return;
            if (gap <= 0)
            {
                _subLabel.enabled = true;
                _subLabel.Apply();
                return;
            }
            _subLabel.enabled = false; // không để nhãn tự viết đè lúc popup bật
            _subLabel.GetComponent<TMP_Text>().text = Loc.Format("gameover.near_best", Loc.Number(gap));
        }
    }
}
