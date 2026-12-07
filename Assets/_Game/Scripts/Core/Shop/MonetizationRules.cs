using System.Collections.Generic;

namespace SuitMerge.Core.Shop
{
    /// <summary>
    /// Luật hiển thị quảng cáo xen kẽ (Interstitial) — thuần C#, có unit test.
    /// Quy tắc: chỉ hiện từ màn 11 trở đi (và Vô tận — miễn hoàn toàn L1–L10 cho người chơi mới làm quen),
    /// sau mỗi 2 màn kết thúc (thắng hoặc thua), cách nhau tối thiểu 60 giây, miễn thêm 60 giây sau mỗi lần
    /// xem QC thưởng (Hồi sinh / Quà 30 coin); thoát/chơi lại từ menu Tạm dừng không tính;
    /// TẮT HẲN khi đã mua gói Gỡ quảng cáo (<c>noAds</c>) hoặc ở màn thử.
    /// </summary>
    public static class AdRules
    {
        /// <summary>Không hiện quảng cáo xen kẽ ở L1–L10 để bảo vệ trải nghiệm làm quen của người chơi mới.</summary>
        public const int InterstitialMinLevel = 11;
        /// <summary>Số ván hoàn thành giữa 2 lần hiện quảng cáo xen kẽ.</summary>
        public const int InterstitialEveryRounds = 2;
        /// <summary>Thời gian nghỉ tối thiểu giữa 2 quảng cáo xen kẽ (giây).</summary>
        public const double InterstitialCooldownSeconds = 60.0;
        /// <summary>Thời gian miễn QC xen kẽ ngay sau khi người chơi vừa xem xong QC thưởng (giây).</summary>
        public const double RewardedGraceSeconds = 60.0;

        /// <summary>Ván vừa kết thúc có tính vào bộ đếm quảng cáo xen kẽ hay không (levelId = 0 là Vô tận).</summary>
        public static bool CountsTowardInterstitial(bool noAds, bool isDevOrTrial, int levelId)
        {
            if (noAds || isDevOrTrial) return false;
            return levelId == 0 || levelId >= InterstitialMinLevel;
        }

        /// <summary>
        /// Có đủ điều kiện hiện quảng cáo xen kẽ lúc rời màn vừa chơi xong hay không.
        /// Lần đầu tiên từ L11 trở đi (<paramref name="hasShownInterstitial"/> = false): hiện ngay sau khi hoàn thành
        /// 1 ván (vd xong L11 → hiện luôn); từ lần thứ 2 trở đi áp dụng chu kỳ 2 ván + nghỉ 60 giây + miễn 60 giây sau QC thưởng.
        /// </summary>
        public static bool ShouldShowInterstitial(
            bool noAds,
            bool isDevOrTrial,
            int levelId,
            int roundsSinceLastAd,
            double secondsSinceLastAd,
            double secondsSinceLastRewarded = double.PositiveInfinity,
            bool hasShownInterstitial = true)
        {
            if (!CountsTowardInterstitial(noAds, isDevOrTrial, levelId)) return false;
            int requiredRounds = hasShownInterstitial ? InterstitialEveryRounds : 1;
            if (roundsSinceLastAd < requiredRounds) return false;
            if (hasShownInterstitial && secondsSinceLastAd < InterstitialCooldownSeconds) return false;
            return secondsSinceLastRewarded >= RewardedGraceSeconds;
        }
    }

    /// <summary>
    /// Đợt A (06/12): danh sách duy nhất toàn bộ 15 gói IAP tiền thật (5 gói mua 1 lần + 10 gói tiêu hao)
    /// dùng để đăng ký với Unity IAP và đồng bộ với Cửa hàng.
    /// </summary>
    public static class IapProductCatalog
    {
        public static IReadOnlyList<ShopProduct> AllProducts()
        {
            var list = new List<ShopProduct>();
            foreach (ShopProduct p in ShopCatalog.All) list.Add(p);
            foreach (ThemeInfo t in ThemeCatalog.All)
                if (t.Bundle != null) list.Add(t.Bundle);
            list.Add(ThemeCatalog.AllThemes);
            return list;
        }

        public static ShopProduct ById(string productId)
        {
            if (string.IsNullOrEmpty(productId)) return null;
            return ShopCatalog.ById(productId) ?? ThemeCatalog.ProductById(productId);
        }

        /// <summary>Gói mua 1 lần (Gói khởi đầu, Gỡ quảng cáo, 3 gói Theme) → Unity IAP NonConsumable.</summary>
        public static bool IsNonConsumable(ShopProduct product) => product != null && product.OneTime;
    }
}
