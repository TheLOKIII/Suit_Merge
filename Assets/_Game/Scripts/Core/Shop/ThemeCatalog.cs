using System.Collections.Generic;

namespace SuitMerge.Core.Shop
{
    /// <summary>1 theme trong Bộ sưu tập / Cửa hàng.</summary>
    public sealed class ThemeInfo
    {
        public ThemeInfo(string id, int coinPrice, ShopProduct bundle, bool released)
        {
            Id = id;
            CoinPrice = coinPrice;
            Bundle = bundle;
            Released = released;
        }

        /// <summary>"velvet" · "ink" · "neon" (trùng tên thư mục art Velvet / Ink / Neon).</summary>
        public string Id { get; }
        /// <summary>Giá "Chỉ theme" bằng coin (0 = có sẵn).</summary>
        public int CoinPrice { get; }
        /// <summary>Gói "Theme + quà" bằng tiền thật (null = không có).</summary>
        public ShopProduct Bundle { get; }
        /// <summary>Đã mở bán chưa (false = hiện "Sắp ra mắt").</summary>
        public bool Released { get; }
        public bool IsDefault => CoinPrice == 0;
    }

    /// <summary>
    /// Bước K3 (Figma 06 / 08): 3 theme, giá + gói đúng Figma 06. Bước K3b (30/11): mở bán Thủy Mặc + Midnight Neon
    /// (art màn chơi Codex Đợt 27 / 27b) — mua bằng coin, gói "Theme + quà", hoặc "TRỌN BỘ THEME".
    /// </summary>
    public static class ThemeCatalog
    {
        public const string VelvetId = "velvet";
        public const string InkId = "ink";
        public const string NeonId = "neon";

        public static readonly ThemeInfo Velvet = new ThemeInfo(VelvetId, 0, null, released: true);

        /// <summary>Thủy Mặc: 500 coin, hoặc 49.000₫ kèm 600 coin + Hoàn tác ×3 (lộ trình v2 #6).</summary>
        public static readonly ThemeInfo Ink = new ThemeInfo(InkId, 500,
            new ShopProduct("theme_ink", ProductKind.ThemeBundle, 49000, new ShopReward(600, undo: 3), oneTime: true), released: true);

        /// <summary>Midnight Neon: 700 coin, hoặc 69.000₫ kèm 900 coin + Búa ×2.</summary>
        public static readonly ThemeInfo Neon = new ThemeInfo(NeonId, 700,
            new ShopProduct("theme_neon", ProductKind.ThemeBundle, 69000, new ShopReward(900, hammer: 2), oneTime: true), released: true);

        /// <summary>"TRỌN BỘ THEME": cả hai theme + 1.000 coin + 3 lượt mỗi booster, 99.000₫ (lẻ 118.000₫). Chỉ bán khi chưa có theme nào.</summary>
        public static readonly ShopProduct AllThemes =
            new ShopProduct("theme_all", ProductKind.ThemeBundle, 99000, new ShopReward(1000, 3, 3, 3, 3), 118000, oneTime: true);

        /// <summary>Thứ tự hiển thị: Velvet, Thủy Mặc, Midnight Neon.</summary>
        public static readonly IReadOnlyList<ThemeInfo> All = new[] { Velvet, Ink, Neon };

        public static ThemeInfo ById(string id)
        {
            foreach (ThemeInfo t in All)
                if (t.Id == id) return t;
            return null;
        }

        /// <summary>Bước K3b: gói theme theo mã sản phẩm (theme_ink / theme_neon / theme_all); không phải gói theme → null.</summary>
        public static ShopProduct ProductById(string productId)
        {
            if (productId == AllThemes.Id) return AllThemes;
            foreach (ThemeInfo t in All)
                if (t.Bundle != null && t.Bundle.Id == productId) return t.Bundle;
            return null;
        }

        /// <summary>Bước K3b: các theme 1 gói mở khoá (gói lẻ = 1 theme, trọn bộ = mọi theme phải mua).</summary>
        public static IReadOnlyList<string> ThemesOf(ShopProduct product)
        {
            var ids = new List<string>();
            if (product == null) return ids;
            foreach (ThemeInfo t in All)
                if (!t.IsDefault && (product == AllThemes || t.Bundle == product)) ids.Add(t.Id);
            return ids;
        }

        public static int IndexOf(string id)
        {
            for (int i = 0; i < All.Count; i++)
                if (All[i].Id == id) return i;
            return -1;
        }
    }

    /// <summary>Bước K3: luật sở hữu / dùng theme.</summary>
    public static class ThemeRules
    {
        /// <summary>Theme có sẵn (Velvet) luôn thuộc về người chơi; theme khác phải có trong danh sách đã mua.</summary>
        public static bool IsOwned(string id, ICollection<string> owned)
        {
            ThemeInfo t = ThemeCatalog.ById(id);
            if (t == null) return false;
            return t.IsDefault || (owned != null && owned.Contains(id));
        }

        public static int OwnedCount(ICollection<string> owned)
        {
            int n = 0;
            foreach (ThemeInfo t in ThemeCatalog.All)
                if (IsOwned(t.Id, owned)) n++;
            return n;
        }

        /// <summary>Dùng được khi đã mở bán và đã sở hữu.</summary>
        public static bool CanEquip(string id, ICollection<string> owned)
        {
            ThemeInfo t = ThemeCatalog.ById(id);
            return t != null && t.Released && IsOwned(id, owned);
        }

        /// <summary>Theme thật sự dùng: theme đã lưu nếu dùng được, không thì Velvet.</summary>
        public static string Effective(string saved, ICollection<string> owned) =>
            CanEquip(saved, owned) ? saved : ThemeCatalog.VelvetId;

        /// <summary>Bước K3b: bán được (đã mở bán, chưa có, không phải theme mặc định).</summary>
        public static bool ForSale(string id, ICollection<string> owned)
        {
            ThemeInfo t = ThemeCatalog.ById(id);
            return t != null && t.Released && !t.IsDefault && !IsOwned(id, owned);
        }

        /// <summary>Bước K3b: số coin còn thiếu để mua theme bằng coin (0 = đủ).</summary>
        public static int Shortfall(string id, int coins)
        {
            ThemeInfo t = ThemeCatalog.ById(id);
            return t == null ? 0 : System.Math.Max(0, t.CoinPrice - coins);
        }

        /// <summary>Bước K3b: mua bằng coin — đủ coin + còn bán thì trừ coin, trả true (nơi gọi thêm theme vào danh sách đã có).</summary>
        public static bool TryBuyWithCoins(Wallet wallet, string id, ICollection<string> owned)
        {
            if (wallet == null || !ForSale(id, owned)) return false;
            return ShopRules.TrySpend(wallet, ThemeCatalog.ById(id).CoinPrice);
        }

        /// <summary>Bước K3b: thẻ "TRỌN BỘ THEME" chỉ hiện khi chưa có theme nào phải mua (đã chốt: có 1 theme thì ẩn).</summary>
        public static bool AllThemesForSale(ICollection<string> owned)
        {
            foreach (ThemeInfo t in ThemeCatalog.All)
                if (!t.IsDefault && IsOwned(t.Id, owned)) return false;
            return true;
        }
    }
}
