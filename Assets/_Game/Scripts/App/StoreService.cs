using System;
using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Shop;
using UnityEngine;
#if SUITMERGE_UNITY_IAP
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif

namespace SuitMerge.App
{
    /// <summary>
    /// Đợt A (06/12, Q4-A): dịch vụ mua hàng IAP thật qua Unity IAP 4.x (<c>com.unity.purchasing</c>).
    /// Đăng ký đủ 15 sản phẩm từ <see cref="IapProductCatalog"/> (5 gói mua 1 lần + 10 gói tiêu hao),
    /// hỗ trợ đọc giá bản địa từ Store, Khôi phục giao dịch và hộp thoại test chuẩn trên Editor / Windows.
    /// </summary>
    public sealed class StoreService : MonoBehaviour
#if SUITMERGE_UNITY_IAP
        , IDetailedStoreListener
#endif
    {
        private static StoreService _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _instance = null;

        public static event Action StoreReady;

        public static void EnsureInitialized() => Instance();

        public static bool IsReady => _instance != null && _instance._ready;

        public static string GetLocalizedPrice(string productId) =>
            _instance != null ? _instance.GetLocalizedPriceInternal(productId) : null;

        public static void Buy(ShopProduct product, Action<StoreOutcome> onComplete) =>
            Instance().BuyInternal(product, onComplete);

        public static void Restore(Action<IReadOnlyList<string>> onComplete) =>
            Instance().RestoreInternal(onComplete);

        private static StoreService Instance()
        {
            if (_instance != null) return _instance;
            var go = new GameObject("SuitMerge.StoreService");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<StoreService>();
            _instance.Init();
            return _instance;
        }

        private bool _ready;
#if SUITMERGE_UNITY_IAP
        private string _pendingProductId;
        private Action<StoreOutcome> _pendingBuy;
        private IStoreController _controller;
        private IExtensionProvider _extensions;
#endif

        private void Init()
        {
#if SUITMERGE_UNITY_IAP
            if (_ready) return;
            var module = StandardPurchasingModule.Instance();
#if UNITY_EDITOR || UNITY_STANDALONE
            // Q14-B (06/12): ẩn bảng xám FakeStore trong Editor → bấm Mua đi thẳng vào UI "Đang xử lý → Mua thành công".
            // Trên Android thật luôn dùng Google Play Billing chính thức.
            module.useFakeStoreUIMode = FakeStoreUIMode.Default;
#endif
            var builder = ConfigurationBuilder.Instance(module);
            foreach (ShopProduct p in IapProductCatalog.AllProducts())
            {
                ProductType type = IapProductCatalog.IsNonConsumable(p) ? ProductType.NonConsumable : ProductType.Consumable;
                builder.AddProduct(p.Id, type);
            }
            Debug.Log($"[Suit Merge · IAP] Khởi tạo Unity IAP ({IapProductCatalog.AllProducts().Count} gói)...");
            UnityPurchasing.Initialize(this, builder);
#else
            _ready = true;
            Debug.Log("[Suit Merge · IAP] Chưa cài com.unity.purchasing — chạy cửa hàng giả lập dự phòng.");
            StoreReady?.Invoke();
#endif
        }

        private string GetLocalizedPriceInternal(string productId)
        {
#if SUITMERGE_UNITY_IAP
            if (!_ready || _controller == null || string.IsNullOrEmpty(productId)) return null;
            Product p = _controller.products.WithID(productId);
            if (p == null || p.metadata == null || string.IsNullOrEmpty(p.metadata.localizedPriceString)) return null;
#if UNITY_EDITOR || UNITY_STANDALONE
            // FakeStore của Unity trả "$0.01" mặc định → giữ giá VNĐ đẹp đã thiết kế khi test trên máy tính
            if (p.metadata.localizedPrice <= 0.02m) return null;
#endif
            return p.metadata.localizedPriceString;
#else
            return null;
#endif
        }

        private void BuyInternal(ShopProduct product, Action<StoreOutcome> onComplete)
        {
            if (product == null)
            {
                onComplete?.Invoke(StoreOutcome.Failed);
                return;
            }
#if SUITMERGE_UNITY_IAP
#if !UNITY_EDITOR && !UNITY_STANDALONE
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                onComplete?.Invoke(StoreOutcome.Offline);
                return;
            }
#endif
            if (!_ready || _controller == null)
            {
                Init();
                onComplete?.Invoke(StoreOutcome.Offline);
                return;
            }
            Product p = _controller.products.WithID(product.Id);
            if (p == null || !p.availableToPurchase)
            {
                Debug.LogWarning($"[Suit Merge · IAP] Sản phẩm chưa sẵn sàng trên Store: {product.Id}");
                onComplete?.Invoke(StoreOutcome.Failed);
                return;
            }
            _pendingProductId = product.Id;
            _pendingBuy = onComplete;
            _controller.InitiatePurchase(p);
#else
            StartCoroutine(FallbackBuy(product, onComplete));
#endif
        }

