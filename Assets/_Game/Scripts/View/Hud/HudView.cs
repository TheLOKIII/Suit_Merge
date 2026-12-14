using System.Collections;
using SuitMerge.Core.Model;
using SuitMerge.Core.Progress;
using SuitMerge.View.Animation;
using SuitMerge.View.Cards;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;

namespace SuitMerge.View.Hud
{
    /// <summary>
    /// HUD màn chơi: kỷ lục, điểm (chữ + bóng chữ), coin, lá UP NEXT.
    /// Bước 4.5: chế độ Level ẩn điểm / kỷ lục / coin (HUD Level riêng: LevelHudView); dòng kỷ lục lấy chữ từ bảng chữ.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI scoreShadowText;
        [SerializeField] private TextMeshProUGUI bestText;
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private MiniCardView nextCard;

        [Header("Velvet (bước B1) — để trống / mặc định = giao diện cũ")]
        [Tooltip("Thanh điểm dưới HUD (Endless: điểm / kỷ lục).")]
        [SerializeField] private ScoreBarView scoreBar;
        [Tooltip("Ô ĐIỂM hiện cả ở chế độ Level.")]
        [SerializeField] private bool scoreInLevel;
        [Tooltip("Ô kỷ lục chỉ ghi số (không có chữ \"KỶ LỤC\").")]
        [SerializeField] private bool bestNumberOnly;
        [Tooltip("Số có dấu phân cách nghìn (1.240).")]
        [SerializeField] private bool groupDigits;
        [Tooltip("Chỉ hiện ở Endless (nhãn CHẾ ĐỘ / ∞ / KỶ LỤC).")]
        [SerializeField] private GameObject[] endlessOnly;
        [Tooltip("Khối đôi ở ô KẾ TIẾP: 2 lá thu nhỏ theo tỉ lệ này để vừa khung.")]
        [SerializeField, Range(0.3f, 1f)] private float pairNextScale = 1f;

        private const float PairNextGap = 4f;
        private float _nextScale = 1f; // Figma up-next-pair: 2 lá 50, khe 4
        private MiniCardView _nextSecond;
        private Vector2 _nextHome;

        private Coroutine _countRoutine;
        private int _countTarget;
        private string _bestLabel; // khác null → dòng BEST hiện chữ này (scene Sandbox: "SANDBOX")
        private int _lastBest;
        private bool _endlessVisible = true;

        /// <summary>Lá UP NEXT (để animation biết vị trí / kích thước).</summary>
        public RectTransform NextCardRect => (RectTransform)nextCard.transform;

        /// <summary>Đặt điểm ngay. Nếu đang đếm tăng tới đúng số này thì để nó đếm nốt.</summary>
        public void SetScore(int score)
        {
            if (_countRoutine != null && _countTarget == score) return;
            StopCount();
            WriteScore(score);
        }

        /// <summary>Dòng "BEST …" phía trên điểm. Chưa gán ô chữ thì bỏ qua. Đang đếm điểm thì để đếm cập nhật.</summary>
        public void SetBest(int best)
        {
            if (_countRoutine != null) return;
            WriteBest(best);
        }

        /// <summary>Điểm đếm tăng dần từ <paramref name="from"/> tới <paramref name="to"/>; BEST = max(kỷ lục đã lưu, điểm đang hiện).</summary>
        public void AnimateScore(int from, int to, float duration, int savedBest)
        {
            StopCount();
            if (!isActiveAndEnabled || duration <= 0f)
            {
                WriteScore(to);
                WriteBest(Mathf.Max(savedBest, to));
                return;
            }
            _countTarget = to;
            _countRoutine = StartCoroutine(CountRoutine(from, to, duration, savedBest));
        }

        public void SetCoins(int coins)
        {
            if (coinText != null) coinText.text = coins.ToString();
        }

        /// <summary>Bước 4.5: hiện (Endless) / ẩn (Level) điểm, dòng kỷ lục và coin.</summary>
        public void SetEndlessElementsVisible(bool visible)
        {
            _endlessVisible = visible;
            SetActive(scoreText != null ? scoreText.transform.parent : null, visible || scoreInLevel);
            SetActive(bestText != null ? bestText.transform : null, visible);
            SetActive(coinText != null ? coinText.transform.parent : null, visible);
            if (endlessOnly != null)
                foreach (GameObject go in endlessOnly)
                    if (go != null && go.activeSelf != visible) go.SetActive(visible);
            // Bước V3 (01/12): Vô tận KHÔNG có thanh điểm (không gợi ý "phải đạt mốc"); Level: LevelHudView đặt mức (mục tiêu ĐIỂM)
            if (visible && scoreBar != null) scoreBar.SetTarget(0);
        }

