using UnityEngine;

namespace SuitMerge.View.Animation
{
    /// <summary>
    /// Bản sửa UI (01/12): chuyển động "thở" lặp cho hình trang trí (bàn bài ở Home) — trôi lên xuống nhẹ
    /// + phập phồng rất nhẹ lệch pha, chạy theo thời gian thật (không bị tạm dừng / tua nhanh ảnh hưởng).
    /// Gắn lên RectTransform có tâm xoay ở giữa.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class IdleFloat : MonoBehaviour
    {
        [Tooltip("Biên độ trôi lên xuống (đơn vị canvas).")]
        [SerializeField] private float amplitude = 6f;
        [Tooltip("Chu kỳ trôi (giây).")]
        [SerializeField] private float period = 2.6f;
        [Tooltip("Biên độ phập phồng (0,01 = ±1 %).")]
        [SerializeField] private float breathe = 0.008f;

        private RectTransform _rt;
        private Vector2 _basePos;
        private Vector3 _baseScale;

        private void OnEnable()
        {
            _rt = (RectTransform)transform;
            _basePos = _rt.anchoredPosition;
            _baseScale = _rt.localScale;
        }

        private void OnDisable()
        {
            if (_rt == null) return;
            _rt.anchoredPosition = _basePos;
            _rt.localScale = _baseScale;
        }

        private void Update()
        {
            float w = Mathf.PI * 2f / Mathf.Max(0.1f, period);
            float t = Time.unscaledTime * w;
            _rt.anchoredPosition = _basePos + new Vector2(0f, Mathf.Sin(t) * amplitude);
            // phập phồng nhanh gấp đôi, lệch pha: bàn "hạ" thì hơi nở ra, như đặt nhẹ xuống
            float s = 1f + Mathf.Sin(t * 2f - 0.6f) * breathe;
            _rt.localScale = new Vector3(_baseScale.x * s, _baseScale.y * s, _baseScale.z);
        }
    }
}
