using System;
using UnityEngine;

namespace SuitMerge.View.Animation
{
    /// <summary>
    /// Bước B4: rung điện thoại ở khoảnh khắc lớn (thua, thắng, combo từ ×3, tạo lá Át — bạn chốt 29/11).
    /// Dùng rung mặc định của Unity (Android ~0,4 s, không chỉnh mạnh / nhẹ). Công tắc Cài đặt → RUNG lưu bằng PlayerPrefs,
    /// mặc định BẬT. Trong Editor / máy không rung được thì bỏ qua. 2 lần rung gần nhau (vd combo rồi Át) gộp làm 1.
    /// </summary>
    public static class Haptics
    {
        private const string PrefKey = "vibrate_on";
        /// <summary>Khoảng nghỉ tối thiểu giữa 2 lần rung (giây, giờ thực).</summary>
        private const float MinGap = 0.6f;

        private static bool? _on;
        private static float _last = -10f;

        public static event Action Changed;

        public static bool On => _on ??= PlayerPrefs.GetInt(PrefKey, 1) == 1;

        public static void SetOn(bool on)
        {
            if (On == on) return;
            _on = on;
            PlayerPrefs.SetInt(PrefKey, on ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Rung 1 lần (nếu đang BẬT và là máy cầm tay).</summary>
        public static void Pulse()
        {
            if (!On || !Application.isMobilePlatform) return;
            float now = Time.realtimeSinceStartup;
            if (now - _last < MinGap) return;
            _last = now;
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
