using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>
    /// Level Editor (13/12): trạng thái đang sửa, dạng ScriptableObject để hệ Undo của Unity (Ctrl+Z / Ctrl+Y) ghi lại được.
    /// Màn đang sửa lưu dưới dạng chữ JSON (đúng định dạng <c>LevelWriter</c>); hoàn tác chỉ cần đọc lại chữ này.
    /// Không lưu thành asset (DontSave).
    /// </summary>
    public sealed class LevelEditorState : ScriptableObject
    {
        /// <summary>Đường dẫn file đang mở (Assets/...).</summary>
        public string path;
        /// <summary>Nội dung màn đang sửa.</summary>
        public string json;
    }
}
