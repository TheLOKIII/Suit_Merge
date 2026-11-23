using SuitMerge.View.Cards;
using SuitMerge.View.Popups;
using SuitMerge.View.Animation;
using UnityEngine;

namespace SuitMerge.View.ArtV4
{
    [CreateAssetMenu(menuName = "Suit Merge/Art v4 Theme")]
    public sealed class ArtV4ThemeData : ScriptableObject
    {
        public string displayName;
        public int coinPrice;
        public CardTheme cards;
        public UiTheme ui;
        public FxTheme fx;
        public SfxTheme audio;
        public Sprite background, victory, defeat, logo, royalFace;
        public Sprite[] boosters; // Undo, Swap, Hammer, Joker
        public Sprite[] stones; // HP3, HP2, HP1
        public Sprite[] ice; // 2 layers, 1 layer; opposite corners remain clear
        public Sprite bomb, backWarm, backCool;
        public Sprite safeBombOverlay, homeHero;
        [Tooltip("Ảnh homeHero đã vẽ sẵn 3 lá bài trên bàn: màn Home không đặt thêm lá thật.")]
        public bool heroHasCards;
        public Sprite[] sigils; // H, D, C, S. Floor layer, not blocking card.
        public Sprite progressTrack, progressFill, hudPanel, coinIcon, settingsIcon;
        public Sprite[] navigationIcons; // Home, Shop, Collection
        [Header("Bàn & tay (Đợt 1)")]
        [Tooltip("Khung bàn 936×936, 9-slice lề 44.")]
        public Sprite boardPanel;
        [Tooltip("Ô trống và ô không tồn tại (ruột trong suốt, lộ nền bàn), 400×400.")]
        public Sprite cellEmpty, cellVoid;
        [Tooltip("Khung ô Kế tiếp 164×200, giữa trong suốt.")]
        public Sprite nextFrame;
        [Tooltip("Ngón tay hướng dẫn, dùng chung 3 theme.")]
        public Sprite handPointer;
    }
}
