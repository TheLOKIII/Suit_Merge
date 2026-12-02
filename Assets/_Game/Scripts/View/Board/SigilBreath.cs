using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Board
{
    /// <summary>
    /// Bước E4: ô ấn "thở" chậm — quầng sáng màu chất lên xuống (chu kỳ ≈ 2,6 s, lệch pha theo ô cho bàn không nháy đồng loạt).
    /// <see cref="Boost"/> (lá đang kéo sẽ kích hoạt ấn này) → sáng mạnh, nhịp nhanh, icon phập phồng.
    /// </summary>
    public sealed class SigilBreath : MonoBehaviour
    {
        private Image _glow;
        private Image _glyph;
        private Color _color;
        private float _alpha;
        private float _phase;

        public bool Boost { get; set; }

        public void Setup(Image glow, Image glyph, Color color, float alpha, float phase)
        {
            _glow = glow;
            _glyph = glyph;
            _color = color;
            _alpha = alpha;
            _phase = phase;
            Boost = false;
            Tick();
        }

        private void Update() => Tick();

        private void OnDisable()
        {
            if (_glyph != null) _glyph.rectTransform.localScale = Vector3.one;
        }

        private void Tick()
        {
            if (_glow == null) return;
            float t = Time.unscaledTime;
            float s = Boost ? 0.5f + 0.5f * Mathf.Sin(t * 9f) : 0.5f + 0.5f * Mathf.Sin(t * 2.4f + _phase);
            float a = Boost ? Mathf.Lerp(0.75f, 1f, s) : _alpha * Mathf.Lerp(0.6f, 1f, s);
            _glow.color = new Color(_color.r, _color.g, _color.b, a);
            if (_glyph != null) _glyph.rectTransform.localScale = Vector3.one * (Boost ? Mathf.Lerp(1f, 1.15f, s) : 1f);
        }
    }
}
