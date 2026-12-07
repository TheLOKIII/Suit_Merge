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
