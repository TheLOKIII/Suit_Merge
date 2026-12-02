namespace SuitMerge.Core.Rules
{
    /// <summary>3 công tắc trong Cài đặt dùng cho thao tác ẩn bật cheat (Docs 88).</summary>
    public enum CheatSwitch
    {
        Sound,
        Music,
        Vibrate
    }

    /// <summary>
    /// Bước Cheat (02/12, bạn chốt — Docs 88): thao tác ẩn mở ô mật mã = bấm công tắc
    /// Âm thanh → Nhạc nền → Rung, lặp 3 vòng (9 lần bấm) trong <see cref="WindowSeconds"/> giây.
    /// Sai thứ tự thì đếm lại (bấm Âm thanh lúc sai = bắt đầu vòng mới). Không phụ thuộc Unity: nơi gọi truyền thời gian (giây).
    /// </summary>
    public sealed class CheatGesture
    {
        public const int Rounds = 3;
        public const double WindowSeconds = 15.0;
        private static readonly CheatSwitch[] Order = { CheatSwitch.Sound, CheatSwitch.Music, CheatSwitch.Vibrate };
        private static int Needed => Rounds * Order.Length;

        private int _count;
        private double _start;

        /// <summary>Số lần bấm đúng liên tiếp hiện tại (0 … 8).</summary>
        public int Progress => _count;

        /// <summary>Ghi 1 lần bấm công tắc ở thời điểm <paramref name="time"/> (giây). Trả true khi vừa hoàn tất thao tác ẩn.</summary>
        public bool Press(CheatSwitch which, double time)
        {
            if (_count > 0 && time - _start > WindowSeconds) _count = 0; // quá giờ → bắt đầu lại
            if (which == Order[_count % Order.Length])
            {
                if (_count == 0) _start = time;
                _count++;
            }
            else
            {
                _count = 0;
                if (which == Order[0]) { _start = time; _count = 1; } // bấm Âm thanh = mở vòng mới
            }
            if (_count < Needed) return false;
            _count = 0;
            return true;
        }

        public void Reset() => _count = 0;
    }
}
