using UnityEngine;

namespace SuitMerge.View.Cards
{
    /// <summary>
    /// Bước E5: huy hiệu bom đập nhịp — <see cref="Rate"/> nhịp / giây (0 = đứng yên; CD ≤ 3: 1,6; CD 1: 2,6).
    /// <see cref="Defuse"/> (đang kéo lá sẽ gỡ bom này) → phập phồng nhẹ đều.
    /// </summary>
    public sealed class BombPulse : MonoBehaviour
    {
        public float Rate { get; set; }
        public bool Defuse { get; set; }

        private void OnDisable() => transform.localScale = Vector3.one;

        private void Update()
        {
            float t = Time.unscaledTime;
            if (Defuse)
            {
                transform.localScale = Vector3.one * (1f + 0.06f * (0.5f + 0.5f * Mathf.Sin(t * 8f)));
                return;
            }
            if (Rate <= 0f)
            {
                transform.localScale = Vector3.one;
                return;
            }
            // nhịp tim: phồng nhanh rồi xẹp dần
            float k = (t * Rate) % 1f;
            float beat = k < 0.18f ? k / 0.18f : Mathf.Max(0f, 1f - (k - 0.18f) / 0.35f);
            transform.localScale = Vector3.one * (1f + 0.14f * beat);
        }
    }
}
