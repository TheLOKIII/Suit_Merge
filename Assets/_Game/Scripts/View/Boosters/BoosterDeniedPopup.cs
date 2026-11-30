using System;
using SuitMerge.Core.Level;
using SuitMerge.Core.Session;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D2 (Figma 27 "CHƯA DÙNG ĐƯỢC"): luật chưa cho dùng booster lúc này — dòng lý do vàng, ô booster gạch chéo,
    /// đoạn giải thích, "Chưa trừ lượt Joker" (xanh), ĐÃ HIỂU. Hình minh hoạ riêng cho Joker + khối đôi: bước D4.
    /// </summary>
    public class BoosterDeniedPopup : PopupView
    {
        [SerializeField] private Image hero;
        [SerializeField] private Image slotIcon;
        [SerializeField] private Sprite[] icons = Array.Empty<Sprite>();
        [SerializeField] private TextMeshProUGUI reasonText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI noteText;
        [SerializeField] private Button okButton;
        [Header("Bước D4 — Figma 27: Joker gặp khối đôi")]
        [Tooltip("Ô icon booster + dấu gạch chéo + tên (mọi lý do khác).")]
        [SerializeField] private GameObject genericArt;
        [Tooltip("\"Lá đơn ✓ / Khối đôi (đang cầm) ✗\" — chỉ khi Joker bị chặn vì đang cầm khối đôi.")]
        [SerializeField] private GameObject jokerPairArt;

        public event Action Closed;

        private BoosterType _type;
        private BoosterDenyReason _reason;

        private void Awake()
        {
            okButton.onClick.AddListener(() =>
            {
                Hide();
                Closed?.Invoke();
            });
            Loc.Changed += Refresh;
        }

        private void OnDestroy() => Loc.Changed -= Refresh;

        public void Show(BoosterType type, BoosterDenyReason reason)
        {
            _type = type;
            _reason = reason;
            Sprite icon = (int)type < icons.Length ? icons[(int)type] : null;
            if (icon != null)
            {
                hero.sprite = icon;
                slotIcon.sprite = icon;
            }
            bool pairArt = jokerPairArt != null && type == BoosterType.Joker && reason == BoosterDenyReason.PairPiece;
            if (jokerPairArt != null) jokerPairArt.SetActive(pairArt);
            if (genericArt != null) genericArt.SetActive(!pairArt);
            Refresh();
            Open();
        }

        private void Refresh()
        {
            string key = BoosterText.DenyKey(_reason);
            reasonText.text = Loc.Get(key);
            bodyText.text = Loc.Get(key + "_body");
            nameText.text = BoosterText.Upper(_type);
            noteText.text = Loc.Format("booster.not_charged", BoosterText.Name(_type));
        }
    }
}
