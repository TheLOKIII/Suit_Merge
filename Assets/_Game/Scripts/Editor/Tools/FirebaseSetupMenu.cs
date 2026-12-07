using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.Core.Config;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Đợt B (06/12, Q19-A): menu 1 bấm để kiểm tra file <c>Assets/google-services.json</c> và 2 gói Firebase Unity SDK
    /// (<c>Firebase.Analytics.dll</c>, <c>Firebase.Crashlytics.dll</c>), rồi tự bật Scripting Define Symbols cho Android / iOS.
    /// </summary>
    public static class FirebaseSetupMenu
    {
        private const string DefineAnalytics = "SUITMERGE_FIREBASE_ANALYTICS";
        private const string DefineCrashlytics = "SUITMERGE_FIREBASE_CRASHLYTICS";
        private const string GoogleServicesPath = "Assets/google-services.json";

        [MenuItem("Suit Merge/Build/Firebase/1 · Kiểm tra & kích hoạt SDK", priority = 500)]
        public static void CheckAndEnableSdk()
        {
            var report = new StringBuilder();
            report.AppendLine("[Suit Merge · Firebase] Kiểm tra cài đặt Firebase Analytics + Crashlytics:");

            bool hasConfig = File.Exists(GoogleServicesPath);
            bool packageMatch = false;
            if (hasConfig)
            {
                string json = File.ReadAllText(GoogleServicesPath);
                packageMatch = json.Contains(AppBuildInfo.Package, StringComparison.Ordinal);
            }
            report.AppendLine(hasConfig
                ? (packageMatch
                    ? $"  ✓ Đã có {GoogleServicesPath} (khớp gói {AppBuildInfo.Package})"
                    : $"  ! Đã có {GoogleServicesPath} NHƯNG chưa thấy gói \"{AppBuildInfo.Package}\" bên trong")
                : $"  ✗ Chưa có {GoogleServicesPath} (tải từ Firebase Console rồi thả vào thư mục Assets/)");

            bool hasAnalytics = FindPluginDll("Firebase.Analytics.dll");
            bool hasCrashlytics = FindPluginDll("Firebase.Crashlytics.dll");
            report.AppendLine(hasAnalytics
                ? "  ✓ Đã import FirebaseAnalytics.unitypackage"
                : "  ✗ Chưa import FirebaseAnalytics.unitypackage");
            report.AppendLine(hasCrashlytics
                ? "  ✓ Đã import FirebaseCrashlytics.unitypackage"
                : "  ✗ Chưa import FirebaseCrashlytics.unitypackage");

            bool canEnableAny = hasAnalytics || hasCrashlytics;
            if (canEnableAny)
            {
                UpdateDefines(NamedBuildTarget.Android, hasAnalytics, hasCrashlytics);
                UpdateDefines(NamedBuildTarget.iOS, hasAnalytics, hasCrashlytics);
                report.AppendLine("  → Đã tự bật cờ biên dịch Firebase cho Android / iOS!");
            }
            else
            {
                report.AppendLine("  → Chưa bật cờ Firebase (game vẫn chạy bình thường và ghi log kiểm tra trên Console Editor).");
            }

            string text = report.ToString();
            Debug.Log(text);
            EditorUtility.DisplayDialog("Suit Merge · Firebase", text, "Đóng");
        }

        [MenuItem("Suit Merge/Build/Firebase/2 · Tắt cờ Firebase SDK", priority = 501)]
        public static void DisableSdkDefines()
        {
            UpdateDefines(NamedBuildTarget.Android, enableAnalytics: false, enableCrashlytics: false);
            UpdateDefines(NamedBuildTarget.iOS, enableAnalytics: false, enableCrashlytics: false);
            Debug.Log("[Suit Merge · Firebase] Đã tắt cờ biên dịch Firebase cho Android / iOS (quay về chế độ log kiểm tra).");
            EditorUtility.DisplayDialog("Suit Merge · Firebase", "Đã tắt cờ Firebase Analytics & Crashlytics.", "Đóng");
        }

        private static bool FindPluginDll(string fileName)
        {
            string firebaseDir = Path.Combine(Application.dataPath, "Firebase");
            if (!Directory.Exists(firebaseDir)) return false;
            return Directory.GetFiles(firebaseDir, fileName, SearchOption.AllDirectories).Length > 0;
        }

        private static void UpdateDefines(NamedBuildTarget target, bool enableAnalytics, bool enableCrashlytics)
        {
            string raw = PlayerSettings.GetScriptingDefineSymbols(target);
            var set = new HashSet<string>(
                raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()),
                StringComparer.Ordinal);
            if (enableAnalytics) set.Add(DefineAnalytics); else set.Remove(DefineAnalytics);
            if (enableCrashlytics) set.Add(DefineCrashlytics); else set.Remove(DefineCrashlytics);
            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", set));
        }
    }
}
