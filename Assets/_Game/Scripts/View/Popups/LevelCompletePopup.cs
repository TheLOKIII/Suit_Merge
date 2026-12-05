using System;
using System.Collections;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Thắng level (Figma popup-level-complete 178:444): LEVEL N · HOÀN THÀNH! · ĐIỂM · coin thưởng · TIẾP TỤC.
    /// Nút "NHẬN ×2" (quảng cáo) chưa có tới M7. Coin chỉ HIỂN THỊ, chưa cộng ví (M7).
    /// Animation phần 4: hiện xong → ĐIỂM đếm từ 0 lên (0,6s) → coin đếm +0 → +N rồi nảy → nút TIẾP TỤC nhún nhẹ mời bấm
    /// (dừng khi người chơi nhấn). Chạy theo giờ thực.
    /// Bước B3 (Velvet, Figma 30): tiêu đề cố định HOÀN THÀNH! · phụ đề "Màn 09" · 3 sao (luôn 3, bật lần lượt trước khi đếm điểm) ·
    /// Điểm / Thưởng · MÀN TIẾP THEO / VỀ HOME. Các ô Velvet để trống = kiểu cũ.
    /// </summary>
    public class LevelCompletePopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private Button continueButton;

        [Header("Velvet (bước B3, Figma 30) — để trống = kiểu cũ")]
        [Tooltip("Phụ đề \"Màn 09\". Có ô này thì tiêu đề (titleText) không đổi theo level.")]
        [SerializeField] private TextMeshProUGUI levelText;
        [Tooltip("Các ngôi sao (tâm xoay ở giữa) bật lần lượt khi popup hiện xong.")]
        [SerializeField] private RectTransform[] stars;
        [SerializeField] private Button homeButton;
        [Tooltip("Bản sửa B3: tắt = nút TIẾP TỤC không phập phồng (Velvet: cúp phập phồng — PopupFx).")]
        [SerializeField] private bool inviteOnButton = true;

        public event Action ContinueClicked;
        /// <summary>Bước B3: nút VỀ HOME.</summary>
        public event Action HomeClicked;

        private const float ScoreCountDuration = 0.6f;
        private const float CoinCountDuration = 0.4f;
        private const float InvitePeriod = 1.2f;
        private const float InviteScale = 1.06f;
        private const float StarStagger = 0.14f;
        private const float StarPop = 0.32f;

        private int _score, _coins;
        private Coroutine _count, _invite;
        private ButtonPress _press;

        private void Awake()
        {
            continueButton.onClick.AddListener(() => ContinueClicked?.Invoke());
            if (homeButton != null) homeButton.onClick.AddListener(() => HomeClicked?.Invoke());
            _press = continueButton.GetComponent<ButtonPress>();
            if (_press != null) _press.Pressed += StopInvite;
        }

        private void OnDestroy()
        {
            if (_press != null) _press.Pressed -= StopInvite;
        }

        private Vector2? _continueHome;

        public void Show(int levelId, int score, int coins) => Show(levelId, score, coins, true);

        /// <summary>Docs 116: <paramref name="homeAllowed"/> = false (người chơi mới chưa qua L10) → ẩn VỀ HOME, chỉ MÀN TIẾP THEO.</summary>
        public void Show(int levelId, int score, int coins, bool homeAllowed)
        {
            PopupButtonLayout.SetSecondary(continueButton, homeButton, homeAllowed, ref _continueHome);
            _score = score;
            _coins = coins;
            if (levelText != null) levelText.text = Loc.Format("complete.level", levelId.ToString("00"));
            else if (titleText != null) titleText.text = Loc.Format("complete.title", levelId);
            SetStars(0f);
            scoreText.text = Loc.Number(0);
            rewardText.text = Loc.Format("complete.reward", 0);
            StopInvite();
            if (_count != null) StopCoroutine(_count);
            _count = null;
            Open();
        }

        protected override void OnShown() => _count = StartCoroutine(CountUp());

        private IEnumerator CountUp()
        {
            if (stars != null && stars.Length > 0)
            {
                // Sao bật lần lượt 0 → 1,25 → 1 (mỗi sao trễ StarStagger)
                float total = StarPop + StarStagger * (stars.Length - 1);
                yield return Tween.Run(total, k =>
                {
                    float t = k * total;
                    for (int i = 0; i < stars.Length; i++)
                    {
                        if (stars[i] == null) continue;
                        float p = Mathf.Clamp01((t - i * StarStagger) / StarPop);
                        float sc = p < 0.6f ? Mathf.Lerp(0f, 1.25f, Ease.OutCubic(p / 0.6f)) : Mathf.Lerp(1.25f, 1f, Ease.OutCubic((p - 0.6f) / 0.4f));
                        stars[i].localScale = Vector3.one * sc;
                    }
                }, null, unscaled: true);
                SetStars(1f);
            }
            yield return Tween.Run(ScoreCountDuration, k => scoreText.text = Loc.Number(Mathf.RoundToInt(_score * k)), Ease.OutCubic, unscaled: true);
            scoreText.text = Loc.Number(_score);
            yield return Tween.Run(CoinCountDuration, k => rewardText.text = Loc.Format("complete.reward", Mathf.RoundToInt(_coins * k)), Ease.OutQuad, unscaled: true);
            rewardText.text = Loc.Format("complete.reward", _coins);
            Transform coinRow = rewardText.transform.parent != null ? rewardText.transform.parent : rewardText.transform;
            yield return Tween.Punch(coinRow, Vector3.one, 0.25f, 0.3f, unscaled: true);
            coinRow.localScale = Vector3.one;
            _count = null;
            if (inviteOnButton) _invite = StartCoroutine(Invite());
        }

        /// <summary>Nút TIẾP TỤC phập phồng nhẹ mời bấm.</summary>
        private IEnumerator Invite()
        {
            Transform t = continueButton.transform;
            float time = 0f;
            while (true)
            {
                float p = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * time / InvitePeriod);
                t.localScale = Vector3.one * Mathf.Lerp(1f, InviteScale, p);
                time += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private void SetStars(float scale)
        {
            if (stars == null) return;
            foreach (RectTransform s in stars)
                if (s != null) s.localScale = Vector3.one * scale;
        }

        private void StopInvite()
        {
            if (_invite != null) StopCoroutine(_invite);
            _invite = null;
            if (continueButton != null) continueButton.transform.localScale = Vector3.one;
        }

        private void OnDisable()
        {
            _count = null;
            _invite = null;
            if (continueButton != null) continueButton.transform.localScale = Vector3.one;
            SetStars(1f);
            // Đóng giữa lúc đang đếm → lần sau mở vẫn đúng số
            if (scoreText != null) scoreText.text = Loc.Number(_score);
            if (rewardText != null) rewardText.text = Loc.Format("complete.reward", _coins);
        }
    }
}
