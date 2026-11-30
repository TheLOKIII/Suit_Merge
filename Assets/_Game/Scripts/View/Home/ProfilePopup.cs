using System;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 70 HỒ SƠ): chọn 1 trong 6 avatar (khung vàng sáng + dấu ✓ ở ảnh đang chọn) · "Tên: …" + nút ĐỔI
    /// (sửa tên tại chỗ) · LƯU · ✕ (đóng, không lưu).
    /// </summary>
    public class ProfilePopup : PopupView
    {
        [SerializeField] private Button[] avatarButtons;
        [SerializeField] private Image[] avatarFrames;
        [SerializeField] private Sprite frameDefault;
        [SerializeField] private Sprite frameSelected;
        [Tooltip("Dấu ✓ — dời tới góc dưới-phải avatar đang chọn.")]
        [SerializeField] private RectTransform selectedMark;
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private Button editButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button closeButton;

        /// <summary>LƯU: (avatar, tên).</summary>
        public event Action<int, string> Saved;

        private int _avatar;

        private void Awake()
        {
            for (int i = 0; i < avatarButtons.Length; i++)
            {
                int index = i;
                avatarButtons[i].onClick.AddListener(() => Select(index));
            }
            editButton.onClick.AddListener(() =>
            {
                nameInput.interactable = true;
                nameInput.Select();
                nameInput.ActivateInputField();
            });
            nameInput.onEndEdit.AddListener(_ => nameInput.interactable = false);
            saveButton.onClick.AddListener(() =>
            {
                Saved?.Invoke(_avatar, nameInput.text);
                Hide();
            });
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(int avatar, string playerName, int maxNameLength)
        {
            nameInput.characterLimit = maxNameLength;
            nameInput.text = string.IsNullOrEmpty(playerName) ? Loc.Get("home.player") : playerName;
            nameInput.interactable = false;
            Select(avatar);
            Open();
        }

        private void Select(int index)
        {
            _avatar = Mathf.Clamp(index, 0, avatarFrames.Length - 1);
            for (int i = 0; i < avatarFrames.Length; i++)
                avatarFrames[i].sprite = i == _avatar ? frameSelected : frameDefault;
            if (selectedMark != null)
            {
                var frame = (RectTransform)avatarFrames[_avatar].transform;
                // Figma: dấu 36 ở góc dưới-phải khung 104 — tâm dấu lệch (+36, −36) so với tâm khung
                selectedMark.position = frame.TransformPoint(frame.rect.center + new Vector2(36f, -36f));
                selectedMark.SetAsLastSibling();
            }
        }
    }
}
