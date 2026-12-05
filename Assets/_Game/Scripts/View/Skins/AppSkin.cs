using System;
using System.Collections.Generic;
using UnityEngine;

namespace SuitMerge.View.Skins
{
    /// <summary>
    /// Bước H (02/12): bảng đổi ảnh toàn app cho một theme — mỗi cặp là ảnh Velvet (bản gốc trong scene) và ảnh của theme
    /// (cùng tên, cùng kích thước, cùng 9-slice; ArtV4/Images/&lt;Theme&gt;/&lt;Nhóm&gt;/&lt;Tên&gt;.png).
    /// Velvet không có AppSkin (null = giữ nguyên). Bộ dựng K3b tạo ArtV4/Data/&lt;Theme&gt;/AppSkin.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Suit Merge/App Skin", fileName = "AppSkin")]
    public class AppSkin : ScriptableObject
    {
        [Tooltip("Ảnh Velvet đang gắn trong scene (Home, Shop, popup, Loading, nút…).")]
        public Sprite[] velvet = Array.Empty<Sprite>();
        [Tooltip("Ảnh theme thay cho phần tử cùng chỉ số của 'velvet'.")]
        public Sprite[] themed = Array.Empty<Sprite>();

        [Header("Chữ theo theme (Docs 90 · T1)")]
        [Tooltip("Material chữ Velvet (Fonts/Velvet/Baloo2 Velvet *) — bóng / viền tím.")]
        public Material[] velvetFonts = Array.Empty<Material>();
        [Tooltip("Bản của theme (Fonts/<Theme>/…): cùng thông số, bóng / viền đổi màu theo theme.")]
        public Material[] themedFonts = Array.Empty<Material>();
        [Tooltip("Màu chữ tím Velvet (chữ phụ tím nhạt, chữ tím đậm) — so đúng RGB, giữ alpha.")]
        public Color32[] velvetColors = Array.Empty<Color32>();
        [Tooltip("Màu thay cho phần tử cùng chỉ số của 'velvetColors' (mỗi màu khác nhau để quy ngược được).")]
        public Color32[] themedColors = Array.Empty<Color32>();

        [NonSerialized] private Dictionary<Sprite, Sprite> _map, _back;
        [NonSerialized] private Dictionary<Material, Material> _fontMap, _fontBack;
        [NonSerialized] private Dictionary<int, Color32> _colorMap, _colorBack;

        public int Count => Math.Min(velvet?.Length ?? 0, themed?.Length ?? 0);

        private void Build()
        {
            if (_map != null) return;
            _map = new Dictionary<Sprite, Sprite>();
            _back = new Dictionary<Sprite, Sprite>();
            for (int i = 0; i < Count; i++)
            {
                if (velvet[i] == null || themed[i] == null) continue;
                _map[velvet[i]] = themed[i];
                _back[themed[i]] = velvet[i];
            }
        }

        /// <summary>Ảnh theme cho <paramref name="velvetSprite"/>; không có trong bảng → null.</summary>
        public Sprite Lookup(Sprite velvetSprite)
        {
            if (velvetSprite == null) return null;
            Build();
            return _map.TryGetValue(velvetSprite, out Sprite s) ? s : null;
        }

        /// <summary>Ảnh Velvet gốc của <paramref name="themedSprite"/> (ảnh theme này); không phải ảnh của theme → null.</summary>
        public Sprite Reverse(Sprite themedSprite)
        {
            if (themedSprite == null) return null;
            Build();
            return _back.TryGetValue(themedSprite, out Sprite s) ? s : null;
        }

        /// <summary>Khoá màu chỉ theo RGB (alpha giữ nguyên khi đổi).</summary>
        public static int Rgb(Color c)
        {
            Color32 k = c;
            return (k.r << 16) | (k.g << 8) | k.b;
        }

        private void BuildText()
        {
            if (_fontMap != null) return;
            _fontMap = new Dictionary<Material, Material>();
            _fontBack = new Dictionary<Material, Material>();
            int nf = Math.Min(velvetFonts?.Length ?? 0, themedFonts?.Length ?? 0);
            for (int i = 0; i < nf; i++)
            {
                if (velvetFonts[i] == null || themedFonts[i] == null) continue;
                _fontMap[velvetFonts[i]] = themedFonts[i];
                _fontBack[themedFonts[i]] = velvetFonts[i];
            }
            _colorMap = new Dictionary<int, Color32>();
            _colorBack = new Dictionary<int, Color32>();
            int nc = Math.Min(velvetColors?.Length ?? 0, themedColors?.Length ?? 0);
            for (int i = 0; i < nc; i++)
            {
                _colorMap[Rgb(velvetColors[i])] = themedColors[i];
                _colorBack[Rgb(themedColors[i])] = velvetColors[i];
            }
        }

        /// <summary>Material chữ của theme cho material Velvet <paramref name="velvetMat"/>; không có → null.</summary>
        public Material LookupFont(Material velvetMat)
        {
            if (velvetMat == null) return null;
            BuildText();
            return _fontMap.TryGetValue(velvetMat, out Material m) ? m : null;
        }

        /// <summary>Material Velvet gốc của material theme <paramref name="themedMat"/>; không phải của theme này → null.</summary>
        public Material ReverseFont(Material themedMat)
        {
            if (themedMat == null) return null;
            BuildText();
            return _fontBack.TryGetValue(themedMat, out Material m) ? m : null;
        }

        /// <summary>Màu theme cho màu Velvet <paramref name="velvet"/> (giữ alpha); không có trong bảng → false.</summary>
        public bool LookupColor(Color velvet, out Color themed)
        {
            BuildText();
            themed = velvet;
            if (!_colorMap.TryGetValue(Rgb(velvet), out Color32 c)) return false;
            themed = WithAlpha(c, velvet.a);
            return true;
        }

        /// <summary>Màu Velvet gốc của màu theme <paramref name="themedColor"/> (giữ alpha); không phải màu của theme này → false.</summary>
        public bool ReverseColor(Color themedColor, out Color velvet)
        {
            BuildText();
            velvet = themedColor;
            if (!_colorBack.TryGetValue(Rgb(themedColor), out Color32 c)) return false;
            velvet = WithAlpha(c, themedColor.a);
            return true;
        }

        private static Color WithAlpha(Color32 c, float a) => new Color(c.r / 255f, c.g / 255f, c.b / 255f, a);

        private void OnValidate()
        {
            _map = _back = null;
            _fontMap = _fontBack = null;
            _colorMap = _colorBack = null;
        }
    }
}
