using UnityEngine;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước B3 (Velvet, Figma 30 HOÀN THÀNH! / 23 KỶ LỤC MỚI!): hiệu ứng nền sau hình minh hoạ khi popup đang mở —
    /// tia sáng (FXWinRays) xoay chậm + confetti (FXConfetti) hiện dần và rơi nhẹ một đoạn rồi đứng yên.
    /// Gắn vào gốc popup; chạy theo giờ thực (popup mở khi game đã dừng lượt). Ô nào trống thì bỏ qua.
    /// </summary>
    public class PopupFx : MonoBehaviour
    {
        [SerializeField] private RectTransform rays;
        [Tooltip("Độ / giây (âm = xoay theo chiều kim đồng hồ).")]
        [SerializeField] private float raysSpin = -18f;
        [SerializeField] private RectTransform confetti;
        [SerializeField] private float confettiFall = 28f;
        [SerializeField] private float confettiDuration = 1.4f;

        private Vector2 _confettiHome;
        private bool _homeSaved;
        private float _time;
        private CanvasGroup _confettiGroup;

        private void OnEnable()
        {
            _time = 0f;
            if (confetti == null) return;
            if (!_homeSaved)
            {
                _confettiHome = confetti.anchoredPosition;
                _homeSaved = true;
            }
            if (_confettiGroup == null)
            {
                _confettiGroup = confetti.GetComponent<CanvasGroup>();
                if (_confettiGroup == null) _confettiGroup = confetti.gameObject.AddComponent<CanvasGroup>();
                _confettiGroup.blocksRaycasts = false;
                _confettiGroup.interactable = false;
            }
            Apply(0f);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            if (rays != null) rays.Rotate(0f, 0f, raysSpin * dt);
            if (confetti != null && _time <= confettiDuration + dt) Apply(Mathf.Clamp01(_time / confettiDuration));
        }

        private void Apply(float k)
        {
            // Rơi chậm dần (OutCubic), hiện nhanh ở 30% đầu
            float fall = 1f - Mathf.Pow(1f - k, 3f);
            confetti.anchoredPosition = _confettiHome + new Vector2(0f, -confettiFall * fall);
            _confettiGroup.alpha = Mathf.Clamp01(k / 0.3f);
        }

        private void OnDisable()
        {
            if (rays != null) rays.localRotation = Quaternion.identity;
            if (confetti != null && _homeSaved) confetti.anchoredPosition = _confettiHome;
        }
    }
}
