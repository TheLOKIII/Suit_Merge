using SuitMerge.Core.Config;
using UnityEngine;

namespace SuitMerge.View.Layout
{
    /// <summary>
    /// Bước R (01/12): khung thiết kế (DesignFrame) co giãn theo màn thật thay vì cố định 500×1080 ở giữa.
    /// - Phủ đúng vùng an toàn (Screen.safeArea): tránh tai thỏ, lỗ camera, thanh vuốt; nền vẫn phủ kín cả màn vì nền nằm ngoài khung.
    /// - Vùng an toàn thấp hơn 1080 đơn vị (vd iPhone tai thỏ) → thu nhỏ đều cả khung để bố cục 500×1080 vẫn vừa, không chồng lên nhau.
    /// - Con trong khung được builder ghim theo vùng (trên / giữa / dưới, trái / phải / tràn ngang) — xem LayoutPin.
    /// Chỉ chạy lúc Play / bản build: trong Editor khung giữ đúng 500×1080 để các builder đặt toạ độ như Figma.
    /// </summary>
    [DefaultExecutionOrder(-500)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFrame : MonoBehaviour
    {
        [Tooltip("Kích thước thiết kế (Figma). Vùng an toàn nhỏ hơn thì khung thu nhỏ đều cho vừa.")]
        [SerializeField] private Vector2 designSize = new Vector2(500f, 1080f);

        private RectTransform _rt;
        private Rect _safe;
        private Vector2Int _screen;
        private Vector2 _parentSize;

        /// <summary>Tỉ lệ thu nhỏ đang dùng (1 = không thu).</summary>
        public float Scale { get; private set; } = 1f;

        private void Awake()
        {
            _rt = (RectTransform)transform;
            Apply();
        }

        private void OnEnable() => Apply();

        private void Update()
        {
            var parent = _rt != null ? _rt.parent as RectTransform : null;
            if (parent == null) return;
            if (Screen.safeArea != _safe || Screen.width != _screen.x || Screen.height != _screen.y || parent.rect.size != _parentSize)
                Apply();
        }

        /// <summary>Đặt lại khung theo vùng an toàn hiện tại.</summary>
        public void Apply()
        {
            if (_rt == null) _rt = (RectTransform)transform;
            var parent = _rt.parent as RectTransform;
            if (parent == null || Screen.width <= 0 || Screen.height <= 0) return;
            Vector2 ps = parent.rect.size;
            if (ps.x <= 0f || ps.y <= 0f) return;

            _safe = Screen.safeArea;
            _screen = new Vector2Int(Screen.width, Screen.height);
            _parentSize = ps;

            Rect r = Fit(_safe, new Vector2(Screen.width, Screen.height), ps, designSize, out float scale);
            Scale = scale;
            _rt.anchorMin = _rt.anchorMax = _rt.pivot = new Vector2(0.5f, 0.5f);
            _rt.anchoredPosition = r.center - ps * 0.5f;
            _rt.sizeDelta = r.size / scale;
            _rt.localScale = new Vector3(scale, scale, 1f);
        }

        /// <summary>
        /// Vùng an toàn (pixel màn) → hình chữ nhật trong cha (đơn vị canvas, gốc dưới-trái) + tỉ lệ thu nhỏ để vừa <paramref name="design"/>.
        /// Tách riêng để kiểm thử.
        /// </summary>
        public static Rect Fit(Rect safePx, Vector2 screenPx, Vector2 parentSize, Vector2 design, out float scale)
        {
            var f = ScreenLayout.FitSafeArea(safePx.x, safePx.y, safePx.width, safePx.height, screenPx.x, screenPx.y,
                parentSize.x, parentSize.y, design.x, design.y);
            scale = f.scale;
            return new Rect(f.x, f.y, f.w, f.h);
        }
    }
}
