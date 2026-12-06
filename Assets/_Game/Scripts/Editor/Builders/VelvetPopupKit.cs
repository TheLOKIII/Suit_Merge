using System;
using System.Collections.Generic;
using System.IO;
using SuitMerge.View.Animation;
using SuitMerge.View.Localization;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bộ dựng popup Velvet dùng chung cho bước B2–B4 (Figma "Full Asset Velvet", khung 500×1080, toạ độ trên-trái):
    /// nền tối viền · hình minh hoạ 190 phía trên khung · khung 430 (9-slice) · ruy băng tiêu đề · ô lõm · chỉ vàng ·
    /// nút Primary (xanh) / Secondary (tím) / Danger (đỏ) 324 với chữ 24 có bóng cùng màu nút.
    /// Toạ độ con của "Panel" tính từ góc trên-trái khung (giống Figma).
    /// </summary>
    internal static class VelvetPopupKit
    {
        public const string Img = "Assets/_Game/ArtV4/Images/";
        private const string FontPath = "Assets/_Game/Fonts/Baloo2-Bold SDF.asset";
        private const string MatDir = "Assets/_Game/Fonts/Velvet";

        // Figma tokens
        public static readonly Color TextBody = new Color32(0xFF, 0xF3, 0xE0, 0xFF);   // nội dung
        public static readonly Color TextSub = new Color32(0xF4, 0xD9, 0xA0, 0xFF);    // phụ đề vàng nhạt
        public static readonly Color TextLabel = new Color32(0xE8, 0xC6, 0xF0, 0xFF);  // nhãn dòng
        public static readonly Color TextValue = new Color32(0xFF, 0xE0, 0x8A, 0xFF);  // số vàng

        /// <summary>Bước B5: đang chạy gộp "Dựng lại tất cả" → các bước không bật hộp thoại riêng.</summary>
        public static bool Batch;
        /// <summary>Bước B5: bước vừa chạy bị lỗi (menu gộp dừng lại).</summary>
        public static bool LastFailed;

        public enum ButtonKind { Primary, Secondary, Danger }
        /// <summary>Neutral: khung vàng + ruy băng hồng · Lose: khung + ruy băng xám · Win (B3): khung vàng + ruy băng vàng.</summary>
        public enum Mood { Neutral, Lose, Win }

        /// <summary>Bóng chữ tiêu đề (Figma text-shadow 0 2px, 90%): ruy băng vàng / ruy băng xám.</summary>
        public static readonly Color TitleShadowWin = new Color32(0x7A, 0x3A, 0x00, 0xE6);
        public static readonly Color TitleShadowLose = new Color32(0x2A, 0x35, 0x50, 0xE6);

        /// <summary>Khung đặt hình minh hoạ: x 120 (= 155 − 35), cao hơn đỉnh khung 153.</summary>
        public static readonly Rect HeroRect = new Rect(120f, -153f, 190f, 190f);

        private static TMP_FontAsset _font;
        private static readonly Dictionary<ButtonKind, Material> _btnMats = new Dictionary<ButtonKind, Material>();

        public static TMP_FontAsset Font => _font != null ? _font : (_font = Load<TMP_FontAsset>(FontPath));

        public static T Load<T>(string path) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) throw new Exception("Thiếu " + path);
            return a;
        }

        public static Sprite S(string rel) => Load<Sprite>(Img + rel + ".png");

        // ------------------------------------------------------------------ khung popup

        /// <summary>Gốc popup phủ toàn Canvas + nền tối viền (chặn chạm). Bản cũ cùng tên bị xoá (chạy lại = dựng lại).</summary>
        public static RectTransform Root(RectTransform canvas, string name)
        {
            Transform old = canvas.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = NewUI(name, canvas);
            root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            var dim = root.gameObject.AddComponent<Image>();
            dim.sprite = S("Velvet/Popup/PopupDimVignette");
            dim.type = Image.Type.Simple;
            dim.preserveAspect = false;
            dim.raycastTarget = true;
            return root;
        }

        /// <summary>"Panel" (PopupView bật / thu khung này): rộng 430, tâm dọc ở <paramref name="centerY"/> của khung 1080.</summary>
        public static RectTransform Panel(RectTransform root, float height, float centerY, Mood mood, string titleKey, string titleVi)
        {
            var panel = NewUI("Panel", root);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(430f, height);
            panel.anchoredPosition = new Vector2(0f, 540f - centerY);

            var frame = NewUI("Khung", panel);
            frame.anchorMin = Vector2.zero; frame.anchorMax = Vector2.one;
            frame.offsetMin = frame.offsetMax = Vector2.zero;
            var fi = frame.gameObject.AddComponent<Image>();
            fi.sprite = S(mood == Mood.Lose ? "Velvet/Popup/PopupFrame_Lose" : "Velvet/Popup/PopupFrame_Neutral");
            fi.raycastTarget = true;
            Sliced(fi);

            string banner = mood == Mood.Lose ? "Lose" : mood == Mood.Win ? "Win" : "Neutral";
            NewImage("Ruy băng", panel, S("Velvet/Popup/PopupTitleBanner_" + banner), -12, -14, 454, 97, sliced: true);
            // Bản sửa B3: y 8 → −4 — Baloo 2 có khoảng trên dòng lớn nên chữ hoa ở y 8 nằm thấp hơn tâm mặt ruy băng ~12
            var title = NewText("Tiêu đề", panel, titleVi, 36, -4, 358, 51, 32, Color.white);
            StyleTitle(title, mood == Mood.Lose ? TitleShadowLose : mood == Mood.Win ? TitleShadowWin : TitleShadowNeutral, "Title " + mood);
            Localize(title, titleKey);
            return panel;
        }

        /// <summary>Hình minh hoạ nằm SAU khung và ruy băng (Figma: chân hình bị ruy băng che).</summary>
        public static Image Hero(RectTransform panel, string sprite)
        {
            var img = NewImage("Hình minh hoạ", panel, S(sprite), HeroRect.x, HeroRect.y, HeroRect.width, HeroRect.height);
            img.transform.SetAsFirstSibling();
            return img;
        }

        /// <summary>Bước B3: bóng dưới chữ tiêu đề của Panel (material TMP riêng theo màu).</summary>
        public static void TitleShadow(RectTransform panel, Color color, string name)
        {
            var title = panel.Find("Tiêu đề").GetComponent<TextMeshProUGUI>();
            StyleTitle(title, color, name);
        }

        // Bản sửa UI (01/12) — quy tắc: chữ tiêu đề luôn to, căn giữa theo hình chữ thật, có viền tối + đổ bóng (không phẳng)
        public static readonly Color TitleShadowNeutral = new Color32(0x3E, 0x07, 0x5C, 0xFF);

        /// <summary>
        /// Chữ tiêu đề (ruy băng popup, tiêu đề màn): cỡ tự co 26 → 40, căn giữa theo hình chữ (CenterGeoAligned — không lệch
        /// vì khoảng trên dòng của Baloo 2 hay dấu tiếng Việt), viền tối + bóng đổ cùng màu, chữ dày thêm.
        /// </summary>
        public static void StyleTitle(TextMeshProUGUI t, Color shadow, string name, float maxSize = 40f)
        {
            t.enableAutoSizing = true;
            t.fontSizeMin = 26f;
            t.fontSizeMax = maxSize;
            t.fontSize = maxSize;
            t.alignment = TextAlignmentOptions.CenterGeoAligned;
            t.characterSpacing = 1f;
            t.fontSharedMaterial = TitleMat("Baloo2 Velvet Title " + name, shadow);
        }

        private static Material TitleMat(string name, Color c)
        {
            Material m = ShadowMat(name, c, -1.1f, 0.35f);
            m.SetFloat("_FaceDilate", 0.12f);
            m.SetColor("_OutlineColor", c);
            m.SetFloat("_OutlineWidth", 0.16f);
            m.SetFloat("_OutlineSoftness", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        public static Image Inset(Transform parent, float x, float y, float w, float h) =>
            // Bản sửa UI (U5, 01/12): khung sạch Đợt 30 — lõi phẳng, không vệt mờ (thay PopupInsetPanel viền nhoè)
            NewImage("Ô nội dung", parent, S("Velvet/Popup/PopupFieldClean"), x, y, w, h, sliced: true);

        public static Image Divider(Transform parent, float y) =>
            NewImage("Dải ngăn", parent, S("Velvet/Popup/PopupDivider"), 55, y, 320, 21);

        /// <summary>Nút Velvet: ảnh 9-slice Normal / Pressed, chữ 24 trắng có bóng cùng màu nút, nhún khi bấm.</summary>
        public static Button Btn(Transform parent, ButtonKind kind, float x, float y, float w, float h, string key, string vi)
        {
            string name = kind == ButtonKind.Primary ? "ButtonPrimary" : kind == ButtonKind.Secondary ? "ButtonSecondary" : "ButtonDanger";
            var img = NewImage("Nút " + vi, parent, S("Velvet/Button/" + name + "_Normal"), x, y, w, h, sliced: true);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var st = btn.spriteState;
            st.pressedSprite = S("Velvet/Button/" + name + "_Pressed");
            st.disabledSprite = S("Velvet/Button/" + name + "_Disabled");
            btn.spriteState = st;
            img.gameObject.AddComponent<ButtonPress>();
            CenterPivot(img.rectTransform); // bản sửa B3: nhún quanh tâm nút, không lệch về góc trên-trái

            // Chữ: canh giữa phần thân (đế dày 8 phía dưới)
            var label = NewUI("Chữ", img.transform);
            label.anchorMin = Vector2.zero; label.anchorMax = Vector2.one;
            label.offsetMin = new Vector2(10f, 6f);
            label.offsetMax = new Vector2(-10f, 0f);
            var t = label.gameObject.AddComponent<TextMeshProUGUI>();
            Style(t, 24f, Color.white);
            t.text = vi;
            t.characterSpacing = 2f;
            t.fontSharedMaterial = ButtonMat(kind);
            Localize(t, key);
            return btn;
        }

        // ------------------------------------------------------------------ chữ / ảnh / bố cục

        public static RectTransform NewUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>Đặt rect theo toạ độ trên-trái trong cha (cha = Panel → toạ độ trong khung popup như Figma).</summary>
        public static RectTransform Place(Transform t, float x, float y, float w, float h)
        {
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
            return rt;
        }

        /// <summary>Đổi tâm xoay về giữa mà không xê dịch hình (để nảy / xoay quanh tâm).</summary>
        public static void CenterPivot(RectTransform rt)
        {
            Vector2 size = rt.sizeDelta;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition += new Vector2(size.x / 2f, -size.y / 2f);
        }

        public static Image NewImage(string name, Transform parent, Sprite sprite, float x, float y, float w, float h, bool sliced = false)
        {
            var rt = Place(NewUI(name, parent), x, y, w, h);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            img.type = Image.Type.Simple;
            img.preserveAspect = !sliced;
            return sliced ? Sliced(img) : img;
        }

        /// <summary>Ảnh xuất @2x (PPU 200) → viền 9-slice hiện đúng 1/2 số px trên canvas 100 px/unit.</summary>
        public static Image Sliced(Image img)
        {
            img.type = Image.Type.Sliced;
            img.preserveAspect = false;
            if (img.sprite != null) img.pixelsPerUnitMultiplier = SliceMultiplier(img.sprite, img.rectTransform.sizeDelta);
            return img;
        }

        /// <summary>
        /// Bản sửa UI (01/12) — ảnh 9-slice không bao giờ bị bóp méo:
        /// · Ảnh thường: viền hiện 1/2 số px (@2x) nhưng nếu tổng viền lớn hơn ô thì thu viền theo tỉ lệ (góc nhỏ lại, giữ dáng).
        /// · Nút (Button* / UIButton*): mọi màu cùng bán kính góc như nút tím CHƠI LẠI (20 đơn vị ở nút cao 64),
        ///   nút thấp hơn 64 thu góc theo chiều cao → nút nhỏ (ĐỔI, nút giá…) vẫn đúng dáng chữ nhật bo góc.
        /// </summary>
        public static float SliceMultiplier(Sprite sprite, Vector2 size)
        {
            Vector4 b = sprite.border; // x trái · y dưới · z phải · w trên (px)
            float scale = 0.5f;        // đơn vị canvas / px ảnh
            string n = sprite.name;
            if (n.StartsWith("Button") || n.StartsWith("UIButton"))
            {
                float radiusPx = n.Contains("Secondary") ? 40f : n.Contains("PlayXL") ? 56f : 48f;
                float corner = 20f * Mathf.Min(1f, size.y / 64f);
                scale = corner / radiusPx;
            }
            if (size.y > 0f && b.y + b.w > 0f) scale = Mathf.Min(scale, size.y * 0.98f / (b.y + b.w));
            if (size.x > 0f && b.x + b.z > 0f) scale = Mathf.Min(scale, size.x * 0.98f / (b.x + b.z));
            // canvas 100 px/unit: kích thước hiện = px × 100 / (ppu × mult)  →  mult = 100 / (ppu × scale)
            return 100f / (sprite.pixelsPerUnit * Mathf.Max(scale, 0.05f));
        }

        public static TextMeshProUGUI NewText(string name, Transform parent, string text, float x, float y, float w, float h, float size, Color color)
        {
            var rt = Place(NewUI(name, parent), x, y, w, h);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            Style(t, size, color);
            t.text = text;
            return t;
        }

        public static void Style(TextMeshProUGUI t, float size, Color color)
        {
            t.font = Font;
            t.fontSize = size;
            t.enableAutoSizing = false;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
        }

        /// <summary>Chữ nhiều dòng (xuống dòng theo bề rộng hộp), căn giữa cả 2 chiều.</summary>
        public static TextMeshProUGUI Wrap(TextMeshProUGUI t)
        {
            t.textWrappingMode = TextWrappingModes.Normal;
            t.alignment = TextAlignmentOptions.Center;
            t.lineSpacing = -8f;
            return t;
        }

        public static void Localize(TMP_Text t, string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            var loc = t.gameObject.AddComponent<LocalizedLabel>();
            var so = new SerializedObject(loc);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Material chữ nút: bóng phía dưới cùng màu đế nút (Figma text-shadow 0 2px, 90%).</summary>
        private static Material ButtonMat(ButtonKind kind)
        {
            if (_btnMats.TryGetValue(kind, out var cached) && cached != null) return cached;
            Color c = kind == ButtonKind.Primary ? new Color32(0x0C, 0x45, 0x18, 0xE6)
                    : kind == ButtonKind.Secondary ? new Color32(0x2B, 0x0F, 0x60, 0xE6)
                    : new Color32(0x56, 0x08, 0x0D, 0xE6);
            var m = ShadowMat("Baloo2 Velvet Button " + kind, c);
            _btnMats[kind] = m;
            return m;
        }

        /// <summary>
        /// Bản sửa B4: chữ nút NHỎ (vd "TIẾNG VIỆT ›" cao 46) — bóng tím đậm, lệch nhiều hơn, không loang vào nét chữ
        /// (bóng của nút lớn ở cỡ 17 bị nhoè, chữ lẫn vào nền nút tím nhạt).
        /// </summary>
        public static void SmallButtonLabel(TextMeshProUGUI label, float size)
        {
            label.fontSize = size;
            label.characterSpacing = 0f;
            label.color = Color.white;
            label.fontSharedMaterial = ShadowMat("Baloo2 Velvet Button Small", new Color32(0x2B, 0x0F, 0x60, 0xFF), -1f, 0.05f);
        }

        /// <summary>Bước K1: chữ có bóng dưới cùng màu chỉ định (Figma text-shadow 0 2px) — dùng chung material theo tên.</summary>
        public static void TextShadow(TMP_Text t, string name, Color c) => t.fontSharedMaterial = ShadowMat("Baloo2 Velvet " + name, c);

        /// <summary>Docs 124: material bóng chữ theo tên (cùng file với <see cref="TextShadow"/>) — để gán vào trường Material[] của view.</summary>
        public static Material NamedShadow(string name, Color c) => ShadowMat("Baloo2 Velvet " + name, c);

        /// <summary>Docs 124: bóng chữ trên nút đỏ (= "Button Danger" của nút Danger) và nút tím RẤT KHÓ.</summary>
        public static readonly Color ShadowDanger = new Color32(0x56, 0x08, 0x0D, 0xE6);
        public static readonly Color ShadowVeryHard = new Color32(0x36, 0x0A, 0x5A, 0xE6);

        /// <summary>
        /// Bước K2: material chữ viền (Figma stroke 2–3 px) + bóng dưới (Figma drop shadow 0 2px) — chữ trong Cửa hàng.
        /// Tạo 1 lần trong Fonts/Velvet theo tên, chạy lại thì cập nhật màu.
        /// </summary>
        public static Material OutlineMat(string name, Color outline, float width, Color shadow)
        {
            Material m = ShadowMat("Baloo2 Velvet " + name, shadow, -0.9f, 0.3f);
            m.EnableKeyword("OUTLINE_ON");
            m.SetColor("_OutlineColor", outline);
            m.SetFloat("_OutlineWidth", width);
            m.SetFloat("_FaceDilate", width * 0.5f);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>Material chữ có bóng dưới (underlay) — tạo 1 lần trong Fonts/Velvet, chạy lại thì cập nhật màu.</summary>
        private static Material ShadowMat(string name, Color c, float offsetY = -0.6f, float dilate = 0.15f)
        {
            Directory.CreateDirectory(MatDir);
            string path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Font.material) { name = name };
                AssetDatabase.CreateAsset(m, path);
            }
            m.EnableKeyword("UNDERLAY_ON");
            m.SetColor("_UnderlayColor", c);
            m.SetFloat("_UnderlayOffsetX", 0f);
            m.SetFloat("_UnderlayOffsetY", offsetY);
            m.SetFloat("_UnderlayDilate", dilate);
            m.SetFloat("_UnderlaySoftness", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        // ------------------------------------------------------------------ SerializedObject

        private static SerializedProperty Prop(SerializedObject so, string name)
        {
            var p = so.FindProperty(name);
            if (p == null) throw new Exception($"Không có trường \"{name}\" trong {so.targetObject.GetType().Name}");
            return p;
        }

        public static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetFloat(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetBool(Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Trường enum: đặt theo giá trị số (vd GoalItemView.Style.Row).</summary>
        public static void SetEnum(Object target, string field, int value)
        {
            var so = new SerializedObject(target);
            Prop(so, field).intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Mảng tham chiếu component (vd RectTransform[]).</summary>
        public static void SetRefs(Object target, string field, IList<Object> items)
        {
            var so = new SerializedObject(target);
            var p = Prop(so, field);
            p.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(Object target, string field, IList<GameObject> items)
        {
            var so = new SerializedObject(target);
            var p = Prop(so, field);
            p.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
