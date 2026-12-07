using SuitMerge.Core.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Cards
{
    /// <summary>
    /// Bước B1 (Velvet): bố cục lá bài theo Figma "Card/Velvet/Playable" (mặt 68 px):
    /// icon chất góc trên-trái cách 2,43 cỡ 29,14 · số hạng font riêng của theme, mép phải ở 59,9, tâm dọc ở 44,93, cỡ 29,14.
    /// Mặt lá theo bậc (<see cref="CardTheme.GetFace"/>) và hình chìm J/Q/K (chữ lớn) / Ace (chất lớn) như scene ArtV4Preview.
    /// Chỉ dùng khi <see cref="CardTheme.v4Layout"/> bật — theme cũ (scene Sandbox) giữ bố cục cũ.
    /// </summary>
    public static class CardLayout
    {
        public const float SuitInset = 2.43f / 68f;
        public const float SuitSize = 29.143f / 68f;
        public const float RankRight = 59.9f / 68f;
        public const float RankCenterFromTop = 44.93f / 68f;
        public const float RankFont = 29.143f / 68f;
        /// <summary>"10" hẹp lại một chút để không chạm icon chất (giống scene xem trước art cũ: 0,55 / 0,60).</summary>
        public const float TwoCharFont = 0.55f / 0.60f;

        private const string WatermarkName = "Watermark";

        /// <summary>Mặt lá + font số hạng + hình chìm cho lá <paramref name="card"/>.</summary>
        public static void ApplyCard(CardTheme theme, Card card, Transform root, Image face, TextMeshProUGUI rankText)
        {
            if (theme == null || card == null) return;
            if (face != null)
            {
                face.sprite = card.IsJoker && theme.jokerFace != null ? theme.jokerFace : theme.GetFace(card.Rank);
                face.type = Image.Type.Simple;
                face.preserveAspect = card.IsJoker && theme.jokerFace != null; // bước D4: ảnh Joker giữ tỉ lệ
            }
            if (rankText != null && theme.font != null && rankText.font != theme.font) rankText.font = theme.font;
            SetWatermark(theme, card, root, face);
        }

        /// <summary>Đặt icon chất, số hạng và hình chìm theo cỡ hiện tại của lá.</summary>
        public static void Layout(RectTransform root, Image suitIcon, TextMeshProUGUI rankText)
        {
            if (root == null) return;
            if (suitIcon != null)
                SetAnchors(suitIcon.rectTransform, SuitInset, 1f - SuitInset - SuitSize, SuitInset + SuitSize, 1f - SuitInset);

            float size = root.rect.height;
            if (rankText != null)
            {
                float center = 1f - RankCenterFromTop;
                SetAnchors(rankText.rectTransform, RankRight - 1f, center - 0.3f, RankRight, center + 0.3f);
                rankText.alignment = TextAlignmentOptions.Right;
                rankText.textWrappingMode = TextWrappingModes.NoWrap;
                rankText.overflowMode = TextOverflowModes.Overflow;
                rankText.margin = Vector4.zero;
                if (size > 0f)
                    rankText.fontSize = RankFont * size * (rankText.text != null && rankText.text.Length > 1 ? TwoCharFont : 1f);
            }

            Transform wm = root.Find(WatermarkName);
            if (wm != null && size > 0f)
            {
                var text = wm.GetComponentInChildren<TextMeshProUGUI>(true);
                if (text != null) text.fontSize = 0.93f * size;
            }
        }

        private static void SetWatermark(CardTheme theme, Card card, Transform root, Image face)
        {
            Transform wm = root.Find(WatermarkName);
            bool jqk = !card.IsJoker && card.Rank >= Rank.Jack && card.Rank <= Rank.King;
            bool ace = !card.IsJoker && card.Rank == Rank.Ace;
            if (!jqk && !ace)
            {
                if (wm != null && wm.gameObject.activeSelf) wm.gameObject.SetActive(false);
                return;
            }
            if (wm == null) wm = BuildWatermark(root, face);
            wm.gameObject.SetActive(true);

            var text = wm.Find("Rank").GetComponent<TextMeshProUGUI>();
            var suit = wm.Find("Suit").GetComponent<Image>();
            text.gameObject.SetActive(jqk);
            suit.gameObject.SetActive(ace);
            if (jqk)
            {
                text.text = card.Rank.ToLabel();
                text.color = theme.tierWatermark;
                if (theme.font != null) text.font = theme.font;
            }
            else
            {
                suit.sprite = theme.GetSuitSprite(card.Suit);
                suit.color = new Color(0.2f, 0.2f, 0.2f, theme.tierWatermark.a * 0.9f);
            }
        }

        /// <summary>Lớp hình chìm nằm ngay trên mặt lá (dưới icon chất và số hạng).</summary>
        private static Transform BuildWatermark(Transform root, Image face)
        {
            var mask = NewChild(WatermarkName, root);
            if (face != null && face.transform.parent == root) mask.SetSiblingIndex(face.transform.GetSiblingIndex() + 1);
            else mask.SetAsFirstSibling();
            // Khung cắt: (5%, 5%) rộng 90%, cao 86% (theo scene xem trước art cũ)
            SetAnchors(mask, 0.05f, 1f - 0.05f - 0.86f, 0.95f, 0.95f);
            mask.gameObject.AddComponent<RectMask2D>();

            // Chữ hạng lớn: lệch (−5%, −14%) so với khung cắt, rộng 100%, cao 110% cạnh lá
            var textRt = NewChild("Rank", mask);
            float top = 1f + 0.14f / 0.86f;
            SetAnchors(textRt, -0.05f / 0.9f, top - 1.1f / 0.86f, 0.95f / 0.9f, top);
            var text = textRt.gameObject.AddComponent<TextMeshProUGUI>();
            text.alignment = TextAlignmentOptions.TopLeft;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;

            // Ace: chất lớn ở (19%, 12%) cỡ 76% cạnh lá — tính lại theo khung cắt
            var suitRt = NewChild("Suit", mask);
            SetAnchors(suitRt, (0.19f - 0.05f) / 0.9f, (1f - 0.12f - 0.76f - 0.09f) / 0.86f, (0.95f - 0.05f) / 0.9f, (1f - 0.12f - 0.09f) / 0.86f);
            var img = suitRt.gameObject.AddComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            return mask;
        }

        private static RectTransform NewChild(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static void SetAnchors(RectTransform t, float minX, float minY, float maxX, float maxY)
        {
            t.anchorMin = new Vector2(minX, minY);
            t.anchorMax = new Vector2(maxX, maxY);
            t.offsetMin = t.offsetMax = Vector2.zero;
        }
    }
}
