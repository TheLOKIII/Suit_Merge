using System;

namespace SuitMerge.Core.Config
{
    /// <summary>Nhóm âm theo độ to mong muốn (bước A · cân độ to 01/12).</summary>
    public enum SfxGroup
    {
        /// <summary>Nút / UI: Button, Toggle, PopupOpen — nhỏ nhất.</summary>
        Ui,
        /// <summary>Thao tác: nhấc / đặt / xoay / rút lá, thả sai, booster bị chặn.</summary>
        Action,
        /// <summary>Ghép, chất, booster, đá — mốc.</summary>
        Main,
        /// <summary>Khoảnh khắc lớn: Thắng / Thua / Át / Mở khoá / Xong mục tiêu / Rương / Mua / Đổi theme.</summary>
        Big,
    }

    /// <summary>
    /// Toán âm lượng thuần (không phụ thuộc Unity) — để test được:
    /// đổi dB ↔ hệ số, mức RMS mục tiêu từng nhóm, tự tính độ lợi cân âm, giảm âm khi nhiều âm giống nhau phát chồng.
    /// Mức nhóm khớp prompt Codex Đợt 29 (RMS cả file: UI −24 · thao tác −22 · chính −20 · lớn −18 dBFS).
    /// </summary>
    public static class AudioMix
    {
        public const float MinGainDb = -18f;
        public const float MaxGainDb = 6f;
        /// <summary>Âm "mạnh" (Thắng / Thua / Át) làm nhạc nền nhỏ đi bấy nhiêu dB.</summary>
        public const float DuckStrongDb = -10f;
        /// <summary>Âm "vừa" (Mở khoá, Xong mục tiêu, Rương, Mua, Đổi theme).</summary>
        public const float DuckMediumDb = -5f;
        /// <summary>Tối đa bấy nhiêu bản của cùng 1 âm được phát chồng; bản thứ 3 thay bản cũ nhất.</summary>
        public const int MaxSameClip = 2;
        /// <summary>Các bản cùng 1 âm bắt đầu trong khoảng này (giây) tính là "phát chồng" → giảm âm.</summary>
        public const float StackWindow = 0.15f;

        // Docs 112 (05/12, bạn chốt): nhạc nền dịu khi chơi, nhỏ + trầm khi có popup.
        /// <summary>Trong màn chơi nhạc nhỏ đi bấy nhiêu dB so với Home.</summary>
        public const float GameplayMusicDb = -3f;
        /// <summary>Trong màn chơi lọc bớt tiếng cao trên tần số này (Hz) → nhạc tròn, bớt chói.</summary>
        public const float GameplayCutoffHz = 9000f;
        /// <summary>Có popup: nhạc nhỏ thêm bấy nhiêu dB.</summary>
        public const float PopupMusicDb = -8f;
        /// <summary>Có popup: chỉ giữ tiếng dưới tần số này (Hz) → trầm, như vọng từ phòng bên.</summary>
        public const float PopupCutoffHz = 1000f;
        /// <summary>Không lọc (trên ngưỡng tai nghe).</summary>
        public const float OpenCutoffHz = 22000f;
        /// <summary>Thời gian (giây) nhạc trầm xuống khi mở popup / lên lại khi đóng hết popup.</summary>
        public const float PopupFadeDown = 0.3f, PopupFadeUp = 0.6f;

        /// <summary>
        /// Mức nhạc theo trạng thái (0..1 đã làm mượt): <paramref name="gameplay"/> = đang trong màn chơi, <paramref name="popup"/> = có popup.
        /// Trả hệ số độ to và tần số cắt (nội suy theo thang log cho nghe đều tai).
        /// </summary>
        public static (float gain, float cutoffHz) MusicShape(float gameplay, float popup)
        {
            gameplay = Clamp01(gameplay);
            popup = Clamp01(popup);
            float gain = DbToLinear(gameplay * GameplayMusicDb + popup * PopupMusicDb);
            float cut = LogLerp(OpenCutoffHz, GameplayCutoffHz, gameplay);
            cut = LogLerp(cut, PopupCutoffHz, popup);
            return (gain, cut);
        }

        public static float LogLerp(float a, float b, float t) => (float)Math.Exp(Math.Log(a) + (Math.Log(b) - Math.Log(a)) * Clamp01(t));

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        public static float DbToLinear(float db) => (float)Math.Pow(10.0, db / 20.0);