        /// <summary>Ô điểm đang hiện — chữ điểm ♦ chỉ bay vào khi ô điểm hiện.</summary>
        public bool ScoreVisible => (_endlessVisible || scoreInLevel) && scoreText != null && scoreText.gameObject.activeInHierarchy;

        /// <summary>Viết lại các chữ phụ thuộc ngôn ngữ (dòng kỷ lục, số có dấu phân cách).</summary>
        public void RefreshLanguage()
        {
            WriteBest(_lastBest);
            if (groupDigits && scoreText != null && _countRoutine == null) WriteScore(_lastScore);
            if (scoreBar != null) scoreBar.RefreshLanguage();
        }

        private static void SetActive(Transform t, bool on)
        {
            if (t != null && t.gameObject.activeSelf != on) t.gameObject.SetActive(on);
        }

        /// <summary>Thay dòng "BEST n" bằng chữ cố định (null = trở lại hiện BEST).</summary>
        public void SetBestLabel(string label)
        {
            _bestLabel = label;
            if (label != null && bestText != null) bestText.text = label;
        }

        // ---------- Bước 1.4b: chữ điểm ♦ bay vào ô điểm ----------

        private Coroutine _bumpRoutine;

        /// <summary>Tâm ô điểm (toạ độ thế giới) — đích bay của chữ điểm ♦.</summary>
        public Vector3 ScoreWorldCenter
        {
            get
            {
                RectTransform rt = scoreText.rectTransform;
                return rt.TransformPoint(rt.rect.center);
            }
        }

        /// <summary>Ô điểm nảy lên (phóng to rồi về cỡ cũ).</summary>
        public void BumpScore(float scale, float duration)
        {
            if (!isActiveAndEnabled) return;
            if (_bumpRoutine != null) StopCoroutine(_bumpRoutine);
            _bumpRoutine = StartCoroutine(BumpRoutine(scale, duration));
        }

        private IEnumerator BumpRoutine(float scale, float duration)
        {
            Transform a = scoreText.transform;
            Transform b = scoreShadowText != null ? scoreShadowText.transform : null;
            yield return Tween.Run(duration, k =>
            {
                // 0 → đỉnh ở 30% → về 1
                float s = k < 0.3f ? Mathf.Lerp(1f, scale, Ease.OutCubic(k / 0.3f)) : Mathf.Lerp(scale, 1f, Ease.OutCubic((k - 0.3f) / 0.7f));
                a.localScale = Vector3.one * s;
                if (b != null) b.localScale = Vector3.one * s;
            });
            _bumpRoutine = null;
        }

        /// <summary>
        /// Piece UP NEXT; null = hết lá (ẩn). M4.5: khối đôi hiện 2 lá nhỏ đúng hướng (Figma up-next-pair 177:375):
        /// 2 lá cạnh nhau căn giữa chỗ lá đơn, khe 4 (Docs 114: khối dọc cũng vẽ ngang — trước xếp lá ② dưới lá ① nên tràn khung).
        /// </summary>
        public void SetNext(Piece piece)
        {
            EnsureSecondNext();
            var first = (RectTransform)nextCard.transform;
            var second = (RectTransform)_nextSecond.transform;
            nextCard.SetCard(piece?.First);
            _nextSecond.SetCard(piece != null && piece.IsPair ? piece.Second : null);
            _nextScale = piece != null && piece.IsPair ? pairNextScale : 1f;
            first.localScale = second.localScale = Vector3.one * _nextScale;
            first.anchoredPosition = _nextHome;
            if (piece == null || !piece.IsPair) return;

            // Docs 114: khung KẾ TIẾP chỉ đủ 1 hàng → khối đôi luôn vẽ NẰM NGANG (khối dọc cũng vậy), lá ① trái lá ② phải
            Vector2 size = first.rect.size * _nextScale;
            float half = size.x / 2f + PairNextGap / 2f;
            first.anchoredPosition = _nextHome + new Vector2(-half, 0f);
            second.anchoredPosition = _nextHome + new Vector2(half, 0f);
        }

