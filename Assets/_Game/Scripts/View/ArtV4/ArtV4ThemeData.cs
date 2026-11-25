using SuitMerge.View.Cards;
using SuitMerge.View.Popups;
using SuitMerge.View.Animation;
using System;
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
        [Header("Booster & khu tay (Đợt 3) · code ghép: nền ô + icon + huy hiệu + chữ")]
        [Tooltip("Nền ô booster 4 trạng thái, cùng khuôn, 9-slice.")]
        public Sprite boosterTile, boosterTilePressed, boosterTileSelected, boosterTileDisabled;
        [Tooltip("Nền huy hiệu: số lượt / bản mờ (khóa, không dùng được) / HỦY.")]
        public Sprite badgeCount, badgeDim, badgeCancel;
        [Tooltip("Khay chứa 4 booster, 9-slice. Velvet không có (null = không vẽ).")]
        public Sprite dockSurface;
        [Tooltip("Khu tay bài giữ lá đang cầm, 9-slice (thay hand-frame Classic).")]
        public Sprite handStation;
        [Tooltip("Ổ khóa dùng chung 3 theme.")]
        public Sprite lockIcon;

        [Serializable]
        public sealed class ButtonSkin
        {
            [Tooltip("9-slice 44, 840×160.")] public Sprite normal, pressed, disabled;
            public Sprite Get(bool interactable, bool isPressed) => !interactable && disabled != null ? disabled : isPressed && pressed != null ? pressed : normal;
        }

        [Header("Nút, popup, chọn màn (Đợt 5)")]
        public ButtonSkin buttonPrimary, buttonSecondary, buttonGold, buttonDanger;
        [Tooltip("Viên công tắc BẬT/TẮT, 9-slice ngang 34.")]
        public Sprite pillOn, pillOff;
        [Tooltip("Thân popup 1000×900, 9-slice 56; nút vuông Pause/Settings 160×168, 9-slice 36.")]
        public Sprite popupBody, pauseFace;
        [Tooltip("Ruy băng tiêu đề popup, 9-slice ngang 90.")]
        public Sprite popupRibbon;
        [Tooltip("Nền nút tròn (đóng/quay lại).")]
        public Sprite roundButton, roundButtonPressed;
        [Tooltip("Ô chọn màn 4 trạng thái, 9-slice 44.")]
        public Sprite levelDone, levelCurrent, levelOpen, levelLocked;
        [Tooltip("Icon dùng chung: Play, Pause, Home, Sound, Music, Vibrate, Settings, Close, Retry, Next.")]
        public Sprite[] commonIcons;

        [Header("Home & điều hướng (Đợt 6) · navigationIcons = Home, Shop, Collection")]
        [Tooltip("Viên hồ sơ (9-slice 44), khung avatar thường/đang chọn.")]
        public Sprite profilePanel, avatarFrame, avatarFrameSelected;
        [Tooltip("6 avatar dùng chung 3 theme (tròn, 256²).")]
        public Sprite[] avatars;
        [Tooltip("Logo Home theo theme; thẻ chơi màn (9-slice 50) + icon; nút Vô tận + icon.")]
        public Sprite brandLogo, levelCard, iconLevel, endlessButton, iconEndless;
        [Tooltip("Thanh điều hướng (9-slice) và nền tab đang chọn.")]
        public Sprite navBar, navTabSelected;

        [Header("Shop & Bộ sưu tập (Đợt 9)")]
        [Tooltip("Ảnh giới thiệu CỦA theme này (màn chơi thu nhỏ 600×1080, bản cắt thẻ Shop 304×384, ô Bộ sưu tập 280×224).")]
        public Sprite themePreview, themeThumb, themeTile;
        [Tooltip("Khung UI khi theme này đang dùng: thẻ Shop (9-slice 48), ô Bộ sưu tập thường/đang chọn (26), khung ảnh lớn (44).")]
        public Sprite shopCard, collectionTile, collectionTileSelected, previewFrame;

        [Header("UI v2 (Đợt 11)")]
        [Tooltip("Nút tròn Đóng có X vẽ nổi (192²) thường/nhấn.")]
        public Sprite roundClose, roundClosePressed;
        [Tooltip("Toggle: rãnh bật/tắt (464×224) + núm (208²) — trạng thái đọc bằng vị trí núm và màu rãnh.")]
        public Sprite toggleTrackOn, toggleTrackOff, toggleKnob;
        [Tooltip("Hàng cài đặt lõm (9-slice 48), huy hiệu icon (152²), tab Shop bật/tắt (9-slice 40 ngang), ô số dư (48 ngang) + nút “+”.")]
        public Sprite settingsRow, iconBadge, tabOn, tabOff, balancePill, plusButton;

        [Header("Shop gói IAP (Đợt 10)")]
        [Tooltip("Khung theo theme: thẻ gói (9-slice 48), thẻ gói nổi bật (56), ruy băng mục (40 ngang, tô màu theo mục), chip đếm giờ (26).")]
        public Sprite packCard, packCardFeatured, sectionRibbon, timerChip;
        [Tooltip("Màu nhấn IAP của theme: tô HeroRays, Spinner, viền nổi bật.")]
        public Color iapAccent = Color.white;
        [Tooltip("Art gói dùng chung: Coin1–6 (bậc tăng dần), Combo1–4, NoAds, Gift (256²).")]
        public Sprite[] shopCoins, shopCombos;
        public Sprite shopNoAds, shopGift;
        [Tooltip("Dùng chung: tia sáng sau gói (trắng, tô màu), nhãn góc -% (không số), icon đồng hồ/quảng cáo, vòng đang xử lý (trắng, tô màu + xoay).")]
        public Sprite shopHeroRays, shopCornerTag, shopIconClock, shopIconAd, shopSpinner;

        [Header("Shop v3 (Đợt 13) · một trang cuộn")]
        [Tooltip("Bảng tiêu đề Shop 600×152; dải tiêu đề mục 1000×128 theo màu Red, Orange, Purple, Blue, Green.")]
        public Sprite shopTitlePlaque;
        public Sprite[] shopSectionHeaders;
        [Tooltip("Thân thẻ gói thường/nổi bật 512² (9-slice 96), ô vật phẩm 144², khay thưởng 256² (9-slice 48).")]
        public Sprite shopPackPanel, shopPackPanelFeatured, shopItemSlot, shopItemTray;

        [Header("Hướng dẫn & chọn mục tiêu (Đợt 14)")]
        [Tooltip("Thân bong bóng lời dẫn 720×232 (9-slice 48) + đuôi 72×48 chỉ xuống (xoay 180° cho đuôi lên). Chữ tối đặt lên.")]
        public Sprite tutorialBubble, tutorialTail;
        [Tooltip("Vòng chọn ô 216×216 (gồm quầng), tâm trong suốt — phủ lên lá (Búa) hoặc ô trống (Joker), code cho nhấp nháy.")]
        public Sprite cellTarget;
        [Tooltip("Màu chữ trong bong bóng hướng dẫn.")]
        public Color tutorialText = new Color(.23f,.10f,.28f);
    }
}
