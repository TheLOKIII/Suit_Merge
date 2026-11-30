using SuitMerge.App;
using SuitMerge.Core.Shop;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước K3b: menu thử theme (lưu trong PlayerPrefs — dùng được cả khi đang Play ở Home).
    /// Xoá theme đã mua để thử lại luồng mua; coi như đã mua; chọn theme đang dùng để vào màn chơi xem ngay.
    /// </summary>
    public static class ThemeDevMenu
    {
        private const string Root = "Suit Merge/Theme (thử)/";

        [MenuItem(Root + "Xoá theme đã mua (về Velvet)", priority = 1)]
        private static void Reset()
        {
            SaveData.ResetThemes();
            Debug.Log("[Suit Merge] Theme: đã xoá theme đã mua, đang dùng Velvet.");
        }

        [MenuItem(Root + "Coi như đã mua Thủy Mặc + Midnight Neon", priority = 2)]
        private static void OwnAll()
        {
            SaveData.AddOwnedTheme(ThemeCatalog.InkId);
            SaveData.AddOwnedTheme(ThemeCatalog.NeonId);
            Debug.Log("[Suit Merge] Theme: đã có Thủy Mặc + Midnight Neon.");
        }

        [MenuItem(Root + "Dùng Velvet Night", priority = 20)]
        private static void UseVelvet() => Use(ThemeCatalog.VelvetId);

        [MenuItem(Root + "Dùng Thủy Mặc (tự mua nếu chưa có)", priority = 21)]
        private static void UseInk() => Use(ThemeCatalog.InkId);

        [MenuItem(Root + "Dùng Midnight Neon (tự mua nếu chưa có)", priority = 22)]
        private static void UseNeon() => Use(ThemeCatalog.NeonId);

        private static void Use(string id)
        {
            SaveData.AddOwnedTheme(id);
            if (EditorApplication.isPlaying) ThemeService.Equip(id);
            else SaveData.EquippedTheme = id;
            Debug.Log($"[Suit Merge] Theme: đang dùng {SaveData.EquippedTheme} — vào màn chơi để xem.");
        }
    }
}