        /// <summary>Lối tắt: lá UP NEXT (thành Piece lá đơn); null = hết lá (ẩn).</summary>
        public void SetNext(Card card) => SetNext(card != null ? Piece.Single(card) : null);

        /// <summary>Tâm lá UP NEXT thứ <paramref name="slot"/> (0 = lá ①, 1 = lá ② của khối đôi) — gốc lá bay xuống tay.</summary>
        public Vector3 NextCardCenterWorld(int slot)
        {
            EnsureSecondNext();
            var rt = (RectTransform)(slot == 1 ? _nextSecond.transform : nextCard.transform);
            return rt.TransformPoint(rt.rect.center);
        }

        /// <summary>Piece UP NEXT mới bật ra (0 → 1, có nảy).</summary>
        public IEnumerator PopNext(Piece piece, float duration)
        {
            SetNext(piece);
            if (piece == null) yield break;
            Vector3 full = Vector3.one * _nextScale;
            if (piece.IsPair) StartCoroutine(Tween.Scale(_nextSecond.transform, Vector3.zero, full, duration, Ease.OutBack));
            yield return Tween.Scale(nextCard.transform, Vector3.zero, full, duration, Ease.OutBack);
        }

        /// <summary>Animation phần 4 (màn vào level): lá UP NEXT hiện dần — 0 = ẩn, 1 = đúng cỡ (vượt 1 = nảy).</summary>
        public void SetNextAppear(float k)
        {
            EnsureSecondNext();
            Vector3 s = Vector3.one * (Mathf.Max(0f, k) * _nextScale);
            nextCard.transform.localScale = s;
            _nextSecond.transform.localScale = s;
        }

        /// <summary>Lá nhỏ thứ 2 cho khối đôi: nhân bản lá UP NEXT có sẵn (scene cũ không cần dựng lại).</summary>
        private void EnsureSecondNext()
        {
            if (_nextSecond != null) return;
            _nextHome = ((RectTransform)nextCard.transform).anchoredPosition;
            _nextSecond = Instantiate(nextCard, nextCard.transform.parent);
            _nextSecond.name = "NextCard2";
            _nextSecond.SetCard(null);
        }

        /// <summary>Lối tắt: lá UP NEXT mới bật ra.</summary>
        public IEnumerator PopNext(Card card, float duration) => PopNext(card != null ? Piece.Single(card) : null, duration);

        private IEnumerator CountRoutine(int from, int to, float duration, int savedBest)
        {
            yield return Tween.Run(duration, k =>
            {
                int value = Mathf.RoundToInt(Mathf.Lerp(from, to, k));
                WriteScore(value);
                WriteBest(Mathf.Max(savedBest, value));
            }, Ease.OutCubic);
            _countRoutine = null;
        }

        private void StopCount()
        {
            if (_countRoutine != null) StopCoroutine(_countRoutine);
            _countRoutine = null;
        }

        private int _lastScore;

        private void WriteScore(int score)
        {
            _lastScore = score;
            string s = groupDigits ? Loc.Number(score) : score.ToString();
            scoreText.text = s;
            if (scoreShadowText != null) scoreShadowText.text = s;
            if (scoreBar != null) scoreBar.SetScore(score);
            if (_endlessVisible && _runBest > 0 && !_recordShown && score > _runBest && isActiveAndEnabled)
            {
                _recordShown = true;
                StartCoroutine(RecordFlash());
            }
            else if (_endlessVisible && !_nearShown && !_recordShown && isActiveAndEnabled && NearRecord.InRunGap(score, _runBest) > 0)
            {
                _nearShown = true; // 14/12 ý 5: sắp phá kỷ lục — nhắc 1 lần / ván
                StartCoroutine(NearFlash(NearRecord.InRunGap(score, _runBest)));
            }
        }

        // ------------------------------------------------------------------ Bước V3: phá kỷ lục trong ván Vô tận

        private int _runBest = -1;
        private bool _recordShown;
        private bool _nearShown;
        private TextMeshProUGUI _nearPop;
        private static readonly Color RecordGold = new Color32(0xFF, 0xD4, 0x4D, 0xFF);

        /// <summary>Ván Vô tận mới: nhớ kỷ lục lúc bắt đầu — vượt qua lần đầu trong ván thì ô KỶ LỤC nháy + chữ "KỶ LỤC MỚI!".</summary>
        public void BeginEndlessRun(int savedBest)
        {
            _runBest = savedBest;
            _recordShown = false;
            _nearShown = false;
        }

