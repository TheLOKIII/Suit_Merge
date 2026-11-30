using System;
using SuitMerge.Core.Level;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D3 (Figma 28 "MỞ KHÓA ĐỔI LÁ"): booster mới mở — ổ khoá vàng, "Màn 12 · Booster mới", minh hoạ (lá thật),
    /// mô tả + ghi chú, "Quà mở khóa: [icon] ×N", DÙNG THỬ NGAY, ✕. Mỗi booster 1 khối minh hoạ riêng (bộ dựng tạo).
    /// </summary>
    public class BoosterUnlockPopup : PopupView
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI noteText;
        [SerializeField] private Image giftIcon;
        [SerializeField] private TextMeshProUGUI giftText;
        [Tooltip("Icon booster theo thứ tự Undo, Swap, Hammer, Joker.")]
        [SerializeField] private Sprite[] icons = Array.Empty<Sprite>();
        [Tooltip("Khối minh hoạ theo thứ tự Undo, Swap, Hammer, Joker (trống = không có).")]
        [SerializeField] private GameObject[] illustrations = Array.Empty<GameObject>();
        [SerializeField] private Button tryButton;
        [SerializeField] private Button closeButton;

        /// <summary>Đóng popup; true = bấm DÙNG THỬ NGAY.</summary>
        public event Action<BoosterType, bool> Closed;

        private BoosterType _type;
        private int _levelId;
        private int _gift;

        private void Awake()
        {
            tryButton.onClick.AddListener(() => Close(true));
            closeButton.onClick.AddListener(() => Close(false));
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        private void Close(bool tryNow)
        {
            Hide();
            Closed?.Invoke(_type, tryNow);
        }

        public void Show(BoosterType type, int levelId, int gift)
        {
            _type = type;
            _levelId = levelId;
            _gift = gift;
            for (int i = 0; i < illustrations.Length; i++)
                if (illustrations[i] != null) illustrations[i].SetActive(i == (int)type);
            if ((int)type < icons.Length && icons[(int)type] != null) giftIcon.sprite = icons[(int)type];
            Refresh();
            Open();
        }

        private void Refresh()
        {
            titleText.text = Loc.Format("booster.unlock_title", BoosterText.Upper(_type));
            subText.text = Loc.Format("booster.unlock_sub", _levelId);
            descText.text = Loc.Get("booster.short." + BoosterText.Key(_type));
            noteText.text = Loc.Get("booster.note." + BoosterText.Key(_type));
            giftText.text = "×" + _gift;
        }
    }
}
