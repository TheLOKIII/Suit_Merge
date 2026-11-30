using System;
using SuitMerge.View.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Collection
{
    /// <summary>
    /// Bước K3 (Figma 08): tab Bộ sưu tập — BỘ SƯU TẬP + ví coin · "Đã có 1/3 theme" · ảnh lớn theme đang xem ·
    /// 3 ô theme · "✓ ĐANG DÙNG VELVET NIGHT". Chỉ hiển thị + báo sự kiện; CollectionController (App) quyết định.
    /// </summary>
    public class CollectionPage : MonoBehaviour
    {
        [SerializeField] private CoinCounter coinCounter;
        [SerializeField] private Button coinPlusButton;
        [SerializeField] private TextMeshProUGUI ownedText;
        [SerializeField] private Image preview;
        [Tooltip("Theo thứ tự ThemeCatalog: Velvet, Thủy Mặc, Midnight Neon.")]
        [SerializeField] private ThemeTile[] tiles;
        [SerializeField] private TextMeshProUGUI usingText;

        public event Action<int> TileClicked;
        public event Action CoinsClicked;

        private bool _ready;

        private void Init()
        {
            if (_ready) return;
            _ready = true;
            for (int i = 0; i < tiles.Length; i++)
            {
                int index = i;
                if (tiles[i] != null && tiles[i].Button != null) tiles[i].Button.onClick.AddListener(() => TileClicked?.Invoke(index));
            }
            if (coinPlusButton != null) coinPlusButton.onClick.AddListener(() => CoinsClicked?.Invoke());
        }

        private void Awake() => Init();

        public void SetCoins(int coins, bool animate)
        {
            Init();
            if (coinCounter != null) coinCounter.Set(coins, animate);
        }

        public void SetOwnedText(string text)
        {
            if (ownedText != null) ownedText.text = text;
        }

        public void SetUsingText(string text)
        {
            if (usingText != null) usingText.text = text;
        }

        public void SetPreview(Sprite sprite)
        {
            if (preview != null && sprite != null) preview.sprite = sprite;
        }

        public void SetTile(int index, string themeName, bool owned, bool released)
        {
            if (index >= 0 && index < tiles.Length && tiles[index] != null) tiles[index].Set(themeName, owned, released);
        }
    }
}
