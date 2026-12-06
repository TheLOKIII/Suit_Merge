using System.Collections.Generic;
using SuitMerge.View.Animation;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Hud
{
    /// <summary>
    /// Docs 132 (bạn chốt 06/12): báo bom sắp nổ.
    ///   · Bàn có bom còn ≤ 2: tiếng tích tắc nhỏ chạy liên tục khớp nhịp đập huy hiệu bom (<see cref="BombPulse"/>: 1,6 nhịp / giây,
    ///     còn 1: 2,6), nhạc nền nhỏ đi một chút; tiếng tích tắc mỗi lượt đếm (EventPlayer) vẫn giữ.
    ///   · Bom còn 1: viền màn hình ánh đỏ nhấp nháy theo nhịp + lá bom rung lắc nhẹ.
    /// Dừng khi bom được gỡ / nổ, khi có popup (tạm dừng, thắng, thua…) hoặc rời màn chơi. Đọc lá đang hiện trên bàn (không cần Core).
    /// </summary>
    public class BombAlarm : MonoBehaviour
    {
        [SerializeField] private BoardView boardView;
        [SerializeField] private EventPlayer eventPlayer;
        [Tooltip("Viền màn hình (ảnh trắng, tô đỏ lúc chạy).")]
        [SerializeField] private Image vignette;
        [SerializeField] private Color glow = new Color(1f, 0.13f, 0.12f, 1f);

        /// <summary>Bom còn ≤ mức này → tích tắc liên tục.</summary>
        public const int TickAt = 2;
        /// <summary>Nhịp / giây — khớp BombPulse (CD ≤ 3: 1,6; CD 1: 2,6).</summary>
        public const float RateWarn = 1.6f, RateCritical = 2.6f;
        private const float TickVolume = 0.45f, TickVolumeCritical = 0.6f, DuckDb = -4f, VignetteMax = 0.55f, WobbleDeg = 5f;

        private int _lastBeat = -1;
        private float _vignetteA;
        private readonly List<Transform> _wobbling = new List<Transform>();
        private readonly List<Transform> _wobbleNow = new List<Transform>();

        /// <summary>Nhịp theo bom thấp nhất (0 = không báo).</summary>
        public static float RateFor(int lowestCountdown) =>
            lowestCountdown <= 0 ? 0f : lowestCountdown <= 1 ? RateCritical : lowestCountdown <= TickAt ? RateWarn : 0f;

        private void Update()
        {
            bool live = AudioService.GameplayMusic && AudioService.OpenPopupCount == 0 && Time.timeScale > 0f && boardView != null;
            int lowest = int.MaxValue;
            _wobbleNow.Clear();
            if (live)
                foreach (CellView c in boardView.Cells)
                {
                    CardView v = c != null ? c.CardView : null;
                    int? cd = v != null && v.gameObject.activeInHierarchy ? v.ShownBombCountdown : null;
                    if (cd == null || cd.Value <= 0) continue;
                    if (cd.Value < lowest) lowest = cd.Value;
                    if (cd.Value <= 1) _wobbleNow.Add(v.transform);
                }
            float rate = lowest == int.MaxValue ? 0f : RateFor(lowest);
            float t = Time.unscaledTime;

            // tích tắc liên tục: 1 tiếng mỗi nhịp (đầu nhịp, ngay trước lúc huy hiệu phồng lên)
            if (rate > 0f)
            {
                int beat = Mathf.FloorToInt(t * rate);
                if (beat != _lastBeat)
                {
                    bool critical = rate >= RateCritical;
                    if (_lastBeat >= 0)
                    {
                        AudioService.PlayOr(SfxId.BombTick, critical ? 1.15f : 1f, critical ? TickVolumeCritical : TickVolume, false,
                            SfxId.Button, critical ? 1.4f : 1.15f, critical ? 0.7f : 0.5f);
                        AudioService.DuckMusic(1.2f / rate, DuckDb);
                    }
                    _lastBeat = beat;
                }
            }
            else _lastBeat = -1;

            // viền màn hình đỏ + lá rung khi bom còn 1
            float k = (t * RateCritical) % 1f;
            float beatShape = k < 0.18f ? k / 0.18f : Mathf.Max(0f, 1f - (k - 0.18f) / 0.35f);
            bool critical1 = rate >= RateCritical;
            float target = critical1 ? VignetteMax * (0.45f + 0.55f * beatShape) : 0f;
            _vignetteA = Mathf.MoveTowards(_vignetteA, target, Time.unscaledDeltaTime * 3f);
            if (vignette != null)
            {
                bool show = _vignetteA > 0.001f;
                if (show && !vignette.enabled) HardLevelBanner.FitToCanvas(vignette);
                vignette.enabled = show;
                vignette.color = new Color(glow.r, glow.g, glow.b, _vignetteA);
            }

            bool busy = eventPlayer != null && eventPlayer.IsPlaying; // lượt đang chạy hoạt ảnh → không đụng lá
            foreach (Transform tr in _wobbling)
                if (tr != null && (busy || !_wobbleNow.Contains(tr))) tr.localRotation = Quaternion.identity;
            _wobbling.Clear();
            if (busy) return;
            float wob = WobbleDeg * beatShape * Mathf.Sin(t * 38f);
            foreach (Transform tr in _wobbleNow)
            {
                tr.localRotation = Quaternion.Euler(0f, 0f, wob);
                _wobbling.Add(tr);
            }
        }

        private void OnDisable()
        {
            foreach (Transform tr in _wobbling)
                if (tr != null) tr.localRotation = Quaternion.identity;
            _wobbling.Clear();
            _vignetteA = 0f;
            if (vignette != null) vignette.enabled = false;
            _lastBeat = -1;
        }
    }
}
