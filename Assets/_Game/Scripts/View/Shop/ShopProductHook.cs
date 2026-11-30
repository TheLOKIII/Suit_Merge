using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2: gắn lên 1 nút trong trang Cửa hàng để báo gói nào được bấm.
    /// <see cref="Details"/> = bấm vào thân thẻ (mở popup chi tiết 52 / 53); không thì là nút giá (mua ngay).
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ShopProductHook : MonoBehaviour
    {
        [SerializeField] private string productId;
        [SerializeField] private bool details;

        public string ProductId => productId;
        public bool Details => details;
        public Button Button => GetComponent<Button>();
    }
}
