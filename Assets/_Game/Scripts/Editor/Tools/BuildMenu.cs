using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using SuitMerge.Core.Config;
using SuitMerge.View.Skins;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước I1 (Docs 95/96, bạn chốt 03/12): chuẩn bị + build bản APK / Windows.
    ///   · "Cài đặt build" ghi Player Settings từ <see cref="AppBuildInfo"/> (công ty, package, phiên bản, màn dọc, cửa sổ Windows, icon).
    ///   · "Kiểm trước build" — đủ 3 scene, đủ 3 theme; thiếu icon chỉ cảnh báo.
    ///   · "APK / Windows / Cả hai" — tự chạy 2 bước trên rồi build ra Builds/ (không đưa lên git).
    /// Android cần module "Android Build Support" (Unity Hub); thiếu → báo, không build.
    /// Chạy không giao diện: Unity.exe -batchmode -projectPath … -executeMethod SuitMerge.EditorTools.BuildMenu.BatchAll -quit
    /// </summary>
    public static class BuildMenu
    {
        private const string Menu = "Suit Merge/Build/";
        private const string RegistryPath = "Assets/_Game/Data/Themes/Resources/ThemeRegistry.asset";
        private const string SkinDir = "Assets/_Game/Data/Themes/Resources/Skins/";

        [MenuItem(Menu + "1 · Cài đặt build (Player Settings)", priority = 1)]
        public static void ApplyMenu()
        {
            string log = ApplySettings();
            Debug.Log(log);
            EditorUtility.DisplayDialog("Build", log, "OK");
        }

        [MenuItem(Menu + "2 · Kiểm trước build", priority = 2)]
        public static void CheckMenu()
        {
            string err = Check(out string warn);
            string msg = (err.Length == 0 ? "Đạt." : "LỖI:\n" + err) + (warn.Length > 0 ? "\n\nCảnh báo:\n" + warn : "");
            if (err.Length > 0) Debug.LogError(msg); else Debug.Log(msg);
            EditorUtility.DisplayDialog("Kiểm trước build", msg, "OK");
        }

        [MenuItem(Menu + "Build APK (Android)", priority = 20)]
        public static void ApkMenu() => Run(true, false, true);

        [MenuItem(Menu + "Build Windows", priority = 21)]
        public static void WindowsMenu() => Run(false, true, true);

        [MenuItem(Menu + "Build cả hai", priority = 22)]
        public static void BothMenu() => Run(true, true, true);

        /// <summary>Gọi từ dòng lệnh (-executeMethod): build cả hai, mã thoát 0 = thành công.</summary>
        public static void BatchAll() => EditorApplication.Exit(Run(true, true, false) ? 0 : 1);

        /// <summary>Ghi Player Settings + danh sách scene. Trả log.</summary>
        public static string ApplySettings()
        {
            var log = new StringBuilder("Cài đặt build:\n");
            PlayerSettings.companyName = AppBuildInfo.Company;
            PlayerSettings.productName = AppBuildInfo.Product;
            PlayerSettings.bundleVersion = AppBuildInfo.Version;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AppBuildInfo.Package);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, AppBuildInfo.Package);
            log.AppendLine($"  · {AppBuildInfo.Company} / {AppBuildInfo.Product} · {AppBuildInfo.Package} · v{AppBuildInfo.Version} (mã {AppBuildInfo.VersionCode})");

            // Màn dọc (trước là tự xoay cả ngang — game chỉ dựng cho màn dọc)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // Android: IL2CPP + ARM64 (bắt buộc với Google Play), APK (không phải AAB)
            PlayerSettings.Android.bundleVersionCode = AppBuildInfo.VersionCode;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            log.AppendLine("  · Android: màn dọc, IL2CPP, ARM64, APK");

            // Windows: cửa sổ dọc, đổi cỡ được; Mono (IL2CPP Windows cần Visual Studio C++)
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.defaultScreenWidth = AppBuildInfo.WindowWidth;
            PlayerSettings.defaultScreenHeight = AppBuildInfo.WindowHeight;
            PlayerSettings.resizableWindow = true;
            log.AppendLine($"  · Windows: cửa sổ {AppBuildInfo.WindowWidth}×{AppBuildInfo.WindowHeight}, đổi cỡ được, Mono");

            // Không hiện màn "Made with Unity" — game có màn Loading riêng
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;

            EditorBuildSettings.scenes = AppBuildInfo.Scenes.Select(s => new EditorBuildSettingsScene(s, true)).ToArray();
            log.AppendLine("  · Scene: " + string.Join(" → ", AppBuildInfo.Scenes.Select(Path.GetFileNameWithoutExtension)));

            log.AppendLine("  · Icon: " + ApplyIcons());
            AssetDatabase.SaveAssets();
            return log.ToString();
        }

        /// <summary>Gắn icon Codex Đợt 34 nếu có. Trả mô tả.</summary>
        private static string ApplyIcons()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(AppBuildInfo.Icon);
            if (icon == null) return "chưa có (chờ Codex Đợt 34) — giữ icon mặc định";
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            var fg = AssetDatabase.LoadAssetAtPath<Texture2D>(AppBuildInfo.IconForeground);
            var bg = AssetDatabase.LoadAssetAtPath<Texture2D>(AppBuildInfo.IconBackground);
            return "AppIcon.png" + (fg != null && bg != null ? " + " + ApplyAdaptive(bg, fg) : " (thiếu ảnh adaptive)");
        }

        /// <summary>Icon adaptive Android (nền + hình trước). Kiểu AndroidPlatformIconKind chỉ có khi cài module Android → tra bằng reflection.</summary>
        private static string ApplyAdaptive(Texture2D background, Texture2D foreground)
        {
            Type kinds = Type.GetType("UnityEditor.Android.AndroidPlatformIconKind, UnityEditor.Android.Extensions");
            object kind = kinds?.GetProperty("Adaptive", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (!(kind is PlatformIconKind k)) return "adaptive bỏ qua (chưa cài module Android)";
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, k);
            foreach (PlatformIcon i in icons) i.SetTextures(background, foreground);
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, k, icons);
            return "adaptive Android (" + icons.Length + " cỡ)";
        }

        /// <summary>Kiểm trước build. Trả lỗi (rỗng = đạt); <paramref name="warn"/> = cảnh báo không chặn.</summary>
        public static string Check(out string warn)
        {
            var err = new StringBuilder();
            var w = new StringBuilder();
            foreach (string s in AppBuildInfo.Scenes)
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(s) == null) err.AppendLine("  · thiếu scene " + s);
            var reg = AssetDatabase.LoadAssetAtPath<ThemeRegistry>(RegistryPath);
            if (reg == null || reg.themeIds == null) err.AppendLine("  · chưa có ThemeRegistry — chạy Dựng scene › Dựng lại tất cả");
            else
            {
                if (reg.themeIds.Length != 3) err.AppendLine("  · ThemeRegistry cần đủ 3 theme");
                // Docs 110 · T2: GameSkin nằm ở Resources/Skins/<id>.asset, nạp theo tên khi cần
                GameSkin[] skins = reg.themeIds.Select(id => AssetDatabase.LoadAssetAtPath<GameSkin>(SkinDir + id + ".asset")).ToArray();
                for (int i = 0; i < skins.Length; i++)
                    if (skins[i] == null) err.AppendLine("  · thiếu " + SkinDir + reg.themeIds[i] + ".asset — chạy Dựng scene › Dựng lại tất cả");
                foreach (GameSkin s in skins.Where(s => s != null).Skip(1))
                    if (s.app == null) err.AppendLine("  · theme " + s.themeId + " thiếu AppSkin (ảnh toàn app)");
            }
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(AppBuildInfo.Icon) == null) w.AppendLine("  · chưa có icon app (Codex Đợt 34) — dùng icon Unity mặc định");
            if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != AppBuildInfo.Package) w.AppendLine("  · chưa chạy \"Cài đặt build\"");
            warn = w.ToString();
            return err.ToString();
        }

        private static bool Run(bool android, bool windows, bool dialogs)
        {
            if (EditorApplication.isPlaying)
            {
                if (dialogs) EditorUtility.DisplayDialog("Build", "Hãy thoát Play mode trước.", "OK");
                return false;
            }
            var log = new StringBuilder(ApplySettings());
            string err = Check(out string warn);
            if (warn.Length > 0) log.Append("Cảnh báo:\n").Append(warn);
            if (err.Length > 0)
            {
                log.Append("DỪNG — lỗi:\n").Append(err);
                Finish(log, false, dialogs);
                return false;
            }
            bool ok = true;
            if (android)
            {
                if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                {
                    log.AppendLine("Android: CHƯA CÀI module — Unity Hub › Installs › 6000.3.15f1 › Add modules › Android Build Support (+ OpenJDK, Android SDK & NDK Tools).");
                    ok = false;
                }
                else ok &= Build(BuildTarget.Android, AppBuildInfo.ApkPath, log);
            }
            if (windows) ok &= Build(BuildTarget.StandaloneWindows64, AppBuildInfo.WindowsPath, log);
            Finish(log, ok, dialogs);
            return ok;
        }

        private static bool Build(BuildTarget target, string path, StringBuilder log)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var opt = new BuildPlayerOptions
            {
                scenes = AppBuildInfo.Scenes,
                locationPathName = path,
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(opt);
            BuildSummary s = report.summary;
            bool ok = s.result == BuildResult.Succeeded;
            log.AppendLine($"{target}: {(ok ? "XONG" : "LỖI " + s.result)} · {path} · {s.totalSize / 1048576f:0.0} MB · {s.totalTime.TotalMinutes:0.0} phút · {s.totalErrors} lỗi");
            return ok;
        }

        private static void Finish(StringBuilder log, bool ok, bool dialogs)
        {
            if (ok) Debug.Log(log.ToString()); else Debug.LogError(log.ToString());
            if (dialogs) EditorUtility.DisplayDialog(ok ? "Build xong" : "Build chưa xong", log.ToString(), "OK");
        }
    }
}
