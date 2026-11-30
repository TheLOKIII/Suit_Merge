using SuitMerge.Core.Model;
using SuitMerge.View.Cards;
using SuitMerge.View.Popups;
using UnityEngine;

namespace SuitMerge.View.Boosters
{
    /// <summary>
    /// Bước D3: 1 lá minh hoạ cố định trong popup booster (Figma 28 / 37 / 38) — vẽ bằng prefab lá thật lúc chạy
    /// (đúng bộ lá của theme đang dùng). Bộ dựng chỉ đặt khung + mã lá ("8H").
    /// </summary>
    public class BoosterCardSlot : MonoBehaviour
    {
        [SerializeField] private UiTheme theme;
        [Tooltip("Mã lá: \"8H\", \"7D\", \"10S\"…")]
        [SerializeField] private string card = "8H";

        private CardView _view;

        private void OnEnable()
        {
            if (_view != null || theme == null || theme.cardPrefab == null || !Card.TryParse(card, out Card c)) return;
            _view = Instantiate(theme.cardPrefab, transform);
            var rt = (RectTransform)_view.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
            _view.SetShadowVisible(false);
            _view.SetRaycastTarget(false);
            _view.SetCard(c);
        }
    }
}
