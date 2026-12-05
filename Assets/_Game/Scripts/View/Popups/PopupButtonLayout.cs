using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Popups
{
    /// <summary>
    /// Docs 116: popup 2 nút xếp dọc (nút chính trên, VỀ HOME dưới) — ẩn nút dưới khi người chơi mới chưa qua mốc (L10):
    /// nút chính dời xuống GIỮA chỗ 2 nút cũ để khung cân, không chừa lỗ trống. Hiện lại → nút chính về chỗ cũ.
    /// </summary>
    public static class PopupButtonLayout
    {
        public static void SetSecondary(Button primary, Button secondary, bool show, ref Vector2? primaryHome)
        {
            if (primary == null || secondary == null) return;
            var p = (RectTransform)primary.transform;
            var s = (RectTransform)secondary.transform;
            if (!primaryHome.HasValue) primaryHome = p.anchoredPosition;
            secondary.gameObject.SetActive(show);
            p.anchoredPosition = show ? primaryHome.Value : Center(primaryHome.Value, p, s);
        }

        /// <summary>Tâm nút chính đặt ở giữa mép trên nút chính và mép dưới nút phụ (khác chiều cao vẫn cân).</summary>
        private static Vector2 Center(Vector2 home, RectTransform p, RectTransform s)
        {
            float pTop = home.y + p.rect.height * (1f - p.pivot.y);
            float sBottom = s.anchoredPosition.y - s.rect.height * s.pivot.y;
            float mid = (pTop + sBottom) * 0.5f;
            return new Vector2(home.x, mid - p.rect.height * (0.5f - p.pivot.y));
        }
    }
}
