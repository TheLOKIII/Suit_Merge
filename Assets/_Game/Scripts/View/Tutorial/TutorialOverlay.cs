using System;
using System.Collections.Generic;
using SuitMerge.View.Animation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuitMerge.View.Tutorial
{
    /// <summary>
    /// Bước C2: lớp hướng dẫn kiểu Figma 65–67 (khung 500×1080, toạ độ trên-trái).
    /// Lớp tối #0B0414 62 % có LỖ bo góc chừa vùng cần chú ý (ô bàn, khay tay, ô MỤC TIÊU) — vẽ bằng texture tạo lúc chạy;
    /// chạm trong lỗ đi xuyên xuống (kéo lá được), ngoài lỗ bị chặn (MENU / booster không bấm được) · bong bóng Velvet
    /// chỉ xuống / chỉ lên · đường kéo nét đứt vàng #FFC83D · "1 / 3" · "Chạm để chơi tiếp" (chạm bất kỳ đâu).
    /// Bước không có vùng sáng (L3): chỉ hiện bong bóng, không chặn chạm. Bàn tay chỉ dùng <c>HintPointerView</c> có sẵn
    /// (nằm trên lớp này).
    /// </summary>
    public class TutorialOverlay : MonoBehaviour, ICanvasRaycastFilter, IPointerClickHandler
    {
        /// <summary>Vùng sáng: hình chữ nhật theo toạ độ thế giới + lề + bo góc (đơn vị khung 500).</summary>
        public readonly struct Hole
        {
            public readonly Vector3 WorldMin, WorldMax;
            public readonly float Pad, Radius;

            public Hole(Vector3 worldMin, Vector3 worldMax, float pad, float radius)
            {
                WorldMin = worldMin;
                WorldMax = worldMax;
                Pad = pad;
                Radius = radius;
            }

            public static Hole Of(RectTransform rt, float pad, float radius)
            {
                var c = new Vector3[4];
                rt.GetWorldCorners(c);
                return new Hole(c[0], c[2], pad, radius);
            }

            /// <summary>Hình chữ nhật bao 2 RectTransform (vd ô góc trên-trái và ô góc dưới-phải của vùng sáng).</summary>
            public static Hole Span(RectTransform a, RectTransform b, float pad, float radius)
            {
                var ca = new Vector3[4];
                var cb = new Vector3[4];
                a.GetWorldCorners(ca);
                b.GetWorldCorners(cb);
                return new Hole(Vector3.Min(ca[0], cb[0]), Vector3.Max(ca[2], cb[2]), pad, radius);
            }
        }

        private static readonly Color32 DimColor = new Color32(0x0B, 0x04, 0x14, 158); // Figma fill-opacity 0.62

        [SerializeField] private RawImage dim;
        [Tooltip("4 dải tối phủ phần màn hình ngoài khung 500×1080 (máy dài / rộng hơn khung).")]
        [SerializeField] private Image[] outside = Array.Empty<Image>();
        [SerializeField] private RectTransform bubble;
        [SerializeField] private Image bubbleImage;
        [SerializeField] private TextMeshProUGUI bubbleText;
        [SerializeField] private Sprite bubbleDown;
        [SerializeField] private Sprite bubbleUp;
        [SerializeField] private TextMeshProUGUI counterText;
        [SerializeField] private TextMeshProUGUI tapText;
        [SerializeField] private RectTransform pathRoot;
        [Tooltip("Vùng sáng khay tay — Figma (22, 705, 340×145), bo 26.")]
        [SerializeField] private RectTransform handArea;
        [Tooltip("Vùng sáng ô MỤC TIÊU — Figma 67 (340, 30, 148×98), bo 20.")]
        [SerializeField] private RectTransform goalArea;
        [SerializeField] private Color pathColor = new Color32(0xFF, 0xC8, 0x3D, 0xFF);
        [Tooltip("Tâm dọc bong bóng 360×140 (tâm xoay ở giữa): Figma chỉ xuống ở y 72 → tâm 142, chỉ lên ở y 200 → tâm 270.")]
        [SerializeField] private float bubbleDownY = 142f;
        [SerializeField] private float bubbleUpY = 270f;
        [Tooltip("Tâm ngang bong bóng (toạ độ khung 500) khi chỉ xuống / chỉ lên. Bản sửa UI: bong bóng chỉ lên lệch phải để đuôi nằm dưới ô MỤC TIÊU.")]
        [SerializeField] private float bubbleDownX = 250f;
        [SerializeField] private float bubbleUpX = 250f;

        public event Action Continued;

        private readonly List<Rect> _holes = new List<Rect>(); // toạ độ local của dim
        private readonly List<RectTransform> _dashes = new List<RectTransform>();
        private Texture2D _texture;
        private Color32[] _pixels;
        private bool _blockAll, _spotlight;
        private Vector2 _p0, _p1, _p2; // đường kéo (local của pathRoot)
        private bool _hasPath;
        private float _phase, _shownAt;

        public bool IsShown => gameObject.activeSelf;

        private const float DashLength = 7f, DashWidth = 5f, DashPeriod = 11f;
        private const float DesignWidth = 500f;

        /// <summary>
        /// Bước R (bố cục co giãn): đặt tâm bong bóng theo toạ độ Figma (x trong khung 500, y tính từ mép trên)
        /// nhưng quy về tâm ngang + mép trên của lớp cha thật — đúng cả khi khung rộng / cao hơn 500×1080, bất kể neo của bong bóng.
        /// </summary>
        private void PlaceBubble(float designX, float designY)
        {
            var parent = bubble.parent as RectTransform;
            if (parent == null) { bubble.anchoredPosition = new Vector2(designX, -designY); return; }
            Rect r = parent.rect;
            // (designX, designY) là vị trí tâm xoay như anchoredPosition cũ (neo trên-trái) — giữ nguyên nghĩa, chỉ đổi gốc toạ độ
            Vector2 pivotLocal = new Vector2(r.center.x + designX - DesignWidth * 0.5f, r.yMax - designY);
            bubble.localPosition = new Vector3(pivotLocal.x, pivotLocal.y, bubble.localPosition.z);
        }

        /// <summary>
        /// Hiện 1 bước. Không có lỗ nào (<paramref name="boardHoles"/> rỗng, không khay tay, không ô MỤC TIÊU) = không có lớp tối
        /// (chỉ bong bóng, không chặn chạm). Có ô MỤC TIÊU → bong bóng chỉ lên (Figma 67).
        /// <paramref name="pathFrom"/> / <paramref name="pathTo"/> (thế giới) = đường kéo nét đứt; null = không có.
        /// <paramref name="counter"/> = "1 / 3" (null = ẩn). <paramref name="tapToContinue"/> = chặn mọi chạm, chạm bất kỳ đâu → <see cref="Continued"/>.
        /// </summary>
        public void Show(string text, IReadOnlyList<Hole> boardHoles, bool focusHand, bool focusGoal, Vector3? pathFrom, Vector3? pathTo,
            string counter, bool tapToContinue)
        {
            gameObject.SetActive(true);
            var holes = new List<Hole>();
            if (boardHoles != null) holes.AddRange(boardHoles);
            if (focusHand && handArea != null) holes.Add(Hole.Of(handArea, 0f, 26f));
            if (focusGoal && goalArea != null) holes.Add(Hole.Of(goalArea, 0f, 20f));
            bool pointUp = focusGoal;
            _spotlight = holes.Count > 0;
            _blockAll = tapToContinue;

            if (dim != null) dim.gameObject.SetActive(_spotlight || tapToContinue);
            foreach (Image o in outside)
                if (o != null)
                {
                    o.gameObject.SetActive(_spotlight || tapToContinue);
                    o.color = DimColor;
                }
            BuildHoles(holes);

            if (bubble != null)
            {
                bubble.gameObject.SetActive(!string.IsNullOrEmpty(text));
                PlaceBubble(pointUp ? bubbleUpX : bubbleDownX, pointUp ? bubbleUpY : bubbleDownY);
                if (bubbleImage != null) bubbleImage.sprite = pointUp ? bubbleUp : bubbleDown;
                if (bubbleText != null)
                {
                    bubbleText.text = text;
                    // Thân bong bóng cao 116 (đuôi 24 ở dưới khi chỉ xuống, ở trên khi chỉ lên):
                    // vùng chữ 320×88 (lề 14 px trên/dưới) + tự co cỡ 12–19 để câu dài không tràn viền.
                    bubbleText.rectTransform.sizeDelta = new Vector2(320f, 88f);
                    bubbleText.rectTransform.anchoredPosition = new Vector2(20f, pointUp ? -38f : -14f);
                    bubbleText.textWrappingMode = TextWrappingModes.Normal;
                    bubbleText.enableAutoSizing = true;
                    bubbleText.fontSizeMin = 12f;
                    bubbleText.fontSizeMax = 19f;
                }
            }
            if (counterText != null)
            {
                counterText.gameObject.SetActive(!string.IsNullOrEmpty(counter));
                counterText.text = counter;
            }
            if (tapText != null) tapText.gameObject.SetActive(tapToContinue);

            _hasPath = pathRoot != null && pathFrom.HasValue && pathTo.HasValue;
            if (pathRoot != null) pathRoot.gameObject.SetActive(_hasPath);
            if (_hasPath)
            {
                _p0 = pathRoot.InverseTransformPoint(pathFrom.Value);
                _p2 = pathRoot.InverseTransformPoint(pathTo.Value);
                // Figma "Đường kéo": cong nhẹ — đoạn đầu dốc đứng, đoạn cuối nghiêng về ô đích
                Vector2 d = _p2 - _p0;
                _p1 = _p0 + new Vector2(d.x * 0.25f, d.y * 0.5f);
                LayoutDashes();
            }
            _shownAt = Time.unscaledTime;
            if (bubble != null) bubble.localScale = Vector3.one * 0.9f;
        }

        public void Hide()
        {
            _holes.Clear();
            _blockAll = false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            float t = Time.unscaledTime - _shownAt;
            if (bubble != null) bubble.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, Ease.OutBack(Mathf.Clamp01(t / 0.25f)));
            if (tapText != null && tapText.gameObject.activeSelf)
                tapText.alpha = 0.65f + 0.35f * (0.5f + 0.5f * Mathf.Sin(t * 4f));
            if (_hasPath)
            {
                _phase = (_phase + Time.unscaledDeltaTime * 18f) % DashPeriod; // nét đứt chạy dần về ô đích
                LayoutDashes();
            }
        }

        // ------------------------------------------------------------------ Lớp tối có lỗ

        private void BuildHoles(IReadOnlyList<Hole> holes)
        {
            _holes.Clear();
            if (dim == null) return;
            RectTransform rt = dim.rectTransform;
            Rect area = rt.rect;
            int w = Mathf.Max(1, Mathf.RoundToInt(area.width));
            int h = Mathf.Max(1, Mathf.RoundToInt(area.height));
            if (_texture == null || _texture.width != w || _texture.height != h)
            {
                if (_texture != null) Destroy(_texture);
                _texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
                {
                    name = "TutorialDim", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
                };
                _pixels = new Color32[w * h];
            }
            for (int i = 0; i < _pixels.Length; i++) _pixels[i] = DimColor;

            float sx = w / area.width, sy = h / area.height;
            if (holes != null)
                foreach (Hole hole in holes)
                {
                    Vector2 a = rt.InverseTransformPoint(hole.WorldMin);
                    Vector2 b = rt.InverseTransformPoint(hole.WorldMax);
                    var r = Rect.MinMaxRect(Mathf.Min(a.x, b.x) - hole.Pad, Mathf.Min(a.y, b.y) - hole.Pad,
                        Mathf.Max(a.x, b.x) + hole.Pad, Mathf.Max(a.y, b.y) + hole.Pad);
                    _holes.Add(r);
                    Carve(r, hole.Radius, area, sx, sy, w, h);
                }
            _texture.SetPixels32(_pixels);
            _texture.Apply(false);
            dim.texture = _texture;
            dim.color = Color.white;
        }

        /// <summary>Khoét lỗ bo góc (khử răng cưa 1 px bằng khoảng cách tới mép); nhiều lỗ chồng nhau = hợp.</summary>
        private void Carve(Rect r, float radius, Rect area, float sx, float sy, int w, int h)
        {
            int x0 = Mathf.Clamp(Mathf.FloorToInt((r.xMin - area.xMin) * sx) - 1, 0, w);
            int x1 = Mathf.Clamp(Mathf.CeilToInt((r.xMax - area.xMin) * sx) + 1, 0, w);
            int y0 = Mathf.Clamp(Mathf.FloorToInt((r.yMin - area.yMin) * sy) - 1, 0, h);
            int y1 = Mathf.Clamp(Mathf.CeilToInt((r.yMax - area.yMin) * sy) + 1, 0, h);
            Vector2 c = r.center, half = r.size * 0.5f;
            float rad = Mathf.Min(radius, Mathf.Min(half.x, half.y));
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    var p = new Vector2(area.xMin + (x + 0.5f) / sx, area.yMin + (y + 0.5f) / sy) - c;
                    Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - half + new Vector2(rad, rad);
                    float dist = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - rad;
                    float cover = Mathf.Clamp01(0.5f - dist * sx);
                    int i = y * w + x;
                    byte alpha = (byte)Mathf.RoundToInt(DimColor.a * (1f - cover));
                    if (alpha < _pixels[i].a) _pixels[i].a = alpha;
                }
        }

        /// <summary>Chạm trong lỗ đi xuyên xuống (kéo lá); ngoài lỗ bị chặn. Bước "chạm để chơi tiếp" chặn hết.</summary>
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (_blockAll || dim == null) return true;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(dim.rectTransform, screenPoint, eventCamera, out Vector2 local))
                return true;
            foreach (Rect r in _holes)
                if (r.Contains(local)) return false;
            return true;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_blockAll || Time.unscaledTime - _shownAt < 0.3f) return; // tránh chạm vội ngay lúc vừa hiện
            Continued?.Invoke();
        }

        // ------------------------------------------------------------------ Đường kéo nét đứt

        private void LayoutDashes()
        {
            const int samples = 64;
            var pts = new Vector2[samples + 1];
            var len = new float[samples + 1];
            for (int i = 0; i <= samples; i++)
            {
                float t = i / (float)samples;
                pts[i] = (1 - t) * (1 - t) * _p0 + 2 * (1 - t) * t * _p1 + t * t * _p2;
                if (i > 0) len[i] = len[i - 1] + Vector2.Distance(pts[i - 1], pts[i]);
            }
            float total = len[samples];
            int n = 0;
            for (float s = _phase; s + DashLength <= total; s += DashPeriod)
            {
                RectTransform dash = Dash(n++);
                Vector2 a = At(pts, len, s), b = At(pts, len, s + DashLength);
                dash.anchoredPosition = (a + b) * 0.5f;
                Vector2 dir = b - a;
                dash.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            }
            for (int i = n; i < _dashes.Count; i++) _dashes[i].gameObject.SetActive(false);
        }

        private static Vector2 At(Vector2[] pts, float[] len, float s)
        {
            for (int i = 1; i < len.Length; i++)
                if (len[i] >= s)
                {
                    float seg = len[i] - len[i - 1];
                    return Vector2.Lerp(pts[i - 1], pts[i], seg > 0f ? (s - len[i - 1]) / seg : 0f);
                }
            return pts[pts.Length - 1];
        }

        private RectTransform Dash(int index)
        {
            while (_dashes.Count <= index)
            {
                var go = new GameObject("Nét " + _dashes.Count, typeof(RectTransform)) { layer = pathRoot.gameObject.layer };
                var rt = (RectTransform)go.transform;
                rt.SetParent(pathRoot, false);
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(DashLength, DashWidth);
                var img = go.AddComponent<Image>();
                img.color = pathColor;
                img.raycastTarget = false;
                _dashes.Add(rt);
            }
            RectTransform dash = _dashes[index];
            dash.gameObject.SetActive(true);
            return dash;
        }

        private void OnDestroy()
        {
            if (_texture != null) Destroy(_texture);
        }
    }
}
