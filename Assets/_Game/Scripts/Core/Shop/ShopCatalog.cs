using System.Collections.Generic;
using SuitMerge.Core.Level;

namespace SuitMerge.Core.Shop
{
    /// <summary>Loại gói mua bằng tiền thật (bước K2, thanh toán giả lập).</summary>
    public enum ProductKind
    {
        Starter,
        NoAds,
        Combo,
        Coins,
        /// <summary>Bước K3: gói "Theme + quà" / "Trọn bộ theme" (mở bán ở K3b).</summary>
        ThemeBundle
    }

    /// <summary>Phần thưởng của 1 gói: coin + số lượt từng booster (theo thứ tự <see cref="BoosterType"/>).</summary>
    public sealed class ShopReward
    {
        private readonly int[] _boosters;

        public ShopReward(int coins, int undo = 0, int swap = 0, int hammer = 0, int joker = 0)
        {
            Coins = coins;
            _boosters = new[] { undo, swap, hammer, joker };
        }

        public int Coins { get; }

        public int Booster(BoosterType type)
        {
            int i = (int)type;
            return i >= 0 && i < _boosters.Length ? _boosters[i] : 0;
        }

        /// <summary>Số ô vật phẩm cần hiện (coin nếu có + mỗi loại booster có lượt).</summary>
        public int ItemCount
        {
            get
            {
                int n = Coins > 0 ? 1 : 0;
                foreach (int b in _boosters)
                    if (b > 0) n++;
                return n;
            }
        }
    }

    /// <summary>1 gói trong Cửa hàng (giá VNĐ hiển thị; mua qua cửa hàng giả lập).</summary>
    public sealed class ShopProduct
    {
        public ShopProduct(string id, ProductKind kind, int priceVnd, ShopReward reward, int fullPriceVnd = 0, bool oneTime = false)
        {
            Id = id;
            Kind = kind;
            PriceVnd = priceVnd;
            Reward = reward;
            FullPriceVnd = fullPriceVnd;
            OneTime = oneTime;
        }

        public string Id { get; }
        public ProductKind Kind { get; }
        public int PriceVnd { get; }
        /// <summary>Giá gốc bị gạch (0 = không có).</summary>
        public int FullPriceVnd { get; }
        public ShopReward Reward { get; }
        /// <summary>Chỉ mua được 1 lần (Gói khởi đầu, Gỡ quảng cáo).</summary>
        public bool OneTime { get; }
    }

    /// <summary>
    /// Bước K2 (30/11): danh mục Cửa hàng lấy đúng số liệu Figma 49 / 50 / 07 / 51 (trang "Full Asset Velvet").
    /// Mục Theme (Figma 06) để sang bước K3.
    /// </summary>
    public static class ShopCatalog
    {
        /// <summary>Gói khởi đầu mở sau khi thắng level này (sau khi hoàn thành 10 màn làm quen).</summary>
        public const int StarterAfterLevel = 10;
        /// <summary>Thời gian mua gói khởi đầu tính từ lần đầu hiện.</summary>
        public const int StarterHours = 48;
        public const int DailyGiftCoins = 50;
        public const int AdGiftCoins = 30;
        public const int AdGiftsPerDay = 3;

        public static readonly ShopProduct Starter =
            new ShopProduct("starter", ProductKind.Starter, 22000, new ShopReward(500, 3, 1, 1, 1), 109000, oneTime: true);

        public static readonly ShopProduct NoAds =
            new ShopProduct("no_ads", ProductKind.NoAds, 49000, new ShopReward(300), oneTime: true);

        /// <summary>Combo: Mini · Sức mạnh · Siêu cấp (Phổ biến) · Huyền thoại (Tốt nhất).</summary>
        public static readonly IReadOnlyList<ShopProduct> Combos = new[]
        {
            new ShopProduct("combo_mini", ProductKind.Combo, 49000, new ShopReward(1000, 2, 1, 1, 1)),
            new ShopProduct("combo_power", ProductKind.Combo, 99000, new ShopReward(2500, 3, 2, 2, 2)),
            new ShopProduct("combo_super", ProductKind.Combo, 199000, new ShopReward(6000, 6, 5, 5, 5)),
            new ShopProduct("combo_legend", ProductKind.Combo, 499000, new ShopReward(15000, 15, 12, 12, 12)),
        };

        /// <summary>6 gói coin (nhãn thưởng thêm +8% … +41% chỉ để hiển thị).</summary>
        public static readonly IReadOnlyList<ShopProduct> CoinPacks = new[]
        {
            new ShopProduct("coins_500", ProductKind.Coins, 22000, new ShopReward(500)),
            new ShopProduct("coins_1200", ProductKind.Coins, 49000, new ShopReward(1200)),
            new ShopProduct("coins_2600", ProductKind.Coins, 99000, new ShopReward(2600)),
            new ShopProduct("coins_5500", ProductKind.Coins, 199000, new ShopReward(5500)),
            new ShopProduct("coins_12000", ProductKind.Coins, 399000, new ShopReward(12000)),
            new ShopProduct("coins_32000", ProductKind.Coins, 999000, new ShopReward(32000)),
        };

        /// <summary>Nhãn góc gói coin theo thứ tự (rỗng = không có nhãn).</summary>
        public static readonly IReadOnlyList<string> CoinPackTags = new[] { "", "+8%", "+16%", "+22%", "+32%", "+41%" };

        public static IEnumerable<ShopProduct> All
        {
            get
            {
                yield return Starter;
                yield return NoAds;
                foreach (ShopProduct p in Combos) yield return p;
                foreach (ShopProduct p in CoinPacks) yield return p;
            }
        }

        public static ShopProduct ById(string id)
        {
            foreach (ShopProduct p in All)
                if (p.Id == id) return p;
            return null;
        }

        /// <summary>Giá 1 lượt booster bằng coin (Figma 07 / 18; Joker 150 theo spec 9 — chốt ở bước D2).</summary>
        public static int BoosterPrice(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.Undo: return 60;
                case BoosterType.Swap: return 80;
                case BoosterType.Hammer: return 120;
                default: return 150;
            }
        }

        /// <summary>Level mở booster (spec 12.3): Undo 4, Swap 12, Hammer 18, Joker 23.</summary>
        public static int BoosterUnlockLevel(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.Undo: return 4;
                case BoosterType.Swap: return 12;
                case BoosterType.Hammer: return 18;
                default: return 23;
            }
        }
    }
}
