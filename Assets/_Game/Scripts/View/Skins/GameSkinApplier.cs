using System;
using SuitMerge.View.Animation;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using SuitMerge.View.Hand;
using SuitMerge.View.Hud;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Skins
{
    /// <summary>
    /// Bước K3b: thay ảnh màn chơi theo theme. Bộ dựng K3b quét scene Game, ghi lại mọi Image đang dùng ảnh Velvet của một ô
    /// (<see cref="GameSkinSlot"/>) — lúc vào màn chỉ cần thay sprite. Lá bài đổi qua <see cref="CardTheme.Active"/>,
    /// ô trống / ô khoá qua <see cref="CellView.SkinEmpty"/>; âm qua <see cref="AudioService.Theme"/>.
    /// </summary>
    public class GameSkinApplier : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public Image image;
            public GameSkinSlot slot;
        }

        [SerializeField] private Entry[] images = Array.Empty<Entry>();
        [Tooltip("Nút tạm dừng: ảnh lúc nhấn (SpriteSwap).")]
        [SerializeField] private Button pauseButton;
        [Tooltip("Chữ KẾ TIẾP.")]
        [SerializeField] private TextMeshProUGUI[] nextLabels = Array.Empty<TextMeshProUGUI>();
        [Tooltip("Số BỘ BÀI, nhãn L4…L23 dưới booster.")]
        [SerializeField] private TextMeshProUGUI[] backgroundTexts = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private LevelHudView levelHud;
        [Tooltip("Bước G3: hiệu ứng theo theme (trống → tự tìm trong scene).")]
        [SerializeField] private EventPlayer eventPlayer;
        [Tooltip("Bước G3: mũi tên xoay khối đôi (trống → tự tìm trong scene).")]
        [SerializeField] private HandView handView;

        private Material[] _shadowMats;

        public GameSkin Current { get; private set; }

        public void Apply(GameSkin skin)
        {
            if (skin == null) return;
            Current = skin;
            foreach (Entry e in images)
            {
                if (e.image == null) continue;
                Sprite s = skin.Get(e.slot);
                if (s != null) e.image.sprite = s;
            }
            if (pauseButton != null && skin.Get(GameSkinSlot.PausePressed) != null)
            {
                SpriteState st = pauseButton.spriteState;
                st.pressedSprite = skin.Get(GameSkinSlot.PausePressed);
                pauseButton.spriteState = st;
            }

            CardTheme.Active = skin.cards;
            CellView.SkinEmpty = skin.Get(GameSkinSlot.CellEmpty);
            CellView.SkinLocked = skin.Get(GameSkinSlot.CellVoid);
            CellView.SkinStones = skin.stones ?? Array.Empty<Sprite>(); // bước E1
            CellView.SkinSigils = skin.sigils ?? Array.Empty<Sprite>(); // bước E4
            CellView.SigilGlyphs = skin.sigilGlyphs ?? Array.Empty<Sprite>();
            CellView.SigilDisc = skin.sigilDisc;
            CellView.SigilGlow = skin.sigilGlow;
            if (skin.audio != null) AudioService.Theme = skin.audio;

            foreach (TextMeshProUGUI t in nextLabels)
                if (t != null) t.color = skin.nextLabelColor;
            if (_shadowMats == null)
            {
                _shadowMats = new Material[backgroundTexts.Length];
                for (int i = 0; i < backgroundTexts.Length; i++)
                    if (backgroundTexts[i] != null) _shadowMats[i] = backgroundTexts[i].fontSharedMaterial;
            }
            for (int i = 0; i < backgroundTexts.Length; i++)
            {
                TextMeshProUGUI t = backgroundTexts[i];
                if (t == null) continue;
                t.color = skin.backgroundTextColor;
                t.fontSharedMaterial = skin.backgroundTextShadow || t.font == null ? _shadowMats[i] : t.font.material;
            }
            if (levelHud != null) levelHud.SetDeckBaseColor(skin.backgroundTextColor);

            // Bước G2: icon mục tiêu trên HUD theo theme (gọi trước khi vào màn → HUD dựng mục tiêu bằng bộ này)
            if (levelHud != null && skin.ui != null) levelHud.SetTheme(skin.ui);
            // Bước G3: hiệu ứng (vòng, lấp lánh, nhãn chất, mảnh đá / băng…) + mũi tên xoay
            if (eventPlayer == null) eventPlayer = FindAnyObjectByType<EventPlayer>(FindObjectsInactive.Include);
            if (eventPlayer != null && skin.fx != null) eventPlayer.SetFxTheme(skin.fx);
            if (handView == null) handView = FindAnyObjectByType<HandView>(FindObjectsInactive.Include);
            if (handView != null && skin.rotateArrow != null) handView.SetRotateArrow(skin.rotateArrow);
        }

        private void OnDestroy()
        {
            // Rời màn chơi: Home / scene khác vẽ lá theo prefab như cũ
            if (CardTheme.Active == (Current != null ? Current.cards : null)) CardTheme.Active = null;
            CellView.SkinEmpty = null;
            CellView.SkinLocked = null;
        }
    }
}
