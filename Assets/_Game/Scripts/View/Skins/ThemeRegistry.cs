using System;
using UnityEngine;

namespace SuitMerge.View.Skins
{
    /// <summary>
    /// Bước K3b: danh sách theme, đặt trong Resources để scene nào cũng lấy được (Home đổi nhạc, màn chơi đổi ảnh).
    /// File: Data/Themes/Resources/ThemeRegistry.asset (bộ dựng K3b tạo).
    /// Docs 110 · T2 (05/12): registry chỉ giữ TÊN theme, không trỏ thẳng GameSkin — trước đây trỏ thẳng nên vừa mở game Unity
    /// nạp cả 3 theme (ảnh + âm) vào RAM. Giờ GameSkin nằm ở Resources/Skins/&lt;id&gt;.asset, nạp khi cần và chỉ giữ theme
    /// đang dùng; theme cũ được nhả khi đổi (<see cref="ReleaseUnused"/>).
    /// </summary>
    [CreateAssetMenu(menuName = "Suit Merge/Theme Registry", fileName = "ThemeRegistry")]
    public class ThemeRegistry : ScriptableObject
    {
        public const string ResourceName = "ThemeRegistry";
        /// <summary>Thư mục trong Resources chứa GameSkin: Resources/Skins/velvet.asset…</summary>
        public const string SkinFolder = "Skins/";

        [Tooltip("Mã theme theo thứ tự; theme đầu (velvet) là mặc định khi không tìm thấy.")]
        public string[] themeIds = { "velvet", "ink", "neon" };

        private static ThemeRegistry _instance;
        private static GameSkin _current;

        public static ThemeRegistry Instance => _instance != null ? _instance : (_instance = Resources.Load<ThemeRegistry>(ResourceName));

        /// <summary>Theme đang nạp (null = chưa nạp theme nào).</summary>
        public static GameSkin Current => _current;

        /// <summary>
        /// GameSkin của theme <paramref name="themeId"/> (nạp từ Resources nếu chưa nạp); không có → theme đầu (Velvet);
        /// chưa dựng → null. Chỉ giữ 1 theme: nạp theme khác thì theme cũ hết được trỏ tới, <see cref="ReleaseUnused"/> nhả RAM.
        /// </summary>
        public static GameSkin Get(string themeId)
        {
            ThemeRegistry r = Instance;
            if (r == null || r.themeIds == null || r.themeIds.Length == 0) return null;
            string id = Array.IndexOf(r.themeIds, themeId) >= 0 ? themeId : r.themeIds[0];
            if (_current != null && _current.themeId == id) return _current;
            GameSkin skin = Resources.Load<GameSkin>(SkinFolder + id);
            if (skin == null && id != r.themeIds[0]) skin = Resources.Load<GameSkin>(SkinFolder + r.themeIds[0]);
            if (skin != null) _current = skin;
            return skin;
        }

        /// <summary>Nhả ảnh / âm không còn ai trỏ tới (theme vừa thay). Gọi sau khi đã áp theme mới.</summary>
        public static AsyncOperation ReleaseUnused() => Resources.UnloadUnusedAssets();

        /// <summary>Play mode không nạp lại domain (Enter Play Mode Options) → xoá bộ đệm tĩnh mỗi lần vào Play.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
            _current = null;
        }
    }
}
