using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>Đợt B (06/12, Q7-A, Q18-A, Q19-A): kiểm chuẩn danh mục sự kiện Firebase Analytics & Crashlytics và điểm nối trong App/Editor.</summary>
    public class FirebaseDotBTests
    {
        private static string _root;

        private static string Root
        {
            get
            {
                if (_root != null) return _root;
                var roots = new List<string> { Directory.GetCurrentDirectory() };
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (!string.IsNullOrEmpty(env)) roots.Add(env);
                string r = roots.FirstOrDefault(x => Directory.Exists(Path.Combine(x, "Assets/_Game")));
                if (r == null) Assert.Inconclusive("Không thấy Assets/_Game.");
                return _root = r.Replace('\\', '/').TrimEnd('/') + "/";
            }
        }

        [Test]
        public void TelemetryCatalog_AllEventParamAndCrashKeys_FollowFirebaseRulesAndAreUnique()
        {
            IReadOnlyList<string> events = TelemetryCatalog.AllEventNames();
            Assert.AreEqual(13, events.Count, "đủ 13 sự kiện thuộc 4 nhóm Q18-A");
            Assert.AreEqual(events.Count, events.Distinct().Count(), "tên sự kiện không trùng");
            foreach (string e in events)
                Assert.IsTrue(TelemetryCatalog.IsValidFirebaseName(e), "tên sự kiện hợp lệ Firebase: " + e);

            IReadOnlyList<string> parms = TelemetryCatalog.AllParamNames();
            Assert.AreEqual(parms.Count, parms.Distinct().Count(), "tên tham số không trùng");
            foreach (string p in parms)
                Assert.IsTrue(TelemetryCatalog.IsValidFirebaseName(p), "tên tham số hợp lệ Firebase: " + p);

            IReadOnlyList<string> keys = TelemetryCatalog.AllCrashlyticsKeys();
            Assert.AreEqual(4, keys.Count, "4 khoá ngữ cảnh Crashlytics (scene, level, theme, no_ads)");
            foreach (string k in keys)
                Assert.IsTrue(TelemetryCatalog.IsValidFirebaseName(k), "khoá Crashlytics hợp lệ: " + k);
        }

        [Test]
        public void TelemetryCatalog_RejectsReservedOrInvalidNames_AndNormalizesTokens()
        {
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName(""));
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName("1level"));
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName("LevelStart"));
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName("firebase_custom"));
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName("google_event"));
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName("ga_session"));
            Assert.IsFalse(TelemetryCatalog.IsValidFirebaseName(new string('a', 41)));

            Assert.AreEqual("no_space_for_pair", TelemetryCatalog.NormalizeToken("NoSpaceForPair"));
            Assert.AreEqual("very_hard", TelemetryCatalog.NormalizeToken("VeryHard"));
            Assert.AreEqual("shop_gift", TelemetryCatalog.NormalizeToken("shop_gift"));
            Assert.AreEqual("unknown", TelemetryCatalog.NormalizeToken("  "));
        }

        [Test]
        public void FirebaseWiring_LinkXml_Gitignore_AnalyticsService_AndEditorSetupMenu()
        {
            string link = File.ReadAllText(Root + "Assets/link.xml");
            foreach (string asm in new[] { "Firebase.App", "Firebase.Analytics", "Firebase.Crashlytics" })
                StringAssert.Contains(asm, link);

            string gitignore = File.ReadAllText(Root + ".gitignore");
            StringAssert.Contains("google-services.json", gitignore);
            StringAssert.Contains("GoogleService-Info.plist", gitignore);

            string analytics = File.ReadAllText(Root + "Assets/_Game/Scripts/App/AnalyticsService.cs");
            foreach (string s in new[] { "SUITMERGE_FIREBASE_ANALYTICS", "SUITMERGE_FIREBASE_CRASHLYTICS", "CheckAndFixDependenciesAsync", "FirebaseAnalytics.LogEvent", "Crashlytics.SetCustomKey" })
                StringAssert.Contains(s, analytics);

            string menu = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Tools/FirebaseSetupMenu.cs");
            foreach (string s in new[] { "SUITMERGE_FIREBASE_ANALYTICS", "SUITMERGE_FIREBASE_CRASHLYTICS", "Assets/google-services.json", "AppBuildInfo.Package" })
                StringAssert.Contains(s, menu);

            string loading = File.ReadAllText(Root + "Assets/_Game/Scripts/App/LoadingController.cs");
            StringAssert.Contains("AnalyticsService.EnsureInitialized()", loading);

            string game = string.Concat(System.Array.ConvertAll(Directory.GetFiles(Root + "Assets/_Game/Scripts/App", "GameBootstrap*.cs"), File.ReadAllText));
            foreach (string s in new[] { "LogLevelStart", "LogLevelComplete", "LogLevelFail", "LogEndlessStart", "LogEndlessEnd", "LogTutorialComplete", "LogBoosterUse", "LogRewardedAd" })
                StringAssert.Contains(s, game);

            string shop = File.ReadAllText(Root + "Assets/_Game/Scripts/App/ShopController.cs");
            foreach (string s in new[] { "LogIapAttempt", "LogIapSuccess", "LogIapFail", "LogRewardedAd" })
                StringAssert.Contains(s, shop);

            string ads = File.ReadAllText(Root + "Assets/_Game/Scripts/App/AdService.cs");
            StringAssert.Contains("LogInterstitialAd", ads);

            string theme = File.ReadAllText(Root + "Assets/_Game/Scripts/App/ThemeService.cs");
            StringAssert.Contains("LogThemeEquip", theme);
        }
    }
}
