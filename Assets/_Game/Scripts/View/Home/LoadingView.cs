using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 01 Loading): thanh tiến độ vàng (9-slice, dài dần) + số % + "Đang chuẩn bị bàn chơi…" + phiên bản.
    /// Chỉ hiển thị; ai nạp scene thì gọi <see cref="SetProgress"/>.
    /// </summary>
    public class LoadingView : MonoBehaviour
    {
        [SerializeField] private RectTransform fill;
        [Tooltip("Bề rộng thanh khi đầy (Figma: 400).")]
        [SerializeField] private float fullWidth = 400f;
        [Tooltip("Bề rộng nhỏ nhất (đủ 2 đầu bo của ảnh 9-slice).")]
        [SerializeField] private float minWidth = 40f;
        [SerializeField] private TextMeshProUGUI percentText;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI versionText;

        private void Awake()
        {
            ResolveStatusText();
        }

        private void Start()
        {
            if (versionText != null) versionText.text = Loc.Format("app.version", Application.version);
            SetProgress(0f);
        }

        /// <summary><paramref name="progress"/> 0 → 1.</summary>
        public void SetProgress(float progress)
        {
            progress = Mathf.Clamp01(progress);
            if (fill != null) fill.sizeDelta = new Vector2(Mathf.Lerp(minWidth, fullWidth, progress), fill.sizeDelta.y);
            if (percentText != null) percentText.text = Mathf.RoundToInt(progress * 100f) + "%";
        }

        /// <summary>
        /// 08/12 (bạn chốt): đổi màu chữ Loading theo theme (nền sáng Thủy Mặc → nâu mực). "0%" đậm 100 %, trạng thái 85 %, phiên bản 60 %.
        /// Màu trong suốt (a = 0) = giữ màu gốc dựng sẵn.
        /// </summary>
        public void ApplyTextColor(Color color)
        {
            if (color.a <= 0f) return;
            ResolveStatusText();
            if (percentText != null) percentText.color = color;
            if (statusText != null) statusText.color = new Color(color.r, color.g, color.b, color.a * StatusAlpha);
            if (versionText != null) versionText.color = new Color(color.r, color.g, color.b, color.a * VersionAlpha);
        }

        public const float StatusAlpha = 0.85f, VersionAlpha = 0.6f;

        /// <summary>07/12 (Q21-A): cập nhật dòng chữ trạng thái theo từng giai đoạn tải.</summary>
        public void SetStatus(string text)
        {
            ResolveStatusText();
            if (statusText != null && text != null) statusText.text = text;
        }

        private void ResolveStatusText()
        {
            if (statusText != null) return;
            Transform t = transform.Find("Trạng thái");
            if (t != null) statusText = t.GetComponent<TextMeshProUGUI>();
        }
    }
}
