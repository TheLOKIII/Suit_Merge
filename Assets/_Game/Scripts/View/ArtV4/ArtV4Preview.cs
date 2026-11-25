using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.ArtV4
{
    // Independent asset preview. Home buttons do not implement game economy or level logic.
    public sealed class ArtV4Preview : MonoBehaviour
    {
        public ArtV4ThemeData[] themes;
        public bool animateLoadingDemo = true;
        private int selected, mode = 1;
        private RectTransform canvasHost, canvasRoot;
        private AudioSource music;
        private Coroutine motion;
        private Image loadingFill;
        private TextMeshProUGUI loadingPercent;
        private Color Ink => selected == 1 ? new Color(.26f,.33f,.24f) : new Color(1,.97f,.89f);
        private Color Muted => selected == 1 ? new Color(.41f,.45f,.35f) : new Color(.85f,.76f,.89f);
        private ArtV4ThemeData Theme => themes[selected];

        private void Start() { music = gameObject.AddComponent<AudioSource>(); music.loop = true; Build(0); }
        private RectTransform Rect(string label, Transform parent, float x, float y, float w, float h)
        {
            var go = new GameObject(label, typeof(RectTransform));
            var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h); return rt;
        }
        private Image Image(string label, Transform parent, Sprite sprite, float x, float y, float w, float h, bool preserve = true)
        {
            var im = Rect(label, parent, x, y, w, h).gameObject.AddComponent<Image>();
            im.sprite = sprite; im.raycastTarget = false; im.preserveAspect = preserve; return im;
        }
        private TextMeshProUGUI Text(string value, Transform parent, float x, float y, float w, float h, int size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = Rect(value, parent, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = Theme.ui.font != null ? Theme.ui.font : Theme.cards.font; t.text = value; t.fontSize = size; t.color = color;
            t.alignment = align; t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.NoWrap; return t;
        }
        private Image Plate(string label, Transform parent, Sprite sprite, float x, float y, float w, float h)
        {
            var im = Image(label,parent,sprite,x,y,w,h,false); im.type = UnityEngine.UI.Image.Type.Sliced; return im;
        }
        private void Mode(int next) { mode = next; Build(selected); }
        public void ShowPreview(int themeIndex, int viewMode)
        {
            mode = Mathf.Clamp(viewMode,0,8); Build(Mathf.Clamp(themeIndex,0,themes.Length-1));
        }
        private void Control(string title, Transform parent, float x, float y, float w, float h, System.Action action)
        {
            var im = Plate(title,parent,Theme.ui.buttonPurple,x,y,w,h); im.raycastTarget=true;
            im.gameObject.AddComponent<Button>().onClick.AddListener(()=>action());
            Text(title,im.transform,4,0,w-8,h,14,Ink);
        }
        private RectTransform Card(Transform parent, int suit, string rank, float x, float y, float size=80)
        {
            var rt=Rect("Card "+rank,parent,x,y,size,size*1.05f);
            var r=rank=="A"?SuitMerge.Core.Model.Rank.Ace:rank=="K"?SuitMerge.Core.Model.Rank.King:rank=="Q"?SuitMerge.Core.Model.Rank.Queen:rank=="J"?SuitMerge.Core.Model.Rank.Jack:(SuitMerge.Core.Model.Rank)int.Parse(rank);
            Plate("Face",rt,Theme.cards.GetFace(r),0,0,size,size); // mặt lá theo bậc (Đợt 2)
            var suitSprite=new[]{Theme.cards.heart,Theme.cards.diamond,Theme.cards.club,Theme.cards.spade}[suit];
            // 25/11 (phương án B): bỏ icon góc; J/Q/K có chữ hạng lớn chìm, Ace có chất lớn chìm — màu viền T3, alpha thấp
            if(rank=="J"||rank=="Q"||rank=="K"){var mask=Rect("Watermark",rt,size*.05f,size*.05f,size*.9f,size*.86f);mask.gameObject.AddComponent<RectMask2D>();
                var wm=Text(rank,mask,-size*.05f,-size*.14f,size,size*1.1f,Mathf.RoundToInt(size*.93f),Theme.cards.tierWatermark,TextAlignmentOptions.TopLeft);wm.font=Theme.cards.font;}
            else if(rank=="A"){var w=Image("Watermark",rt,suitSprite,size*.19f,size*.12f,size*.76f,size*.76f);var c=Color.white;c.a=Theme.cards.tierWatermark.a*.9f;w.color=new Color(.2f,.2f,.2f,c.a);}
            Image("Suit",rt,suitSprite,size*.04f,size*.04f,size*.43f,size*.43f);
            Text(rank,rt,size*.20f,size*.24f,size*.73f,size*.70f,Mathf.RoundToInt(size*(rank=="10"?.55f:.60f)),suit<2?Theme.cards.redRankColor:Theme.cards.blackRankColor,TextAlignmentOptions.BottomRight).font=Theme.cards.font; // font hạng riêng theme
            return rt;
        }
        private void Build(int index)
        {
            selected=index; if(motion!=null)StopCoroutine(motion);
            if(canvasHost!=null)Destroy(canvasHost.gameObject);
            loadingFill=null; loadingPercent=null;
            var go=new GameObject("Art v4 — visual preview",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvasHost=(RectTransform)go.transform; go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(500,1080); scaler.matchWidthOrHeight=.5f;
            for(int i=0;i<themes.Length;i++){int pick=i;Control(themes[i].displayName,canvasHost,10+i*163,10,153,37,()=>Build(pick));}
            string[] modes={"Loading","Home","Blocker","Chơi","Popup","Shop","Gói","Shop3","HD"};for(int m=0;m<modes.Length;m++){int pick=m;Control(modes[m],canvasHost,10+m*54,53,51,30,()=>Mode(pick));}
            canvasRoot=Rect("Preview viewport",canvasHost,25,94,500,1080);canvasRoot.localScale=Vector3.one*.83f; // đủ chỗ cho thanh điều hướng Home v6
            Image("Illustrated background",canvasRoot,Theme.background,0,0,500,1080,false);
            if(mode==0)DrawLoading(); else if(mode==1)DrawHome(); else if(mode==2)DrawBoard(); else if(mode==3)DrawPlay(); else if(mode==4)DrawPopup(); else if(mode==5)DrawShop(); else if(mode==6)DrawIap(); else if(mode==7)DrawShopV3(); else DrawTutorial();
            if(music!=null&&music.clip!=Theme.audio.music){music.clip=Theme.audio.music;music.volume=.18f;music.Play();}
        }
        private void DrawLoading()
        {
            Image("Marked card-fan brand",canvasRoot,Theme.logo,70,250,360,197);
            var cards=new[]{Card(canvasRoot,1,"J",136,548,68),Card(canvasRoot,3,"Q",216,548,68),Card(canvasRoot,0,"K",296,548,68)};
            Plate("Load track",canvasRoot,Theme.progressTrack,60,778,380,14);
            loadingFill=Image("Live progress",canvasRoot,Theme.progressFill,62,780,376,10,false);
            loadingFill.type=UnityEngine.UI.Image.Type.Filled;loadingFill.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;loadingFill.fillOrigin=0;
            Text("Đang chuẩn bị bàn chơi…",canvasRoot,60,815,380,25,19,Ink);
            loadingPercent=Text("0%",canvasRoot,60,850,380,23,15,Muted);
            SetLoadingProgress(0);motion=StartCoroutine(LoadingWave(cards));
        }
        public void SetLoadingProgress(float value)
        {
            float p=Mathf.Clamp01(value);if(loadingFill!=null)loadingFill.fillAmount=p;
            if(loadingPercent!=null)loadingPercent.text=Mathf.RoundToInt(p*100)+"%";
        }
        private IEnumerator LoadingWave(RectTransform[] cards)
        {
            float elapsed=0;
            while(mode==0)
            {
                elapsed+=Time.unscaledDeltaTime;
                for(int i=0;i<cards.Length;i++){float wave=Mathf.Sin(elapsed/1.2f*Mathf.PI*2-i*Mathf.PI*2/3)*8;
                    cards[i].anchoredPosition=new Vector2(136+i*80,-548-wave);cards[i].localRotation=Quaternion.Euler(0,0,wave*.16f);}
                if(animateLoadingDemo){SetLoadingProgress(elapsed/2.4f);if(elapsed>=2.65f){motion=null;Mode(1);yield break;}}
                yield return null;
            }
        }
        // Đợt 6: Home v6 ghép từ lớp (player HUD · logo · bàn có lá · thẻ Màn · Vô tận · điều hướng)
        private void DrawHome()
        {
            Color hud=Color.white, nav=selected==2?Color.white:new Color(.29f,.18f,.12f);
            Plate("Profile",canvasRoot,Theme.profilePanel!=null?Theme.profilePanel:Theme.hudPanel,20,30,222,62);
            if(Theme.avatars!=null&&Theme.avatars.Length>0)Image("Avatar",canvasRoot,Theme.avatars[0],29,36,50,50);
            Image("Avatar frame",canvasRoot,Theme.avatarFrame,26,33,56,56);
            Text("Người chơi",canvasRoot,90,38,120,24,16,hud,TextAlignmentOptions.Left);Text("Khách",canvasRoot,90,60,120,20,11,new Color(1,1,1,.7f),TextAlignmentOptions.Left);Text("›",canvasRoot,208,36,28,48,24,hud);
            Plate("Wallet",canvasRoot,Theme.hudPanel,254,30,156,62);Image("Coin",canvasRoot,Theme.coinIcon,264,43,36,36);Text("640",canvasRoot,302,30,100,62,22,selected==1?Ink:hud); // ví Thủy Mặc nền sáng
            var gear=Plate("Settings",canvasRoot,Theme.pauseFace,420,30,62,62);if(Theme.commonIcons!=null&&Theme.commonIcons.Length>6)Image("Settings icon",gear.transform,Theme.commonIcons[6],13,13,36,36);
            Image("Brand",canvasRoot,Theme.brandLogo!=null?Theme.brandLogo:Theme.logo,130,132,240,140);
            var scene=Rect("Animated card table",canvasRoot,-10,372,520,347);
            Image("Home diorama",scene,Theme.homeHero,0,0,520,347);
            if(!Theme.heroHasCards)for(int i=0;i<3;i++){var card=Card(scene,new[]{1,3,0}[i],"8",150+i*74,160-(i==1?12:0),70);card.localRotation=Quaternion.Euler(0,0,i==0?8:i==2?-8:0);}
            var lvl=Plate("Level card",canvasRoot,Theme.levelCard!=null?Theme.levelCard:Theme.hudPanel,40,800,300,96);lvl.raycastTarget=true;lvl.gameObject.AddComponent<Button>().onClick.AddListener(()=>Mode(3));
            Image("Level icon",lvl.transform,Theme.iconLevel,14,14,68,68);Text("MÀN 09",lvl.transform,80,0,210,96,26,Color.white);
            var endless=Image("Endless",canvasRoot,Theme.endlessButton,356,800,100,96,false);Image("Endless icon",endless.transform,Theme.iconEndless,14,8,72,72);
            Plate("Navigation",canvasRoot,Theme.navBar!=null?Theme.navBar:Theme.hudPanel,0,944,500,136);
            if(Theme.navTabSelected!=null)Image("Selected tab",canvasRoot,Theme.navTabSelected,168,918,164,120,false);
            string[] labels={"SHOP","HOME","BỘ SƯU TẬP"};int[] order={1,0,2}; // navigationIcons: Home, Shop, Collection
            for(int i=0;i<3;i++){bool on=i==1;float x=i*167;Image(labels[i],canvasRoot,Theme.navigationIcons[order[i]],x+83-(on?32:26),on?930:972,on?64:52,on?64:52);Text(labels[i],canvasRoot,x,on?996:1028,167,22,on?13:11,nav);}
            motion=StartCoroutine(HomeFloat(scene));
        }
        private IEnumerator HomeFloat(RectTransform scene)
        {
            Vector2 home=scene.anchoredPosition;
            while(true){float t=Time.unscaledTime;scene.anchoredPosition=home+new Vector2(0,Mathf.Sin(t*2.6f)*3);yield return null;}
        }
        // Đợt 1 · Bàn & tay: đúng toạ độ màn chơi (bàn 468 tại 16,168; ô 84, lề 12, khe 6; tay tại 184,676; Kế tiếp tại 374,690).
        private void DrawPlay()
        {
            Text("BÀN & TAY · XEM THỬ",canvasRoot,25,70,450,45,28,Ink);
            Text("Ô khuyết lộ nền bàn · khối đôi có cung xoay",canvasRoot,25,118,450,30,16,Muted);
            Plate("Board panel (9-slice 44)",canvasRoot,Theme.boardPanel,16,168,468,468);
            var voids=new[]{4,20};var cards=new System.Collections.Generic.Dictionary<int,(int,string)>{{2,(0,"8")},{6,(2,"6")},{7,(2,"6")},{9,(1,"Q")},{11,(3,"10")},{13,(3,"J")},{15,(0,"5")},{17,(1,"K")}};
            for(int row=0;row<5;row++)for(int col=0;col<5;col++)
            {
                int n=row*5+col;float x=16+12+col*90,y=168+12+row*90;
                bool isVoid=System.Array.IndexOf(voids,n)>=0;
                Image(isVoid?"Void cell":"Empty cell",canvasRoot,isVoid?Theme.cellVoid:Theme.cellEmpty,x,y,84,84,false);
                if(cards.TryGetValue(n,out var c))Card(canvasRoot,c.Item1,c.Item2,x+2,y,80);
            }
            // Đợt 7: viền cảnh báo bàn sắp đầy + vòng/tia merge tô màu chất (ảnh FX là mặt nạ trắng)
            if(Theme.fx.edgeGlow!=null){var edge=Plate("Edge warning",canvasRoot,Theme.fx.edgeGlow,16,168,468,468);edge.color=new Color(.85f,.28f,.25f,.7f);}
            Color gold=Theme.fx.diamondColor;var ring=Image("Merge ring",canvasRoot,Theme.fx.ring,190,162,120,120);ring.color=gold;
            for(int i=0;i<4;i++){var sp=Image("Merge spark",canvasRoot,Theme.fx.spark,i%2==0?170:288,i<2?154:250,34,34);sp.color=gold;}
            const float k=.88f;float cx=250,cy=742;
            if(Theme.handStation!=null){float hw=310,hh=hw*Theme.handStation.rect.height/Theme.handStation.rect.width;Plate("Hand station",canvasRoot,Theme.handStation,cx-hw/2,cy-hh/2,hw,hh);} // Đợt 3: khay tay bài
            Image("Hand pair frame H",canvasRoot,Theme.fx.handPairH,cx-126*k,cy-66*k,252*k,132*k,false);
            Card(canvasRoot,1,"9",cx-108*k,cy-56*k,104*k);Card(canvasRoot,3,"9",cx+4*k,cy-56*k,104*k);
            Image("Rotate arc top",canvasRoot,Theme.fx.rotateArrow,cx-80*k,cy-88*k-20*k,160*k,40*k,false);
            var arcB=Image("Rotate arc bottom",canvasRoot,Theme.fx.rotateArrow,cx-80*k,cy+88*k-20*k,160*k,40*k,false);
            arcB.rectTransform.pivot=new Vector2(.5f,.5f);arcB.rectTransform.anchoredPosition+=new Vector2(80*k,-20*k);arcB.rectTransform.localRotation=Quaternion.Euler(0,0,180);
            Text("KẾ TIẾP",canvasRoot,370,662,110,22,13,Muted);
            Image("Next frame",canvasRoot,Theme.nextFrame,384,690,82,100,false);
            Card(canvasRoot,2,"4",397,707,56);
            Image("Vertical pair frame",canvasRoot,Theme.fx.handPairV,40,690,66*1f,126*1f,false);
            Text("Khối dọc",canvasRoot,20,820,106,20,12,Muted);
            Text("ACE",canvasRoot,380,808,90,20,12,Muted);Card(canvasRoot,1,"A",383,830,84);
            if(Theme.fx.aceBanner!=null){var ban=Plate("Ace banner",canvasRoot,Theme.fx.aceBanner,120,866,240,74);Text("ACE!",ban.transform,0,6,240,40,26,Theme.fx.diamondColor);Text("+100.000",ban.transform,0,40,240,26,15,Color.white);
                Color[] suits={Theme.fx.heartColor,Theme.fx.diamondColor,Theme.fx.clubColor,Theme.fx.spadeColor};
                for(int i=0;i<10;i++){var cf=Theme.fx.confetti!=null&&Theme.fx.confetti.Length>0?Theme.fx.confetti[i%Theme.fx.confetti.Length]:Theme.fx.spark;var c=Image("Confetti",canvasRoot,cf,110+i*26,848+(i%3)*42,16,16);c.color=suits[i%4];c.rectTransform.localRotation=Quaternion.Euler(0,0,i*37);}}
            Image("Hint pointer",canvasRoot,Theme.handPointer,16+12+3*90+30,168+12+2*90+38,120,149);
        }
        // Đợt 5: nút 4 loại × 3 trạng thái, popup TẠM DỪNG ghép từ lớp, ô chọn màn, icon dùng chung
        // Đợt 11: bộ UI v2 — nút 3 lớp theo vai trò, popup Cài đặt có toggle, tab, ô số dư, 13 icon
        private void DrawPopup()
        {
            Text("UI v2 · NÚT · CÀI ĐẶT",canvasRoot,25,40,450,40,24,Ink);
            var skins=new[]{Theme.buttonPrimary,Theme.buttonGold,Theme.buttonSecondary,Theme.buttonDanger};string[] names={"TIẾP TỤC","MUA","ĐỂ SAU","BỎ VÁN"};
            var outline=new Color(.1f,.05f,.12f,.85f);
            for(int r=0;r<4;r++)for(int c=0;c<3;c++){var b=Plate(names[r],canvasRoot,c==0?skins[r].normal:c==1?skins[r].pressed:skins[r].disabled,25+c*152,88+r*54,144,50);
                var t=Text(names[r],b.transform,0,c==1?2:-2,144,50,17,Color.white);t.fontStyle=FontStyles.Bold;t.outlineWidth=.22f;t.outlineColor=outline;}
            // tab + số dư
            string[] tabs={"GÓI","THEME","BOOSTER"};for(int i=0;i<3;i++){var tb=Plate("Tab",canvasRoot,i==0?Theme.tabOn:Theme.tabOff,25+i*92,312,88,36);Text(tabs[i],tb.transform,0,0,88,36,13,Color.white).outlineWidth=.2f;}
            var bal=Plate("Balance",canvasRoot,Theme.balancePill,318,312,126,36);Image("Coin",bal.transform,Theme.coinIcon,6,4,28,28);Text("1.250",bal.transform,34,0,84,36,16,Color.white).outlineWidth=.2f;
            Image("Plus",canvasRoot,Theme.plusButton,440,310,40,40);
            // popup Cài đặt
            Plate("Popup body",canvasRoot,Theme.popupBody,40,392,420,330);
            var rib=Plate("Popup ribbon",canvasRoot,Theme.popupRibbon,95,366,310,64);var rt=Text("CÀI ĐẶT",rib.transform,0,4,310,50,24,Color.white);rt.outlineWidth=.25f;rt.outlineColor=outline;
            Image("Round close",canvasRoot,Theme.roundClose,416,368,56,56);
            string[] rows={"Âm thanh","Nhạc nền","Rung","Ngôn ngữ"};int[] icons={3,4,5,12};
            for(int i=0;i<4;i++){float y=440+i*66;Plate("Settings row",canvasRoot,Theme.settingsRow,62,y,376,60);
                var badge=Image("Badge",canvasRoot,Theme.iconBadge,70,y+4,52,52);if(icons[i]<Theme.commonIcons.Length)Image("Row icon",badge.transform,Theme.commonIcons[icons[i]],9,9,34,34);
                Text(rows[i],canvasRoot,132,y,170,60,18,Ink,TextAlignmentOptions.Left);
                if(i<3){bool on=i<2;Image("Toggle track",canvasRoot,on?Theme.toggleTrackOn:Theme.toggleTrackOff,346,y+12,76,37);Image("Toggle knob",canvasRoot,Theme.toggleKnob,on?384:344,y+10,40,40);}
                else{var lb=Plate("Language",canvasRoot,Theme.buttonSecondary.normal,320,y+8,108,48);var lt=Text("TIẾNG VIỆT",lb.transform,0,-2,108,48,12,Color.white);lt.outlineWidth=.22f;lt.outlineColor=outline;}}
            var nodes=new[]{Theme.levelDone,Theme.levelCurrent,Theme.levelLocked};
            for(int i=0;i<3;i++){var n=Plate("Level node",canvasRoot,nodes[i],40+i*90,744,76,76);Text("0"+(i+2),n.transform,0,8,76,40,24,selected==1?Ink:Color.white);if(i==2)Image("Lock",n.transform,Theme.lockIcon,26,46,24,24);}
            Image("Round pause",canvasRoot,Theme.roundButton,330,752,60,60);if(Theme.commonIcons.Length>1)Image("Pause",canvasRoot,Theme.commonIcons[1],344,766,32,32);
            Image("Round pressed",canvasRoot,Theme.roundButtonPressed,404,752,60,60);if(Theme.commonIcons.Length>6)Image("Settings",canvasRoot,Theme.commonIcons[6],418,766,32,32);
            for(int i=0;i<Theme.commonIcons.Length;i++)Image("Common icon",canvasRoot,Theme.commonIcons[i],22+i*35,846,32,32);
        }
        // Đợt 9: thẻ Shop dùng khung của theme đang dùng + ảnh giới thiệu của từng theme; hàng ô Bộ sưu tập
        private void DrawShop()
        {
            Text("CỬA HÀNG · BỘ SƯU TẬP",canvasRoot,25,40,450,40,24,Ink);
            string[] desc={"Sân khấu tím · mặc định","Giấy dó · sơn mài · hoa mai","Kính tối · ánh sáng hologram"};
            for(int i=0;i<themes.Length;i++){float y=90+i*196;var card=Plate("Shop card",canvasRoot,Theme.shopCard,28,y,444,184);
                Image("Thumb",card.transform,themes[i].themeThumb,12,12,128,160,false);
                Text(themes[i].displayName,card.transform,156,16,280,34,24,Ink,TextAlignmentOptions.Left);Text(desc[i],card.transform,156,52,280,22,14,Muted,TextAlignmentOptions.Left);
                var b=Plate("Buy",card.transform,i==selected?Theme.buttonSecondary.disabled:Theme.buttonPrimary.normal,156,118,270,50);Text(i==selected?"ĐANG DÙNG":themes[i].coinPrice>0?"MUA · "+themes[i].coinPrice:"ĐÃ CÓ",b.transform,0,0,270,50,18,Color.white);}
            for(int i=0;i<themes.Length;i++){float x=30+i*150;Image("Tile art",canvasRoot,themes[i].themeTile,x+4,694,132,106,false);
                Plate("Tile frame",canvasRoot,i==selected?Theme.collectionTileSelected:Theme.collectionTile,x,690,140,112);
                if(i!=selected&&Theme.lockIcon!=null)Image("Lock",canvasRoot,Theme.lockIcon,x+50,724,40,40);Text(themes[i].displayName,canvasRoot,x,806,140,22,13,Ink);}
            Image("Preview",canvasRoot,Theme.themePreview,190,836,120,216,false);if(Theme.previewFrame!=null)Plate("Preview frame",canvasRoot,Theme.previewFrame,190,836,120,216);
        }
        // Đợt 10: Shop gói IAP — ghép theo màn 49 (Shop gói đầu) + thang Coin1–6 + vòng Đang xử lý
        private void DrawIap()
        {
            Text("CỬA HÀNG · GÓI",canvasRoot,25,40,450,40,24,Ink);
            var red=new Color(.78f,.2f,.22f);var green=new Color(.2f,.55f,.3f);
            var r1=Plate("Ribbon special",canvasRoot,Theme.sectionRibbon,25,92,450,48);r1.color=red;Text("ƯU ĐÃI ĐẶC BIỆT",r1.transform,0,0,450,48,18,Color.white);
            var hero=Plate("Pack featured",canvasRoot,Theme.packCardFeatured,25,150,450,372);
            Text("GÓI KHỞI ĐẦU",hero.transform,0,14,450,36,24,Ink);Text("Cơ hội đầu tiên · chỉ một lần",hero.transform,0,50,450,22,13,Muted);
            var rays=Image("Hero rays",hero.transform,Theme.shopHeroRays,145,66,160,160);var c=Theme.iapAccent;c.a=.85f;rays.color=c;
            Image("Combo art",hero.transform,Theme.shopCombos!=null&&Theme.shopCombos.Length>3?Theme.shopCombos[3]:null,165,86,120,120);
            var tag=Image("Corner tag",hero.transform,Theme.shopCornerTag,370,16,60,30,false);Text("-80%",tag.transform,0,0,60,30,14,new Color(.25f,.1f,.15f));
            for(int b=0;b<4&&Theme.boosters!=null&&b<Theme.boosters.Length;b++){Image("Item",hero.transform,Theme.boosters[b],70+b*85,232,34,34);Text("×"+(b==0?3:1),hero.transform,104+b*85,236,40,26,14,Ink,TextAlignmentOptions.Left);}
            var chip=Plate("Timer chip",hero.transform,Theme.timerChip,160,276,130,30);Image("Clock",chip.transform,Theme.shopIconClock,10,5,20,20);Text("47:59:12",chip.transform,36,0,88,30,14,Color.white,TextAlignmentOptions.Left);
            var price=Plate("Price",hero.transform,Theme.buttonPrimary.normal,125,314,200,46);Text("22.000đ",price.transform,0,0,200,46,20,Color.white);
            var r2=Plate("Ribbon coin",canvasRoot,Theme.sectionRibbon,25,536,450,48);r2.color=green;Text("GÓI COIN",r2.transform,0,0,450,48,18,Color.white);
            string[] prices={"19.000đ","39.000đ","79.000đ","129.000đ","249.000đ","499.000đ"};
            for(int i=0;i<6;i++){float x=25+(i%3)*152,y=594+(i/3)*176;var t=Plate("Coin pack "+(i+1),canvasRoot,Theme.packCard,x,y,142,166);
                Image("Coin art",t.transform,Theme.shopCoins!=null&&i<Theme.shopCoins.Length?Theme.shopCoins[i]:null,23,8,96,96);
                var pb=Plate("Price",t.transform,Theme.buttonPrimary.normal,11,116,120,40);Text(prices[i],pb.transform,0,0,120,40,15,Color.white);}
            var sp=Image("Spinner",canvasRoot,Theme.shopSpinner,40,960,72,72);sp.color=Theme.iapAccent;spinner=sp.rectTransform;spinner.pivot=new Vector2(.5f,.5f);spinner.anchoredPosition+=new Vector2(36,-36); // xoay quanh tâm
            Text("Đang xử lý giao dịch…",canvasRoot,124,980,300,30,16,Ink,TextAlignmentOptions.Left);
            Image("Ad icon",canvasRoot,Theme.shopIconAd,380,970,48,48);Image("No ads",canvasRoot,Theme.shopNoAds,432,966,56,56);
        }
        private RectTransform spinner;
        // Đợt 13: Shop v3 — bảng tiêu đề, dải mục 5 màu, thẻ gói thường/nổi bật (9-slice 96), khay + ô vật phẩm
        private void DrawShopV3()
        {
            var title=Image("Shop title plaque",canvasRoot,Theme.shopTitlePlaque,60,24,380,96);Text("CỬA HÀNG",title.transform,0,18,380,52,30,Color.white).outlineWidth=.22f;
            string[] names={"ƯU ĐÃI ĐẶC BIỆT","THEME","COMBO","BOOSTER","COIN"};
            for(int i=0;i<5;i++){var h=Image("Section header "+i,canvasRoot,Theme.shopSectionHeaders[i],20,136+i*62,460,59,false);Text(names[i],h.transform,0,6,460,46,22,Color.white).outlineWidth=.22f;}
            var pack=Plate("Pack panel featured (9-slice 96)",canvasRoot,Theme.shopPackPanelFeatured,24,460,452,300);
            Text("GÓI KHỞI ĐẦU",pack.transform,0,18,452,40,26,Color.white).outlineWidth=.2f;
            var tray=Plate("Item tray (9-slice 48)",pack.transform,Theme.shopItemTray,26,70,400,150);
            for(int i=0;i<3;i++){var slot=Image("Item slot",tray.transform,Theme.shopItemSlot,22+i*124,13,124,124,false);Image("Item",slot.transform,i==0?Theme.shopCoins[2]:i==1?Theme.boosters[2]:Theme.boosters[3],18,18,88,88);}
            var buy=Plate("Buy",pack.transform,Theme.buttonGold.normal,96,232,260,56);Text("49.000 đ",buy.transform,0,4,260,48,24,Color.white).outlineWidth=.25f;
            for(int i=0;i<2;i++){var p=Plate(i==0?"Pack panel normal":"Pack panel normal small",canvasRoot,i==0?Theme.shopPackPanel:Theme.shopPackPanelFeatured,24+i*232,780,220,250);
                Image("Coins",p.transform,Theme.shopCoins[3+i],50,30,120,120);var b=Plate("Price",p.transform,Theme.buttonPrimary.normal,20,176,180,52);Text(i==0?"22.000 đ":"99.000 đ",b.transform,0,2,180,46,20,Color.white).outlineWidth=.25f;}
        }
        // Đợt 14: hướng dẫn lần đầu + Joker chọn ô (vòng chọn nhấp nháy, bong bóng đuôi xuống/lên, ngón tay)
        private void DrawTutorial()
        {
            var dim=Image("Dim",canvasRoot,null,0,0,500,1080,false);dim.color=new Color(.03f,.01f,.05f,.62f);
            Plate("Board panel",canvasRoot,Theme.boardPanel,16,290,468,468);
            var cards=new System.Collections.Generic.Dictionary<int,(int,string)>{{1,(0,"8")},{6,(2,"6")},{7,(2,"6")},{9,(1,"5")},{11,(3,"7")},{13,(3,"7")},{15,(0,"5")},{17,(1,"8")},{23,(2,"4")}};
            var targets=new System.Collections.Generic.List<Image>();
            for(int row=0;row<5;row++)for(int col=0;col<5;col++)
            {
                int n=row*5+col;float x=16+12+col*90,y=290+12+row*90;
                Image("Empty cell",canvasRoot,Theme.cellEmpty,x,y,84,84,false);
                if(cards.TryGetValue(n,out var c))Card(canvasRoot,c.Item1,c.Item2,x+2,y,80);
                else {var t=Image("Cell target",canvasRoot,Theme.cellTarget,x-8,y-8,100,100,false);t.rectTransform.pivot=new Vector2(.5f,.5f);t.rectTransform.anchoredPosition+=new Vector2(50,-50);targets.Add(t);}
            }
            Bubble("Kéo lá trên tay vào một ô trống trên bàn.",70,150,false);
            Bubble("Chạm ô sáng để đặt Joker.",70,800,true);
            Image("Hand pointer",canvasRoot,Theme.handPointer,250,400,96,119);
            motion=StartCoroutine(Pulse(targets));
        }
        private void Bubble(string text,float x,float y,bool tailUp)
        {
            float w=360,h=100;
            var tail=Image("Tutorial tail",canvasRoot,Theme.tutorialTail,x+w/2-18,tailUp?y-22:y+h-4,36,24,false);
            if(tailUp){tail.rectTransform.pivot=new Vector2(.5f,.5f);tail.rectTransform.anchoredPosition+=new Vector2(18,-12);tail.rectTransform.localRotation=Quaternion.Euler(0,0,180);}
            var body=Plate("Tutorial bubble (9-slice 48)",canvasRoot,Theme.tutorialBubble,x,y,w,h);
            var t=Text(text,body.transform,22,10,w-44,h-20,19,Theme.tutorialText);t.textWrappingMode=TMPro.TextWrappingModes.Normal;
        }
        private IEnumerator Pulse(System.Collections.Generic.List<Image> items)
        {
            while(true){float k=.5f+.5f*Mathf.Sin(Time.unscaledTime*5f);
                foreach(var im in items){var c=im.color;c.a=.6f+.4f*k;im.color=c;im.rectTransform.localScale=Vector3.one*(1f+.05f*k);}
                yield return null;}
        }
        private void Update(){ if(spinner!=null) spinner.Rotate(0,0,-240f*Time.unscaledDeltaTime); }
        private void DrawBoard()
        {
            Text("BỘ ASSET · XEM THỬ",canvasRoot,25,70,450,45,28,Ink);
            Text("Blocker cùng mặt phẳng với lá bài",canvasRoot,25,118,450,30,16,Muted);
            // Đợt 4: 14 icon mục tiêu của theme
            var goals=new[]{Theme.ui.goalScore,Theme.ui.goalCheck,Theme.ui.goalHeart,Theme.ui.goalDiamond,Theme.ui.goalClub,Theme.ui.goalSpade,Theme.ui.goalSigilHeart,Theme.ui.goalSigilDiamond,Theme.ui.goalSigilClub,Theme.ui.goalSigilSpade,Theme.ui.goalStone,Theme.ui.goalIce,Theme.ui.goalFaceDown,Theme.ui.goalBomb};
            for(int g=0;g<goals.Length;g++)if(goals[g]!=null)Image("Goal icon",canvasRoot,goals[g],22+g*32.5f,152,30,30);
            for(int row=0;row<5;row++)for(int col=0;col<5;col++)
            {
                int n=row*5+col;float x=24+col*91,y=200+row*85;
                if(row==0&&col<3){Image("Stone HP"+(3-col),canvasRoot,Theme.stones[col],x,y,84,88);continue;}
                if(n==6){Image("Warm back",canvasRoot,Theme.backWarm,x,y,84,88);continue;}
                if(n==11){Image("Cool back",canvasRoot,Theme.backCool,x,y,84,88);continue;}
                if(n==22){Image("Sigil floor",canvasRoot,Theme.sigils[1],x,y,84,88);Card(canvasRoot,n%4,"J",x+5,y+4,74);continue;}
                var card=Card(canvasRoot,n%4,n%7==0?"K":n%3==0?"10":"8",x,y,80);
                if(n==7||n==8)Image("Frozen surface",card,Theme.ice[n-7],0,0,80,84);
                if(n==9||n==4){Image("Countdown frame",card,n==9?Theme.bomb:Theme.safeBombOverlay,0,0,80,84);Text(n==9?"3":"8",card,46,3,29,25,19,Color.white);}
            }
            string[] labels={"HOÀN TÁC","ĐỔI NEXT","BÚA","JOKER"};int[] prices={60,80,120,150};
            // Đợt 3: dock ghép theo lớp — Undo thường · Đổi đang chọn · Búa đang nhấn · Joker khóa
            if(Theme.dockSurface!=null)Plate("Dock surface",canvasRoot,Theme.dockSurface,14,657,472,82);
            var tiles=new[]{Theme.boosterTile,Theme.boosterTileSelected,Theme.boosterTilePressed,Theme.boosterTileDisabled};string[] counts={"3","2","1","L4"};
            for(int i=0;i<4;i++){var face=Plate(labels[i],canvasRoot,tiles[i]!=null?tiles[i]:Theme.ui.buttonPurple,22+i*121,665,105,66);var icon=Image("Generated booster",face.transform,Theme.boosters[i],22,0,60,60);
                if(i==3){icon.color=new Color(1,1,1,.45f);if(Theme.lockIcon!=null)Image("Lock",face.transform,Theme.lockIcon,80,-6,24,24);}
                var badge=Image("Badge",face.transform,i==3?Theme.badgeDim:Theme.badgeCount,80,44,28,28);if(badge.sprite!=null)Text(counts[i],badge.transform,0,0,28,28,i==3?10:13,Color.white);
                Text(labels[i],canvasRoot,20+i*121,738,110,25,13,Ink);Text(prices[i]+" coin",canvasRoot,20+i*121,766,110,25,14,Muted);}
            Image("Victory banner",canvasRoot,Theme.victory,65,805,370,210);
            Text("CHIẾN THẮNG!",canvasRoot,105,954,290,40,24,selected==1?Ink:Color.white);
        }
    }
}
