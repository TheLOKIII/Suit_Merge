using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SuitMerge.View.Skins
{
    /// <summary>
    /// Bước H (02/12): đổi ảnh toàn app theo theme đang dùng — Loading, Home, Shop, Bộ sưu tập, mọi popup và nút trong màn chơi.
    /// Scene luôn được dựng bằng ảnh Velvet (builder giữ nguyên); khi vào scene / đổi theme, mọi ảnh Velvet có trong AppSkin
    /// được thay bằng ảnh cùng tên của theme:
    ///   · Image.sprite, Button.spriteState (nhấn / tắt…);
    ///   · trường Sprite / Sprite[] / List&lt;Sprite&gt; của component SuitMerge.* (ảnh trạng thái mà code tự gán: tab điều hướng, công tắc…).
    /// Không lưu trạng thái: ảnh đang gắn được quy về Velvet (qua mọi AppSkin) rồi mới đổi sang theme mới → đổi qua lại không lệch.
    /// Ảnh màn chơi (bàn, ô, lá, HUD…) vẫn do GameSkinApplier lo — các ảnh đó không nằm trong AppSkin.
    /// Docs 90 · T1: chữ TMP cũng đổi — material bóng / viền tím (Baloo2 Velvet *) → bản theme, màu chữ tím nhạt / tím đậm → màu theme;
    /// trường Color của component SuitMerge.* (màu chữ code tự gán) cũng đổi theo bảng màu. Chỉ đổi màu có trong bảng (so đúng RGB).
    /// </summary>
    public static class AppSkinSwap
    {
        private static readonly Dictionary<Type, FieldInfo[]> FieldCache = new Dictionary<Type, FieldInfo[]>();

        /// <summary>AppSkin đang áp dụng (null = Velvet).</summary>
        public static AppSkin Current { get; private set; }

        /// <summary>Áp AppSkin của <paramref name="skin"/> (null / Velvet → trả về ảnh Velvet). Trả số ảnh đã đổi.</summary>
        public static int Apply(GameSkin skin) => Apply(skin != null ? skin.app : null);

        public static int Apply(AppSkin app)
        {
            AppSkin previous = Current;
            Current = app;
            List<AppSkin> all = AllSkins(previous, app);
            int n = 0;
            foreach (Image img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Sprite s = Map(img.sprite, app, all);
                if (s != img.sprite) { img.sprite = s; n++; }
            }
            foreach (Selectable sel in Object.FindObjectsByType<Selectable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                SpriteState st = sel.spriteState, nw = st;
                nw.highlightedSprite = Map(st.highlightedSprite, app, all);
                nw.pressedSprite = Map(st.pressedSprite, app, all);
                nw.selectedSprite = Map(st.selectedSprite, app, all);
                nw.disabledSprite = Map(st.disabledSprite, app, all);
                if (!Same(st, nw)) { sel.spriteState = nw; n++; }
            }
            foreach (TMP_Text t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Material m = MapFont(t.fontSharedMaterial, app, all);
                if (m != t.fontSharedMaterial) { t.fontSharedMaterial = m; n++; }
                Color c = MapColor(t.color, app, all);
                if (c != t.color) { t.color = c; n++; }
            }
            foreach (MonoBehaviour mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                foreach (FieldInfo f in Fields(mb.GetType())) n += SwapField(mb, f, app, all);
            }
            return n;
        }

        /// <summary>Docs 124: ảnh / material Velvet mà code gán lúc chạy (sau khi đã áp theme) → bản của theme đang dùng.</summary>
        public static Sprite Themed(Sprite s) => Map(s, Current, AllSkins(null, Current));

        public static Material ThemedFont(Material m) => MapFont(m, Current, AllSkins(null, Current));

        /// <summary>Ảnh <paramref name="s"/> sau khi đổi sang theme <paramref name="app"/>: quy về Velvet trước, rồi tra bảng theme.</summary>
        public static Sprite Map(Sprite s, AppSkin app, List<AppSkin> all)
        {
            if (s == null) return null;
            Sprite velvet = s;
            foreach (AppSkin a in all)
            {
                Sprite v = a.Reverse(s);
                if (v != null) { velvet = v; break; }
            }
            Sprite t = app != null ? app.Lookup(velvet) : null;
            return t != null ? t : velvet;
        }

        /// <summary>Material chữ sau khi đổi sang theme <paramref name="app"/>: quy về material Velvet trước, rồi tra bảng theme.</summary>
        public static Material MapFont(Material m, AppSkin app, List<AppSkin> all)
        {
            if (m == null) return null;
            Material velvet = m;
            foreach (AppSkin a in all)
            {
                Material v = a.ReverseFont(m);
                if (v != null) { velvet = v; break; }
            }
            Material t = app != null ? app.LookupFont(velvet) : null;
            return t != null ? t : velvet;
        }

        /// <summary>Màu chữ sau khi đổi sang theme <paramref name="app"/>: quy về màu Velvet trước, rồi tra bảng theme (giữ alpha).</summary>
        public static Color MapColor(Color c, AppSkin app, List<AppSkin> all)
        {
            Color velvet = c;
            foreach (AppSkin a in all)
                if (a.ReverseColor(c, out Color v)) { velvet = v; break; }
            if (app != null && app.LookupColor(velvet, out Color t)) return t;
            return velvet;
        }

        /// <summary>
        /// Docs 110 · T2: bảng để quy ảnh về Velvet = AppSkin đang áp trước đó (ảnh đang gắn chỉ có thể là Velvet hoặc theme đó)
        /// + AppSkin mới. Không nạp AppSkin của theme thứ ba (trước đây duyệt cả 3 → cả 3 theme nằm trong RAM).
        /// </summary>
        private static List<AppSkin> AllSkins(AppSkin previous, AppSkin app)
        {
            var list = new List<AppSkin>();
            if (previous != null) list.Add(previous);
            if (app != null && !list.Contains(app)) list.Add(app);
            return list;
        }

        /// <summary>Play mode không nạp lại domain → xoá theme đang áp (scene mới luôn dựng bằng ảnh Velvet).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Current = null;

        private static bool Same(SpriteState a, SpriteState b) =>
            a.highlightedSprite == b.highlightedSprite && a.pressedSprite == b.pressedSprite &&
            a.selectedSprite == b.selectedSprite && a.disabledSprite == b.disabledSprite;

        /// <summary>Trường Sprite / Sprite[] / List&lt;Sprite&gt; (public hoặc [SerializeField]) của component trong namespace SuitMerge.</summary>
        private static FieldInfo[] Fields(Type type)
        {
            if (FieldCache.TryGetValue(type, out FieldInfo[] cached)) return cached;
            var list = new List<FieldInfo>();
            if (type.Namespace != null && type.Namespace.StartsWith("SuitMerge", StringComparison.Ordinal))
            {
                for (Type t = type; t != null && t != typeof(MonoBehaviour); t = t.BaseType)
                {
                    foreach (FieldInfo f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    {
                        if (!f.IsPublic && f.GetCustomAttribute<SerializeField>() == null) continue;
                        if (f.FieldType == typeof(Sprite) || f.FieldType == typeof(Sprite[]) || f.FieldType == typeof(List<Sprite>) ||
                            f.FieldType == typeof(Color) || f.FieldType == typeof(Color32)) list.Add(f);
                    }
                }
            }
            FieldInfo[] arr = list.ToArray();
            FieldCache[type] = arr;
            return arr;
        }

        private static int SwapField(MonoBehaviour mb, FieldInfo f, AppSkin app, List<AppSkin> all)
        {
            object v = f.GetValue(mb);
            switch (v)
            {
                case Sprite s:
                {
                    Sprite m = Map(s, app, all);
                    if (m == s) return 0;
                    f.SetValue(mb, m);
                    return 1;
                }
                case Color c:
                {
                    Color m = MapColor(c, app, all);
                    if (m == c) return 0;
                    f.SetValue(mb, m);
                    return 1;
                }
                case Color32 c32:
                {
                    Color32 m = MapColor(c32, app, all);
                    if (m.r == c32.r && m.g == c32.g && m.b == c32.b && m.a == c32.a) return 0;
                    f.SetValue(mb, m);
                    return 1;
                }
                case IList list:
                {
                    int n = 0;
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (!(list[i] is Sprite s)) continue;
                        Sprite m = Map(s, app, all);
                        if (m == s) continue;
                        list[i] = m;
                        n++;
                    }
                    return n;
                }
                default:
                    return 0;
            }
        }
    }
}