        private void RestoreInternal(Action<IReadOnlyList<string>> onComplete)
        {
#if SUITMERGE_UNITY_IAP
            if (!_ready || _controller == null)
            {
                onComplete?.Invoke(CollectSavedNonConsumables());
                return;
            }
#if UNITY_IOS || UNITY_STANDALONE_OSX
            if (_extensions != null)
            {
                _extensions.GetExtension<IAppleExtensions>().RestoreTransactions((ok, err) =>
                {
                    Debug.Log($"[Suit Merge · IAP] Apple RestoreTransactions: {ok} {err}");
                    onComplete?.Invoke(SyncOwnedNonConsumables());
                });
                return;
            }
#endif
            onComplete?.Invoke(SyncOwnedNonConsumables());
#else
            StartCoroutine(FallbackRestore(onComplete));
#endif
        }

#if SUITMERGE_UNITY_IAP
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _controller = controller;
            _extensions = extensions;
            _ready = true;
            SyncOwnedNonConsumables();
            Debug.Log("[Suit Merge · IAP] Unity IAP sẵn sàng.");
            StoreReady?.Invoke();
        }

        public void OnInitializeFailed(InitializationFailureReason error) => OnInitializeFailed(error, null);

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            _ready = false;
            Debug.LogWarning($"[Suit Merge · IAP] Khởi tạo thất bại: {error} — {message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
        {
            string id = purchaseEvent.purchasedProduct.definition.id;
            Debug.Log($"[Suit Merge · IAP] Mua thành công: {id}");
            if (_pendingBuy != null && string.Equals(_pendingProductId, id, StringComparison.Ordinal))
            {
                Action<StoreOutcome> cb = _pendingBuy;
                _pendingBuy = null;
                _pendingProductId = null;
                cb.Invoke(StoreOutcome.Success);
            }
            else
            {
                // Giao dịch tồn đọng / tự khôi phục lúc mở app → cấp quyền NonConsumable an toàn
                GrantEntitlementOnly(id);
            }
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason) =>
            FinishFailed(product?.definition?.id, failureReason, null);

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription) =>
            FinishFailed(product?.definition?.id, failureDescription?.reason ?? PurchaseFailureReason.Unknown, failureDescription?.message);

        private void FinishFailed(string id, PurchaseFailureReason reason, string detail)
        {
            Debug.LogWarning($"[Suit Merge · IAP] Mua thất bại ({id}): {reason} — {detail}");
            if (_pendingBuy == null) return;
            Action<StoreOutcome> cb = _pendingBuy;
            _pendingBuy = null;
            _pendingProductId = null;

            StoreOutcome outcome;
            if (reason == PurchaseFailureReason.UserCancelled) outcome = StoreOutcome.Cancelled;
            else if (reason == PurchaseFailureReason.PurchasingUnavailable || Application.internetReachability == NetworkReachability.NotReachable)
                outcome = StoreOutcome.Offline;
            else outcome = StoreOutcome.Failed;
            cb.Invoke(outcome);
        }

        private List<string> SyncOwnedNonConsumables()
        {
            if (_controller != null)
            {
                foreach (Product p in _controller.products.all)
                    if (p != null && p.hasReceipt && p.definition.type == ProductType.NonConsumable)
                        GrantEntitlementOnly(p.definition.id);
            }
            return CollectSavedNonConsumables();
        }

        private static void GrantEntitlementOnly(string productId)
        {
            ShopProduct sp = IapProductCatalog.ById(productId);
            if (sp == null) return;
            if (sp.Kind == ProductKind.NoAds && !SaveData.NoAds) SaveData.NoAds = true;
            else if (sp.Kind == ProductKind.Starter && !SaveData.StarterBought) SaveData.StarterBought = true;
            else if (sp.Kind == ProductKind.ThemeBundle) ThemeService.Unlock(sp);
        }
#else
        private IEnumerator FallbackBuy(ShopProduct product, Action<StoreOutcome> onComplete)
        {
            yield return new WaitForSecondsRealtime(FakeStore.ProcessingSeconds);
            StoreOutcome outcome = FakeStore.NextOutcome;
            Debug.Log($"[Suit Merge · IAP] Cửa hàng giả lập: {product.Id} → {outcome}");
            onComplete?.Invoke(outcome);
        }

        private IEnumerator FallbackRestore(Action<IReadOnlyList<string>> onComplete)
        {
            yield return new WaitForSecondsRealtime(FakeStore.ProcessingSeconds);
            onComplete?.Invoke(CollectSavedNonConsumables());
        }
#endif

        private static List<string> CollectSavedNonConsumables()
        {
            var ids = new List<string>();
            if (SaveData.NoAds) ids.Add(ShopCatalog.NoAds.Id);
            List<string> ownedThemes = SaveData.OwnedThemes;
            foreach (ThemeInfo t in ThemeCatalog.All)
                if (!t.IsDefault && ThemeRules.IsOwned(t.Id, ownedThemes) && t.Bundle != null)
                    ids.Add(t.Bundle.Id);
            return ids;
        }
    }
}
