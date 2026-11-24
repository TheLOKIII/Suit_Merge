const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
await figma.loadFontAsync({family:'Baloo 2',style:'ExtraBold'});await figma.loadFontAsync({family:'Baloo 2',style:'Bold'});
if(p.children.some(n=>n.name==='08 · Casual v6 / Cards & Victory'))throw new Error('v6 already exists');
const made=[];const add=n=>{made.push(n.id);return n};
const rgb=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});
const fill=h=>({type:'SOLID',color:rgb(h)});const gradient=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...rgb(a),a:1}},{position:1,color:{...rgb(b),a:1}}]});
function frame(parent,name,x,y,w,h,color){const n=add(figma.createFrame());parent.appendChild(n);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.fills=color?[fill(color)]:[];return n}
function rect(parent,name,x,y,w,h,color,r=0){const n=add(figma.createRectangle());parent.appendChild(n);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.cornerRadius=r;n.fills=color?[typeof color==='string'?fill(color):color]:[];return n}
function txt(parent,str,x,y,w,size,color,center=false){const n=add(figma.createText());parent.appendChild(n);n.name=str;n.fontName={family:'Baloo 2',style:'ExtraBold'};n.fontSize=size;n.lineHeight={unit:'PERCENT',value:110};n.characters=str;n.textAutoResize='HEIGHT';n.resize(w,n.height);n.x=x;n.y=y;n.fills=[fill(color)];if(center)n.textAlignHorizontal='CENTER';return n}
const review=frame(p,'08 · Casual v6 / Cards & Victory',6700,760,1490,1450,'20142D');review.cornerRadius=24;
txt(review,'SUIT MERGE / CASUAL v6',40,30,1350,38,'FFF2D0');
txt(review,'Lá bài gần bản tham khảo · Popup chiến thắng cùng một phong cách',42,83,1350,19,'CEB8E0');
txt(review,'01 / BÀN CHƠI',40,140,500,19,'FFDA72');txt(review,'02 / CHIẾN THẮNG TRÊN BÀN CHƠI',580,140,520,19,'FFDA72');txt(review,'03 / CHI TIẾT',1120,140,320,19,'FFDA72');
const lib=frame(p,'09 · Casual v6 / Components',6700,2350,1100,650,'2A1939');
const coll=await figma.variables.getVariableCollectionByIdAsync('VariableCollectionId:270:39750');const red=await figma.variables.getVariableByIdAsync('VariableID:284:41145');const black=await figma.variables.getVariableByIdAsync('VariableID:284:41146');
const existing=await figma.variables.getLocalVariablesAsync();let faceToken=existing.find(v=>v.name==='Casual/Card/Face');if(!faceToken){faceToken=figma.variables.createVariable('Casual/Card/Face',coll,'COLOR');faceToken.scopes=['SHAPE_FILL'];faceToken.setValueForMode(coll.defaultModeId,rgb('FFFBE9'));faceToken.setVariableCodeSyntax('WEB','var(--casual-card-face)')}
const suitIds={H:'270:39785',D:'270:39796',C:'270:39807',S:'270:39818'};const bases={};const royals={};
let effect=figma.getLocalEffectStyles().find(s=>s.name==='Casual/Card/Soft');if(!effect){effect=figma.createEffectStyle();effect.name='Casual/Card/Soft';effect.effects=[{type:'DROP_SHADOW',color:{r:.09,g:.02,b:.15,a:.25},offset:{x:0,y:3},radius:1,spread:0,visible:true,blendMode:'NORMAL'}]}
for(const [i,s] of ['H','D','C','S'].entries()){
const c=add(figma.createComponent());lib.appendChild(c);c.name='Casual/Card/Number/'+s;c.x=30+i*125;c.y=60;c.resize(80,84);c.fills=[];c.clipsContent=false;c.effectStyleId=effect.id;
rect(c,'Card thickness',0,3,80,80,'CDBCA2',12);
const face=rect(c,'Face',0,0,80,80,'FFFBE9',12);face.fills=[figma.variables.setBoundVariableForPaint(fill('FFFBE9'),'color',faceToken)];face.strokes=[fill('FFFFFF')];face.strokeWeight=1.2;
const rank=txt(c,'8',12,14,56,45,s==='H'||s==='D'?'C62E27':'2A2A2A',true);rank.name='Rank';rank.fills=[figma.variables.setBoundVariableForPaint(fill('2A2A2A'),'color',i<2?red:black)];
const sm=await figma.getNodeByIdAsync(suitIds[s]);
for(const [x,y] of [[5,5],[61,61]]){const n=sm.createInstance();c.appendChild(n);n.rescale(14/n.width);n.x=x;n.y=y;n.name='Suit/'+s;made.push(n.id,...n.findAll(()=>true).map(n=>n.id));}
c.description='Rank centered; small same-color suit corners. Red H/D, black C/S. No large repeated suit or medallion.';
bases[s]=c;
const royal=c.clone();lib.appendChild(royal);made.push(royal.id,...royal.findAll(()=>true).map(n=>n.id));royal.name='Casual/Card/Royal/'+s;royal.y=190;royal.children.find(n=>n.name==='Rank').characters='Q';
const f=royal.children.find(n=>n.name==='Face');f.strokes=[fill('C694E3')];f.strokeWeight=2;
for(const y of [7,72]){const line=rect(royal,'Royal corner accent',28,y,24,2,'C694E3',1);}
royal.description='J/Q/K: centered letters, lilac outline and two short ornaments; no image or character artwork.';royals[s]=royal;
}
function card(parent,s,rank,x,y,scale=1){const c=(['J','Q','K'].includes(rank)?royals:bases)[s];const n=c.createInstance();parent.appendChild(n);if(scale!==1)n.rescale(scale);n.x=x;n.y=y;const t=n.findOne(n=>n.type==='TEXT'&&n.name==='Rank');t.characters=rank;if(rank==='10')t.fontSize=39*scale;made.push(n.id,...n.findAll(()=>true).map(n=>n.id));return n}
function button(parent,label,x,y,w=310){const n=frame(parent,'Button / '+label,x,y,w,64);rect(n,'Depth',0,7,w,54,'197E63',17);const face=rect(n,'Face',0,0,w,56,gradient('79E8AA','35BD85'),17);face.strokes=[fill('B0FFD0')];face.strokeWeight=2;rect(n,'Top highlight',12,5,w-24,3,'9DF1BE',2);const t=txt(n,label,10,13,w-20,25,'FFFFFF',true);t.effects=[{type:'DROP_SHADOW',color:{...rgb('15745A'),a:1},offset:{x:0,y:2},radius:0,spread:0,visible:true,blendMode:'NORMAL'}];return n}
const game=frame(review,'Casual v6 / Gameplay',40,185,500,1080);game.fills=[gradient('6D248D','3C155E')];game.cornerRadius=26;
txt(game,'SUIT MERGE',28,28,360,30,'FFF1B9');rect(game,'Pause face',426,27,46,46,gradient('B86EE0','8E43B2'),13);txt(game,'Ⅱ',435,34,28,26,'FFFFFF',true);
txt(game,'MÀN 09',28,88,180,16,'DDADE8');txt(game,'1.450',28,111,280,49,'FFFFFF');txt(game,'ĐIỂM',315,132,150,17,'DDADE8',true);
const goal=rect(game,'Goal panel',28,182,444,55,'8D48A6',15);goal.strokes=[fill('AC67C3')];goal.strokeWeight=1;
txt(game,'TẠO LÁ 9',44,198,180,18,'FFF8DF');txt(game,'0 / 1',347,198,104,18,'FFF8DF',true);
const board=frame(game,'Board / 5x5',28,266,444,460,'45165F');board.cornerRadius=20;board.strokes=[fill('78388F')];board.strokeWeight=2;
const ranks=[['2','3','','5',''],['','8','8','6',''],['2','','8','','Q'],['3','5','','10',''],['','J','6','','K']];const suits=['H','S','D','C'];
for(let row=0;row<5;row++)for(let col=0;col<5;col++){const x=12+col*84,y=12+row*88;const empty=rect(board,'Cell '+row+','+col,x,y,80,82,'572170',12);empty.strokes=[fill('6A2D80')];empty.strokeWeight=1;if(ranks[row][col])card(board,suits[(row*3+col)%4],ranks[row][col],x,y);}
txt(game,'GHÉP 3 LÁ CÙNG HẠNG',28,744,444,17,'E5C3EC',true);
card(game,'C','8',159,800);card(game,'H','8',245,800);
txt(game,'LÁ ĐANG CẦM',146,900,200,15,'E5C3EC',true);txt(game,'TIẾP THEO',374,785,100,13,'E5C3EC',true);card(game,'D','10',394,816,.65);
const toolsRow=add(figma.createAutoLayout('HORIZONTAL',{name:'Power-up controls / visual sample',itemSpacing:18}));game.appendChild(toolsRow);toolsRow.x=58;toolsRow.y=968;toolsRow.fills=[];
for(const label of ['UP','ĐỔI','LÙI'])button(toolsRow,label,0,0,116);
const win=game.clone();review.appendChild(win);made.push(win.id,...win.findAll(()=>true).map(n=>n.id));win.name='Casual v6 / Victory overlay';win.x=580;win.y=185;
const dim=rect(win,'Dimmed board',0,0,500,1080,'190C2A',26);dim.opacity=.76;
const pop=frame(win,'Win popup / animated',20,235,460,610);pop.clipsContent=false;
const rays=frame(pop,'Celebration rays',10,-90,440,440);rays.clipsContent=false;
for(let i=0;i<12;i++){const a=i*Math.PI/6;const a1=a-.065,a2=a+.065;const x=220,y=210;const v=add(figma.createVector());rays.appendChild(v);v.name='Ray '+i;v.vectorPaths=[{windingRule:'NONZERO',data:'M '+(x+Math.cos(a1)*62)+' '+(y+Math.sin(a1)*62)+' L '+(x+Math.cos(a1)*203)+' '+(y+Math.sin(a1)*203)+' L '+(x+Math.cos(a2)*203)+' '+(y+Math.sin(a2)*203)+' L '+(x+Math.cos(a2)*62)+' '+(y+Math.sin(a2)*62)+' Z'}];v.fills=[fill('FFDC68')];v.opacity=.16;}
rect(pop,'Body depth',29,153,402,382,'5B2187',28);
const body=rect(pop,'Body',25,142,410,378,gradient('F6E9FF','E8D4F7'),28);body.strokes=[fill('AD5ED3')];body.strokeWeight=5;
const inner=rect(pop,'Inner rim',35,152,390,357,null,21);inner.strokes=[fill('FFFFFF')];inner.strokeWeight=2;
const header=frame(pop,'Header / trophy trumpets ribbon',0,-48,460,230);header.clipsContent=false;
const art=rect(header,'ART / Victory header',0,0,460,230,null);
const title=txt(header,'CHIẾN THẮNG!',55,151,350,32,'FFF8D7',true);title.name='Editable banner title';title.effects=[{type:'DROP_SHADOW',color:{...rgb('651080'),a:1},offset:{x:0,y:3},radius:0,spread:0,visible:true,blendMode:'NORMAL'}];
const content=add(figma.createAutoLayout('VERTICAL',{name:'Result content',itemSpacing:14}));pop.appendChild(content);content.x=60;content.y=198;content.fills=[];content.counterAxisAlignItems='CENTER';
txt(content,'MỤC TIÊU HOÀN THÀNH',0,0,340,18,'774494',true);
const score=frame(content,'Score well',0,0,340,116,'FFFBEA');score.cornerRadius=18;score.strokes=[fill('DAB9E8')];score.strokeWeight=2;
txt(score,'ĐIỂM CỦA BẠN',10,13,320,15,'A17B9B',true);txt(score,'2.800',10,36,320,55,'6B298C',true);
button(content,'TIẾP TỤC',0,0,340);
txt(content,'Một bước nữa, một kỷ lục mới!',0,0,340,14,'92689E',true);
const confetti=frame(pop,'Confetti',0,-100,460,250);confetti.clipsContent=false;
for(let i=0;i<14;i++){const x=15+(i*71)%430,y=10+(i*47)%200;const n=rect(confetti,'Confetti '+i,x,y,6+(i%3)*2,12,['FFD65D','D865ED','7DE3B1'][i%3],2);n.rotation=(i*31)%180;}
txt(review,'SỐ Ở TRUNG TÂM',1120,199,320,20,'FFF2D0');
card(review,'H','10',1120,245,1.25);card(review,'S','8',1250,245,1.25);
txt(review,'J / Q / K',1120,380,320,20,'FFF2D0');
card(review,'D','J',1120,425,1);card(review,'C','Q',1220,425,1);card(review,'H','K',1320,425,1);
txt(review,'Cùng bố cục bài số.\nViền và họa tiết góc làm điểm nhấn.\nKhông dùng ảnh nhân vật.',1120,535,320,18,'CCB4DB');
txt(review,'BANNER CHIẾN THẮNG',1120,680,320,20,'FFF2D0');
txt(review,'Cúp + kèn + dải băng hoạt hình.\nChữ trên banner chỉnh sửa được.\nTia sáng và giấy màu là lớp riêng.',1120,727,320,18,'CCB4DB');
button(review,'TIẾP TỤC',1120,885,320);
txt(review,'NÚT NỔI MỀM',1120,843,320,20,'FFF2D0');
txt(review,'Bản mẫu để duyệt phong cách · Giữ nguyên v5 để so sánh · Chưa tích hợp Unity',40,1330,1400,19,'CCB4DB');
return {review:review.id,library:lib.id,game:game.id,win:win.id,popup:pop.id,header:header.id,art:art.id,rays:rays.id,confetti:confetti.id,content:content.id,createdNodeIds:made};
