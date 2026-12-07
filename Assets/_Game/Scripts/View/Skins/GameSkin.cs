using System;
using SuitMerge.View.Animation;
using SuitMerge.View.Cards;
using SuitMerge.View.Popups;
using UnityEngine;

namespace SuitMerge.View.Skins
{
    /// <summary>Các ô ảnh của màn chơi đổi theo theme — tên file trùng nhau ở Images/Velvet/Game, Images/Ink, Images/Neon.</summary>
    public enum GameSkinSlot
    {
        Background, BoardPanel, CellEmpty, CellVoid, HudPanel, HudChip, NextSlot, DeckStack, HandStation,
        PauseNormal, PausePressed, GoalTrack, GoalFill, GoalStar,
        BoosterNormal, BoosterPressed, BoosterSelected, BoosterDisabled, BadgeCount, BadgeLock,
        /// <summary>Đợt 31 (01/12): băng gợi ý khi chọn mục tiêu Búa / Đổi lá.</summary>
        HintBanner
    }

    /// <summary>
    /// Bước K3b: bộ ảnh + bộ lá + bảng âm của 1 theme cho MÀN CHƠI (Home / Shop / popup vẫn Velvet — đã chốt).
    /// Bộ dựng K3b tạo 3 file Data/Themes/Resources/Skins/&lt;id&gt;.asset (Docs 110 · T2: nạp theo tên khi cần); <see cref="ThemeRegistry"/> giữ tên theme.
    /// </summary>
    [CreateAssetMenu(menuName = "Suit Merge/Game Skin", fileName = "GameSkin")]
    public class GameSkin : ScriptableObject
    {
        /// <summary>Tên file ảnh của từng ô (không đuôi .png).</summary>
        public static readonly string[] FileNames =
        {
            "GameBackground", "GameBoardPanel", "GameCell_Empty", "GameCell_Void", "GameHudPanel", "GameHudChip", "GameNextSlot",
            "GameDeckStack", "GameHandStation", "GamePauseButton_Normal", "GamePauseButton_Pressed", "GameGoalBar_Track",
            "GameGoalBar_Fill", "GameGoalStar", "GameBoosterTile_Normal", "GameBoosterTile_Pressed", "GameBoosterTile_Selected",
            "GameBoosterTile_Disabled", "GameBadgeCount", "GameBadgeLock", "GameHintBanner"
        };

        [Tooltip("velvet · ink · neon (ThemeCatalog).")]
        public string themeId;
        [Tooltip("Theo thứ tự GameSkinSlot.")]
        public Sprite[] sprites = Array.Empty<Sprite>();
        [Tooltip("Mặt lá 4 bậc + 4 chất của theme (bố cục lá v4).")]
        public CardTheme cards;
        [Tooltip("Nhạc + 36 âm của theme — dùng ở MỌI màn (Home, màn chơi).")]
        public SfxTheme audio;
        [Tooltip("Bước E1: ảnh Đá theo HP — phần tử 0 = HP1, 1 = HP2, 2 = HP3.")]
        public Sprite[] stones = Array.Empty<Sprite>();
        [Tooltip("Bước E4: sàn ô ấn theo theme — H, D, C, S.")]
        public Sprite[] sigils = Array.Empty<Sprite>();
        [Tooltip("Bước E4: icon chất trắng (tô màu bằng code) — H, D, C, S. Dùng chung 3 theme.")]
        public Sprite[] sigilGlyphs = Array.Empty<Sprite>();
        [Tooltip("Bước E4: đĩa tròn trắng (huy hiệu ấn trên lá) + quầng sáng mềm (ấn dưới sàn).")]
        public Sprite sigilDisc, sigilGlow;

        [Header("Bước G (02/12): icon + hiệu ứng màn chơi theo theme")]
        [Tooltip("Icon 4 booster theo thứ tự BoosterType: Hoàn tác, Đổi, Búa, Joker (ô booster + băng chọn mục tiêu).")]
        public Sprite[] boosterIcons = Array.Empty<Sprite>();
        [Tooltip("UI màn chơi: chép Velvet UI.asset (font, nút) rồi thay icon mục tiêu HUD theo theme.")]
        public UiTheme ui;
        [Tooltip("Hiệu ứng màn chơi: chép FxTheme chung rồi thay ảnh theo theme (viền ô gợi ý giữ chung — bạn chốt).")]
        public FxTheme fx;
        [Tooltip("Mũi tên xoay khối đôi trên tay.")]
        public Sprite rotateArrow;
        [Tooltip("Bước H: bảng đổi ảnh toàn app (Home, Shop, popup, Loading, nút). Velvet để trống.")]
        public AppSkin app;

        [Header("Chữ nằm thẳng trên nền (KẾ TIẾP, số BỘ BÀI, nhãn L4…L23 dưới booster)")]
        public Color nextLabelColor = new Color32(0xFF, 0xF4, 0xD6, 0xFF); // Docs 128: kem
        public Color backgroundTextColor = Color.white;
        [Tooltip("Giữ bóng chữ tím (nền tối). Tắt = chữ phẳng (nền sáng — Thủy Mặc).")]
        public bool backgroundTextShadow = true;
        [Tooltip("Màu chữ màn Loading (0%, trạng thái, phiên bản) khi nền Loading của theme sáng. Trong suốt = giữ màu gốc (Velvet / Neon).")]
        public Color loadingTextColor = Color.clear; // 08/12 (bạn chốt): Thủy Mặc nâu mực #5E2529

        /// <summary>Icon booster <paramref name="index"/> (thứ tự BoosterType); không có → null (giữ ảnh đang dùng).</summary>
        public Sprite BoosterIcon(int index) => boosterIcons != null && index >= 0 && index < boosterIcons.Length ? boosterIcons[index] : null;

        public Sprite Get(GameSkinSlot slot)
        {
            int i = (int)slot;
            return sprites != null && i < sprites.Length ? sprites[i] : null;
        }
    }
}