        public static float LinearToDb(float linear) => linear <= 1e-6f ? -120f : (float)(20.0 * Math.Log10(linear));

        public static float TargetRmsDb(SfxGroup g)
        {
            switch (g)
            {
                case SfxGroup.Ui: return -24f;
                case SfxGroup.Action: return -22f;
                case SfxGroup.Big: return -18f;
                default: return -20f;
            }
        }

        /// <summary>Đỉnh cho phép sau khi cân (dBFS).</summary>
        public static float PeakCeilingDb(SfxGroup g)
        {
            switch (g)
            {
                case SfxGroup.Ui: return -6f;
                case SfxGroup.Action: return -4f;
                case SfxGroup.Big: return -1f;
                default: return -3f;
            }
        }

        /// <summary>
        /// Độ lợi (dB) đưa 1 file về mức nhóm: RMS mục tiêu − RMS đo được, nhưng không để đỉnh vượt trần của nhóm,
        /// kẹp trong [<see cref="MinGainDb"/>, <see cref="MaxGainDb"/>]. File im lặng → 0.
        /// </summary>
        /// <param name="offsetDb">Bước S6: âm lặp mỗi lượt (nhấc / rút lá) đặt mục tiêu thấp hơn nhóm (vd −4 dB).</param>
        public static float AutoGainDb(float rmsDb, float peakDb, SfxGroup g, float offsetDb = 0f)
        {
            if (rmsDb <= -100f) return 0f;
            float gain = TargetRmsDb(g) + offsetDb - rmsDb;
            gain = Math.Min(gain, PeakCeilingDb(g) - peakDb);
            gain = Math.Max(MinGainDb, Math.Min(MaxGainDb, gain));
            return (float)Math.Round(gain, 1);
        }

        /// <summary>Hệ số âm lượng khi <paramref name="count"/> bản cùng 1 âm phát gần như cùng lúc (tính cả bản mới): 1/√n.</summary>
        public static float StackScale(int count) => count <= 1 ? 1f : (float)(1.0 / Math.Sqrt(count));

        /// <summary>RMS + đỉnh (dBFS) của mẫu PCM [-1, 1] (mọi kênh xen kẽ).</summary>
        public static (float rmsDb, float peakDb) Measure(float[] samples)
        {
            if (samples == null || samples.Length == 0) return (-120f, -120f);
            double sum = 0; float peak = 0f;
            foreach (float s in samples)
            {
                sum += (double)s * s;
                float a = Math.Abs(s);
                if (a > peak) peak = a;
            }
            return (LinearToDb((float)Math.Sqrt(sum / samples.Length)), LinearToDb(peak));
        }

        /// <summary>
        /// Bước S9 (02/12): âm có đoạn mở đầu <paramref name="lead"/> giây khớp với hình (♠ gom lực trước tiếng nổ).
        /// Hình chạy đúng tốc độ (<paramref name="playbackRate"/> ≈ 1) → phát từ đầu, lúc hình bắt đầu (trả 0);
        /// hình đang tua nhanh → phát lúc nổ và bỏ qua đoạn mở đầu (trả <paramref name="lead"/>) để tiếng nổ không trễ.
        /// </summary>
        public static float LeadSkip(float lead, float playbackRate) => playbackRate > 1.01f ? Math.Max(0f, lead) : 0f;

        /// <summary>
        /// Bước S6 (01/12): chọn 1 trong <paramref name="count"/> biến thể của âm, KHÔNG trùng bản vừa phát (<paramref name="last"/>, −1 = chưa phát)
        /// để âm lặp mỗi lượt (nhấc / đặt / rút lá) đỡ nhàm. <paramref name="random01"/> ∈ [0, 1) là số ngẫu nhiên.
        /// </summary>
        public static int PickVariant(int count, int last, double random01)
        {
            if (count <= 1) return 0;
            if (random01 < 0d) random01 = 0d;
            if (random01 >= 1d) random01 = 0.999999d;
            bool hasLast = last >= 0 && last < count;
            int choices = hasLast ? count - 1 : count;
            int i = (int)(random01 * choices);
            if (hasLast && i >= last) i++; // bỏ qua bản vừa phát
            return i;
        }
    }
}
