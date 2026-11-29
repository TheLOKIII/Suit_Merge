using UnityEngine;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước B3 (Velvet, Figma 30 HOÀN THÀNH! / 23 KỶ LỤC MỚI!): hiệu ứng nền sau hình minh hoạ khi popup đang mở —
    /// tia sáng (FXWinRays) xoay chậm + confetti (FXConfetti) hiện dần và rơi nhẹ một đoạn rồi đứng yên.
    /// Gắn vào gốc popup; chạy theo giờ thực (popup mở khi game đã dừng lượt). Ô nào trống thì bỏ qua.
    /// Bản sửa B3: hình minh hoạ (cúp / vương miện, tâm xoay ở giữa) phập phồng nhẹ.
    /// </summary>
    public class PopupFx : MonoBehaviour
    {
        [SerializeField] private RectTransform rays;
        [Tooltip("Độ / giây (âm = xoay theo chiều kim đồng hồ).")]
        [SerializeField] private float raysSpin = -18f;
        [SerializeField] private RectTransform confetti;
        [SerializeField] private float confettiFall = 28f;
        [SerializeField] private float confettiDuration = 1.4f;
        [SerializeField] private RectTransform hero;
        [SerializeField] private float heroPeriod = 1.3f;
        [SerializeField] private float heroScale = 1.07f;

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
            if (hero != null)
            {
                // Phập phồng 1 → heroScale → 1 (cos mượt), bắt đầu từ cỡ gốc
                float p = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * _time / heroPeriod);
                hero.localScale = Vector3.one * Mathf.Lerp(1f, heroScale, p);
            }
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
            if (hero != null) hero.localScale = Vector3.one;
            if (confetti != null && _homeSaved) confetti.anchoredPosition = _confettiHome;
        }
    }
}
