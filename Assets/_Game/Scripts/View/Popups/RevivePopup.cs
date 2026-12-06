using System;
using System.Collections.Generic;
using SuitMerge.Core.Model;
using SuitMerge.Core.Session;
using SuitMerge.View.Cards;
using SuitMerge.View.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Bước C1: popup HỒI SINH (Figma 72 Hết bài · 73 Bàn đầy · 74 Khối đôi hết chỗ) — 1 popup cho cả 3 kiểu.
    /// Dòng lý do (vàng) · ô minh hoạ TRƯỚC → SAU vẽ bằng lá THẬT của ván · dòng cách cứu · dòng ghi chú
    /// (Level "mỗi màn", Endless "mỗi ván") · XEM QUẢNG CÁO (xanh, icon ▶) · BỎ QUA (tím). Không có nút X.
    /// Nội dung theo lý do thua CHÍNH (<see cref="RevivePlan.Reason"/>); lần hồi sinh vẫn chữa hết mọi chỗ kẹt.
    /// </summary>
    public class RevivePopup : PopupView
    {
        /// <summary>Toạ độ trong khay 146×91 (Figma): lá / ô 40 ở x 9 / 55 / 100, y 14.</summary>
        private const float CellSize = 40f;
        private const float CellY = 14f;
        private const float CellStep = 45.5f;
        private const float PairCardSize = 42f;
        private const float PairCardY = 12f;
        private const float DeckSize = 52f;
        private const float DeckY = 8f;
        private const float SparkleSize = 60f;
        private const float TrayWidth = 146f;

        [SerializeField] private UiTheme theme;
        [SerializeField] private TextMeshProUGUI reasonText;
        [SerializeField] private TextMeshProUGUI fixText;
        [SerializeField] private TextMeshProUGUI noteText;
        [SerializeField] private TextMeshProUGUI beforeCaption;
        [SerializeField] private TextMeshProUGUI afterCaption;
        [Tooltip("Khay TRƯỚC 146×91 — lá / bộ bài vẽ vào đây lúc mở popup.")]
        [SerializeField] private RectTransform beforeRoot;
        [SerializeField] private RectTransform afterRoot;
        [SerializeField] private Sprite deckSprite;
        [SerializeField] private Sprite cellSprite;
        [SerializeField] private Sprite sparkleSprite;
        [SerializeField] private Button watchButton;
        [SerializeField] private Button skipButton;

        public event Action WatchClicked;
        public event Action SkipClicked;

        private readonly List<GameObject> _spawned = new List<GameObject>();
        private Color? _noteDefaultColor;
        private static readonly Color AdWarnColor = new Color32(0xFF, 0x9E, 0x80, 0xFF);

        private void Awake()
        {
            watchButton.onClick.AddListener(() => Click(WatchClicked));
            skipButton.onClick.AddListener(() => Click(SkipClicked));
        }

        /// <summary>Đợt A (Q3-A): QC thưởng chưa tải được → mở lại 2 nút và báo ngay trên popup Hồi sinh.</summary>
        public void ShowAdUnavailable(string message)
        {
            if (!IsShown) return;
            watchButton.interactable = skipButton.interactable = true;
            if (noteText != null)
            {
                if (!_noteDefaultColor.HasValue) _noteDefaultColor = noteText.color;
                noteText.color = AdWarnColor;
                noteText.text = message;
            }
        }

        /// <summary>Bấm 1 lần là khoá cả 2 nút (tránh bấm đúp xem quảng cáo / bỏ qua).</summary>
        private void Click(Action action)
        {
            if (!IsShown) return;
            watchButton.interactable = skipButton.interactable = false;
            action?.Invoke();
        }

        public void Show(RevivePlan plan, bool endless)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            Clear();
            watchButton.interactable = skipButton.interactable = true;
            if (noteText != null)
            {
                if (!_noteDefaultColor.HasValue) _noteDefaultColor = noteText.color;
                noteText.color = _noteDefaultColor.Value;
                noteText.text = Loc.Get(endless ? "revive.note_endless" : "revive.note");
            }

            switch (plan.Reason)
            {
                case LoseReason.OutOfCards:
                    reasonText.text = Loc.Get("revive.reason_cards");
                    fixText.text = Loc.Format("revive.fix_cards", plan.AddedCards);
                    AddImage(beforeRoot, deckSprite, (TrayWidth - DeckSize) / 2f, DeckY, DeckSize);
                    AddImage(afterRoot, deckSprite, (TrayWidth - DeckSize) / 2f, DeckY, DeckSize);
                    beforeCaption.text = Loc.Format("revive.cards_left", 0);
                    afterCaption.text = Loc.Format("revive.cards_plus", plan.AddedCards);
                    break;

                case LoseReason.BoardFull:
                    int n = plan.RemovedCards.Count;
                    reasonText.text = Loc.Get("revive.reason_board");
                    fixText.text = Loc.Format("revive.fix_board", n);
                    for (int i = 0; i < n; i++)
                    {
                        float x = TrayWidth / 2f - CellSize / 2f + (i - (n - 1) / 2f) * CellStep;
                        AddImage(beforeRoot, cellSprite, x, CellY, CellSize);
                        AddCard(beforeRoot, plan.RemovedCards[i], x, CellY, CellSize);
                        AddImage(afterRoot, cellSprite, x, CellY, CellSize);
                    }
                    AddImage(afterRoot, sparkleSprite, (TrayWidth - SparkleSize) / 2f, 4f, SparkleSize);
                    beforeCaption.text = Loc.Format("revive.lowest", n);
                    afterCaption.text = Loc.Format("revive.freed", n);
                    break;

                case LoseReason.BombExploded: // bước E5 — Figma 75: lá Bom (TRƯỚC) → lá thường (SAU)
                {
                    reasonText.text = Loc.Get("revive.reason_bomb");
                    // Docs 130 (bạn chốt 06/12): lá bom đã nổ bị phá → TRƯỚC lá bom, SAU ô trống; còn bom khác thì gỡ thành lá thường
                    fixText.text = Loc.Get(plan.DefusedCards.Count > 0 ? "revive.fix_bombs" : "revive.fix_bomb");
                    Card bomb = plan.ExplodedCards.Count > 0 ? plan.ExplodedCards[0] : plan.DefusedCards.Count > 0 ? plan.DefusedCards[0] : null;
                    float bx = (TrayWidth - PairCardSize) / 2f;
                    if (bomb != null) AddCard(beforeRoot, bomb, bx, PairCardY, PairCardSize);
                    if (plan.ExplodedCards.Count > 0)
                    {
                        float cx = (TrayWidth - CellSize) / 2f;
                        AddImage(afterRoot, cellSprite, cx, CellY, CellSize);
                        AddImage(afterRoot, sparkleSprite, (TrayWidth - SparkleSize) / 2f, 4f, SparkleSize);
                        afterCaption.text = Loc.Get("revive.empty_cell");
                    }
                    else if (bomb != null)
                    {
                        Card plain = bomb.Clone();
                        plain.BombCountdown = null;
                        AddCard(afterRoot, plain, bx, PairCardY, PairCardSize);
                        afterCaption.text = Loc.Get("revive.plain_card");
                    }
                    beforeCaption.text = Loc.Get("revive.bomb_card");
                    break;
                }

                default: // NoSpaceForPair
                    reasonText.text = Loc.Get("revive.reason_pair");
                    fixText.text = Loc.Get("revive.fix_pair");
                    Piece pair = plan.PieceBefore;
                    if (pair != null && pair.IsPair)
                    {
                        // Figma 74: 2 lá 42 sát nhau giữa khay (x 31 / 74), lá ① bên trái
                        AddCard(beforeRoot, pair.First, TrayWidth / 2f - PairCardSize - 0.5f, PairCardY, PairCardSize);
                        AddCard(beforeRoot, pair.Second, TrayWidth / 2f + 0.5f, PairCardY, PairCardSize);
                        AddCard(afterRoot, pair.First, (TrayWidth - PairCardSize) / 2f, PairCardY, PairCardSize);
                    }
                    beforeCaption.text = Loc.Get("revive.pair");
                    afterCaption.text = Loc.Get("revive.single");
                    break;
            }
            Open();
        }

        private void Clear()
        {
            foreach (GameObject go in _spawned)
                if (go != null) Destroy(go);
            _spawned.Clear();
        }

        /// <summary>Đặt hình theo toạ độ trên-trái trong khay (như Figma); đặt trước chữ chú thích.</summary>
        private void AddImage(RectTransform parent, Sprite sprite, float x, float y, float size)
        {
            if (parent == null || sprite == null) return;
            var go = new GameObject(sprite.name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            var rt = Place((RectTransform)go.transform, parent, x, y, size);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            _spawned.Add(rt.gameObject);
        }

        private void AddCard(RectTransform parent, Card card, float x, float y, float size)
        {
            if (parent == null || card == null || theme == null || theme.cardPrefab == null) return;
            CardView view = Instantiate(theme.cardPrefab, parent);
            view.name = "Lá " + card;
            Place((RectTransform)view.transform, parent, x, y, size);
            view.SetShadowVisible(false);
            view.SetRaycastTarget(false);
            view.SetCard(card);
            _spawned.Add(view.gameObject);
        }

        private static RectTransform Place(RectTransform rt, RectTransform parent, float x, float y, float size)
        {
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = new Vector2(x + size / 2f, -(y + size / 2f));
            rt.localScale = Vector3.one;
            rt.SetSiblingIndex(Mathf.Max(0, parent.childCount - 2)); // trước chữ chú thích (con cuối)
            return rt;
        }
    }
}
