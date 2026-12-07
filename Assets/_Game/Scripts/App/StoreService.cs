using System;
using System.Collections;
using System.Collections.Generic;
using SuitMerge.Core.Shop;
using UnityEngine;
#if SUITMERGE_UNITY_IAP
using UnityEngine.Purchasing;
#endif

namespace SuitMerge.App
{
    /// <summary>
    /// Nâng cấp Unity IAP 5.x (<c>com.unity.purchasing</c> 5.1.2, 07/12):
    /// dùng kiến trúc hướng sự kiện mới <c>UnityIAPServices.StoreController()</c> + <c>Connect()</c> + <c>FetchProducts()</c>
    /// + <c>PurchaseProduct()</c> + <c>ConfirmPurchase()</c> + <c>RestoreTransactions()</c>.
    /// Đăng ký đủ 15 sản phẩm từ <see cref="IapProductCatalog"/> (5 gói mua 1 lần + 10 gói tiêu hao);
    /// FakeStore của IAP 5 mặc định ẩn hộp thoại xám trong Editor (<c>FakeStoreUIMode.Default</c>, khớp Q14-B).
    /// </summary>
    public sealed class StoreService : MonoBehaviour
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
        private bool _initializing;
        private string _pendingProductId;
        private Action<StoreOutcome> _pendingBuy;
        private StoreController _controller;
#endif

        private void Init()
        {
#if SUITMERGE_UNITY_IAP
            if (_ready || _initializing) return;
            InitAsync();
#else
            _ready = true;
            Debug.Log("[Suit Merge · IAP] Chưa cài com.unity.purchasing 5.x — chạy cửa hàng giả lập dự phòng.");
            StoreReady?.Invoke();
#endif
        }

#if SUITMERGE_UNITY_IAP
        private async void InitAsync()
        {
            _initializing = true;
            try
            {
                if (_controller == null)
                {
                    _controller = UnityIAPServices.StoreController();
                    _controller.OnStoreDisconnected += OnStoreDisconnected;
                    _controller.OnProductsFetched += OnProductsFetched;
                    _controller.OnProductsFetchFailed += OnProductsFetchFailed;
                    _controller.OnPurchasesFetched += OnPurchasesFetched;
                    _controller.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
                    _controller.OnPurchasePending += OnPurchasePending;
                    _controller.OnPurchaseConfirmed += OnPurchaseConfirmed;
                    _controller.OnPurchaseFailed += OnPurchaseFailed;
                }

                IReadOnlyList<ShopProduct> catalog = IapProductCatalog.AllProducts();
                Debug.Log($"[Suit Merge · IAP] Khởi tạo Unity IAP 5 ({catalog.Count} gói)...");
                await _controller.Connect();
                if (this == null) return;

                var defs = new List<ProductDefinition>(catalog.Count);
                foreach (ShopProduct p in catalog)
                {
                    ProductType type = IapProductCatalog.IsNonConsumable(p) ? ProductType.NonConsumable : ProductType.Consumable;
                    defs.Add(new ProductDefinition(p.Id, type));
                }
                _controller.FetchProducts(defs);
            }
            catch (Exception ex)
            {
                _initializing = false;
                _ready = false;
                Debug.LogWarning($"[Suit Merge · IAP] Kết nối Unity IAP 5 thất bại: {ex.Message}");
            }
        }

        private void OnDestroy()
        {
            if (_controller == null) return;
            _controller.OnStoreDisconnected -= OnStoreDisconnected;
            _controller.OnProductsFetched -= OnProductsFetched;
            _controller.OnProductsFetchFailed -= OnProductsFetchFailed;
            _controller.OnPurchasesFetched -= OnPurchasesFetched;
            _controller.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
            _controller.OnPurchasePending -= OnPurchasePending;
            _controller.OnPurchaseConfirmed -= OnPurchaseConfirmed;
            _controller.OnPurchaseFailed -= OnPurchaseFailed;
        }
#endif