        private IEnumerator RecordFlash()
        {
            if (bestText == null) yield break;
            AudioService.Play(SfxId.GoalDone, vary: false);
            Transform best = bestText.transform;
            Color baseColor = bestText.color;

            // Chữ "KỶ LỤC MỚI!" nổi lên phía dưới ô kỷ lục rồi mờ dần
            if (_nearPop != null) Destroy(_nearPop.gameObject); // đang nhắc "còn X" thì nhường chỗ
            TextMeshProUGUI pop = MakePop("Kỷ lục mới", Loc.Get("newbest.title"), 0.8f);
            var popRt = (RectTransform)pop.transform;
            Vector2 popHome = ((RectTransform)best).anchoredPosition + new Vector2(0f, -46f);

            yield return Tween.Run(1.4f, k =>
            {
                // ô kỷ lục: 2 nhịp nảy + ánh vàng
                float beat = k < 0.5f ? Mathf.Sin(k / 0.5f * Mathf.PI * 2f) : 0f;
                best.localScale = Vector3.one * (1f + 0.22f * Mathf.Abs(beat));
                bestText.color = Color.Lerp(baseColor, RecordGold, k < 0.7f ? 1f : 1f - (k - 0.7f) / 0.3f);
                if (pop != null)
                {
                    float rise = Ease.OutCubic(Mathf.Clamp01(k / 0.35f));
                    popRt.anchoredPosition = popHome + new Vector2(0f, -18f * rise);
                    popRt.localScale = Vector3.one * (k < 0.2f ? Mathf.Lerp(0.4f, 1.1f, k / 0.2f) : Mathf.Lerp(1.1f, 1f, Mathf.Clamp01((k - 0.2f) / 0.15f)));
                    pop.alpha = k < 0.75f ? 1f : 1f - (k - 0.75f) / 0.25f;
                }
            }, unscaled: true);
            best.localScale = Vector3.one;
            bestText.color = baseColor;
            if (pop != null) Destroy(pop.gameObject);
        }

        /// <summary>Chữ nổi dưới ô kỷ lục (bản sao ô kỷ lục, màu vàng).</summary>
        private TextMeshProUGUI MakePop(string name, string text, float sizeScale)
        {
            TextMeshProUGUI pop = Instantiate(bestText, bestText.transform.parent);
            pop.name = name;
            pop.text = text;
            pop.color = RecordGold;
            pop.raycastTarget = false;
            pop.enableAutoSizing = false;
            pop.fontSize = bestText.fontSize * sizeScale;
            pop.enableWordWrapping = false;
            pop.overflowMode = TextOverflowModes.Overflow;
            pop.transform.localScale = Vector3.one;
            return pop;
        }

        /// <summary>14/12 ý 5: "Còn X nữa là kỷ lục!" — nhẹ hơn chữ KỶ LỤC MỚI (không tiếng, không nảy ô kỷ lục), hiện ~2,2 s rồi mờ.</summary>
        private IEnumerator NearFlash(int gap)
        {
            if (bestText == null) yield break;
            TextMeshProUGUI pop = _nearPop = MakePop("Sắp kỷ lục", Loc.Format("hud.near_best", Loc.Number(gap)), 0.6f);
            var popRt = (RectTransform)pop.transform;
            Vector2 popHome = ((RectTransform)bestText.transform).anchoredPosition + new Vector2(0f, -40f);
            yield return Tween.Run(2.2f, k =>
            {
                if (pop == null) return;
                float rise = Ease.OutCubic(Mathf.Clamp01(k / 0.25f));
                popRt.anchoredPosition = popHome + new Vector2(0f, -12f * rise);
                pop.alpha = k < 0.15f ? k / 0.15f : k < 0.8f ? 1f : 1f - (k - 0.8f) / 0.2f;
            }, unscaled: true);
            if (pop != null) Destroy(pop.gameObject);
        }

        private void WriteBest(int best)
        {
            _lastBest = best;
            if (bestText != null)
                bestText.text = _bestLabel ?? (bestNumberOnly ? (groupDigits ? Loc.Number(best) : best.ToString()) : Loc.Format("hud.best", best));
            if (_endlessVisible && scoreBar != null) scoreBar.SetTarget(0); // bước V3: Vô tận không có thanh điểm
        }
    }
}
