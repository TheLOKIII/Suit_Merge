using SuitMerge.View.Popups;
using UnityEngine;

namespace SuitMerge.View.Shop
{
    /// <summary>
    /// Bước K2 (Figma 54): "ĐANG XỬ LÝ" — vòng chờ xoay, không có nút (chặn chạm tới khi cửa hàng giả lập trả lời).
    /// </summary>
    public class ShopProcessingPopup : PopupView
    {
        [SerializeField] private RectTransform spinner;
        [Tooltip("Độ / giây (âm = theo chiều kim đồng hồ).")]
        [SerializeField] private float speed = -300f;

        public void Show() => Open();

        private void Update()
        {
            if (spinner != null) spinner.Rotate(0f, 0f, speed * Time.unscaledDeltaTime);
        }
    }
}
