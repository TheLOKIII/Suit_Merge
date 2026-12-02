using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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
            Current = app;
            List<AppSkin> all = AllSkins(app);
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
            foreach (MonoBehaviour mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                foreach (FieldInfo f in Fields(mb.GetType())) n += SwapField(mb, f, app, all);
            }
            return n;
        }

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

        private static List<AppSkin> AllSkins(AppSkin app)
        {
            var list = new List<AppSkin>();
            ThemeRegistry r = ThemeRegistry.Instance;
            if (r != null && r.skins != null)
                foreach (GameSkin g in r.skins)
                    if (g != null && g.app != null && !list.Contains(g.app)) list.Add(g.app);
            if (app != null && !list.Contains(app)) list.Add(app);
            return list;
        }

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
                        if (f.FieldType == typeof(Sprite) || f.FieldType == typeof(Sprite[]) || f.FieldType == typeof(List<Sprite>)) list.Add(f);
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
