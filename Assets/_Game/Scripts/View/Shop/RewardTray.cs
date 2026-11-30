using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2 (Figma 52 / 53 / 55): khay vật phẩm — tối đa 5 ô 84 (coin trước, rồi Undo · Swap · Hammer · Joker),
    /// hàng 1 tối đa 3 ô, hàng 2 phần còn lại, mỗi hàng căn giữa. Khay cao 116 (1 hàng) hoặc 212 (2 hàng).
    /// </summary>
    public class RewardTray : MonoBehaviour
    {
        [Tooltip("5 ô (Ô vật phẩm) theo thứ tự dựng — vị trí được xếp lại lúc hiện.")]
        [SerializeField] private RectTransform[] slots;
        [SerializeField] private Image[] icons;
        [SerializeField] private TextMeshProUGUI[] counts;
        [SerializeField] private Sprite coinIcon;
        [Tooltip("Icon booster theo thứ tự Undo, Swap, Hammer, Joker.")]
        [SerializeField] private Sprite[] boosterIcons;

        private const float Slot = 84f;
        private const float Gap = 12f;
        private const float Pad = 16f;

        /// <summary>Hiện phần thưởng; trả chiều cao khay.</summary>
        public float Show(ShopReward reward)
        {
            var items = new List<(Sprite icon, string count)>();
            if (reward != null)
            {
                if (reward.Coins > 0) items.Add((coinIcon, Loc.Number(reward.Coins)));
                for (int i = 0; i < 4; i++)
                {
                    int n = reward.Booster((BoosterType)i);
                    if (n > 0 && boosterIcons != null && i < boosterIcons.Length) items.Add((boosterIcons[i], "×" + n));
                }
            }

            int total = Mathf.Min(items.Count, slots.Length);
            int firstRow = total <= 3 ? total : (total + 1) / 2;
            int rows = total == 0 ? 1 : total <= 3 ? 1 : 2;
            var tray = (RectTransform)transform;
            float width = tray.sizeDelta.x;

            for (int i = 0; i < slots.Length; i++)
            {
                bool on = i < total;
                slots[i].gameObject.SetActive(on);
                if (!on) continue;
                icons[i].sprite = items[i].icon;
                counts[i].text = items[i].count;

                int row = i < firstRow ? 0 : 1;
                int inRow = row == 0 ? firstRow : total - firstRow;
                int col = row == 0 ? i : i - firstRow;
                float rowWidth = inRow * Slot + (inRow - 1) * Gap;
                float x = (width - rowWidth) / 2f + col * (Slot + Gap);
                float y = Pad + row * (Slot + Gap);
                slots[i].anchoredPosition = new Vector2(x, -y);
            }

            float height = Pad * 2f + rows * Slot + (rows - 1) * Gap;
            tray.sizeDelta = new Vector2(width, height);
            return height;
        }
    }
}
