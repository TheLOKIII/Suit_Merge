using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Collection
{
    /// <summary>
    /// Bước K3 (Figma 08): 1 ô theme 140×112 trong Bộ sưu tập — ảnh theme · khung vàng · tên.
    /// Chưa có: phủ tối 45 % + ổ khoá; chưa mở bán: thêm nhãn "Sắp ra mắt".
    /// </summary>
    public class ThemeTile : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private GameObject dim;
        [SerializeField] private GameObject lockIcon;
        [SerializeField] private GameObject comingTag;

        public Button Button => button;

        public void Set(string themeName, bool owned, bool released)
        {
            if (nameText != null) nameText.text = themeName;
            if (dim != null) dim.SetActive(!owned);
            if (lockIcon != null) lockIcon.SetActive(!owned);
            if (comingTag != null) comingTag.SetActive(!released);
        }
    }
}
