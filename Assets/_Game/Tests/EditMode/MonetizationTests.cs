using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SuitMerge.Core.Shop;

namespace SuitMerge.Tests
{
    /// <summary>Đợt A (06/12): kiểm tra luật Quảng cáo xen kẽ (AdRules), danh mục 15 gói IAP (IapProductCatalog) và nối Unity Ads / Unity IAP.</summary>
    public class MonetizationTests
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
        public void IapCatalog_Has15UniqueProducts_5NonConsumable_10Consumable()
        {
            IReadOnlyList<ShopProduct> all = IapProductCatalog.AllProducts();
            Assert.AreEqual(15, all.Count, "đủ 15 gói tiền thật");
            Assert.AreEqual(15, all.Select(p => p.Id).Distinct().Count(), "mã sản phẩm không trùng");
            Assert.AreEqual(5, all.Count(IapProductCatalog.IsNonConsumable), "5 gói mua 1 lần (starter, no_ads, 3 gói theme)");
            Assert.AreEqual(10, all.Count(p => !IapProductCatalog.IsNonConsumable(p)), "10 gói tiêu hao (4 combo + 6 coin)");
            foreach (ShopProduct p in all)
            {
                Assert.Greater(p.PriceVnd, 0, p.Id);
                Assert.AreSame(p, IapProductCatalog.ById(p.Id), "tra ngược theo ID: " + p.Id);
            }
        }

        [Test]
        public void AdRules_SkipsEarlyLevels_NoAds_AndDevTrial()
        {
            Assert.AreEqual(11, AdRules.InterstitialMinLevel, "Miễn QC xen kẽ cho 10 màn làm quen (L1–L10), chỉ tính từ L11");
            for (int lv = 1; lv < AdRules.InterstitialMinLevel; lv++)
            {
                Assert.IsFalse(AdRules.CountsTowardInterstitial(noAds: false, isDevOrTrial: false, levelId: lv), $"L{lv} không đếm QC xen kẽ");
                Assert.IsFalse(AdRules.ShouldShowInterstitial(noAds: false, isDevOrTrial: false, levelId: lv, roundsSinceLastAd: 10, secondsSinceLastAd: 999));
            }
            Assert.IsFalse(AdRules.ShouldShowInterstitial(noAds: true, isDevOrTrial: false, levelId: 11, roundsSinceLastAd: 10, secondsSinceLastAd: 999), "đã mua Gỡ QC → không hiện");
            Assert.IsFalse(AdRules.ShouldShowInterstitial(noAds: false, isDevOrTrial: true, levelId: 11, roundsSinceLastAd: 10, secondsSinceLastAd: 999), "màn thử → không hiện");
        }

        [Test]
        public void AdRules_ShowsImmediatelyAfterLevel11FirstTime_ThenEvery2RoundsWithCooldownAndRewardedGrace()
        {
            Assert.AreEqual(60.0, AdRules.InterstitialCooldownSeconds, "Nghỉ tối thiểu 60 giây giữa 2 QC xen kẽ");
            Assert.AreEqual(60.0, AdRules.RewardedGraceSeconds, "Miễn QC xen kẽ 60 giây sau QC thưởng");
            Assert.IsFalse(AdRules.ShouldShowInterstitial(false, false, 10, 1, 100, hasShownInterstitial: false), "L10 vẫn trong 10 màn làm quen");
            Assert.IsTrue(AdRules.ShouldShowInterstitial(false, false, 11, 1, 10, hasShownInterstitial: false), "L11 lần đầu: chơi xong 1 ván là hiện QC xen kẽ ngay");
            Assert.IsFalse(AdRules.ShouldShowInterstitial(false, false, 11, 1, 10, secondsSinceLastRewarded: 30, hasShownInterstitial: false), "L11 lần đầu vẫn miễn nếu vừa xem QC thưởng");
            Assert.IsFalse(AdRules.ShouldShowInterstitial(false, false, 11, 1, 100, hasShownInterstitial: true), "từ lần 2 trở đi: chưa đủ 2 ván");
            Assert.IsFalse(AdRules.ShouldShowInterstitial(false, false, 11, 2, 45, hasShownInterstitial: true), "từ lần 2 trở đi: chưa hết thời gian nghỉ 60 giây");
            Assert.IsFalse(AdRules.ShouldShowInterstitial(false, false, 11, 2, 100, secondsSinceLastRewarded: 30, hasShownInterstitial: true), "vừa xem QC thưởng → miễn QC xen kẽ");
            Assert.IsTrue(AdRules.ShouldShowInterstitial(false, false, 11, 2, AdRules.InterstitialCooldownSeconds, AdRules.RewardedGraceSeconds, hasShownInterstitial: true), "L11+ đủ 2 ván + đủ cooldown + hết grace");
            Assert.IsTrue(AdRules.ShouldShowInterstitial(false, false, 0, 2, AdRules.InterstitialCooldownSeconds, hasShownInterstitial: true), "Vô tận đủ 2 ván + đủ cooldown");
        }

