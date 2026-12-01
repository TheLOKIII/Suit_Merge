using UnityEngine;

namespace SuitMerge.View.Layout
{
    /// <summary>
    /// Bước R (01/12): dấu của builder "Bố cục co giãn" trên mỗi đối tượng đã được ghim theo vùng màn hình.
    /// Lưu neo gốc (lúc builder đặt theo toạ độ Figma) để bước "Bỏ ghim" trả lại đúng như cũ trước khi các builder khác dựng lại.
    /// Không làm gì lúc chạy game.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LayoutPin : MonoBehaviour
    {
        [Tooltip("Neo gốc (anchorMin) trước khi ghim.")]
        public Vector2 designAnchorMin;
        [Tooltip("Neo gốc (anchorMax) trước khi ghim.")]
        public Vector2 designAnchorMax;
        [Tooltip("Cách ghim: ngang · dọc (chỉ để xem).")]
        public string mode;
    }
}
