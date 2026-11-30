using System;
using System.Collections.Generic;
using SuitMerge.Core.Shop;
using SuitMerge.View.Animation;
using SuitMerge.View.Collection;
using SuitMerge.View.Localization;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Bước K3 (Figma 08 / 15 / 16): tab Bộ sưu tập. Bấm 1 ô → ảnh lớn đổi sang theme đó + popup:
    /// đã có → 15 (DÙNG THEME, hoặc nút xám ĐANG DÙNG nếu đang dùng) · chưa mở bán → "Sắp ra mắt" + ĐÃ HIỂU ·
    /// chưa có (K3b) → 16 XEM Ở SHOP (sang Cửa hàng, cuộn tới mục Theme).
    /// </summary>
    public class CollectionController : MonoBehaviour
    {
        [SerializeField] private CollectionPage page;
        [SerializeField] private ThemeInfoPopup popup;
        [Tooltip("Ảnh lớn 300×540 theo thứ tự Velvet, Thủy Mặc, Midnight Neon (Common/Theme/CommonThemePreview_*).")]
        [SerializeField] private Sprite[] previews;

        private static readonly string[] NameKeys = { "theme.velvet", "theme.ink", "theme.neon" };

        /// <summary>Nút + ở ví (HomeController: sang Cửa hàng, cuộn tới mục Coin).</summary>
        public event Action CoinsClicked;
        /// <summary>"XEM Ở SHOP" (HomeController: sang Cửa hàng, cuộn tới mục Theme).</summary>
        public event Action ShopRequested;

        private int _viewing = -1;

        private void Awake() => popup.HideImmediate();

        private void OnEnable()
        {
            page.TileClicked += OnTile;
            page.CoinsClicked += OnCoins;
            SaveData.Changed += OnSaveChanged;
            Loc.Changed += OnLanguage;
        }

        private void OnDisable()
        {
            page.TileClicked -= OnTile;
            page.CoinsClicked -= OnCoins;
            SaveData.Changed -= OnSaveChanged;
            Loc.Changed -= OnLanguage;
        }

        private void Start() => Refresh(false);

        private void OnCoins() => CoinsClicked?.Invoke();
        private void OnSaveChanged() => Refresh(true);
        private void OnLanguage() => Refresh(false);

        private static string Name(int i) => Loc.Get(NameKeys[i]);

        private void Refresh(bool animate)
        {
            List<string> owned = SaveData.OwnedThemes;
            string equipped = SaveData.EquippedTheme;
            int equippedIndex = Mathf.Max(0, ThemeCatalog.IndexOf(equipped));
            if (_viewing < 0) _viewing = equippedIndex;

            page.SetCoins(SaveData.Coins, animate);
            page.SetOwnedText(Loc.Format("collection.owned", ThemeRules.OwnedCount(owned), ThemeCatalog.All.Count));
            page.SetUsingText(Loc.Format("collection.using", Name(equippedIndex).ToUpperInvariant()));
            for (int i = 0; i < ThemeCatalog.All.Count; i++)
            {
                ThemeInfo t = ThemeCatalog.All[i];
                page.SetTile(i, Name(i), ThemeRules.IsOwned(t.Id, owned), t.Released);
            }
            page.SetPreview(Preview(_viewing));
        }

        private Sprite Preview(int i) => previews != null && i >= 0 && i < previews.Length ? previews[i] : null;

        private void OnTile(int index)
        {
            if (index < 0 || index >= ThemeCatalog.All.Count) return;
            _viewing = index;
            page.SetPreview(Preview(index));

            ThemeInfo t = ThemeCatalog.All[index];
            List<string> owned = SaveData.OwnedThemes;
            string title = Name(index).ToUpperInvariant();

            if (!t.Released)
            {
                popup.Show(title, Preview(index), false, Loc.Get("theme.coming_body"), Loc.Get("btn.got_it"), true, null);
                return;
            }
            if (ThemeRules.IsOwned(t.Id, owned))
            {
                bool inUse = SaveData.EquippedTheme == t.Id;
                popup.Show(title, Preview(index), true, Loc.Get("theme.owned_body"),
                    Loc.Get(inUse ? "theme.in_use" : "btn.use_theme"), !inUse, () => Equip(t.Id));
                return;
            }
            popup.Show(title, Preview(index), false, Loc.Get("theme.not_owned_body"), Loc.Get("btn.view_shop"), true,
                () => ShopRequested?.Invoke());
        }

        private static void Equip(string id)
        {
            SaveData.EquippedTheme = id;
            AudioService.Play(SfxId.ThemeEquip);
            Debug.Log("[Suit Merge] Dùng theme " + id);
        }
    }
}
