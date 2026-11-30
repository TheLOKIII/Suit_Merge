using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2 (Figma 07): 1 ô booster trong mục BOOSTER — đã mở: nút vàng giá coin; chưa mở: phủ tối + ổ khoá
    /// + nút xám "MÀN 18".
    /// </summary>
    public class ShopBoosterTile : MonoBehaviour
    {
        [SerializeField] private BoosterType type;
        [SerializeField] private Button buyButton;
        [Tooltip("Nút vàng giá coin (hiện khi đã mở).")]
        [SerializeField] private GameObject openLook;
        [Tooltip("Phủ tối + ổ khoá + nút xám MÀN N (hiện khi chưa mở).")]
        [SerializeField] private GameObject lockedLook;
        [Tooltip("\"Mở từ màn 4\".")]
        [SerializeField] private TextMeshProUGUI unlockText;
        [Tooltip("Chữ trên nút xám: \"MÀN 18\".")]
        [SerializeField] private TextMeshProUGUI lockedLabel;

        public BoosterType Type => type;
        public Button BuyButton => buyButton;

        public void SetUnlocked(bool unlocked)
        {
            int level = ShopCatalog.BoosterUnlockLevel(type);
            if (unlockText != null) unlockText.text = Loc.Format("shop.unlock_at", level);
            if (lockedLabel != null) lockedLabel.text = Loc.Format("home.level", level);
            if (openLook != null) openLook.SetActive(unlocked);
            if (lockedLook != null) lockedLook.SetActive(!unlocked);
            if (buyButton != null) buyButton.interactable = unlocked;
        }
    }
}