        [Test]
        public void Packages_Asmdef_LinkXml_AndGitignore_ConfiguredForUnityAdsAndIap()
        {
            string manifest = File.ReadAllText(Root + "Packages/manifest.json");
            StringAssert.Contains("\"com.unity.services.levelplay\":", manifest);
            StringAssert.DoesNotContain("\"com.unity.ads\":", manifest, "08/12: gỡ Advertisement Legacy — Unity Ads chỉ còn đấu giá qua LevelPlay");
            StringAssert.Contains("\"com.unity.purchasing\":", manifest);

            string asmdef = File.ReadAllText(Root + "Assets/_Game/Scripts/App/SuitMerge.App.asmdef");
            StringAssert.Contains("SUITMERGE_UNITY_ADS", asmdef);
            StringAssert.Contains("SUITMERGE_UNITY_IAP", asmdef);
            StringAssert.Contains("Unity.LevelPlay", asmdef);
            StringAssert.Contains("com.unity.services.levelplay", asmdef);
            StringAssert.DoesNotContain("UnityEngine.Advertisements", asmdef);
            StringAssert.Contains("Unity.Purchasing", asmdef);

            string link = File.ReadAllText(Root + "Assets/link.xml");
            StringAssert.Contains("Unity.LevelPlay", link);
            StringAssert.Contains("Unity.Purchasing", link);

            string gitignore = File.ReadAllText(Root + ".gitignore");
            StringAssert.Contains("monetization_config.local.json", gitignore);
            StringAssert.Contains("google-services.json", gitignore);

            string sample = File.ReadAllText(Root + "Assets/_Game/Data/Config/Resources/monetization_config.json");
            foreach (string s in new[] { "androidAppKey", "rewardedAndroid", "interstitialAndroid", "YOUR_" })
                StringAssert.Contains(s, sample, "File mẫu (đẩy GitHub) chỉ chứa giá trị giả");
            string strings = File.ReadAllText(Root + "Assets/_Game/Data/Localization/Resources/strings.json");
            StringAssert.Contains("ad.unavailable_title", strings);
            StringAssert.Contains("ad.unavailable_body", strings);
        }

        [Test]
        public void AppServices_WiredToUnityAds_UnityIap_ShopAndRevive()
        {
            string adSrc = File.ReadAllText(Root + "Assets/_Game/Scripts/App/AdService.cs");
            foreach (string s in new[] { "LevelPlay.Init", "OnInitSuccess", "LevelPlayRewardedAd", "LevelPlayInterstitialAd", "OnAdRewarded", "IsAdReady", "SaveData.NoAds", "AudioListener.pause" })
                StringAssert.Contains(s, adSrc);
            StringAssert.DoesNotContain("UnityEngine.Advertisements", adSrc);

            string storeSrc = File.ReadAllText(Root + "Assets/_Game/Scripts/App/StoreService.cs");
            foreach (string s in new[] { "UnityIAPServices.StoreController()", "FetchProducts", "PurchaseProduct", "ConfirmPurchase", "RestoreTransactions", "OnPurchasePending", "OnPurchaseFailed", "IapProductCatalog.AllProducts()", "ProductType.NonConsumable", "ProductType.Consumable" })
                StringAssert.Contains(s, storeSrc);

            string shopSrc = File.ReadAllText(Root + "Assets/_Game/Scripts/App/ShopController.cs");
            StringAssert.Contains("StoreService.Buy", shopSrc);
            StringAssert.Contains("StoreService.Restore", shopSrc);
            StringAssert.Contains("AdService.ShowRewarded", shopSrc);
            StringAssert.Contains("ad.unavailable_body", shopSrc);

            string gameSrc = string.Concat(System.Array.ConvertAll(Directory.GetFiles(Root + "Assets/_Game/Scripts/App", "GameBootstrap*.cs"), File.ReadAllText));
            StringAssert.Contains("AdService.ShowRewarded", gameSrc);
            StringAssert.Contains("AdService.RecordRoundFinished", gameSrc);
            StringAssert.Contains("AdService.TryShowInterstitial", gameSrc);
            StringAssert.Contains("ShowAdUnavailable", gameSrc);
        }

