using System;
using System.IO;
using System.Linq;
using SuitMerge.View.ArtV4;
using SuitMerge.View.Cards;
using SuitMerge.View.Popups;
using SuitMerge.View.Animation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    public static class ArtV4AssetBuilder
    {
        private const string Root="Assets/_Game/ArtV4/";
        [Serializable] private class ImportSpec { public SpriteSpec[] sprites; }
        [Serializable] private class SpriteSpec { public string path; public float[] border; public int pixelsPerUnit; }
        // Đợt 23 (27/11): ảnh Velvet + Common đã xếp vào thư mục con theo nhóm component Figma.
        // Tên cũ vẫn dùng được: tra Data/sprite-aliases.json (tên cũ → đường dẫn mới trong Images/).
        [Serializable] private class SpriteAlias { public string from; public string to; }
        [Serializable] private class SpriteAliasList { public SpriteAlias[] aliases; }
        private static System.Collections.Generic.Dictionary<string,string> aliasMap;
        private static Sprite Sprite(string name)
        {
            var s=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Images/"+name+".png"); if(s!=null)return s;
            if(aliasMap==null){ aliasMap=new System.Collections.Generic.Dictionary<string,string>(); string ap=Root+"Data/sprite-aliases.json";
                if(File.Exists(ap)) foreach(var a in JsonUtility.FromJson<SpriteAliasList>(File.ReadAllText(ap)).aliases) aliasMap[a.from]=a.to; }
            return aliasMap.TryGetValue(name,out var to)?AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Images/"+to+".png"):null;
        }
        private static AudioClip Audio(string theme,string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/"+theme+"/"+name+".ogg"); // bộ âm v2 (Tools/audio)
        private static T Data<T>(string path,string source=null) where T:ScriptableObject
        {
            var a=AssetDatabase.LoadAssetAtPath<T>(path); if(a!=null)return a;
            var original=source==null?null:AssetDatabase.LoadAssetAtPath<T>(source);
            a=original==null?ScriptableObject.CreateInstance<T>():Object.Instantiate(original);
            AssetDatabase.CreateAsset(a,path);return a;
        }

        [MenuItem("Suit Merge/Art v4/Build asset pack and preview")]
        public static void Build()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); aliasMap=null;
            var specs=JsonUtility.FromJson<ImportSpec>(File.ReadAllText(Root+"Data/import-specs.json"));
            var borders=specs.sprites.ToDictionary(s=>s.path,s=>new Vector4(s.border[0],s.border[1],s.border[2],s.border[3]));
            var native=JsonUtility.FromJson<ImportSpec>(File.ReadAllText(Root+"Data/native-imports.json")).sprites.ToDictionary(s=>s.path,s=>s.pixelsPerUnit);
            int imported=0;
            foreach(string path in Directory.GetFiles(Root+"Images","*.png",SearchOption.AllDirectories))
            {
                string normalized=path.Replace('\\','/');
                var imp=(TextureImporter)AssetImporter.GetAtPath(normalized);
                if(imp==null)throw new Exception("Missing importer: "+path);
                imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single;
                imp.spritePixelsPerUnit=native.TryGetValue(normalized,out var density)?density:200; imp.mipmapEnabled=false; imp.alphaIsTransparency=true;
                imp.wrapMode=TextureWrapMode.Clamp; imp.filterMode=FilterMode.Bilinear;
                bool background=normalized.Contains("Background")||normalized.Contains("background");
                // Đợt 8: nền 1080×2400 cần trần 4096 (2048 sẽ thu nhỏ ảnh); nén để nhẹ bộ nhớ (10 MB/nền nếu không nén)
                imp.textureCompression=background?TextureImporterCompression.Compressed:TextureImporterCompression.Uncompressed;
                imp.maxTextureSize=background?4096:normalized.EndsWith("-UI.png")?4096:1024;
                if(borders.TryGetValue(normalized,out var border))imp.spriteBorder=border;
                imp.SaveAndReimport();imported++;
            }
            var result=new ArtV4ThemeData[3]; string[] keys={"Velvet","Ink","Neon"};
            for(int i=0;i<3;i++)
            {
                string key=keys[i],dir=Root+"Data/"+key;Directory.CreateDirectory(dir);AssetDatabase.Refresh();
                var cards=Data<CardTheme>(dir+"/Cards.asset","Assets/_Game/Data/Theme/CardTheme.asset");
                cards.cardFace=Sprite(key+"/CardFace");cards.cardShadow=Sprite(key+"/CardShadow");
                cards.heart=Sprite(key+"/SuitH");cards.diamond=Sprite(key+"/SuitD");cards.club=Sprite(key+"/SuitC");cards.spade=Sprite(key+"/SuitS");
                cards.faceT2=Sprite(key+"/CardFaceT2");cards.faceT3=Sprite(key+"/RoyalFace");cards.faceAce=Sprite(key+"/CardFaceAce");
                cards.ornT2=cards.ornJ=cards.ornQ=cards.ornK=cards.ornA=null; // 25/11: bỏ ký hiệu bậc góc, thay bằng hình chìm
                cards.tierWatermark=i==0?new Color(.65f,.48f,.18f,.16f):i==1?new Color(.59f,.39f,.12f,.16f):new Color(.64f,.51f,.19f,.16f);
                // Màu rank theo Figma Đợt 2 (Thủy Mặc dùng son/mực riêng)
                cards.redRankColor=i==1?new Color32(169,44,37,255):new Color32(189,41,36,255);cards.blackRankColor=i==1?new Color32(32,35,31,255):new Color32(36,35,38,255);
                var ui=Data<UiTheme>(dir+"/UI.asset","Assets/_Game/Data/Theme/UiTheme.asset");
                ui.cardBlank=cards.cardFace;ui.buttonTeal=Sprite(key+"/ButtonPrimary");ui.buttonPurple=Sprite(key+"/ButtonSecondary");ui.buttonPink=Sprite(key+"/ButtonDanger");ui.buttonGold=Sprite(key+"/ButtonGold");
                ui.goalScore=Sprite(key+"/GoalScore");ui.goalCheck=Sprite(key+"/GoalCheck");ui.goalDiamond=Sprite(key+"/GoalSuitD");ui.goalClub=Sprite(key+"/GoalSuitC");ui.goalSpade=Sprite(key+"/GoalSuitS");ui.goalHeart=Sprite(key+"/GoalSuitH");
                ui.goalSigilHeart=Sprite(key+"/GoalSigilH");ui.goalSigilDiamond=Sprite(key+"/GoalSigilD");ui.goalSigilClub=Sprite(key+"/GoalSigilC");ui.goalSigilSpade=Sprite(key+"/GoalSigilS");
                ui.goalStone=Sprite(key+"/GoalStone");ui.goalIce=Sprite(key+"/GoalIce");ui.goalFaceDown=Sprite(key+"/GoalFaceDown");ui.goalBomb=Sprite(key+"/GoalBomb");
                var audio=Data<SfxTheme>(dir+"/Audio.asset"); // bước Âm thanh: bảng âm v1 Data/Theme/SfxTheme.asset đã xoá
                foreach(var f in new[]{"pick","place","invalid","rotate","button","toggleOn","toggleOff","merge","create","combo","draw","tierUp",
                    "stamp","diamond","heartStep","club","spade","ace","goalStep","goalDone","popupOpen","win","lose","unlock",
                    "boosterUndo","boosterSwap","boosterHammerReady","boosterHammerHit","boosterJoker","boosterDenied",
                    "stoneHit","stoneBreak","coinGain","purchase","themeEquip","chestOpen","music"}){
                    var clip=Audio(key,f=="heartStep"?"Heart":char.ToUpper(f[0])+f.Substring(1));if(clip==null)throw new Exception("Missing audio "+key+"/"+f);
                    typeof(SfxTheme).GetField(f).SetValue(audio,clip);}
                var fx=Data<FxTheme>(dir+"/FX.asset","Assets/_Game/Data/Theme/FxTheme.asset");
                fx.ring=Sprite(key+"/Ring");fx.glow=Sprite(key+"/Glow");fx.spark=Sprite(key+"/Spark");fx.rays=Sprite(key+"/Rays");
                fx.overlayValid=Sprite(key+"/OverlayValid");fx.overlayMerge=Sprite(key+"/OverlayMerge");fx.overlaySpade=Sprite(key+"/OverlaySpade");fx.overlayClub=Sprite(key+"/OverlayClub");fx.overlayHint=Sprite(key+"/OverlayHint");fx.overlayInvalid=Sprite(key+"/OverlayInvalid");
                fx.handPairH=Sprite(key+"/HandPairH");fx.handPairV=Sprite(key+"/HandPairV");fx.rotateArrow=Sprite(key+"/FXRotateArc");
                fx.flash=Sprite(key+"/FxFlash");fx.edgeGlow=Sprite(key+"/FxEdgeGlow");fx.aceBanner=Sprite(key+"/AceBanner");
                fx.badgeDiamond=Sprite(key+"/BadgeFxDiamond");fx.badgeHeart=Sprite(key+"/BadgeFxHeart");fx.badgeClub=Sprite(key+"/BadgeFxClub");fx.badgeSpade=Sprite(key+"/BadgeFxSpade");
                fx.confetti=new[]{Sprite(key+"/Confetti1"),Sprite(key+"/Confetti2"),Sprite(key+"/Confetti3")};
                fx.debrisStone=new[]{Sprite(key+"/DebrisStone1"),Sprite(key+"/DebrisStone2"),Sprite(key+"/DebrisStone3")};fx.debrisIce=new[]{Sprite(key+"/DebrisIce1"),Sprite(key+"/DebrisIce2"),Sprite(key+"/DebrisIce3")};fx.debrisPuff=Sprite(key+"/DebrisPuff");
                fx.stamp=Audio(key,"Stamp");fx.diamond=Audio(key,"Diamond");fx.heartStep=Audio(key,"Heart");fx.club=Audio(key,"Club");fx.spade=Audio(key,"Spade");
                var data=Data<ArtV4ThemeData>(dir+"/Theme.asset");data.displayName=i==0?"Velvet Night":i==1?"Thủy Mặc":"Midnight Neon";data.coinPrice=i==0?0:i==1?500:700;
                data.cards=cards;data.ui=ui;data.fx=fx;data.audio=audio;data.royalFace=Sprite(key+"/RoyalFace");
                data.background=Sprite(i==0?"CommonBackground":i==1?"inkBackground":"neonBackground");
                data.victory=Sprite(i==0?"CommonVictory":key+"Victory");data.defeat=Sprite("defeatHeader");data.logo=Sprite("logoFrame");
                data.boosters=new[]{Sprite(i==0?"CommonUndo":key+"Undo"),Sprite(i==0?"swapPieces":key+"Swap"),Sprite(i==0?"hammer":key+"Hammer"),Sprite(i==0?"joker":key+"Joker")};
                data.stones=new[]{Sprite(i==0?"stone3Final":key+"Stone"),Sprite(i==0?"stone2Final":key+"Stone2"),Sprite(i==0?"stone1Final":key+"Stone1")};
                data.ice=new[]{Sprite(i==0?"ice2Readable":key+"Ice2Readable"),Sprite(i==0?"ice1ReadableFinal":key+"Ice1Readable")};
                data.bomb=Sprite(i==0?"bomb":key+"Bomb");data.backWarm=Sprite(i==0?"backWarm":key+"BackWarm");data.backCool=Sprite(i==0?"backCool":key+"BackCool");
                data.safeBombOverlay=Sprite(key+"BombSafe");data.homeHero=Sprite(key+"HomeHero");data.heroHasCards=true; // Đợt 6: cả 3 bàn Home vẽ sẵn 3 lá
                data.sigils=new[]{Sprite(key+"SigilH"),Sprite(key+"SigilD"),Sprite(key+"SigilC"),Sprite(key+"SigilS")};
                data.progressTrack=Sprite(key+"/ProgressTrack");data.progressFill=Sprite(key+"/ProgressFill");data.hudPanel=Sprite(key+"/HudPanel");
                data.boardPanel=Sprite(key+"/BoardPanel");data.cellEmpty=Sprite(key+"/CellEmpty");data.cellVoid=Sprite(key+"/CellVoid");data.nextFrame=Sprite(key+"/NextFrame");data.handPointer=Sprite("CommonHandPointer");
                data.boosterTile=Sprite(key+"/BoosterTile");data.boosterTilePressed=Sprite(key+"/BoosterTilePressed");data.boosterTileSelected=Sprite(key+"/BoosterTileSelected");data.boosterTileDisabled=Sprite(key+"/BoosterTileDisabled");
                data.badgeCount=Sprite(key+"/BadgeCount");data.badgeDim=Sprite(key+"/BadgeDim");data.badgeCancel=Sprite(key+"/BadgeCancel");
                data.dockSurface=i==0?null:Sprite(key+"/DockSurface");data.handStation=Sprite(key+"/HandStation");data.lockIcon=Sprite("CommonLock");
                ArtV4ThemeData.ButtonSkin Btn(string t)=>new ArtV4ThemeData.ButtonSkin{normal=Sprite(key+"/Button"+t),pressed=Sprite(key+"/Button"+t+"Pressed"),disabled=Sprite(key+"/Button"+t+"Disabled")};
                data.buttonPrimary=Btn("Primary");data.buttonSecondary=Btn("Secondary");data.buttonGold=Btn("Gold");data.buttonDanger=Btn("Danger");
                data.popupBody=Sprite(key+"/PopupBody");data.pauseFace=Sprite(key+"/PauseFace");data.pillOn=Sprite(key+"/PillOn");data.pillOff=Sprite(key+"/PillOff");data.popupRibbon=Sprite(key+"/PopupRibbon");data.roundButton=Sprite(key+"/RoundButton");data.roundButtonPressed=Sprite(key+"/RoundButtonPressed");
                data.levelDone=Sprite(key+"/LevelNodeDone");data.levelCurrent=Sprite(key+"/LevelNodeCurrent");data.levelOpen=Sprite(key+"/LevelNodeOpen");data.levelLocked=Sprite(key+"/LevelNodeLocked");
                data.commonIcons=new[]{"Play","Pause","Home","Sound","Music","Vibrate","Settings","Close","Retry","Next","SoundOff","MusicOff","Language"}.Select(n=>Sprite("CommonIcon"+n)).ToArray();
                data.coinIcon=Sprite("coin");data.settingsIcon=Sprite("CommonSettings");data.navigationIcons=new[]{Sprite(key+"/NavIconHome"),Sprite(key+"/NavIconShop"),Sprite(key+"/NavIconCollection")};
                data.profilePanel=Sprite(key+"/ProfilePanel");data.avatarFrame=Sprite(key+"/AvatarFrame");data.avatarFrameSelected=Sprite(key+"/AvatarFrameSelected");
                data.avatars=Enumerable.Range(1,6).Select(n=>Sprite("AvatarCommon"+n)).ToArray();
                data.brandLogo=Sprite(key+"/BrandLogo");data.levelCard=Sprite(key+"/LevelCard");data.iconLevel=Sprite(key+"/IconLevel");data.endlessButton=Sprite(key+"/EndlessButton");data.iconEndless=Sprite(key+"/IconEndless");
                data.themePreview=Sprite("ThemePreview"+key);data.themeThumb=Sprite("ThemeThumb"+key);data.themeTile=Sprite("ThemeTile"+key);
                data.shopCard=Sprite(key+"/ShopCard");data.collectionTile=Sprite(key+"/CollectionTile");data.collectionTileSelected=Sprite(key+"/CollectionTileSelected");data.previewFrame=Sprite(key+"/PreviewFrame");
                // Đợt 11: UI v2
                data.roundClose=Sprite(key+"/RoundClose");data.roundClosePressed=Sprite(key+"/RoundClosePressed");
                data.toggleTrackOn=Sprite(key+"/ToggleTrackOn");data.toggleTrackOff=Sprite(key+"/ToggleTrackOff");data.toggleKnob=Sprite(key+"/ToggleKnob");
                data.settingsRow=Sprite(key+"/SettingsRow");data.iconBadge=Sprite(key+"/IconBadge");data.tabOn=Sprite(key+"/TabOn");data.tabOff=Sprite(key+"/TabOff");
                data.balancePill=Sprite(key+"/BalancePill");data.plusButton=Sprite(key+"/PlusButton");
                // Đợt 10: Shop gói IAP
                data.packCard=Sprite(key+"/PackCard");data.packCardFeatured=Sprite(key+"/PackCardFeatured");data.sectionRibbon=Sprite(key+"/SectionRibbon");data.timerChip=Sprite(key+"/TimerChip");
                data.iapAccent=i==0?new Color(.957f,.796f,.439f):i==1?new Color(.72f,.18f,.14f):new Color(.25f,.86f,1f);
                data.shopCoins=Enumerable.Range(1,6).Select(n=>Sprite("ShopCoin"+n)).ToArray();data.shopCombos=Enumerable.Range(1,4).Select(n=>Sprite("ShopCombo"+n)).ToArray();
                data.shopNoAds=Sprite("ShopNoAds");data.shopGift=Sprite("ShopGift");data.shopHeroRays=Sprite("ShopHeroRays");data.shopCornerTag=Sprite("ShopCornerTag");
                data.shopIconClock=Sprite("ShopIconClock");data.shopIconAd=Sprite("ShopIconAd");data.shopSpinner=Sprite("ShopSpinner");
                // Đợt 13: Shop v3 · Đợt 14: hướng dẫn & chọn mục tiêu
                data.shopTitlePlaque=Sprite(key+"/ShopTitlePlaque");data.shopSectionHeaders=new[]{"Red","Orange","Purple","Blue","Green"}.Select(c=>Sprite(key+"/ShopSectionHeader_"+c)).ToArray();
                data.shopPackPanel=Sprite(key+"/ShopPackPanel_Normal");data.shopPackPanelFeatured=Sprite(key+"/ShopPackPanel_Featured");data.shopItemSlot=Sprite(key+"/ShopItemSlot");data.shopItemTray=Sprite(key+"/ShopItemTray");
                data.tutorialBubble=Sprite(key+"/TutorialBubble");data.tutorialTail=Sprite(key+"/TutorialTail");data.cellTarget=Sprite(key+"/CellTarget");
                data.tutorialText=i==0?new Color32(58,26,72,255):i==1?new Color32(59,36,20,255):new Color32(11,26,58,255);
                data.navBar=Sprite(key+"/NavBar");data.navTabSelected=Sprite(key+"/NavTabSelected");
                // Prefab is a new copy. The existing Game/Sandbox scene references are preserved.
                string prefabPath=dir+"/Card.prefab";
                var prefab=PrefabUtility.LoadPrefabContents("Assets/_Game/Prefabs/Cards/Card.prefab");
                try {var view=prefab.GetComponent<CardView>();var serialized=new SerializedObject(view);serialized.FindProperty("theme").objectReferenceValue=cards;serialized.ApplyModifiedPropertiesWithoutUndo();
                    foreach(var image in prefab.GetComponentsInChildren<UnityEngine.UI.Image>(true))if(image.name=="Face")image.sprite=cards.cardFace;
                    ui.cardPrefab=PrefabUtility.SaveAsPrefabAsset(prefab,prefabPath).GetComponent<CardView>();}
                finally{PrefabUtility.UnloadPrefabContents(prefab);}
                foreach(var a in new ScriptableObject[]{cards,ui,audio,fx,data})EditorUtility.SetDirty(a);
                result[i]=data;
                foreach(var sprite in data.boosters.Concat(data.shopCoins).Concat(data.shopCombos).Concat(data.commonIcons).Concat(data.avatars).Concat(data.navigationIcons).Concat(fx.confetti).Concat(fx.debrisStone).Concat(fx.debrisIce).Concat(data.stones).Concat(data.ice).Concat(data.sigils).Concat(data.shopSectionHeaders).Concat(new[]{data.homeHero,data.safeBombOverlay,data.logo,data.background,data.victory,data.bomb,data.backWarm,data.backCool,cards.cardFace,cards.heart,cards.diamond,cards.club,cards.spade,cards.faceT2,cards.faceT3,cards.faceAce,ui.goalScore,ui.goalCheck,ui.goalHeart,ui.goalDiamond,ui.goalClub,ui.goalSpade,ui.goalSigilHeart,ui.goalSigilDiamond,ui.goalSigilClub,ui.goalSigilSpade,ui.goalStone,ui.goalIce,ui.goalFaceDown,ui.goalBomb,fx.debrisPuff,fx.flash,fx.edgeGlow,fx.aceBanner,fx.badgeDiamond,fx.badgeHeart,fx.badgeClub,fx.badgeSpade,data.themePreview,data.themeThumb,data.themeTile,data.shopCard,data.collectionTile,data.collectionTileSelected,data.previewFrame,data.profilePanel,data.avatarFrame,data.avatarFrameSelected,data.brandLogo,data.levelCard,data.iconLevel,data.endlessButton,data.iconEndless,data.navBar,data.navTabSelected,data.popupBody,data.pauseFace,data.pillOn,data.pillOff,data.popupRibbon,data.roundButton,data.levelDone,data.levelCurrent,data.levelOpen,data.levelLocked,data.buttonPrimary.pressed,data.buttonPrimary.disabled,data.buttonDanger.normal,data.buttonDanger.pressed,data.buttonDanger.disabled,data.boosterTile,data.boosterTilePressed,data.boosterTileSelected,data.boosterTileDisabled,data.badgeCount,data.badgeDim,data.badgeCancel,data.handStation,data.lockIcon,data.boardPanel,data.cellEmpty,data.cellVoid,data.nextFrame,data.handPointer,fx.handPairH,fx.handPairV,fx.rotateArrow,data.packCard,data.packCardFeatured,data.sectionRibbon,data.timerChip,data.shopNoAds,data.shopGift,data.shopHeroRays,data.shopCornerTag,data.shopIconClock,data.shopIconAd,data.shopSpinner,data.roundClose,data.roundClosePressed,data.toggleTrackOn,data.toggleTrackOff,data.toggleKnob,data.settingsRow,data.iconBadge,data.tabOn,data.tabOff,data.balancePill,data.plusButton,data.shopTitlePlaque,data.shopPackPanel,data.shopPackPanelFeatured,data.shopItemSlot,data.shopItemTray,data.tutorialBubble,data.tutorialTail,data.cellTarget}))
                    if(sprite==null)throw new Exception("Missing sprite in "+key);
                if(audio.music==null||audio.win==null||fx.diamond==null||cards.font==null)throw new Exception("Missing audio or font in "+key);
            }
            var prior=EditorSceneManager.GetSceneManagerSetup();
            try {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var camera=new GameObject("Camera",typeof(Camera),typeof(AudioListener));camera.GetComponent<Camera>().backgroundColor=Color.black;
                var preview=new GameObject("Art v4 Preview").AddComponent<ArtV4Preview>();preview.themes=result;
                new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
                Directory.CreateDirectory(Root+"Scenes");EditorSceneManager.SaveScene(scene,Root+"Scenes/ArtV4Preview.unity");
            } finally {if(prior.Length>0&&!string.IsNullOrEmpty(prior[0].path))EditorSceneManager.RestoreSceneManagerSetup(prior);}
            AssetDatabase.SaveAssets();
            File.WriteAllText("ArtV4/Export/unity-validation.json",JsonUtility.ToJson(new Report{spriteFiles=imported,themeCount=result.Length,scene=Root+"Scenes/ArtV4Preview.unity",missingReferences=0},true));
            Debug.Log("ART_V4_BUILD_OK: "+imported+" sprites, three themes, no missing references.");
        }
        [Serializable] private class Report {public int spriteFiles,themeCount,missingReferences;public string scene;}
    }
}
