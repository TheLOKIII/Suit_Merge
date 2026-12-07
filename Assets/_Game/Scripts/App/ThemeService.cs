using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Skins;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước K3b: dùng / mua theme — lưu (SaveData) và đổi nhạc + âm ngay (âm thanh theo theme ở mọi màn, đã chốt).
    /// Ảnh màn chơi đổi khi vào màn chơi (GameSkinApplier).
    /// </summary>
    public static class ThemeService
    {
        /// <summary>Dùng theme <paramref name="id"/> (đã có): lưu, đổi bảng âm, chuyển nhạc, phát âm "đổi theme".</summary>
        public static void Equip(string id)
        {
            SaveData.EquippedTheme = id;
            GameSkin skin = ThemeRegistry.Get(SaveData.EquippedTheme);
            if (skin != null && skin.audio != null && AudioService.Theme != skin.audio)
            {
                AudioService.Theme = skin.audio;
                AudioService.PlayMusic();
            }
            AppSkinSwap.Apply(skin); // bước H: đổi ảnh toàn app ngay khi bấm DÙNG THEME
            AudioService.Play(SfxId.ThemeEquip);
            AnalyticsService.SetThemeContext(SaveData.EquippedTheme);
            AnalyticsService.LogThemeEquip(SaveData.EquippedTheme);
            Debug.Log($"[Suit Merge] Dùng theme {SaveData.EquippedTheme}");
            ThemeMemoryLog.ReleaseAndLog("sau khi đổi theme"); // Docs 110 · T2.4: nhả ảnh + âm theme cũ
        }

        /// <summary>Thêm các theme <paramref name="product"/> mở khoá (gói theme lẻ / trọn bộ) vào danh sách đã có.</summary>
        public static void Unlock(ShopProduct product)
        {
            foreach (string id in ThemeCatalog.ThemesOf(product)) SaveData.AddOwnedTheme(id);
        }
    }
}