        [Test]
        public void CellView_SigilAndStone_AlwaysPlacedBelowCard_EvenWhenBackgroundIsOnCellRoot()
        {
            string cellSrc = File.ReadAllText(Root + "Assets/_Game/Scripts/View/Board/CellView.cs");
            StringAssert.Contains("UnderCardBaseIndex()", cellSrc, "dùng chỉ số an toàn thay vì lấy sibling của root cell");
            StringAssert.Contains("EnsureSigilBelowCard()", cellSrc, "luôn đảm bảo 3 lớp Ô Ấn nằm dưới lá bài");
            StringAssert.Contains("background.transform.parent == transform", cellSrc, "chỉ cộng trên background nếu background thật sự là con của ô");
            Assert.IsFalse(cellSrc.Contains("int at = background.transform.GetSiblingIndex() + 1;"), "không được lấy thẳng sibling index của background trên root Cell_Velvet");
            Assert.IsFalse(cellSrc.Contains("_stone.transform.SetSiblingIndex(background.transform.GetSiblingIndex() + 1);"), "đá cũng không được lấy thẳng sibling index của background trên root");
        }

        [Test]
        public void HandView_AndBuilder_PlaceHandAfterHud_SoDraggedCardRendersAboveUpNext()
        {
            string handSrc = File.ReadAllText(Root + "Assets/_Game/Scripts/View/Hand/HandView.cs");
            StringAssert.Contains("hand.parent.Find(\"Hud\")", handSrc, "HandView tự đặt sau Hud lúc chạy");
            StringAssert.Contains("hand.SetSiblingIndex(hud.GetSiblingIndex())", handSrc, "di chuyển Hand sang ngay sau Hud (trước Hướng dẫn / Fx)");

            string b1Src = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/GameScreenBuilder.cs");
            StringAssert.Contains("handNode.SetSiblingIndex(hud.GetSiblingIndex())", b1Src, "GameScreenBuilder giữ Hand sau Hud khi dựng lại scene");
        }

        [Test]
        public void CheatAdsToggle_AndShopMinProcessing_WiredAndLocalized()
        {
            string cheatService = File.ReadAllText(Root + "Assets/_Game/Scripts/App/CheatService.cs");
            StringAssert.Contains("ToggleAds()", cheatService);
            StringAssert.Contains("SaveData.NoAds", cheatService);
            StringAssert.Contains("ReloadInterstitialIfNeeded", cheatService);

            string cheatPopup = File.ReadAllText(Root + "Assets/_Game/Scripts/View/Popups/CheatPopup.cs");
            StringAssert.Contains("ToggleAdsClicked", cheatPopup);
            StringAssert.Contains("SetAdsEnabled", cheatPopup);

            string cheatBuilder = File.ReadAllText(Root + "Assets/_Game/Scripts/Editor/Builders/CheatPanelBuilder.cs");
            StringAssert.Contains("adsToggleButton", cheatBuilder);
            StringAssert.Contains("adsToggleLabel", cheatBuilder);

            string home = File.ReadAllText(Root + "Assets/_Game/Scripts/App/HomeController.cs");
            StringAssert.Contains("OnCheatToggleAds", home);

            string shop = File.ReadAllText(Root + "Assets/_Game/Scripts/App/ShopController.cs");
            StringAssert.Contains("MinProcessingSeconds", shop);
            StringAssert.Contains("FinishProcessing", shop);

            string strings = File.ReadAllText(Root + "Assets/_Game/Data/Localization/Resources/strings.json");
            foreach (string key in new[] { "cheat.ads.on", "cheat.ads.off", "cheat.ads.done_on", "cheat.ads.done_off" })
                StringAssert.Contains(key, strings);
        }
    }
}
