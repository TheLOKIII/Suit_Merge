using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SuitMerge.Core.Config;
using SuitMerge.View.Layout;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước R (01/12): bố cục co giãn theo màn thật cho Loading / Home (Cửa hàng, Bộ sưu tập) / Game.
    /// 1. DesignFrame có <see cref="SafeAreaFrame"/>: lúc chạy phủ đúng vùng an toàn, thu nhỏ đều nếu vùng an toàn thấp hơn 1080.
    /// 2. Mỗi đối tượng trong khung được ghim theo vùng của nó trong Figma 500×1080:
    ///    - dọc: thanh trên → mép trên, thanh dưới → mép dưới, còn lại → giữa (khoảng trống chia đều 2 phía);
    ///    - ngang: rộng 500 → tràn hết ngang; thanh trên Home / ví Shop → góc trái / phải; thanh điều hướng → theo tỉ lệ (3 cột đều);
    ///      còn lại → giữ cỡ, căn giữa (màn rộng không kéo méo).
    ///    Toạ độ trong Editor (khung 500×1080) không đổi — chỉ đổi neo. Mỗi đối tượng được ghim có <see cref="LayoutPin"/> lưu neo gốc.
    /// 3. "Bỏ ghim" trả mọi neo về gốc (chạy đầu "Dựng lại tất cả" để các builder khác dựng đúng như cũ, rồi bước này ghim lại ở cuối).
    /// 4. Kiểm tra: mọi nút trong thẻ Shop (khung ShopPackPanel) nằm trong viền vàng trong.
    /// </summary>
    public static class VelvetResponsiveBuilder
    {
        private const string LoadingPath = "Assets/_Game/Scenes/Loading.unity";
        private const string HomePath = "Assets/_Game/Scenes/Home.unity";
        private const string GamePath = "Assets/_Game/Scenes/Game.unity";
        private static readonly Vector2 Design = new Vector2(500f, 1080f);

        private enum HRule { Center, Split, Proportional }

        /// <summary>Vùng dọc tính theo toạ độ Figma trong khung cha (y từ mép trên): đáy ≤ TopEnd → trên; đỉnh ≥ BottomStart → dưới; còn lại → giữa.</summary>
        private sealed class Zone
        {
            public readonly float TopEnd, BottomStart;
            public readonly HRule HTop, HMid, HBottom;
            public Zone(float topEnd, float bottomStart, HRule hTop = HRule.Center, HRule hMid = HRule.Center, HRule hBottom = HRule.Center)
            {
                TopEnd = topEnd; BottomStart = bottomStart; HTop = hTop; HMid = hMid; HBottom = hBottom;
            }
        }

        private sealed class Rules
        {
            public Zone Frame;
            public readonly Dictionary<string, Zone> Containers = new Dictionary<string, Zone>(); // tên → vùng riêng cho con của nó
            public readonly HashSet<string> Skip = new HashSet<string>();                         // giữ nguyên, không đi vào
            public readonly HashSet<string> StretchV = new HashSet<string>();                     // giãn theo chiều cao (vùng cuộn)
        }

        private static readonly Zone AllMiddle = new Zone(-1f, float.MaxValue);
        private static readonly Zone AllTopSplit = new Zone(float.MaxValue, float.MaxValue, HRule.Split, HRule.Split, HRule.Split);

        private static Rules LoadingRules()
        {
            var r = new Rules { Frame = new Zone(-1f, 1000f) }; // chỉ dòng phiên bản ghim đáy; logo + thanh tải ở giữa
            return r;
        }

        private static Rules HomeRules()
        {
            // Khung: thanh điều hướng (y ≥ 940) ghim đáy, tab / vạch ngăn chia theo tỉ lệ 3 cột
            var r = new Rules { Frame = new Zone(200f, 940f, HRule.Center, HRule.Center, HRule.Proportional) };
            r.Containers["Thanh trên · Trang chủ"] = new Zone(200f, 940f, HRule.Split);   // thẻ người chơi góc trái, ví + bánh răng góc phải
            r.Containers["Trang chủ"] = AllMiddle;                                        // logo, bàn, nút CHƠI ở giữa
            r.Containers["Cửa hàng"] = new Zone(200f, 940f);
            r.Containers["Bộ sưu tập"] = new Zone(200f, 940f);
            r.Containers["Thanh trên · Cửa hàng"] = AllTopSplit;                          // dải tràn ngang, ví treo góc phải
            r.Containers["Thanh trên · Bộ sưu tập"] = AllTopSplit;
            r.StretchV.Add("Vùng cuộn");
            return r;
        }

        private static Rules GameRules()
        {
            // HUD (đáy ≤ 200) ghim trên; khay tay / kế tiếp / bộ bài / thanh booster (đỉnh ≥ 690) ghim dưới; bàn ở giữa
            var r = new Rules { Frame = new Zone(200f, 690f) };
            r.Skip.Add("Ambient"); // hạt nền tự rải theo khung lúc chạy
            r.Skip.Add("Fx");      // lớp hiệu ứng tạo lúc chạy
            return r;
        }

        // ------------------------------------------------------------------ Menu

        [MenuItem("Suit Merge/Velvet/R · Bố cục co giãn (vùng an toàn + ghim theo vùng)", priority = 40)]
        public static void ApplyMenu() => Run(true);

        [MenuItem("Suit Merge/Velvet/R · Bỏ ghim bố cục (về khung 500×1080 cố định)", priority = 41)]
        public static void UnpinMenu() => Run(false);

        /// <summary>Gọi từ "Dựng lại tất cả" (bước cuối).</summary>
        public static void Apply() => Run(true);

        /// <summary>Gọi từ "Dựng lại tất cả" (bước đầu) — trả neo gốc để các builder dựng như cũ.</summary>
        public static void Unpin() => Run(false);

        private static void Run(bool pin)
        {
            string title = "Bố cục co giãn";
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog(title, "Hãy thoát Play mode trước.", "OK");
                return;
            }
            if (!VelvetPopupKit.Batch && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var log = new StringBuilder(pin ? "[R] Bố cục co giãn:\n" : "[R] Bỏ ghim bố cục:\n");
            int problems = 0;
            try
            {
                foreach (var (path, rules) in new[] { (LoadingPath, LoadingRules()), (HomePath, HomeRules()), (GamePath, GameRules()) })
                {
                    if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) { log.AppendLine("  · bỏ qua (không có) " + path); continue; }
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    var frame = scene.GetRootGameObjects()
                        .Select(g => g.transform.Find("DesignFrame") as RectTransform)
                        .FirstOrDefault(t => t != null);
                    if (frame == null) throw new Exception("Không thấy Canvas/DesignFrame trong " + path);

                    // Khung luôn về đúng 500×1080 ở giữa trong Editor (SafeAreaFrame chỉ chạy lúc Play)
                    frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
                    frame.sizeDelta = Design;
                    frame.anchoredPosition = Vector2.zero;
                    frame.localScale = Vector3.one;

                    int count;
                    if (pin)
                    {
                        Unpin(frame, Design);
                        if (frame.GetComponent<SafeAreaFrame>() == null) frame.gameObject.AddComponent<SafeAreaFrame>();
                        count = 0;
                        Process(frame, Design, rules.Frame, rules, ref count);
                        log.AppendLine($"  + {path}: ghim {count} đối tượng, khung theo vùng an toàn");
                        if (path == HomePath) problems = CheckShopCards(frame, log);
                    }
                    else
                    {
                        count = Unpin(frame, Design);
                        log.AppendLine($"  · {path}: bỏ ghim {count} đối tượng");
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }
                if (pin) EditorSceneManager.OpenScene(LoadingPath, OpenSceneMode.Single);
                Debug.Log(log.ToString());
                if (problems > 0) Debug.LogError($"[R] Có {problems} nút tràn khỏi viền thẻ Shop — xem dòng \"!\" ở trên.");
                if (!VelvetPopupKit.Batch)
                    EditorUtility.DisplayDialog(title, pin
                        ? "Đã ghim bố cục theo vùng cho Loading / Home / Game. Bấm Play và đổi độ phân giải (Game view / Simulator) để thử." +
                          (problems > 0 ? $"\n\n⚠ {problems} nút tràn khỏi viền thẻ Shop — xem Console." : "")
                        : "Đã bỏ ghim: bố cục về khung 500×1080 cố định.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(log.ToString());
                Debug.LogException(e);
                VelvetPopupKit.LastFailed = true;
                if (!VelvetPopupKit.Batch) EditorUtility.DisplayDialog(title, "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ Ghim

        private static void Process(RectTransform node, Vector2 size, Zone zone, Rules rules, ref int count)
        {
            foreach (RectTransform c in node.Cast<Transform>().OfType<RectTransform>().ToList())
            {
                if (rules.Skip.Contains(c.name)) continue;
                Rect r = DesignRect(c, size);
                bool point = c.anchorMin == c.anchorMax;
                bool named = rules.Containers.TryGetValue(c.name, out Zone own);
                bool full = Mathf.Abs(r.xMin) < 0.5f && Mathf.Abs(r.yMin) < 0.5f && Mathf.Abs(r.width - size.x) < 0.5f && Mathf.Abs(r.height - size.y) < 0.5f;
                if (full)
                {
                    // Lớp phủ kín khung (trang, nhóm thanh trên, lớp hướng dẫn…) → giãn theo khung rồi xét các con bên trong
                    if (point) { Pin(c, size, PinH.Stretch, PinV.Stretch); count++; }
                    Process(c, size, named ? own : zone, rules, ref count);
                    continue;
                }
                if (!point) continue; // neo đặc biệt (đã giãn sẵn theo cạnh) — giữ nguyên

                float top = size.y - r.yMax, bottom = size.y - r.yMin; // toạ độ Figma (y từ mép trên)
                PinV v = rules.StretchV.Contains(c.name) ? PinV.Stretch : ScreenLayout.Vertical(top, bottom, zone.TopEnd, zone.BottomStart);
                HRule rule = v == PinV.Top ? zone.HTop : v == PinV.Bottom ? zone.HBottom : zone.HMid;
                PinH h = r.width >= size.x - 0.5f ? PinH.Stretch
                    : rule == HRule.Split ? (r.center.x < size.x * 0.5f ? PinH.Left : PinH.Right)
                    : rule == HRule.Proportional ? PinH.Proportional
                    : PinH.Center;
                Pin(c, size, h, v);
                count++;
                if (named) Process(c, r.size, own, rules, ref count);
            }
        }

        /// <summary>Hình chữ nhật của <paramref name="rt"/> trong cha cỡ <paramref name="parent"/> (gốc dưới-trái).</summary>
        private static Rect DesignRect(RectTransform rt, Vector2 parent)
        {
            Vector2 min = Vector2.Scale(rt.anchorMin, parent) + rt.offsetMin;
            Vector2 max = Vector2.Scale(rt.anchorMax, parent) + rt.offsetMax;
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Đổi neo mà giữ nguyên hình chữ nhật khi cha đúng cỡ thiết kế.</summary>
        private static void SetAnchors(RectTransform rt, Vector2 parent, Vector2 aMin, Vector2 aMax)
        {
            Rect r = DesignRect(rt, parent);
            var o = ScreenLayout.Offsets(r.xMin, r.yMin, r.xMax, r.yMax, parent.x, parent.y, aMin.x, aMin.y, aMax.x, aMax.y);
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = new Vector2(o.offMinX, o.offMinY);
            rt.offsetMax = new Vector2(o.offMaxX, o.offMaxY);
        }

        private static void Pin(RectTransform rt, Vector2 parent, PinH h, PinV v)
        {
            var pin = rt.GetComponent<LayoutPin>();
            if (pin == null)
            {
                pin = rt.gameObject.AddComponent<LayoutPin>();
                pin.designAnchorMin = rt.anchorMin;
                pin.designAnchorMax = rt.anchorMax;
            }
            Rect r = DesignRect(rt, parent);
            var a = ScreenLayout.Anchors(h, v, parent.x > 0f ? r.center.x / parent.x : 0.5f);
            SetAnchors(rt, parent, new Vector2(a.minX, a.minY), new Vector2(a.maxX, a.maxY));
            pin.mode = h + " · " + v;
            EditorUtility.SetDirty(pin);
        }

        /// <summary>Trả neo gốc cho mọi đối tượng có LayoutPin dưới <paramref name="node"/> (đi từ trên xuống, cha cỡ thiết kế).</summary>
        private static int Unpin(RectTransform node, Vector2 size)
        {
            int n = 0;
            foreach (RectTransform c in node.Cast<Transform>().OfType<RectTransform>().ToList())
            {
                if (c.GetComponentsInChildren<LayoutPin>(true).Length == 0) continue;
                Rect r = DesignRect(c, size);
                var pin = c.GetComponent<LayoutPin>();
                if (pin != null)
                {
                    SetAnchors(c, size, pin.designAnchorMin, pin.designAnchorMax);
                    Object.DestroyImmediate(pin);
                    n++;
                }
                n += Unpin(c, r.size);
            }
            return n;
        }

        // ------------------------------------------------------------------ Kiểm tra nút trong thẻ Shop

        /// <summary>
        /// Mọi nút trong thẻ khung ShopPackPanel phải nằm trong viền vàng trong (Normal: 52 px ảnh, Featured: 50 px ảnh,
        /// nhân tỉ lệ viền thật của Image). Trả số nút tràn; ghi dòng "!" vào log.
        /// </summary>
        internal static int CheckShopCards(Transform root, StringBuilder log)
        {
            int bad = 0, cards = 0, buttons = 0;
            var corners = new Vector3[4];
            foreach (Image card in root.GetComponentsInChildren<Image>(true))
            {
                if (card.sprite == null || !card.sprite.name.StartsWith("ShopPackPanel") || card.name == "Phủ tối") continue;
                cards++;
                float scale = 100f / (card.sprite.pixelsPerUnit * Mathf.Max(card.pixelsPerUnitMultiplier, 0.01f)); // đơn vị canvas / px ảnh
                float inset = (card.sprite.name.Contains("Featured") ? 50f : 52f) * scale;
                RectTransform cr = card.rectTransform;
                Rect inner = cr.rect;
                inner.xMin += inset; inner.xMax -= inset; inner.yMin += inset; inner.yMax -= inset;
                foreach (Button b in card.GetComponentsInChildren<Button>(true))
                {
                    if (b.gameObject == card.gameObject) continue;
                    buttons++;
                    ((RectTransform)b.transform).GetWorldCorners(corners);
                    Vector2 min = cr.InverseTransformPoint(corners[0]), max = cr.InverseTransformPoint(corners[2]);
                    const float tol = 1f;
                    if (min.x < inner.xMin - tol || min.y < inner.yMin - tol || max.x > inner.xMax + tol || max.y > inner.yMax + tol)
                    {
                        bad++;
                        log.AppendLine($"  ! nút \"{b.name}\" tràn khỏi viền thẻ \"{card.name}\" (nút {min.x:0}…{max.x:0} × {min.y:0}…{max.y:0}, lòng {inner.xMin:0}…{inner.xMax:0} × {inner.yMin:0}…{inner.yMax:0})");
                    }
                }
            }
            log.AppendLine($"  · Kiểm tra thẻ Shop: {cards} thẻ, {buttons} nút, {bad} nút tràn viền");
            return bad;
        }
    }
}
