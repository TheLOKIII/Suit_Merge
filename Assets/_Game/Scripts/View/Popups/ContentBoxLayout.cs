using TMPro;
using UnityEngine;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Docs 106 (04/12): khung nội dung popup giới thiệu — dòng chính (tối đa 2 dòng, tự co) ở trên, dòng phụ nằm ngay dưới
    /// phần chữ dòng chính thật sự chiếm và lấp phần còn lại của khung (đáy giữ nguyên). Câu dài không còn tràn ra ngoài khung.
    /// Cả hai ô neo góc trên-trái (bộ dựng VelvetPopupKit.Place).
    /// </summary>
    public class ContentBoxLayout : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI head;
        [SerializeField] private TextMeshProUGUI body;
        [SerializeField] private float gap = 4f;
        [Tooltip("Chiều cao tối thiểu dành cho dòng chính (1 dòng).")]
        [SerializeField] private float minHead = 26f;

        private float _bottom;
        private bool _init;
        private string _lastHead;
        private string _lastBody;

        private void OnEnable() => _lastHead = _lastBody = null;

        private void LateUpdate() => Relayout(false);

        public void Relayout(bool force)
        {
            if (head == null || body == null) return;
            RectTransform br = body.rectTransform;
            if (!_init)
            {
                _bottom = -br.anchoredPosition.y + br.sizeDelta.y;
                _init = true;
            }
            if (!force && head.text == _lastHead && body.text == _lastBody) return;
            _lastHead = head.text;
            _lastBody = body.text;

            head.ForceMeshUpdate();
            float used = string.IsNullOrEmpty(head.text) ? 0f : head.GetRenderedValues(true).y;
            if (float.IsNaN(used) || used < minHead) used = minHead;
            used = Mathf.Min(used, head.rectTransform.sizeDelta.y);
            float top = -head.rectTransform.anchoredPosition.y + used + gap;
            br.anchoredPosition = new Vector2(br.anchoredPosition.x, -top);
            br.sizeDelta = new Vector2(br.sizeDelta.x, Mathf.Max(20f, _bottom - top));
            body.ForceMeshUpdate();
        }
    }
}
