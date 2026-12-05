using UnityEngine;
using UnityEngine.Profiling;

namespace SuitMerge.View.Skins
{
    /// <summary>
    /// Docs 110 · T2.5: ghi log số ảnh / âm đang nằm trong RAM (chỉ Editor + bản Development) để so trước / sau khi chỉ nạp
    /// theme đang dùng. Trong Editor số đếm gồm cả ảnh của chính Unity Editor → chỉ dùng để so tương đối giữa các lần đổi theme.
    /// </summary>
    public static class ThemeMemoryLog
    {
        public static bool Enabled => Application.isEditor || Debug.isDebugBuild;

        /// <summary>Ghi "[Suit Merge] Ảnh trong RAM: N ảnh · X MB · âm M · Y MB (<paramref name="when"/>)".</summary>
        public static void Log(string when)
        {
            if (!Enabled) return;
            long texBytes = 0, audioBytes = 0;
            Texture2D[] tex = Resources.FindObjectsOfTypeAll<Texture2D>();
            foreach (Texture2D t in tex) texBytes += Profiler.GetRuntimeMemorySizeLong(t);
            AudioClip[] clips = Resources.FindObjectsOfTypeAll<AudioClip>();
            foreach (AudioClip c in clips) audioBytes += Profiler.GetRuntimeMemorySizeLong(c);
            GameSkin cur = ThemeRegistry.Current;
            Debug.Log($"[Suit Merge] Ảnh trong RAM: {tex.Length} ảnh · {texBytes / 1048576f:0.0} MB · âm {clips.Length} · {audioBytes / 1048576f:0.0} MB " +
                      $"— theme {(cur != null ? cur.themeId : "?")} ({when})");
        }

        /// <summary>Nhả theme cũ (Resources.UnloadUnusedAssets) rồi ghi log khi nhả xong. Gọi sau khi đã áp theme mới.</summary>
        public static void ReleaseAndLog(string when)
        {
            AsyncOperation op = ThemeRegistry.ReleaseUnused();
            if (op == null) { Log(when); return; }
            op.completed += _ => Log(when);
        }
    }
}