        private string GetLocalizedPriceInternal(string productId)
        {
#if SUITMERGE_UNITY_IAP
            if (!_ready || _controller == null || string.IsNullOrEmpty(productId)) return null;
            Product p = _controller.GetProductById(productId);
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
            Product p = _controller.GetProductById(product.Id);
            if (p == null || !p.availableToPurchase)
            {
                Debug.LogWarning($"[Suit Merge · IAP] Sản phẩm chưa sẵn sàng trên Store: {product.Id}");
                onComplete?.Invoke(StoreOutcome.Failed);
                return;
            }
            _pendingProductId = product.Id;
            _pendingBuy = onComplete;
            _controller.PurchaseProduct(p);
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
            _controller.RestoreTransactions((ok, err) =>
            {
                if (this == null) return;
                Debug.Log($"[Suit Merge · IAP] Khôi phục giao dịch IAP 5: {ok} {err}");
                SyncOwnedFromOrderList(_controller.GetPurchases());
                onComplete?.Invoke(CollectSavedNonConsumables());
            });
#else
            StartCoroutine(FallbackRestore(onComplete));
#endif
        }

#if SUITMERGE_UNITY_IAP
        private void OnStoreDisconnected(StoreConnectionFailureDescription desc)
        {
            _ready = false;
            _initializing = false;
            Debug.LogWarning($"[Suit Merge · IAP] Mất kết nối Store: {desc?.Message}");
        }

        private void OnProductsFetched(List<Product> products)
        {
            _ready = true;
            _initializing = false;
            Debug.Log($"[Suit Merge · IAP] Unity IAP 5 sẵn sàng ({products?.Count ?? 0} gói).");
            _controller.FetchPurchases();
            StoreReady?.Invoke();
        }

        private void OnProductsFetchFailed(ProductFetchFailed failed)
        {
            _ready = false;
            _initializing = false;
            Debug.LogWarning($"[Suit Merge · IAP] Không tải được danh sách gói IAP 5: {failed?.FailureReason}");
        }

        private void OnPurchasesFetched(Orders orders)
        {
            if (orders == null) return;
            SyncOwnedFromOrderList(orders.ConfirmedOrders);
        }

        private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription desc)
        {
            Debug.LogWarning($"[Suit Merge · IAP] Không đọc được lịch sử mua: {desc?.FailureReason} — {desc?.Message}");
        }

        private void OnPurchasePending(PendingOrder pendingOrder)
        {
            string id = FirstProductId(pendingOrder);
            Debug.Log($"[Suit Merge · IAP] Mua thành công (IAP 5): {id}");
            if (_pendingBuy != null && string.Equals(_pendingProductId, id, StringComparison.Ordinal))
            {
                Action<StoreOutcome> cb = _pendingBuy;
                _pendingBuy = null;
                _pendingProductId = null;
                cb.Invoke(StoreOutcome.Success);
            }
            else if (!string.IsNullOrEmpty(id))
            {
                // Giao dịch tồn đọng / tự khôi phục lúc mở app → cấp quyền NonConsumable an toàn
                GrantEntitlementOnly(id);
            }
            _controller.ConfirmPurchase(pendingOrder);
        }

        private void OnPurchaseConfirmed(Order order)
        {
            string id = FirstProductId(order);
            if (!string.IsNullOrEmpty(id))
                Debug.Log($"[Suit Merge · IAP] Đã xác nhận giao dịch: {id}");
        }

        private void OnPurchaseFailed(FailedOrder failedOrder)
        {
            string id = FirstProductId(failedOrder);
            PurchaseFailureReason reason = failedOrder != null ? failedOrder.FailureReason : PurchaseFailureReason.Unknown;
            string detail = failedOrder?.Details;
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

        private static string FirstProductId(Order order)
        {
            IReadOnlyList<CartItem> items = order?.CartOrdered?.Items();
            if (items == null || items.Count == 0) return null;
            return items[0]?.Product?.definition?.id;
        }

        private static void SyncOwnedFromOrderList<T>(IReadOnlyList<T> orders) where T : Order
        {
            if (orders == null) return;
            for (int i = 0; i < orders.Count; i++)
            {
                IReadOnlyList<CartItem> items = orders[i]?.CartOrdered?.Items();
                if (items == null) continue;
                for (int j = 0; j < items.Count; j++)
                {
                    Product p = items[j]?.Product;
                    if (p != null && p.definition != null && p.definition.type == ProductType.NonConsumable)
                        GrantEntitlementOnly(p.definition.id);
                }
            }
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
