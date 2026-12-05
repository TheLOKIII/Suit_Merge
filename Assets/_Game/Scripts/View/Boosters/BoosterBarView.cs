using System;
using System.Collections;
using SuitMerge.Core.Level;
using SuitMerge.Core.Shop;
using SuitMerge.View.Skins;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D2 (Figma 46): thanh 4 booster dưới đáy màn chơi (Hoàn tác · Đổi lá · Búa · Joker) + bong bóng nhắc nhỏ
    /// hiện trên ô vừa bấm ("Mở ở Màn 12"). Chỉ hiển thị — luật do App (BoosterController) + Core quyết định.
    /// </summary>
    public class BoosterBarView : MonoBehaviour
    {
        [Tooltip("Theo thứ tự BoosterType: Undo, Swap, Hammer, Joker.")]
        [SerializeField] private BoosterTileView[] tiles = Array.Empty<BoosterTileView>();
        [SerializeField] private RectTransform bubble;
        [SerializeField] private TextMeshProUGUI bubbleText;
        [SerializeField] private CanvasGroup bubbleGroup;
        [SerializeField] private float bubbleSeconds = 1.6f;

        /// <summary>Bấm 1 ô (kể cả ô khoá / mờ).</summary>
        public event Action<BoosterType> TileClicked;

        private Coroutine _bubble;
        private Material _labelShadow;

        private void Awake()
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] == null) continue;
                var type = (BoosterType)i;
                tiles[i].Clicked += () => TileClicked?.Invoke(type);
            }
            HideBubble();
        }

        public BoosterTileView Tile(BoosterType type)
        {
            int i = (int)type;
            return i >= 0 && i < tiles.Length ? tiles[i] : null;
        }

        public void SetTile(BoosterType type, BoosterTileState state, int count, string unlockLabel) =>
            Tile(type)?.Show(state, count, unlockLabel);

        public void SetSelected(BoosterType? type)
        {
            for (int i = 0; i < tiles.Length; i++)
                if (tiles[i] != null) tiles[i].SetSelected(type.HasValue && (int)type.Value == i);
        }

        /// <summary>
        /// Docs 106 (04/12): đang chọn mục tiêu Búa — ô Búa nổi lên trên lớp tối (canvas con vẽ sau + nhận chạm) để người chơi thấy
        /// và bấm lại ô đó để huỷ. null = trả mọi ô về chỗ cũ.
        /// </summary>
        public void RaiseAboveOverlay(BoosterType? type)
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                BoosterTileView t = tiles[i];
                if (t == null) continue;
                bool on = type.HasValue && (int)type.Value == i;
                var c = t.GetComponent<Canvas>();
                if (!on)
                {
                    if (c != null) c.overrideSorting = false;
                    continue;
                }
                Canvas parent = t.transform.parent != null ? t.transform.parent.GetComponentInParent<Canvas>() : null;
                if (c == null)
                {
                    c = t.gameObject.AddComponent<Canvas>();
                    t.gameObject.AddComponent<GraphicRaycaster>();
                }
                c.overrideSorting = true;
                if (parent != null)
                {
                    Canvas root = parent.rootCanvas;
                    c.sortingLayerID = root.sortingLayerID;
                    c.sortingOrder = root.sortingOrder + 20;
                }
            }
        }

        /// <summary>Bước D2: ảnh ô / huy hiệu + màu chữ "L12" theo theme đang dùng (ô booster đổi ảnh theo trạng thái nên không đi qua GameSkinApplier).</summary>
        public void ApplySkin(GameSkin skin)
        {
            if (skin == null) return;
            foreach (BoosterTileView t in tiles)
            {
                if (t == null) continue;
                t.SetSprites(skin.Get(GameSkinSlot.BoosterNormal), skin.Get(GameSkinSlot.BoosterPressed),
                    skin.Get(GameSkinSlot.BoosterSelected), skin.Get(GameSkinSlot.BoosterDisabled),
                    skin.Get(GameSkinSlot.BadgeCount), skin.Get(GameSkinSlot.BadgeLock));
            }
            for (int i = 0; i < tiles.Length; i++) // bước G2: icon booster theo theme (ô i = BoosterType i)
                if (tiles[i] != null) tiles[i].SetIcon(skin.BoosterIcon(i));
            foreach (BoosterTileView t in tiles)
            {
                if (t == null) continue;
                if (_labelShadow == null && t.LevelLabel != null) _labelShadow = t.LevelLabel.fontSharedMaterial;
                // Nền sáng (Thủy Mặc) → chữ phẳng, không bóng tím
                Material mat = skin.backgroundTextShadow || t.LevelLabel == null || t.LevelLabel.font == null
                    ? _labelShadow : t.LevelLabel.font.material;
                t.SetLabelStyle(skin.backgroundTextColor, mat);
            }
        }

        /// <summary>Bước D3: ô mời bấm (null = tắt hết).</summary>
        public void SetPulse(BoosterType? type)
        {
            for (int i = 0; i < tiles.Length; i++)
                if (tiles[i] != null) tiles[i].SetPulse(type.HasValue && (int)type.Value == i);
        }

        /// <summary>Tâm ô (toạ độ thế giới) — bàn tay chỉ vào.</summary>
        public Vector3 TileCenterWorld(BoosterType type)
        {
            BoosterTileView t = Tile(type);
            return t != null ? t.Rect.TransformPoint(t.Rect.rect.center) : transform.position;
        }

        /// <summary>Tâm cạnh trên của ô (bàn tay bắt đầu từ phía trên).</summary>
        public Vector3 TileTopWorld(BoosterType type)
        {
            BoosterTileView t = Tile(type);
            return t != null ? t.Rect.TransformPoint(new Vector2(t.Rect.rect.center.x, t.Rect.rect.yMax + t.Rect.rect.height)) : transform.position;
        }

        /// <summary>Bong bóng nhỏ trên ô <paramref name="type"/>, tự tắt sau vài giây.</summary>
        public void ShowBubble(BoosterType type, string text) => ShowBubble(type, text, bubbleSeconds);

        /// <param name="seconds">Bước D3: gợi ý L4 giữ lâu hơn.</param>
        public void ShowBubble(BoosterType type, string text, float seconds)
        {
            BoosterTileView tile = Tile(type);
            if (bubble == null || tile == null || !isActiveAndEnabled) return;
            bubbleText.text = text;
            Vector3 pos = bubble.position;
            pos.x = tile.Rect.TransformPoint(tile.Rect.rect.center).x;
            bubble.position = pos;
            // Giữ trong khung 500: bong bóng không tràn ra mép
            var parent = (RectTransform)bubble.parent;
            Vector2 p = bubble.anchoredPosition;
            float half = bubble.rect.width * 0.5f;
            float min = parent.rect.xMin + half + 8f, max = parent.rect.xMax - half - 8f;
            p.x = Mathf.Clamp(p.x, Mathf.Min(min, max), Mathf.Max(min, max));
            bubble.anchoredPosition = p;
            if (_bubble != null) StopCoroutine(_bubble);
            _bubble = StartCoroutine(BubbleRoutine(seconds));
        }

        private IEnumerator BubbleRoutine(float seconds)
        {
            bubble.gameObject.SetActive(true);
            bubble.SetAsLastSibling();
            for (float t = 0f; t < 0.12f; t += Time.unscaledDeltaTime)
            {
                bubbleGroup.alpha = t / 0.12f;
                yield return null;
            }
            bubbleGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(seconds);
            for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
            {
                bubbleGroup.alpha = 1f - t / 0.25f;
                yield return null;
            }
            HideBubble();
        }

        public void HideBubble()
        {
            if (_bubble != null) StopCoroutine(_bubble);
            _bubble = null;
            if (bubble != null) bubble.gameObject.SetActive(false);
            if (bubbleGroup != null) bubbleGroup.alpha = 0f;
        }

        private void OnDisable() => HideBubble();
    }
}
