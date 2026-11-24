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
            mode = Mathf.Clamp(viewMode,0,6); Build(Mathf.Clamp(themeIndex,0,themes.Length-1));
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
            var orn=Theme.cards.GetOrnament(r);if(orn!=null)Image("Tier ornament",rt,orn,size*.69f,size*.07f,size*.24f,size*.24f);
            Image("Suit",rt,new[]{Theme.cards.heart,Theme.cards.diamond,Theme.cards.club,Theme.cards.spade}[suit],size*.075f,size*.055f,size*.31f,size*.31f);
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
            string[] modes={"Loading","Home","Blocker","Bàn chơi","Popup","Shop","Gói"};for(int m=0;m<modes.Length;m++){int pick=m;Control(modes[m],canvasHost,10+m*69,53,65,30,()=>Mode(pick));}
            canvasRoot=Rect("Preview viewport",canvasHost,25,94,500,1080);canvasRoot.localScale=Vector3.one*.83f; // đủ chỗ cho thanh điều hướng Home v6
            Image("Illustrated background",canvasRoot,Theme.background,0,0,500,1080,false);
            if(mode==0)DrawLoading(); else if(mode==1)DrawHome(); else if(mode==2)DrawBoard(); else if(mode==3)DrawPlay(); else if(mode==4)DrawPopup(); else if(mode==5)DrawShop(); else DrawIap();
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
        private void DrawPopup()
        {
            Text("NÚT · POPUP · CHỌN MÀN",canvasRoot,25,62,450,40,24,Ink);
            var skins=new[]{Theme.buttonPrimary,Theme.buttonSecondary,Theme.buttonGold,Theme.buttonDanger};string[] names={"CHƠI","MUA","THỬ LẠI","THOÁT"};
            for(int r=0;r<4;r++)for(int c=0;c<3;c++){var b=Plate(names[r],canvasRoot,c==0?skins[r].normal:c==1?skins[r].pressed:skins[r].disabled,25+c*152,112+r*40,144,34);
                Text(names[r],b.transform,0,0,144,34,13,r==2?new Color(.25f,.16f,.05f,c==2?.55f:1):new Color(1,1,1,c==2?.55f:1));}
            Plate("Popup body",canvasRoot,Theme.popupBody,40,300,420,370);
            var rib=Plate("Popup ribbon",canvasRoot,Theme.popupRibbon,105,278,290,56);Text("TẠM DỪNG",rib.transform,0,4,290,44,22,Color.white);
            var close=Image("Round close",canvasRoot,Theme.roundButton,412,282,48,48);Image("Close icon",close.transform,Theme.commonIcons[7],10,10,28,28);
            string[] rows={"Âm thanh","Nhạc nền","Rung phản hồi"};int[] icons={3,4,5};
            for(int i=0;i<3;i++){float y=356+i*52;Plate("Row",canvasRoot,Theme.hudPanel,70,y,360,44);Image("Row icon",canvasRoot,Theme.commonIcons[icons[i]],82,y+7,30,30);
                Text(rows[i],canvasRoot,120,y,200,44,17,Ink,TextAlignmentOptions.Left);var pill=Plate("Pill",canvasRoot,i<2?Theme.pillOn:Theme.pillOff,334,y+9,84,26);Text(i<2?"BẬT":"TẮT",pill.transform,0,0,84,26,12,i<2?Color.white:Ink);}
            var go=Plate("Continue",canvasRoot,Theme.buttonPrimary.normal,80,520,340,58);Text("TIẾP TỤC",go.transform,0,0,340,58,24,Color.white);
            var quit=Plate("Quit",canvasRoot,Theme.buttonDanger.normal,80,592,340,58);Text("THOÁT",quit.transform,0,0,340,58,24,Color.white);
            var nodes=new[]{Theme.levelDone,Theme.levelDone,Theme.levelCurrent,Theme.levelLocked};
            for(int i=0;i<4;i++){var n=Plate("Level node",canvasRoot,nodes[i],38+i*110,700,96,96);Text("0"+(i+1),n.transform,0,10,96,46,30,selected==1?Ink:Color.white);
                if(i==3)Image("Lock",n.transform,Theme.lockIcon,36,58,24,24);else Text(i==2?"ĐANG CHỌN":"HOÀN THÀNH",n.transform,0,58,96,24,10,selected==1?Ink:Color.white);}
            for(int i=0;i<Theme.commonIcons.Length;i++)Image("Common icon",canvasRoot,Theme.commonIcons[i],28+i*45,830,38,38);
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
