using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SuitMerge.App;
using SuitMerge.Core.Rules;
using SuitMerge.View.Animation;
using SuitMerge.View.Themes;
using SuitMerge.View.Board;
using SuitMerge.View.Cards;
using SuitMerge.View.Hud;
using SuitMerge.View.Popups;
using SuitMerge.View.Shop;
using SuitMerge.View.Skins;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static SuitMerge.EditorTools.UiBuildKit;
using static SuitMerge.EditorTools.ShopBuilder;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước K3b (30/11): mở bán Thủy Mặc + Midnight Neon.
    /// 1. Dữ liệu: bộ lá (GameCards) Ink / Neon từ ảnh Codex Đợt 27 / 27b, 3 GameSkin (ảnh màn chơi + lá + âm + màu chữ trên nền),
    ///    ThemeRegistry trong Resources.
    /// 2. Scene Home: popup theme Figma 09–14 (ThemeOfferPopup) + nối ShopController. Mục Theme Figma 06 do menu K3 dựng.
    /// 3. Scene Game: GameSkinApplier — ghi lại mọi Image đang dùng ảnh màn chơi Velvet để lúc chạy thay theo theme.
    /// Chạy SAU K1, K2, K3 (K1 dọn scene Game, K3 dựng mục Theme); "Dựng lại tất cả" đã gồm bước này.
    /// </summary>
    public static class ThemeSkinBuilder
    {
        private const string HomePath = "Assets/_Game/Scenes/Home.unity";
        private const string GamePath = "Assets/_Game/Scenes/Game.unity";
        private const string DataDir = "Assets/_Game/Data/Themes/";
        private const string RegistryDir = DataDir + "Resources";
        private const string SkinDir = RegistryDir + "/Skins";

        private static void EnsureSkinDir()
        {
            if (!AssetDatabase.IsValidFolder(RegistryDir)) AssetDatabase.CreateFolder(DataDir.TrimEnd('/'), "Resources");
            if (!AssetDatabase.IsValidFolder(SkinDir)) AssetDatabase.CreateFolder(RegistryDir, "Skins");
        }
        private static readonly string[] Themes = { "Velvet", "Ink", "Neon" };
        private static readonly string[] ThemeIds = { "velvet", "ink", "neon" };

        // Màu chữ nằm trên nền (lấy từ ảnh duyệt Codex Đợt 27b): Velvet giữ như cũ · Thủy Mặc nâu đỏ đậm, không bóng · Neon cyan
        // Docs 128 (bạn chốt): chữ KẾ TIẾP kem ở cả 3 theme (viền + bóng đậm theo theme do material lo)
        private static readonly Color[] NextLabel = { new Color32(0xFF, 0xF4, 0xD6, 0xFF), new Color32(0xFF, 0xF4, 0xD6, 0xFF), new Color32(0xFF, 0xF4, 0xD6, 0xFF) };
        private static readonly Color[] BackgroundText = { Color.white, new Color32(0x5E, 0x25, 0x29, 0xFF), new Color32(0x7E, 0xED, 0xFF, 0xFF) };
        private static readonly bool[] TextShadowOn = { true, false, true };
        // 08/12 (bạn chốt): chữ màn Loading — Thủy Mặc nền giấy dó sáng → nâu mực; Velvet / Neon nền tối → giữ màu gốc (trong suốt)
        internal static readonly Color[] LoadingText = { Color.clear, new Color32(0x5E, 0x25, 0x29, 0xFF), Color.clear };

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Dựng scene/Mở bán theme + bảng đổi theme", priority = 19)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Khung K3b", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            _log = new StringBuilder("[Khung K3b] Mở bán theme:\n");
            try
            {
                BuildData();
                BuildHome();
                BuildGame();
                AssetDatabase.SaveAssets();
                Debug.Log(_log.ToString());
                if (!Batch)
                    EditorUtility.DisplayDialog("Khung K3b",
                        "Đã mở bán Thủy Mặc + Midnight Neon: dữ liệu 3 theme, popup mua theme (Home), đổi theme màn chơi (Game).\n" +
                        "Thử nhanh: menu Suit Merge › Theme (thử). Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Khung K3b", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        // ------------------------------------------------------------------ 1. Dữ liệu

        private static string SpritePath(int theme, string file)
        {
            if (theme == 0)
            {
                string game = Img + "Velvet/Game/" + file + ".png";
                return File.Exists(game) ? game : Img + "Velvet/Card/" + file + ".png";
            }
            // Đợt 31 (01/12): bản vẽ lại đặt ở <Theme>/Game/<tên>V2.png (vd băng gợi ý) → ưu tiên bản mới
            string v2 = Img + Themes[theme] + "/Game/" + file + "V2.png";
            return File.Exists(v2) ? v2 : Img + Themes[theme] + "/" + file + ".png";
        }

        private static Sprite Sp(int theme, string file)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath(theme, file));
            if (s == null) throw new Exception("Thiếu ảnh " + SpritePath(theme, file) + " (hoặc ảnh chưa nhập dạng Sprite).");
            return s;
        }

        private static GameSkin[] BuildData()
        {
            var velvetCards = Load<CardTheme>(DataDir + "Velvet/Cards.asset");
            // 01/12: mặt Joker Velvet cùng kiểu Thủy Mặc / Neon (lá vuông + mặt nạ), thay icon booster lá nghiêng
            if (File.Exists(SpritePath(0, "CardFace_Joker")))
            {
                velvetCards.jokerFace = Sp(0, "CardFace_Joker");
                EditorUtility.SetDirty(velvetCards);
            }
            var skins = new GameSkin[3];
            for (int t = 0; t < 3; t++)
            {
                CardTheme cards = t == 0 ? velvetCards : GameCards(t, velvetCards);
                // Docs 110 · T2: GameSkin ở Resources/Skins/<id>.asset (nạp theo tên khi cần). Bản cũ ở <Theme>/GameSkin.asset
                // được CHUYỂN sang (giữ GUID → chỗ nào đang trỏ vẫn đúng).
                string path = SkinDir + "/" + ThemeIds[t] + ".asset";
                string oldPath = DataDir + Themes[t] + "/GameSkin.asset";
                if (AssetDatabase.LoadAssetAtPath<GameSkin>(oldPath) != null && AssetDatabase.LoadAssetAtPath<GameSkin>(path) == null)
                {
                    EnsureSkinDir();
                    string moveErr = AssetDatabase.MoveAsset(oldPath, path);
                    if (!string.IsNullOrEmpty(moveErr)) throw new Exception("Không chuyển được " + oldPath + ": " + moveErr);
                    _log.AppendLine("  · chuyển " + oldPath + " → " + path);
                }
                EnsureSkinDir();
                var skin = AssetDatabase.LoadAssetAtPath<GameSkin>(path);
                if (skin == null)
                {
                    skin = ScriptableObject.CreateInstance<GameSkin>();
                    AssetDatabase.CreateAsset(skin, path);
                }
                skin.themeId = ThemeIds[t];
                skin.sprites = GameSkin.FileNames.Select(f => Sp(t, f)).ToArray();
                // Bước G1: ô không tồn tại (#) luôn trong suốt như Velvet — ảnh CellVoid của Thủy Mặc đục làm mất hình bàn
                skin.sprites[(int)GameSkinSlot.CellVoid] = Sp(0, GameSkin.FileNames[(int)GameSkinSlot.CellVoid]);
                skin.cards = cards;
                skin.audio = Load<SfxTheme>(DataDir + Themes[t] + "/Audio.asset");
                // Bước E1: ảnh Đá HP1..HP3 (Theme.asset lưu HP3, HP2, HP1)
                var art = AssetDatabase.LoadAssetAtPath<ThemeArtData>(DataDir + Themes[t] + "/Theme.asset");
                // Bước G2 / G3: icon booster, icon mục tiêu HUD, hiệu ứng, mũi tên xoay theo theme
                skin.boosterIcons = BoosterIcons(t, art);
                skin.ui = GameUi(t, art);
                skin.fx = GameFx(t, art);
                skin.rotateArrow = AssetDatabase.LoadAssetAtPath<Sprite>(Img + (t == 0 ? "Velvet/FX/" : Themes[t] + "/") + "FXRotateArc.png");
                if (skin.rotateArrow == null) _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh mũi tên xoay FXRotateArc");
                skin.stones = art != null && art.stones != null && art.stones.Length >= 3
                    ? new[] { art.stones[2], art.stones[1], art.stones[0] }
                    : System.Array.Empty<Sprite>();
                // Bước E8 (02/12): đá vẽ lại 3 theme (Codex Đợt 32) — <Theme>/Blocker/<Theme>StoneV2_HP1..3.png, có thì dùng
                Sprite[] stoneV2 = Enumerable.Range(1, 3)
                    .Select(hp => AssetDatabase.LoadAssetAtPath<Sprite>(Img + Themes[t] + "/Blocker/" + Themes[t] + "StoneV2_HP" + hp + ".png")).ToArray();
                if (stoneV2.All(x => x != null))
                {
                    skin.stones = stoneV2;
                    _log.AppendLine("  + " + Themes[t] + ": ảnh Đá V2 (Đợt 32)");
                }
                if (skin.stones.Length == 0) _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh Đá (Theme.asset stones)");
                // Bước H (02/12): ảnh toàn app (Home, Shop, popup, Loading, nút) theo theme — Velvet là bản gốc
                // Docs 90 (03/12): + chữ (material bóng / viền, màu tím) + ảnh trong popup hướng dẫn (ô bàn, băng gợi ý, đá)
                skin.app = t == 0 ? null : AppSkinFor(t, skin);
                // Bước E2: lưng Lá úp đỏ / đen (Theme.asset backWarm / backCool)
                if (art != null && art.backWarm != null && art.backCool != null)
                {
                    cards.backWarm = art.backWarm;
                    cards.backCool = art.backCool;
                    EditorUtility.SetDirty(cards);
                }
                else _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh lưng Lá úp (Theme.asset backWarm / backCool)");
                // Bước E4: Ô ấn — sàn theo theme (Theme.asset sigils H, D, C, S); ♦ Velvet dùng ảnh cùng kiểu 3 ấn kia
                skin.sigils = art != null && art.sigils != null && art.sigils.Length >= 4 ? (Sprite[])art.sigils.Clone() : System.Array.Empty<Sprite>();
                if (t == 0 && skin.sigils.Length >= 4)
                {
                    var velvetD = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Images/Velvet/Blocker/VelvetSigilD.png");
                    if (velvetD != null) skin.sigils[1] = velvetD;
                }
                if (skin.sigils.Length == 0) _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh Ô ấn (Theme.asset sigils)");
                const string sigilDir = "Assets/_Game/Art/Images/Common/Sigil/";
                skin.sigilGlyphs = new[] { "H", "D", "C", "S" }
                    .Select(s => AssetDatabase.LoadAssetAtPath<Sprite>(sigilDir + "SigilGlyph" + s + ".png")).ToArray();
                skin.sigilDisc = AssetDatabase.LoadAssetAtPath<Sprite>(sigilDir + "SigilDisc.png");
                skin.sigilGlow = AssetDatabase.LoadAssetAtPath<Sprite>(sigilDir + "SigilGlow.png");
                if (skin.sigilGlyphs.Any(g => g == null) || skin.sigilDisc == null || skin.sigilGlow == null)
                    _log.AppendLine("  ! thiếu ảnh Common/Sigil (icon chất / đĩa / quầng sáng ô ấn)");
                // Bước E5: huy hiệu bom — Velvet: bom tròn (số vẽ bằng chữ);
                // Thủy Mặc / Neon: khung bom cả lá + ô số góc trên-phải (Theme.asset safeBombOverlay / bomb)
                if (t == 0)
                {
                    cards.bombNormal = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Images/Velvet/Blocker/VelvetBombBadgeSafe.png");
                    cards.bombDanger = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Images/Velvet/Blocker/VelvetBombBadgeDanger.png");
                    cards.bombRect = new Vector4(0.575f, 0.53f, 0.9875f, 0.9875f);
                    cards.bombTextBox = new Vector4(0.64f, 0.56f, 0.94f, 0.86f);
                }
                else if (art != null)
                {
                    cards.bombNormal = art.safeBombOverlay;
                    cards.bombDanger = art.bomb;
                    cards.bombRect = new Vector4(0f, -0.05f, 1f, 1f);
                    cards.bombTextBox = new Vector4(0.56f, 0.69f, 0.93f, 0.96f);
                }
                if (cards.bombNormal == null || cards.bombDanger == null) _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh huy hiệu Bom");
                EditorUtility.SetDirty(cards);
                // Bước E3: lớp Băng (Theme.asset lưu 2 lớp, 1 lớp)
                if (art != null && art.ice != null && art.ice.Length >= 2)
                {
                    cards.ice1 = art.ice[1];
                    cards.ice2 = art.ice[0];
                    EditorUtility.SetDirty(cards);
                }
                else _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh Băng (Theme.asset ice)");
                skin.nextLabelColor = NextLabel[t];
                skin.backgroundTextColor = BackgroundText[t];
                skin.backgroundTextShadow = TextShadowOn[t];
                skin.loadingTextColor = LoadingText[t];
                EditorUtility.SetDirty(skin);
                skins[t] = skin;
            }
            _log.AppendLine("  + 3 GameSkin (Data/Themes/Resources/Skins/<id>.asset): 20 ảnh màn chơi + bộ lá + bảng âm + màu chữ trên nền");

            if (!AssetDatabase.IsValidFolder(RegistryDir)) AssetDatabase.CreateFolder(DataDir.TrimEnd('/'), "Resources");
            string regPath = RegistryDir + "/" + ThemeRegistry.ResourceName + ".asset";
            var reg = AssetDatabase.LoadAssetAtPath<ThemeRegistry>(regPath);
            if (reg == null)
            {
                reg = ScriptableObject.CreateInstance<ThemeRegistry>();
                AssetDatabase.CreateAsset(reg, regPath);
            }
            reg.themeIds = (string[])ThemeIds.Clone(); // Docs 110 · T2: chỉ giữ tên — không trỏ thẳng GameSkin (tránh nạp cả 3 theme)
            EditorUtility.SetDirty(reg);
            _log.AppendLine("  + " + regPath + " (Velvet · Thủy Mặc · Midnight Neon — chỉ tên, nạp theme khi cần)");
            return skins;
        }

        // ------------------------------------------------------------------ Bước G (02/12): icon + hiệu ứng theo theme

        private const string CommonFxPath = "Assets/_Game/Data/Themes/FxTheme.asset";
        private static readonly string[] BoosterNames = { "Undo", "Swap", "Hammer", "Joker" }; // thứ tự BoosterType

        /// <summary>Icon 4 booster: Velvet từ Velvet/Booster; Thủy Mặc / Neon từ Theme.asset boosters (Undo, Swap, Hammer, Joker).</summary>
        private static Sprite[] BoosterIcons(int t, ThemeArtData art)
        {
            Sprite[] icons = t == 0
                ? BoosterNames.Select(n => AssetDatabase.LoadAssetAtPath<Sprite>(Img + "Velvet/Booster/BoosterIcon_" + n + ".png")).ToArray()
                : art != null && art.boosters != null && art.boosters.Length >= 4 ? art.boosters.Take(4).ToArray() : new Sprite[4];
            if (icons.Any(i => i == null)) _log.AppendLine("  ! " + Themes[t] + ": thiếu icon booster — ô thiếu giữ icon Velvet");
            return icons;
        }

        /// <summary>Chép nguyên <paramref name="source"/> vào <paramref name="path"/> (tạo mới nếu chưa có) — sau đó chỉ thay phần riêng theme.</summary>
        private static T CopyOf<T>(T source, string path) where T : ScriptableObject
        {
            var dst = AssetDatabase.LoadAssetAtPath<T>(path);
            if (dst == null)
            {
                dst = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(dst, path);
            }
            EditorUtility.CopySerialized(source, dst);
            dst.name = Path.GetFileNameWithoutExtension(path);
            EditorUtility.SetDirty(dst);
            return dst;
        }

        /// <summary>UI màn chơi: Velvet dùng UI.asset của nó; Thủy Mặc / Neon = GameUI.asset chép Velvet (font, nút) + icon mục tiêu của theme.</summary>
        private static UiTheme GameUi(int t, ThemeArtData art)
        {
            var velvet = Load<UiTheme>(DataDir + "Velvet/UI.asset");
            if (t == 0) return velvet;
            UiTheme ui = CopyOf(velvet, DataDir + Themes[t] + "/GameUI.asset");
            UiTheme src = art != null ? art.ui : null;
            int n = 0;
            void Take(ref Sprite dst, Sprite s)
            {
                if (s == null) return;
                dst = s;
                n++;
            }
            if (src != null)
            {
                Take(ref ui.goalScore, src.goalScore);
                Take(ref ui.goalCheck, src.goalCheck);
                Take(ref ui.goalHeart, src.goalHeart);
                Take(ref ui.goalDiamond, src.goalDiamond);
                Take(ref ui.goalClub, src.goalClub);
                Take(ref ui.goalSpade, src.goalSpade);
                Take(ref ui.goalSigilHeart, src.goalSigilHeart);
                Take(ref ui.goalSigilDiamond, src.goalSigilDiamond);
                Take(ref ui.goalSigilClub, src.goalSigilClub);
                Take(ref ui.goalSigilSpade, src.goalSigilSpade);
                Take(ref ui.goalSigilAny, src.goalSigilAny); // Docs 106: ô ấn chất bất kỳ
                Take(ref ui.goalStone, src.goalStone);
                Take(ref ui.goalIce, src.goalIce);
                Take(ref ui.goalFaceDown, src.goalFaceDown);
                Take(ref ui.goalBomb, src.goalBomb);
            }
            EditorUtility.SetDirty(ui);
            _log.AppendLine("  + " + DataDir + Themes[t] + "/GameUI.asset (chép Velvet UI + " + n + "/14 icon mục tiêu " + Themes[t] + ")");
            if (n < 14) _log.AppendLine("  ! " + Themes[t] + ": thiếu icon mục tiêu — ô thiếu giữ icon Velvet");
            return ui;
        }

        /// <summary>
        /// Hiệu ứng màn chơi: GameFx.asset = chép FxTheme chung (màu chất, viền ô gợi ý — bạn chốt giữ chung) rồi thay ảnh theo theme.
        /// Mảnh đá / băng / bụi: Thủy Mặc / Neon dùng ảnh của theme; Velvet dùng Velvet/FX/VelvetDebris* (Codex Đợt 33) nếu có,
        /// chưa có thì tạm mượn ảnh Thủy Mặc (bạn chốt 02/12).
        /// </summary>
        private static FxTheme GameFx(int t, ThemeArtData art)
        {
            FxTheme fx = CopyOf(Load<FxTheme>(CommonFxPath), DataDir + Themes[t] + "/GameFx.asset");
            FxTheme src = t == 0 ? null : art != null ? art.fx : null;
            int n = 0;
            void Take(ref Sprite dst, Sprite s)
            {
                if (s == null) return;
                dst = s;
                n++;
            }
            void TakeAll(ref Sprite[] dst, Sprite[] s)
            {
                if (s == null || s.Length == 0 || s.Any(x => x == null)) return;
                dst = (Sprite[])s.Clone();
                n++;
            }
            if (src != null)
            {
                Take(ref fx.ring, src.ring);
                Take(ref fx.glow, src.glow);
                Take(ref fx.spark, src.spark);
                Take(ref fx.flash, src.flash);
                Take(ref fx.rays, src.rays);
                Take(ref fx.edgeGlow, src.edgeGlow);
                Take(ref fx.badgeDiamond, src.badgeDiamond);
                Take(ref fx.badgeHeart, src.badgeHeart);
                Take(ref fx.badgeClub, src.badgeClub);
                Take(ref fx.badgeSpade, src.badgeSpade);
                Take(ref fx.handPairH, src.handPairH);
                Take(ref fx.handPairV, src.handPairV);
                Take(ref fx.rotateArrow, src.rotateArrow);
                Take(ref fx.aceBanner, src.aceBanner);
                TakeAll(ref fx.confetti, src.confetti);
            }

            // Mảnh vỡ (trước đây FxTheme chung không có → đá / băng vỡ không toé mảnh ở cả 3 theme)
            string debrisFrom;
            FxTheme debris = src;
            Sprite V(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Img + "Velvet/FX/Velvet" + name + ".png");
            if (t == 0)
            {
                Sprite[] stone = { V("DebrisStone1"), V("DebrisStone2"), V("DebrisStone3") };
                Sprite[] ice = { V("DebrisIce1"), V("DebrisIce2"), V("DebrisIce3") };
                Sprite puff = V("DebrisPuff");
                if (stone.All(x => x != null) && ice.All(x => x != null) && puff != null)
                {
                    TakeAll(ref fx.debrisStone, stone);
                    TakeAll(ref fx.debrisIce, ice);
                    Take(ref fx.debrisPuff, puff);
                    debris = null;
                    debrisFrom = "Velvet (Codex Đợt 33)";
                }
                else
                {
                    debris = AssetDatabase.LoadAssetAtPath<FxTheme>(DataDir + "Ink/FX.asset");
                    debrisFrom = "tạm mượn Thủy Mặc (chưa có Velvet/FX/VelvetDebris*.png)";
                }
            }
            else debrisFrom = Themes[t];
            if (debris != null)
            {
                TakeAll(ref fx.debrisStone, debris.debrisStone);
                TakeAll(ref fx.debrisIce, debris.debrisIce);
                Take(ref fx.debrisPuff, debris.debrisPuff);
            }
            // Bước E8 (02/12): mảnh đá vẽ lại khớp đá mới (Codex Đợt 32) — Velvet/FX/VelvetDebrisStone1..3,
            // <Theme>/FX/<Theme>DebrisStoneV2_1..3 → thay riêng mảnh ĐÁ (băng / bụi giữ như trên)
            Sprite[] stoneDebris = Enumerable.Range(1, 3).Select(i => AssetDatabase.LoadAssetAtPath<Sprite>(Img + (t == 0
                ? "Velvet/FX/VelvetDebrisStone" + i
                : Themes[t] + "/FX/" + Themes[t] + "DebrisStoneV2_" + i) + ".png")).ToArray();
            if (stoneDebris.All(x => x != null))
            {
                TakeAll(ref fx.debrisStone, stoneDebris);
                debrisFrom += " · mảnh đá Đợt 32";
            }
            bool hasDebris = fx.debrisStone != null && fx.debrisStone.Length > 0 && fx.debrisIce != null && fx.debrisIce.Length > 0 && fx.debrisPuff != null;
            if (!hasDebris) _log.AppendLine("  ! " + Themes[t] + ": thiếu ảnh mảnh đá / băng / bụi");
            EditorUtility.SetDirty(fx);
            _log.AppendLine("  + " + DataDir + Themes[t] + "/GameFx.asset (chép FxTheme chung, " + n + " ô ảnh theo theme · mảnh vỡ: " + debrisFrom + " · viền ô giữ chung)");
            return fx;
        }

        // ------------------------------------------------------------------ Bước H (02/12): ảnh toàn app theo theme

        /// <summary>Nhóm ảnh Velvet đổi theo theme ngoài màn chơi (màn chơi do GameSkin lo).</summary>
        private static readonly string[] AppGroups =
            { "Avatar", "Brand", "Button", "Currency", "Hero", "Home", "Loading", "Nav", "Popup", "Result", "Shop", "Tutorial", "UI" };

        /// <summary>
        /// AppSkin.asset của theme <paramref name="t"/>: mỗi ảnh Velvet/&lt;Nhóm&gt;/&lt;Tên&gt;.png ghép với &lt;Theme&gt;/&lt;Nhóm&gt;/&lt;Tên&gt;.png
        /// (bước H xuất từ Figma, cùng kích thước + 9-slice); thêm icon booster và icon mục tiêu của theme. Thiếu ảnh → giữ Velvet.
        /// </summary>
        private static AppSkin AppSkinFor(int t, GameSkin skin)
        {
            UiTheme ui = skin.ui;
            Sprite[] boosters = skin.boosterIcons;
            string path = DataDir + Themes[t] + "/AppSkin.asset";
            var app = AssetDatabase.LoadAssetAtPath<AppSkin>(path);
            if (app == null)
            {
                app = ScriptableObject.CreateInstance<AppSkin>();
                AssetDatabase.CreateAsset(app, path);
            }
            var from = new List<Sprite>();
            var to = new List<Sprite>();
            var missing = new List<string>();
            foreach (string g in AppGroups)
            {
                string dir = Img + "Velvet/" + g;
                if (!Directory.Exists(dir)) continue;
                foreach (string file in Directory.GetFiles(dir, "*.png").OrderBy(f => f, StringComparer.Ordinal))
                {
                    string name = Path.GetFileName(file);
                    var v = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "/" + name);
                    var th = AssetDatabase.LoadAssetAtPath<Sprite>(Img + Themes[t] + "/" + g + "/" + name);
                    if (v == null) continue;
                    if (th == null) { missing.Add(g + "/" + name); continue; }
                    from.Add(v);
                    to.Add(th);
                }
            }
            int extra = 0;
            for (int i = 0; i < BoosterNames.Length && boosters != null && i < boosters.Length; i++)
            {
                var v = AssetDatabase.LoadAssetAtPath<Sprite>(Img + "Velvet/Booster/BoosterIcon_" + BoosterNames[i] + ".png");
                if (v == null || boosters[i] == null) continue;
                from.Add(v); to.Add(boosters[i]); extra++;
            }
            var velvetUi = Load<UiTheme>(DataDir + "Velvet/UI.asset");
            if (velvetUi != null && ui != null && ui != velvetUi)
            {
                foreach (var f in typeof(UiTheme).GetFields().Where(f => f.FieldType == typeof(Sprite) && f.Name.StartsWith("goal", StringComparison.Ordinal)))
                {
                    var v = f.GetValue(velvetUi) as Sprite;
                    var th = f.GetValue(ui) as Sprite;
                    if (v == null || th == null || v == th || from.Contains(v)) continue;
                    from.Add(v); to.Add(th); extra++;
                }
            }
            extra += GuideArt(t, skin, from, to);
            app.velvet = from.ToArray();
            app.themed = to.ToArray();
            TextTables(t, app);
            EditorUtility.SetDirty(app);
            _log.AppendLine("  + " + path + " (" + (from.Count - extra) + " ảnh toàn app + " + extra + " icon booster / mục tiêu · " +
                            "giữ Velvet: " + (missing.Count == 0 ? "không" : string.Join(", ", missing)) + ")");
            return app;
        }

        // ------------------------------------------------------------------ Docs 90 (03/12): dọn nốt theme

        /// <summary>
        /// T2: ảnh màn chơi nằm trong popup hướng dẫn (Hoàn tác / Đổi lá / Búa / Joker, vật cản) — ô bàn trống, băng gợi ý, đá HP3 —
        /// ghép Velvet → ảnh màn chơi của theme (cùng ảnh GameSkin dùng nên bàn chơi không bị lệch). Trả số cặp thêm.
        /// </summary>
        private static int GuideArt(int t, GameSkin skin, List<Sprite> from, List<Sprite> to)
        {
            int added = 0;
            void Pair(Sprite v, Sprite th)
            {
                if (v == null || th == null || v == th || from.Contains(v)) return;
                from.Add(v); to.Add(th); added++;
            }
            Pair(Sp(0, GameSkin.FileNames[(int)GameSkinSlot.CellEmpty]), skin.sprites[(int)GameSkinSlot.CellEmpty]);
            Pair(Sp(0, GameSkin.FileNames[(int)GameSkinSlot.HintBanner]), skin.sprites[(int)GameSkinSlot.HintBanner]);
            Sprite velvetStone = AssetDatabase.LoadAssetAtPath<Sprite>(GuideStonePath);
            if (skin.stones != null && skin.stones.Length >= 3) Pair(velvetStone, skin.stones[2]);
            _log.AppendLine("  + " + Themes[t] + ": " + added + " ảnh popup hướng dẫn (ô bàn, băng gợi ý, đá) theo theme");
            return added;
        }

        /// <summary>Ảnh đá trong minh hoạ Búa (D4): đá Velvet Đợt 32 đầy máu; thiếu thì dùng đá cũ.</summary>
        internal const string GuideStonePath = Img + "Velvet/Blocker/VelvetStoneV2_HP3.png";

        private const string FontDir = "Assets/_Game/Fonts/";

        /// <summary>Màu chữ tím Velvet có trong scene (quét 03/12): chữ phụ tím nhạt + chữ tím đậm. Trắng / vàng / đỏ / xanh lá giữ nguyên.</summary>
        internal static readonly int[] VelvetTextColors =
        {
            0xD9C2EA, 0xE8C6F0, 0xE3CCF2, 0xE9D5FF, 0xB79CC8, 0xB79BC2, 0xF2E6F7, 0xE8CFEF, 0x8A6A9C,
            0x3D1256, 0x3A1A48, 0x290F38,
        };

        /// <summary>Sắc độ theme: [theme] = (chữ sáng, bóng / chữ tối, bóng chữ nút phụ). Thủy Mặc: kem / nâu mực / nâu; Neon: xanh băng / navy / xanh đậm.</summary>
        private static readonly float[][] TextHues = { null, new[] { 37f, 11f, 30f }, new[] { 211f, 226f, 226f } };

        /// <summary>Material chữ có bóng là "nút phụ" (nút tím Velvet → nút be Thủy Mặc / nút xanh Neon).</summary>
        private static readonly string[] SecondaryButtonMats = { "Button Secondary", "Button Small", "Shop Purple" };

        /// <summary>
        /// T1: chép mỗi material Fonts/Velvet/Baloo2 Velvet *.mat thành Fonts/&lt;Theme&gt;/Baloo2 &lt;Theme&gt; *.mat, đổi màu bóng / viền tím
        /// theo sắc độ theme (giữ độ đậm, độ dày, độ lệch). Bóng đỏ / xanh lá / nâu vàng giữ nguyên. Thêm bảng màu chữ tím → màu theme.
        /// </summary>
        private static void TextTables(int t, AppSkin app)
        {
            float[] hue = TextHues[t];
            string dir = FontDir + Themes[t];
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder(FontDir.TrimEnd('/'), Themes[t]);
            var from = new List<Material>();
            var to = new List<Material>();
            int recolored = 0;
            string prefix = "Baloo2 Velvet ";
            foreach (string file in Directory.GetFiles(FontDir + "Velvet", prefix + "*.mat").OrderBy(f => f, StringComparer.Ordinal))
            {
                var src = AssetDatabase.LoadAssetAtPath<Material>(file.Replace('\\', '/'));
                if (src == null) continue;
                string suffix = Path.GetFileNameWithoutExtension(file).Substring(prefix.Length);
                string path = dir + "/Baloo2 " + Themes[t] + " " + suffix + ".mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    mat = new Material(src);
                    AssetDatabase.CreateAsset(mat, path);
                }
                else
                {
                    mat.shader = src.shader;
                    mat.CopyPropertiesFromMaterial(src);
                    mat.shaderKeywords = src.shaderKeywords;
                }
                float dark = SecondaryButtonMats.Contains(suffix) ? hue[2] : hue[1];
                bool changed = false;
                foreach (string prop in new[] { "_UnderlayColor", "_OutlineColor" })
                {
                    if (!mat.HasProperty(prop)) continue;
                    Color c = mat.GetColor(prop);
                    int rgb = AppSkin.Rgb(c);
                    if (!ThemeTint.IsPurple(rgb, 0.2f)) continue;
                    int n = ThemeTint.Shift(rgb, dark);
                    mat.SetColor(prop, new Color(((n >> 16) & 0xFF) / 255f, ((n >> 8) & 0xFF) / 255f, (n & 0xFF) / 255f, c.a));
                    changed = true;
                }
                if (changed) recolored++;
                EditorUtility.SetDirty(mat);
                from.Add(src);
                to.Add(mat);
            }
            app.velvetFonts = from.ToArray();
            app.themedFonts = to.ToArray();

            int[] themed = ThemeTint.Table(VelvetTextColors, hue[0], hue[1]);
            app.velvetColors = VelvetTextColors.Select(ToColor32).ToArray();
            app.themedColors = themed.Select(ToColor32).ToArray();
            _log.AppendLine("  + " + Themes[t] + ": chữ theo theme — " + to.Count + " material (" + recolored + " đổi màu bóng / viền) + " +
                            themed.Length + " màu chữ tím");
        }

        private static Color32 ToColor32(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);

        /// <summary>Bộ lá v4 của Ink / Neon: chép từ bộ lá Velvet (font số, màu số, bố cục v4) rồi thay mặt lá + chất + bóng.</summary>
        private static CardTheme GameCards(int t, CardTheme velvet)
        {
            string path = DataDir + Themes[t] + "/GameCards.asset";
            var cards = AssetDatabase.LoadAssetAtPath<CardTheme>(path);
            if (cards == null)
            {
                if (!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(velvet), path)) throw new Exception("Không chép được " + path);
                cards = Load<CardTheme>(path);
            }
            cards.cardFace = Sp(t, "CardFace_T1");
            cards.faceT2 = Sp(t, "CardFace_T2");
            cards.faceT3 = Sp(t, "CardFace_T3");
            cards.faceAce = Sp(t, "CardFace_Ace");
            cards.cardShadow = Sp(t, "CardShadow");
            cards.heart = Sp(t, "SuitH");
            cards.diamond = Sp(t, "SuitD");
            cards.club = Sp(t, "SuitC");
            cards.spade = Sp(t, "SuitS");
            if (File.Exists(SpritePath(t, "CardFace_Joker"))) cards.jokerFace = Sp(t, "CardFace_Joker"); // Đợt 31: mặt Joker riêng theme
            // Bước G4: font số hạng riêng theme (Thủy Mặc Kaisei Tokumin · Neon Oxanium) — lấy từ Cards.asset của theme
            var themeCards = AssetDatabase.LoadAssetAtPath<CardTheme>(DataDir + Themes[t] + "/Cards.asset");
            if (themeCards != null && themeCards.font != null) cards.font = themeCards.font;
            else _log.AppendLine("  ! " + Themes[t] + ": Cards.asset chưa có font số hạng — giữ font Velvet");
            cards.v4Layout = true;
            EditorUtility.SetDirty(cards);
            _log.AppendLine("  + " + path + " (mặt lá 4 bậc + 4 chất + bóng lá " + Themes[t] + ")");
            return cards;
        }

        // ------------------------------------------------------------------ 2. Scene Home

        private static void BuildHome()
        {
            if (!File.Exists(HomePath)) throw new Exception("Chưa có scene Home — chạy K1, K2, K3 trước.");
            var scene = EditorSceneManager.OpenScene(HomePath, OpenSceneMode.Single);
            var shop = Object.FindAnyObjectByType<ShopController>(FindObjectsInactive.Include);
            var page = Object.FindAnyObjectByType<ShopPage>(FindObjectsInactive.Include);
            if (shop == null || page == null) throw new Exception("Scene Home chưa có Cửa hàng — chạy K2 + K3 trước.");
            if (new SerializedObject(page).FindProperty("themeCards").arraySize < 3)
                throw new Exception("Mục Theme chưa có thẻ bán theme — chạy lại menu K3 (bản K3b) trước.");
            Materials();
            var canvas = (RectTransform)page.GetComponentInParent<Canvas>().rootCanvas.transform;

            ThemeOfferPopup popup = BuildOfferPopup(canvas);
            SetRef(shop, "themePopup", popup);
            SetRef(shop, "heroUnlock", S("Velvet/Hero/HeroUnlock"));
            SetRefs(shop, "themePreviews", Themes.Select(t => (Object)S("Common/Theme/CommonThemePreview_" + t)).ToList());
            _log.AppendLine("  · Nối ShopController: popup theme, hình ổ khoá mở (Figma 56), ảnh xem trước 3 theme");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            _log.AppendLine("  = Đã lưu " + HomePath);
        }

        /// <summary>
        /// Figma 09 (khung 759, tâm 547,5): ảnh theme 191×324 · nội dung y 450 · dải ngăn · nút vàng (icon coin) / nút xanh ·
        /// nút tím · ✕. Bảng thông số 3 hàng (Figma 10 / 11). ThemeOfferPopup tự xếp lại theo nội dung.
        /// </summary>
        private static ThemeOfferPopup BuildOfferPopup(RectTransform canvas)
        {
            var root = Root(canvas, "ThemeOfferPopup (Velvet)");
            var panel = Panel(root, 759f, 547.5f, Mood.Neutral, null, "THỦY MẶC");
            SettingsPopupBuilder.Widen(panel, 430f, new Rect(7, -14, 392, 97), new Rect(55, -4, 296, 51));
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            var title = AutoTitle(panel);

            var preview = NewImage("Ảnh theme", panel, S("Common/Theme/CommonThemePreview_Ink"), 126, 107, 179, 322);
            preview.preserveAspect = false;
            NewImage("Khung ảnh theme", panel, S("Velvet/Shop/ShopThemeCoverFrame"), 120, 106, 191, 324, sliced: true);
            var mark = NewImage("Đã mở", panel, S("Velvet/Tutorial/TutorialCheckMark"), 276, 96, 44, 44);

            var body = Wrap(CardText(panel, "Nội dung", "Giấy dó, sơn mài và hoa mai. Đổi nền, lá bài, HUD và âm thanh.", 40, 450, 350, 64, 20, TextBody));
            var table = Inset(panel, 31, 450, 368, 144);
            var labels = new List<Object>();
            var values = new List<Object>();
            string[] lv = { "Giá", "Bạn đang có", "Còn thiếu" };
            string[] vv = { "700", "640", "60" };
            for (int i = 0; i < 3; i++)
            {
                labels.Add(CardText(panel, "Nhãn " + (i + 1), lv[i], 55, 464 + 40 * i, 180, 32, 20, TextLabel, TextAlignmentOptions.MidlineLeft));
                values.Add(CardText(panel, "Giá trị " + (i + 1), vv[i], 215, 464 + 40 * i, 160, 35, 22, TextValue, TextAlignmentOptions.MidlineRight));
            }
            var divider = Divider(panel, 526);
            (Button buy, TextMeshProUGUI buyLabel) = BuyButton(panel, 53, 561, 324, 64);
            buyLabel.text = "500";
            var coin = NewImage("Icon giá", buy.transform, S("Common/Shop/CommonShopCoinBalance"), 10, 6, 50, 50);
            var green = Btn(panel, ButtonKind.Primary, 53, 561, 324, 64, null, "DÙNG NGAY");
            var secondary = Btn(panel, ButtonKind.Secondary, 53, 643, 324, 64, null, "CHƠI THỬ");

            var popup = root.gameObject.AddComponent<ThemeOfferPopup>();
            SetRef(popup, "panel", panel);
            SetRef(popup, "titleText", title);
            SetRef(popup, "preview", preview);
            SetRef(popup, "ownedMark", mark.gameObject);
            SetRef(popup, "bodyText", body);
            SetRef(popup, "table", table.rectTransform);
            SetRefs(popup, "rowLabels", labels);
            SetRefs(popup, "rowValues", values);
            SetRef(popup, "divider", divider.rectTransform);
            SetRef(popup, "buyButton", buy);
            SetRef(popup, "buyLabel", buyLabel);
            SetRef(popup, "buyCoinIcon", coin.gameObject);
            SetRef(popup, "greenButton", green);
            SetRef(popup, "greenLabel", green.GetComponentInChildren<TextMeshProUGUI>());
            SetRef(popup, "secondaryButton", secondary);
            SetRef(popup, "secondaryLabel", secondary.GetComponentInChildren<TextMeshProUGUI>());
            SetRef(popup, "closeButton", close);
            SetRef(popup, "ribbon", (RectTransform)panel.Find("Ruy băng"));
            root.gameObject.SetActive(false);
            _log.AppendLine("  + ThemeOfferPopup (Velvet) (Figma 09 chi tiết · 10 thiếu coin · 11 MUA THEME? · 12 THEME ĐÃ MỞ! · 13 CHƠI THỬ · 14 THÍCH THEME NÀY?)");
            return popup;
        }

        // ------------------------------------------------------------------ 3. Scene Game

        private static void BuildGame()
        {
            if (!File.Exists(GamePath)) throw new Exception("Chưa có scene Game.");
            var scene = EditorSceneManager.OpenScene(GamePath, OpenSceneMode.Single);
            var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
            if (bootstrap == null) throw new Exception("Scene Game thiếu GameBootstrap.");

            var old = Object.FindAnyObjectByType<GameSkinApplier>(FindObjectsInactive.Include);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var applier = new GameObject("GameSkinApplier").AddComponent<GameSkinApplier>();

            // Ảnh Velvet của từng ô → mọi Image trong scene đang dùng ảnh đó (trừ ô bàn: CellView tự đổi)
            var bySprite = new Dictionary<Sprite, GameSkinSlot>();
            for (int i = 0; i < GameSkin.FileNames.Length; i++)
            {
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath(0, GameSkin.FileNames[i]));
                if (s != null && !bySprite.ContainsKey(s)) bySprite[s] = (GameSkinSlot)i;
            }
            var entries = new List<(Image, GameSkinSlot)>();
            Button pause = null;
            foreach (Image img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (img.sprite == null || !bySprite.TryGetValue(img.sprite, out GameSkinSlot slot)) continue;
                if (img.GetComponentInParent<CellView>(true) != null) continue;
                if (img.GetComponentInParent<PopupView>(true) != null) continue; // popup giữ Velvet (đã chốt)
                entries.Add((img, slot));
                if (slot == GameSkinSlot.PauseNormal) pause = img.GetComponent<Button>();
            }
            var so = new SerializedObject(applier);
            SerializedProperty arr = so.FindProperty("images");
            arr.arraySize = entries.Count;
            for (int i = 0; i < entries.Count; i++)
            {
                SerializedProperty e = arr.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("image").objectReferenceValue = entries[i].Item1;
                e.FindPropertyRelative("slot").enumValueIndex = (int)entries[i].Item2;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            var nextLabels = new List<Object>();
            var bgTexts = new List<Object>();
            foreach (TextMeshProUGUI t in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (t.name == "Label" && t.transform.parent != null && t.transform.parent.name == "UpNext") nextLabels.Add(t);
                else if (t.name == "Bộ bài · số" || t.name.StartsWith("Mở ở ")) bgTexts.Add(t);
            }
            SetRef(applier, "pauseButton", pause);
            SetRefs(applier, "nextLabels", nextLabels);
            SetRefs(applier, "backgroundTexts", bgTexts);
            SetRef(applier, "levelHud", Object.FindAnyObjectByType<LevelHudView>(FindObjectsInactive.Include));
            SetRef(bootstrap, "skinApplier", applier);

            var counts = entries.GroupBy(e => e.Item2).Select(g => g.Key + "×" + g.Count());
            _log.AppendLine("  + GameSkinApplier (scene Game): " + entries.Count + " ảnh (" + string.Join(", ", counts) + ") · " +
                            nextLabels.Count + " chữ KẾ TIẾP · " + bgTexts.Count + " chữ trên nền · nút tạm dừng " + (pause != null ? "có" : "KHÔNG THẤY"));
            if (entries.Count < 10) _log.AppendLine("  ! Ít ảnh hơn dự kiến — chạy lại B1 rồi K3b.");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            _log.AppendLine("  = Đã lưu " + GamePath);
        }
    }
}
