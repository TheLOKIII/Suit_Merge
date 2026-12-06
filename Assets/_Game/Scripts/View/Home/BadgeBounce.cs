using UnityEngine;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Docs 126: huy hiệu ×2 / ×3 trên nút CHƠI nảy theo nhịp — mỗi <see cref="period"/> giây bật lên một cái (phồng, lắc nhẹ quanh
    /// góc nghiêng gốc) rồi đứng yên. Giờ thực, không phụ thuộc Time.timeScale.
    /// </summary>
    public class BadgeBounce : MonoBehaviour
    {
        [SerializeField] private float period = 1.6f;
        [SerializeField] private float hop = 0.35f;
        [SerializeField] private float scaleUp = 0.16f;
        [SerializeField] private float wiggle = 7f;

        private Quaternion _baseRot;
        private bool _init;

        private void OnEnable()
        {
            if (!_init) { _baseRot = transform.localRotation; _init = true; }
        }

        private void Update()
        {
            float t = Mathf.Repeat(Time.unscaledTime, period);
            float s = 1f, a = 0f;
            if (t < hop)
            {
                float u = t / hop;
                s = 1f + scaleUp * Mathf.Sin(u * Mathf.PI) * (1f - 0.5f * u);
                a = wiggle * Mathf.Sin(u * Mathf.PI * 3f) * (1f - u);
            }
            transform.localScale = new Vector3(s, s, 1f);
            transform.localRotation = _baseRot * Quaternion.Euler(0f, 0f, a);
        }

        private void OnDisable()
        {
            if (!_init) return;
            transform.localScale = Vector3.one;
            transform.localRotation = _baseRot;
        }
    }
}
