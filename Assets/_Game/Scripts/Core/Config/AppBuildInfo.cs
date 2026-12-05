namespace SuitMerge.Core.Config
{
    /// <summary>
    /// Bước I1 (Docs 95/96, bạn chốt 03/12): thông tin bản build — menu "Suit Merge › Build" ghi các giá trị này vào Player Settings.
    /// Đổi package sau khi đã cài APK sẽ thành app khác → chốt 1 lần.
    /// </summary>
    public static class AppBuildInfo
    {
        public const string Company = "VuTrong";
        public const string Product = "Suit Merge";
        public const string Package = "com.vutrong.suitmerge";

        /// <summary>Phiên bản hiện cho người chơi (Loading / Cài đặt đọc qua Application.version).</summary>
        public const string Version = "1.0.0";

        /// <summary>Mã phiên bản Android — tăng 1 mỗi lần phát hành APK mới.</summary>
        public const int VersionCode = 1;

        /// <summary>Cửa sổ Windows mặc định: dọc, cùng tỉ lệ máy điện thoại 9 : 20.</summary>
        public const int WindowWidth = 540;
        public const int WindowHeight = 1200;

        /// <summary>Scene theo thứ tự build (Loading mở đầu).</summary>
        public static readonly string[] Scenes =
        {
            "Assets/_Game/Scenes/Loading.unity",
            "Assets/_Game/Scenes/Home.unity",
            "Assets/_Game/Scenes/Game.unity",
        };

        /// <summary>Icon app (Codex Đợt 34). Thiếu file → build vẫn chạy, chỉ cảnh báo.</summary>
        public const string IconDir = "Assets/_Game/ArtV4/Images/App/";
        public const string Icon = IconDir + "AppIcon.png";
        public const string IconForeground = IconDir + "AppIcon_Foreground.png";
        public const string IconBackground = IconDir + "AppIcon_Background.png";

        /// <summary>Thư mục ra (đã có trong .gitignore).</summary>
        public const string OutDir = "Builds/";
        public static string ApkPath => OutDir + "Android/SuitMerge_" + Version + ".apk";
        public const string WindowsPath = OutDir + "Windows/SuitMerge.exe";
    }
}
