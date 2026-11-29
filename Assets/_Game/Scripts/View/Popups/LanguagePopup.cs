using System;
using SuitMerge.Core.Localization;
using SuitMerge.View.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước B4 (Velvet, Figma 71 NGÔN NGỮ): 2 hàng Tiếng Việt / English — bấm hàng nào đổi ngôn ngữ ngay, hàng đang chọn có dấu ✓.
    /// XONG / ✕ đóng popup (mở từ hàng Ngôn ngữ trong Cài đặt).
    /// </summary>
    public class LanguagePopup : PopupView
    {
        [SerializeField] private Button vietnameseRow;
        [SerializeField] private Button englishRow;
        [SerializeField] private GameObject vietnameseCheck;
        [SerializeField] private GameObject englishCheck;
        [SerializeField] private Button doneButton;
        [SerializeField] private Button closeButton;

        public event Action Closed;

        private void Awake()
        {
            vietnameseRow.onClick.AddListener(() => Pick(StringTable.Vietnamese));
            englishRow.onClick.AddListener(() => Pick(StringTable.English));
            doneButton.onClick.AddListener(Close);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
        }

        public void Show()
        {
            Refresh();
            Open();
        }

        private void Pick(string language)
        {
            Loc.SetLanguage(language);
            Refresh();
        }

        private void Close()
        {
            Hide();
            Closed?.Invoke();
        }

        private void Refresh()
        {
            bool en = Loc.IsEnglish;
            if (vietnameseCheck != null) vietnameseCheck.SetActive(!en);
            if (englishCheck != null) englishCheck.SetActive(en);
        }
    }
}
