using System;
using System.Globalization;
using SuitMerge.Core.Localization;

namespace SuitMerge.Core.Shop
{
    /// <summary>
    /// Quy đổi & định dạng giá gói Cửa hàng theo ngôn ngữ hiển thị (Q24-A):
    /// tiếng Việt hiện VNĐ ("22.000₫"), tiếng Anh hiện bậc giá USD chuẩn Google Play ("$0.99" – "$39.99").
    /// Trên máy thật (Android / iOS), <see cref="ResolvePrice"/> luôn ưu tiên giá thực từ Google Play / App Store nếu có.
    /// </summary>
    public static class ShopPriceFormat
    {
        public static string Format(int priceVnd, bool english)
        {
            if (!english)
                return StringTable.FormatNumber(priceVnd, StringTable.Vietnamese) + "₫";

            switch (priceVnd)
            {
                case 22000: return "$0.99";
                case 49000: return "$1.99";
                case 69000: return "$2.99";
                case 99000: return "$3.99";
                case 109000: return "$4.99";
                case 118000: return "$4.98";
                case 199000: return "$7.99";
                case 399000: return "$15.99";
                case 499000: return "$19.99";
                case 999000: return "$39.99";
                default:
                    double usd = priceVnd <= 0 ? 0.0 : Math.Round(priceVnd / 25000.0, 2, MidpointRounding.AwayFromZero);
                    return "$" + usd.ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Ưu tiên giá thực từ Store (Android/iOS); khi chưa có hoặc đang test Editor thì dùng <see cref="Format"/>.</summary>
        public static string ResolvePrice(int priceVnd, bool english, string storeLocalizedPrice) =>
            !string.IsNullOrEmpty(storeLocalizedPrice) ? storeLocalizedPrice : Format(priceVnd, english);

        /// <summary>Ký hiệu tiền tệ cho nhãn trang trí trên nút mua lớn ở popup (₫ / $ / € / £ / ¥).</summary>
        public static string CurrencySymbol(bool english, string storeLocalizedPrice = null)
        {
            if (!string.IsNullOrEmpty(storeLocalizedPrice))
            {
                if (storeLocalizedPrice.IndexOf('₫') >= 0) return "₫";
                if (storeLocalizedPrice.IndexOf('$') >= 0) return "$";
                if (storeLocalizedPrice.IndexOf('€') >= 0) return "€";
                if (storeLocalizedPrice.IndexOf('£') >= 0) return "£";
                if (storeLocalizedPrice.IndexOf('¥') >= 0) return "¥";
            }
            return english ? "$" : "₫";
        }
    }
}
