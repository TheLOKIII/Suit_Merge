using System;
using SuitMerge.Core.Level;
using SuitMerge.Core.Session;

namespace SuitMerge.Core.Shop
{
    /// <summary>Bước D2: ván đang chơi thuộc loại nào (quyết định mở booster).</summary>
    public enum BoosterContext
    {
        /// <summary>Level: booster mở theo số màn (L4 / L12 / L18 / L23).</summary>
        Level,
        /// <summary>Vô tận: mở cả 4 (quyết định 30/11).</summary>
        Endless,
        /// <summary>Chơi thử theme: không dùng booster (quyết định 30/11).</summary>
        Trial
    }

    /// <summary>Bước D2: bấm 1 ô booster thì làm gì.</summary>
    public enum BoosterTapAction
    {
        /// <summary>Ô khoá → rung + bong bóng "Mở ở Màn X" / "Không dùng booster khi chơi thử".</summary>
        Locked,
        /// <summary>Luật không cho dùng lúc này → popup 27 CHƯA DÙNG ĐƯỢC (không trừ lượt).</summary>
        Denied,
        /// <summary>Còn lượt → dùng ngay, trừ 1.</summary>
        Use,
        /// <summary>Hết lượt nhưng dùng được → popup 26 "MUA 1 LƯỢT".</summary>
        OfferBuy
    }

    /// <summary>Bước D2: trạng thái hiển thị của 1 ô booster.</summary>
    public enum BoosterTileState
    {
        Locked,
        /// <summary>Dùng được (còn lượt hoặc hết lượt — huy hiệu hiện 0).</summary>
        Normal,
        /// <summary>Đã mở nhưng lúc này luật chưa cho dùng (vẫn bấm được để xem lý do).</summary>
        Dim
    }

    /// <summary>
    /// Bước D2 — luật thanh booster trong màn chơi (không phụ thuộc Unity): mở khoá theo màn / chế độ, bấm ô thì làm gì,
    /// trừ lượt, mua 1 lượt bằng coin (giá <see cref="ShopCatalog.BoosterPrice"/>).
    /// </summary>
    public static class BoosterRules
    {
        public static bool IsUnlocked(BoosterType type, BoosterContext context, int levelId)
        {
            switch (context)
            {
                case BoosterContext.Endless: return true;
                case BoosterContext.Trial: return false;
                default: return levelId >= ShopCatalog.BoosterUnlockLevel(type);
            }
        }

        /// <summary>Thứ tự quyết định: khoá → luật chặn (popup 27, kể cả khi hết lượt) → còn lượt thì dùng → hết lượt thì mời mua.</summary>
        public static BoosterTapAction OnTap(bool unlocked, BoosterDenyReason deny, int count)
        {
            if (!unlocked) return BoosterTapAction.Locked;
            if (deny != BoosterDenyReason.None) return BoosterTapAction.Denied;
            return count > 0 ? BoosterTapAction.Use : BoosterTapAction.OfferBuy;
        }

        public static BoosterTileState TileState(bool unlocked, BoosterDenyReason deny)
        {
            if (!unlocked) return BoosterTileState.Locked;
            return deny == BoosterDenyReason.None ? BoosterTileState.Normal : BoosterTileState.Dim;
        }

        /// <summary>Trừ 1 lượt. Trả false (không đổi gì) nếu đang 0.</summary>
        public static bool TryConsume(Wallet wallet, BoosterType type)
        {
            if (wallet == null || wallet.Booster(type) <= 0) return false;
            wallet.SetBooster(type, wallet.Booster(type) - 1);
            return true;
        }

        /// <summary>Mua 1 lượt bằng coin (popup 26): trừ giá, +1 lượt. Trả false (không đổi gì) nếu thiếu coin.</summary>
        public static bool TryBuyOne(Wallet wallet, BoosterType type)
        {
            if (!ShopRules.TrySpend(wallet, ShopCatalog.BoosterPrice(type))) return false;
            wallet.SetBooster(type, wallet.Booster(type) + 1);
            return true;
        }

        // ------------------------------------------------------------------ Bước D3: mở khoá booster (Figma 28)

        /// <summary>
        /// Quà khi mở khoá lần đầu (quyết định 30/11): Hoàn tác ×3 (spec: L4 tặng 3), Đổi lá ×1 (Figma 28).
        /// Búa / Joker: tạm ×1 — chốt ở bước D4.
        /// </summary>
        public static int UnlockGift(BoosterType type) => type == BoosterType.Undo ? 3 : 1;

        /// <summary>
        /// Vào level <paramref name="levelId"/>: có hiện popup MỞ KHÓA + tặng quà booster này không. Chỉ 1 lần
        /// (<paramref name="alreadySeen"/>); level ≥ màn mở (người chơi đã đi quá màn mở trước khi có bản này vẫn nhận).
        /// </summary>
        public static bool ShouldOfferUnlock(BoosterType type, int levelId, bool alreadySeen) =>
            !alreadySeen && levelId >= ShopCatalog.BoosterUnlockLevel(type);

        /// <summary>Còn thiếu bao nhiêu coin để mua 1 lượt (0 = đủ) — popup 29.</summary>
        public static int Shortfall(int coins, BoosterType type) => Math.Max(0, ShopCatalog.BoosterPrice(type) - Math.Max(0, coins));
    }
}
