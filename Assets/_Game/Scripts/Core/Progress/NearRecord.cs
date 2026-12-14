namespace SuitMerge.Core.Progress
{
    /// <summary>
    /// 14/12 (bạn chốt, ý 5 Vô tận): báo "sắp phá kỷ lục" để giữ chân người chơi — không thêm thanh điểm (giữ bước V3).
    /// (A) Trong ván: điểm đạt <see cref="InRunShare"/> kỷ lục → 1 lần chữ "Còn X nữa là kỷ lục!".
    /// (B) Popup thua: điểm đạt <see cref="LoseShare"/> kỷ lục mà chưa phá → dòng phụ "Chỉ thiếu X điểm nữa!".
    /// Kỷ lục dưới <see cref="MinBest"/> thì bỏ qua (người mới, kỷ lục còn thấp).
    /// </summary>
    public static class NearRecord
    {
        public const int MinBest = 1000;
        public const double InRunShare = 0.9;
        public const double LoseShare = 0.8;

        /// <summary>Số điểm còn thiếu để chạm kỷ lục nếu nên báo trong ván, ngược lại 0.</summary>
        public static int InRunGap(int score, int best) => Gap(score, best, InRunShare);

        /// <summary>Số điểm còn thiếu để chạm kỷ lục nếu nên báo ở popup thua (chưa phá kỷ lục), ngược lại 0.</summary>
        public static int LoseGap(int score, int best) => Gap(score, best, LoseShare);

        private static int Gap(int score, int best, double share)
        {
            if (best < MinBest || score >= best || score < best * share) return 0;
            return best - score;
        }
    }
}
