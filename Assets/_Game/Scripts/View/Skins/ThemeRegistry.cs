using System;
using UnityEngine;

namespace SuitMerge.View.Skins
{
    /// <summary>
    /// Bước K3b: danh sách GameSkin của 3 theme, đặt trong Resources để scene nào cũng lấy được (Home đổi nhạc, màn chơi đổi ảnh).
    /// File: ArtV4/Data/Resources/ThemeRegistry.asset (bộ dựng K3b tạo).
    /// </summary>
    [CreateAssetMenu(menuName = "Suit Merge/Theme Registry", fileName = "ThemeRegistry")]
    public class ThemeRegistry : ScriptableObject
    {
        public const string ResourceName = "ThemeRegistry";

        [Tooltip("Velvet đầu tiên (mặc định khi không tìm thấy theme).")]
        public GameSkin[] skins = Array.Empty<GameSkin>();

        private static ThemeRegistry _instance;

        public static ThemeRegistry Instance => _instance != null ? _instance : (_instance = Resources.Load<ThemeRegistry>(ResourceName));

        /// <summary>GameSkin của theme <paramref name="themeId"/>; không có → theme đầu (Velvet); chưa dựng → null.</summary>
        public static GameSkin Get(string themeId)
        {
            ThemeRegistry r = Instance;
            if (r == null || r.skins == null || r.skins.Length == 0) return null;
            foreach (GameSkin s in r.skins)
                if (s != null && s.themeId == themeId) return s;
            return r.skins[0];
        }
    }
}
