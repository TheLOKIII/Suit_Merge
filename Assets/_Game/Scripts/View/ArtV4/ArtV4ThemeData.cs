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
    }
}
