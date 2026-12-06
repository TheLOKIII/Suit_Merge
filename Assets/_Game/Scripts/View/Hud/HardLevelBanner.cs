using System.Collections;
using SuitMerge.Core.Level;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using SuitMerge.View.Skins;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Hud
{
    /// <summary>
    /// Docs 126 (06/12, bạn chốt): màn vào màn KHÓ / RẤT KHÓ — thay băng chữ nhỏ Docs 124. Khoảng 2,2 giây, giờ thực, chặn chạm:
    ///   1. tối màn 60 % + viền màn hình đỏ (KHÓ) / tím (RẤT KHÓ) đập theo nhịp tim;
    ///   2. dải sọc chéo full ngang màn hình: 2 nửa lao từ 2 bên vào giữa, đập rung; sọc chạy chéo liên tục;
    ///   3. vòm giữa nhô lên trên dải, đầu lâu to trồi lên nảy nhẹ, mắt đảo (RẤT KHÓ thêm 2 đầu lâu nhỏ 2 bên);
    ///   4. chữ "KHÓ!" / "RẤT KHÓ!" đập từ to xuống + rung, dòng "Thưởng coin ×2 / ×3"; RẤT KHÓ nháy đỏ toàn màn;
    ///   5. giữ ~0,8 giây → đầu lâu / vòm thụt xuống, dải tách đôi trượt ra 2 bên, màn sáng lại.
    /// Âm SfxId.HardLevel / VeryHardLevel (trống + kèn trầm) phát lúc bắt đầu, mốc đập khớp 0,45 s và 1,0 s.
    /// </summary>
    public class HardLevelBanner : MonoBehaviour
    {
        [Header("Nền")]
        [SerializeField] private RectTransform root;
        [Tooltip("Lớp đen phủ (chặn chạm khi chạy).")]
        [SerializeField] private Image dim;
        [SerializeField] private Image vignette;
        [SerializeField] private Image flash;

        [Header("Dải sọc")]
        [Tooltip("Khối chứa dải + vòm + đầu lâu + chữ (rung cả khối).")]
        [SerializeField] private RectTransform stage;
        [SerializeField] private RectTransform leftHalf;
        [SerializeField] private RectTransform rightHalf;
        [Tooltip("2 ảnh sọc (Tiled) của 2 nửa — chạy chéo bằng cách dời theo chu kỳ sọc.")]
        [SerializeField] private Image[] stripes;
        [Tooltip("Ảnh sọc: [1] KHÓ (đỏ), [2] RẤT KHÓ (tím). AppSkinSwap đổi theo theme.")]
        [SerializeField] private Sprite[] stripeSprites;
        [SerializeField] private float stripePeriod = 128f;
        [SerializeField] private float halfWidth = 640f;

        [Header("Vòm + đầu lâu")]
        [SerializeField] private Image dome;
        [Tooltip("Ảnh vòm: [1] đỏ, [2] tím.")]
        [SerializeField] private Sprite[] domeSprites;
        [SerializeField] private RectTransform bigSkull;
        [Tooltip("2 đầu lâu nhỏ 2 bên (chỉ RẤT KHÓ).")]
        [SerializeField] private RectTransform[] sideSkulls;
        [Tooltip("Con ngươi (đảo tròn trong hốc mắt).")]
        [SerializeField] private RectTransform[] pupils;
        [SerializeField] private float pupilRoll = 7f;

        [Header("Chữ")]
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI bonus;
        [Tooltip("Material bóng chữ: [1] đỏ, [2] tím.")]
        [SerializeField] private Material[] textMats;

        [Header("Màu")]
        [SerializeField] private Color hardGlow = new Color(1f, 0.16f, 0.2f, 1f);
        [SerializeField] private Color veryHardGlow = new Color(0.72f, 0.2f, 1f, 1f);
        [SerializeField] private Color veryHardPupil = new Color(1f, 0.32f, 0.36f, 1f);

        // Mốc thời gian (giây) — khớp âm HardLevel / VeryHardLevel
        public const float DimIn = 0.2f, SlamEnd = 0.45f, DomeStart = 0.5f, SkullStart = 0.56f, SideStart = 0.68f,
            TitleStart = 0.82f, TitleImpact = 1.0f, ExitHard = 1.85f, ExitVeryHard = 2.05f, SinkTime = 0.16f, OutTime = 0.26f;

        private const float DimAlpha = 0.6f, StripeSpeed = 150f;

        private Vector2[] _pupilHome;
        private Vector2 _domeHome, _skullHome, _titleHome;
        private Vector2[] _sideHome;
        private bool _cached;

        private void Awake()
        {
            Cache();
            if (root != null) root.gameObject.SetActive(false);
        }

        private void Cache()
        {
            if (_cached) return;
            _cached = true;
            if (dome != null) _domeHome = dome.rectTransform.anchoredPosition;
            if (bigSkull != null) _skullHome = bigSkull.anchoredPosition;
            if (title != null) _titleHome = title.rectTransform.anchoredPosition;
            _sideHome = new Vector2[sideSkulls != null ? sideSkulls.Length : 0];
            for (int i = 0; i < _sideHome.Length; i++) if (sideSkulls[i] != null) _sideHome[i] = sideSkulls[i].anchoredPosition;
            _pupilHome = new Vector2[pupils != null ? pupils.Length : 0];
            for (int i = 0; i < _pupilHome.Length; i++) if (pupils[i] != null) _pupilHome[i] = pupils[i].anchoredPosition;
        }

        /// <summary>Tổng thời gian màn vào (0 = màn thường).</summary>
        public static float Duration(Hardness h) =>
            h == Hardness.Normal ? 0f : (h == Hardness.VeryHard ? ExitVeryHard : ExitHard) + SinkTime + OutTime;

        /// <summary>Chạy màn vào màn khó (màn thường → xong ngay). Gọi trong coroutine màn vào level.</summary>
        public IEnumerator Play(Hardness hardness)
        {
            if (hardness == Hardness.Normal || root == null) yield break;
            Cache();
            bool very = hardness == Hardness.VeryHard;
            Setup(hardness);
            root.gameObject.SetActive(true);
            FitToCanvas(dim);
            FitToCanvas(vignette);
            FitToCanvas(flash);
            AudioService.Play(very ? SfxId.VeryHardLevel : SfxId.HardLevel, 1f, false);

            float exit = very ? ExitVeryHard : ExitHard;
            float total = exit + SinkTime + OutTime;
            for (float t = 0f; t < total; t += Time.unscaledDeltaTime)
            {
                Sample(t, exit, very);
                yield return null;
            }
            Sample(total, exit, very);
            root.gameObject.SetActive(false);
        }

        private void Setup(Hardness h)
        {
            int k = (int)h;
            bool very = h == Hardness.VeryHard;
            Sprite stripe = Pick(stripeSprites, k);
            if (stripes != null && stripe != null)
                foreach (Image s in stripes) if (s != null) s.sprite = stripe;
            Sprite d = Pick(domeSprites, k);
            if (dome != null && d != null) dome.sprite = d;
            Material m = textMats != null && k < textMats.Length ? AppSkinSwap.ThemedFont(textMats[k]) : null;
            if (title != null)
            {
                title.text = Loc.Get(very ? "level.very_hard_banner" : "level.hard_banner");
                if (m != null) title.fontSharedMaterial = m;
            }
            if (bonus != null)
            {
                bonus.text = Loc.Format("level.hard_bonus", HardnessRules.CoinMultiplier(h));
                if (m != null) bonus.fontSharedMaterial = m;
            }
            if (sideSkulls != null)
                foreach (RectTransform s in sideSkulls) if (s != null) s.gameObject.SetActive(very);
            if (pupils != null)
                foreach (RectTransform p in pupils)
                {
                    var img = p != null ? p.GetComponent<Image>() : null;
                    if (img != null) img.color = very ? veryHardPupil : Color.white;
                }
            Color glow = very ? veryHardGlow : hardGlow;
            if (vignette != null) vignette.color = new Color(glow.r, glow.g, glow.b, 0f);
            if (flash != null) flash.color = new Color(1f, 0.1f, 0.12f, 0f);
            if (dim != null) dim.raycastTarget = true;
        }

        private static Sprite Pick(Sprite[] arr, int k) =>
            arr != null && k < arr.Length && arr[k] != null ? AppSkinSwap.Themed(arr[k]) : null;

        /// <summary>Trạng thái mọi phần tại thời điểm <paramref name="t"/>.</summary>
        private void Sample(float t, float exit, bool very)
        {
            float outU = Mathf.Clamp01((t - exit - SinkTime) / OutTime); // dải tách ra
            float sinkU = Mathf.Clamp01((t - exit) / SinkTime);           // đầu lâu / vòm thụt xuống

            // 1. tối màn + viền màn hình nhịp tim
            float dimA = DimAlpha * Mathf.Clamp01(t / DimIn) * (1f - outU);
            if (dim != null) dim.color = new Color(0f, 0f, 0f, dimA);
            if (vignette != null)
            {
                float beat = Heartbeat(t, very ? 0.62f : 0.8f);
                Color c = vignette.color;
                c.a = Mathf.Clamp01(t / DimIn) * (1f - outU) * (0.45f + 0.5f * beat);
                vignette.color = c;
            }

            // 2. dải lao vào / tách ra + sọc chạy
            float inU = Mathf.Clamp01((t - DimIn) / (SlamEnd - DimIn));
            float slide = (1f - inU * inU) + outU * outU; // tăng tốc khi lao vào, tăng tốc khi rời đi
            if (leftHalf != null) leftHalf.anchoredPosition = new Vector2(-halfWidth * slide, 0f);
            if (rightHalf != null) rightHalf.anchoredPosition = new Vector2(halfWidth * slide, 0f);
            float phase = Mathf.Repeat(t * StripeSpeed, stripePeriod);
            if (stripes != null)
                foreach (Image s in stripes)
                    if (s != null) s.rectTransform.anchoredPosition = new Vector2(-stripePeriod + phase, 0f);

            // rung: lúc dải đập (0,45 s) và lúc chữ đập (1,0 s)
            if (stage != null)
                stage.anchoredPosition = Shake(t, SlamEnd, 0.2f, 14f) + Shake(t, TitleImpact, 0.18f, very ? 12f : 9f);

            // 3. vòm + đầu lâu trồi lên (sau chiều xuống ở bước 5)
            float domeU = BackOut(Mathf.Clamp01((t - DomeStart) / 0.24f)) * (1f - sinkU);
            if (dome != null)
            {
                dome.rectTransform.anchoredPosition = _domeHome + new Vector2(0f, -110f * (1f - domeU));
                dome.enabled = t >= DomeStart && outU <= 0f;
            }
            float skullU = Bounce(Mathf.Clamp01((t - SkullStart) / 0.32f)) * (1f - sinkU);
            if (bigSkull != null)
            {
                bigSkull.anchoredPosition = _skullHome + new Vector2(0f, -190f * (1f - skullU) + 4f * Mathf.Sin(t * 5f) * skullU);
                bigSkull.localRotation = Quaternion.Euler(0f, 0f, 5f * Mathf.Sin(t * 3.1f) * skullU);
                bigSkull.gameObject.SetActive(t >= SkullStart && outU <= 0f);
            }
            if (very && sideSkulls != null)
                for (int i = 0; i < sideSkulls.Length; i++)
                {
                    if (sideSkulls[i] == null) continue;
                    float u = Bounce(Mathf.Clamp01((t - SideStart - 0.07f * i) / 0.3f)) * (1f - sinkU);
                    sideSkulls[i].anchoredPosition = _sideHome[i] + new Vector2(0f, -120f * (1f - u));
                    sideSkulls[i].localRotation = Quaternion.Euler(0f, 0f, (i == 0 ? 12f : -12f) + 6f * Mathf.Sin(t * 4f + i));
                    sideSkulls[i].gameObject.SetActive(t >= SideStart && outU <= 0f);
                }
            if (pupils != null)
                for (int i = 0; i < pupils.Length; i++)
                {
                    if (pupils[i] == null) continue;
                    float a = t * (very ? 9f : 6.5f);
                    pupils[i].anchoredPosition = _pupilHome[i] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * pupilRoll;
                }

            // 4. chữ đập từ to xuống + dòng thưởng
            float titleU = Mathf.Clamp01((t - TitleStart) / (TitleImpact - TitleStart));
            if (title != null)
            {
                float s = Mathf.Lerp(2.6f, 1f, titleU * titleU);
                if (t > TitleImpact) s = 1f + 0.08f * Mathf.Exp(-(t - TitleImpact) * 9f) * Mathf.Cos((t - TitleImpact) * 30f);
                title.rectTransform.localScale = new Vector3(s, s, 1f);
                title.alpha = Mathf.Clamp01(titleU * 3f) * (1f - outU);
                title.enabled = t >= TitleStart;
                title.rectTransform.anchoredPosition = _titleHome;
            }
            if (bonus != null)
            {
                float bu = Mathf.Clamp01((t - TitleImpact) / 0.18f);
                bonus.alpha = bu * (1f - outU);
                bonus.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, BackOut(bu));
            }
            if (flash != null)
            {
                Color c = flash.color;
                c.a = very && t >= TitleImpact ? 0.55f * Mathf.Clamp01(1f - (t - TitleImpact) / 0.3f) : 0f;
                flash.color = c;
            }
            if (dim != null && outU >= 1f) dim.raycastTarget = false;
        }

        /// <summary>Nhịp tim "thịch-thịch" (0..1) chu kỳ <paramref name="period"/>.</summary>
        public static float Heartbeat(float t, float period)
        {
            float u = Mathf.Repeat(t, period) / period;
            float a = Mathf.Exp(-Mathf.Pow((u - 0.08f) / 0.05f, 2f));
            float b = 0.7f * Mathf.Exp(-Mathf.Pow((u - 0.3f) / 0.05f, 2f));
            return Mathf.Clamp01(a + b);
        }

        private static Vector2 Shake(float t, float at, float dur, float amp)
        {
            float u = (t - at) / dur;
            if (u < 0f || u > 1f) return Vector2.zero;
            float k = amp * (1f - u) * (1f - u);
            return new Vector2(Mathf.Sin(t * 97f) * k, Mathf.Cos(t * 71f) * k * 0.6f);
        }

        private static float BackOut(float u)
        {
            const float c = 1.9f;
            float x = u - 1f;
            return 1f + (c + 1f) * x * x * x + c * x * x;
        }

        private static float Bounce(float u)
        {
            // lên vượt một chút rồi nảy về
            if (u < 0.6f) { float v = u / 0.6f; return 1.12f * (1f - (1f - v) * (1f - v)); }
            float w = (u - 0.6f) / 0.4f;
            return 1.12f - 0.12f * Mathf.Sin(w * Mathf.PI * 0.5f) + 0.03f * Mathf.Sin(w * Mathf.PI * 2f) * (1f - w);
        }

        /// <summary>Lớp phủ toàn màn: kéo rect phủ đúng canvas gốc (khung thiết kế có thể hẹp hơn màn hình).</summary>
        internal static void FitToCanvas(Graphic g)
        {
            if (g == null || g.canvas == null) return;
            var canvasRt = g.canvas.rootCanvas.transform as RectTransform;
            var rt = g.rectTransform;
            var parent = rt.parent as RectTransform;
            if (canvasRt == null || parent == null) return;
            var corners = new Vector3[4];
            canvasRt.GetWorldCorners(corners);
            Vector3 bl = parent.InverseTransformPoint(corners[0]);
            Vector3 tr = parent.InverseTransformPoint(corners[2]);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            Vector2 pc = parent.rect.center;
            rt.anchoredPosition = new Vector2((bl.x + tr.x) * 0.5f - pc.x, (bl.y + tr.y) * 0.5f - pc.y);
            rt.sizeDelta = new Vector2(Mathf.Abs(tr.x - bl.x) + 4f, Mathf.Abs(tr.y - bl.y) + 4f);
        }

        private void OnDisable()
        {
            if (root != null) root.gameObject.SetActive(false);
        }
    }
}
