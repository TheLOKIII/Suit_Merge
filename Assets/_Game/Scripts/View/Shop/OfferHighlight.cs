using SuitMerge.View.Animation;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Docs 118 (05/12, bạn chốt "đủ bộ"): hiệu ứng mời mua cho popup ƯU ĐÃI KHỞI ĐẦU / GÓI MINI và thẻ TRỌN BỘ THEME.
    /// Ô nào để trống thì bỏ qua. Chạy theo giờ thực (popup mở khi game tạm dừng vẫn chạy), chỉ khi đối tượng đang bật.
    ///   · <see cref="rays"/>: tia sáng sau hình gói xoay chậm;
    ///   · <see cref="beats"/>: nhãn −80 % / TIẾT KIỆM nhịp đập;
    ///   · <see cref="pulseButton"/>: nút mua phập phồng (dừng 1 lúc khi người chơi nhấn, để ButtonPress nhún đúng);
    ///   · <see cref="shine"/>: vệt sáng lướt qua nút mỗi <see cref="ShinePeriod"/> giây (nằm trong ô RectMask2D trên nút);
    ///   · <see cref="glow"/>: viền ánh vàng sau khay vật phẩm sáng / tối nhẹ;
    ///   · Docs 120: <see cref="extraGlows"/> (viền ánh ô đồng hồ) sáng / tối cùng nhịp; <see cref="tick"/> (icon đồng hồ) lắc "tích tắc" mỗi giây.
    /// </summary>
    public class OfferHighlight : MonoBehaviour
    {
        [SerializeField] private RectTransform rays;
        [SerializeField] private RectTransform[] beats;
        [SerializeField] private RectTransform pulseButton;
        [SerializeField] private Image shine;
        [SerializeField] private Graphic glow;
        [SerializeField] private Graphic[] extraGlows;
        [SerializeField] private RectTransform tick;

        private const float RaySpeed = 14f;          // độ / giây
        private const float BeatPeriod = 1.1f, BeatScale = 0.09f;
        private const float PulsePeriod = 1.25f, PulseScale = 0.045f;
        private const float ShinePeriod = 2.5f, ShineSweep = 0.55f;
        private const float GlowPeriod = 1.8f, GlowMin = 0.3f, GlowMax = 0.85f;
        private const float PressPause = 0.8f;
        private const float TickSwing = 0.22f, TickAngle = 10f;

        private static Sprite _shineSprite;
        private ButtonPress _press;
        private float _pausedUntil;
        private float _start;

        private void Awake()
        {
            if (shine != null)
            {
                if (shine.sprite == null) shine.sprite = ShineSprite();
                shine.raycastTarget = false;
            }
            if (pulseButton != null && pulseButton.TryGetComponent(out _press)) _press.Pressed += OnPressed;
        }

        private void OnDestroy()
        {
            if (_press != null) _press.Pressed -= OnPressed;
        }

        private void OnEnable() => _start = Time.unscaledTime;

        private void OnDisable()
        {
            if (pulseButton != null) pulseButton.localScale = Vector3.one;
            if (beats != null)
                foreach (RectTransform b in beats)
                    if (b != null) b.localScale = Vector3.one;
            if (tick != null) tick.localRotation = Quaternion.identity;
        }

        private void OnPressed()
        {
            _pausedUntil = Time.unscaledTime + PressPause;
            if (pulseButton != null) pulseButton.localScale = Vector3.one;
        }

        private void Update()
        {
            float now = Time.unscaledTime, t = now - _start;
            if (rays != null) rays.localRotation = Quaternion.Euler(0f, 0f, -t * RaySpeed);

            if (beats != null)
            {
                // nhịp đập "thịch": lên nhanh, về chậm (2 nhịp đầu chu kỳ)
                float k = (t % BeatPeriod) / BeatPeriod;
                float s = 1f + BeatScale * (Bump(k, 0.0f, 0.18f) + 0.6f * Bump(k, 0.22f, 0.18f));
                foreach (RectTransform b in beats)
                    if (b != null) b.localScale = Vector3.one * s;
            }

            if (pulseButton != null && now >= _pausedUntil)
                pulseButton.localScale = Vector3.one * (1f + PulseScale * 0.5f * (1f - Mathf.Cos(t * 2f * Mathf.PI / PulsePeriod)));

            if (shine != null)
            {
                var host = (RectTransform)shine.rectTransform.parent;
                float w = host.rect.width, sw = shine.rectTransform.rect.width;
                float p = (t % ShinePeriod) / ShineSweep; // 0..1 lúc lướt, > 1 = nghỉ (ẩn ngoài mép phải)
                float x = Mathf.Lerp(-w * 0.5f - sw, w * 0.5f + sw, Mathf.Clamp01(p));
                shine.rectTransform.anchoredPosition = new Vector2(x, 0f);
                shine.enabled = p < 1f;
            }

            float a = Mathf.Lerp(GlowMin, GlowMax, 0.5f * (1f - Mathf.Cos(t * 2f * Mathf.PI / GlowPeriod)));
            SetAlpha(glow, a);
            if (extraGlows != null)
                foreach (Graphic g in extraGlows) SetAlpha(g, a);

            if (tick != null)
            {
                // tích tắc: mỗi đầu giây lắc qua lại 1 nhịp ngắn rồi đứng yên
                float k = t % 1f;
                float ang = k < TickSwing ? Mathf.Sin(k / TickSwing * Mathf.PI * 2f) * TickAngle * (1f - k / TickSwing) : 0f;
                tick.localRotation = Quaternion.Euler(0f, 0f, ang);
            }
        }

        private static void SetAlpha(Graphic g, float a)
        {
            if (g == null) return;
            Color c = g.color;
            c.a = a;
            g.color = c;
        }

        /// <summary>Gò 0 → 1 → 0 trong [start, start + width] của chu kỳ.</summary>
        private static float Bump(float k, float start, float width)
        {
            float u = (k - start) / width;
            return u <= 0f || u >= 1f ? 0f : Mathf.Sin(u * Mathf.PI);
        }

        /// <summary>Dải sáng mềm (trong suốt → trắng → trong suốt theo chiều ngang), tạo 1 lần lúc chạy.</summary>
        private static Sprite ShineSprite()
        {
            if (_shineSprite != null) return _shineSprite;
            const int w = 32, h = 4;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "OfferShine" };
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w;
                float a = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 2f);
                for (int y = 0; y < h; y++) tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            tex.Apply(false, true);
            _shineSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            _shineSprite.name = "OfferShine";
            return _shineSprite;
        }
    }
}
