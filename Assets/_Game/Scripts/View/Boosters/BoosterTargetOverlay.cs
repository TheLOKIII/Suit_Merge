using System;
using SuitMerge.Core.Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D4 (Figma 68 Búa chọn mục tiêu · 69 Joker): băng gợi ý tím trên bàn (icon booster + chữ + nút huỷ), lớp tối khoét lỗ
    /// quanh bàn. Chế độ chọn mục tiêu (Búa): chạm trong bàn → <see cref="BoardTapped"/>, chạm lớp tối / ✕ → <see cref="Cancelled"/>.
    /// Chế độ nhắc (Joker): chỉ hiện băng, không tối, không chặn chạm (người chơi kéo Joker như thường).
    /// Ô hợp lệ sáng viền vàng do BoardView.SetHints lo.
    /// </summary>
    public class BoosterTargetOverlay : MonoBehaviour
    {
        [SerializeField] private GameObject dim;
        [SerializeField] private UiClickRelay[] dimCatchers = Array.Empty<UiClickRelay>();
        [SerializeField] private UiClickRelay boardCatcher;
        [SerializeField] private GameObject banner;
        [SerializeField] private Image icon;
        [Tooltip("Icon booster theo thứ tự Undo, Swap, Hammer, Joker.")]
        [SerializeField] private Sprite[] icons = Array.Empty<Sprite>();
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private Button cancelButton;

        /// <summary>Chạm vào bàn (toạ độ màn hình).</summary>
        public event Action<Vector2> BoardTapped;
        /// <summary>✕ (bộ dựng cũ). Docs 106: bộ dựng mới bỏ ✕, huỷ bằng bấm lại ô Búa.</summary>
        public event Action Cancelled;

        public bool IsShown => gameObject.activeSelf;

        private void Awake()
        {
            // Docs 106 (04/12): chạm vùng tối không huỷ nữa (dễ huỷ nhầm) — huỷ = bấm lại ô Búa (nổi trên lớp tối).
            // Lớp tối vẫn bắt chạm để chặn kéo lá / bấm nút khác khi đang chọn mục tiêu.
            if (boardCatcher != null) boardCatcher.Clicked += p => BoardTapped?.Invoke(p);
            if (cancelButton != null) cancelButton.onClick.AddListener(() => Cancelled?.Invoke());
        }

        /// <summary>Bước G2: icon booster theo theme (phần tử null giữ icon cũ).</summary>
        public void SetIcons(Sprite[] themed)
        {
            if (themed == null) return;
            if (icons.Length < themed.Length) Array.Resize(ref icons, themed.Length);
            for (int i = 0; i < themed.Length; i++)
                if (themed[i] != null) icons[i] = themed[i];
        }

        /// <param name="choose">true = chọn mục tiêu (tối + bắt chạm + nút huỷ); false = chỉ băng nhắc.</param>
        public void Show(BoosterType type, string message, bool choose)
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if ((int)type < icons.Length && icons[(int)type] != null) icon.sprite = icons[(int)type];
            text.text = message;
            if (dim != null) dim.SetActive(choose);
            if (boardCatcher != null) boardCatcher.gameObject.SetActive(choose);
            if (cancelButton != null) cancelButton.gameObject.SetActive(choose);
            if (banner != null) banner.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
