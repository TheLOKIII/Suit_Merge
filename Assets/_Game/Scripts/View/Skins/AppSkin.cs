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

        [NonSerialized] private Dictionary<Sprite, Sprite> _map, _back;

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

        private void OnValidate() => _map = _back = null;
    }
}
