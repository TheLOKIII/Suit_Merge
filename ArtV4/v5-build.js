const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
await figma.loadFontAsync({family:'Abril Fatface',style:'Regular'});await figma.loadFontAsync({family:'Baloo 2',style:'Bold'});await figma.loadFontAsync({family:'Baloo 2',style:'Regular'});
const created=[],mutated=[];const track=n=>{created.push(n.id);return n};
const rgb=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});
const solid=h=>({type:'SOLID',color:rgb(h)});
const grad=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...rgb(a),a:1}},{position:1,color:{...rgb(b),a:1}}]});
const coll=await figma.variables.getVariableCollectionByIdAsync('VariableCollectionId:270:39750');
const vars=await figma.variables.getLocalVariablesAsync();
function token(name,hex){let v=vars.find(v=>v.name===name&&v.variableCollectionId===coll.id);if(!v){v=figma.variables.createVariable(name,coll,'COLOR');v.scopes=['TEXT_FILL','SHAPE_FILL'];v.setValueForMode(coll.defaultModeId,rgb(hex));v.setVariableCodeSyntax('WEB','var(--'+name.replaceAll('/','-').replaceAll(' ','-').toLowerCase()+')')}return v}
const inkRed=token('Suit/Red','C62E27'),inkBlack=token('Suit/Black','2A2A2A');
function ink(n,v){n.fills=[figma.variables.setBoundVariableForPaint(solid('2A2A2A'),'color',v)]}
function rect(par,name,x,y,w,h,fill,r=0){const n=track(figma.createRectangle());par.appendChild(n);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.cornerRadius=r;n.fills=fill?[typeof fill==='string'?solid(fill):fill]:[];return n}
function text(par,str,x,y,size,color,w){const n=track(figma.createText());par.appendChild(n);n.fontName={family:'Baloo 2',style:'Bold'};n.characters=str;n.fontSize=size;n.fills=[solid(color)];n.x=x;n.y=y;if(w){n.textAutoResize='HEIGHT';n.resize(w,n.height)}return n}
let shadow=figma.getLocalEffectStyles().find(s=>s.name==='Velvet Night/Card/Raised');
if(!shadow){shadow=figma.createEffectStyle();shadow.name='Velvet Night/Card/Raised';shadow.effects=[{type:'DROP_SHADOW',color:{r:0.04,g:0.01,b:0.04,a:.38},offset:{x:0,y:3},radius:3,spread:0,visible:true,blendMode:'NORMAL'}]}
let review=p.children.find(n=>n.name==='07 · Velvet Night / Mẫu duyệt v5');
if(review)throw new Error('Review already exists: '+review.id);
review=track(figma.createFrame());p.appendChild(review);review.name='07 · Velvet Night / Mẫu duyệt v5';review.x=4800;review.y=760;review.resize(1740,1580);review.fills=[solid('211627')];review.cornerRadius=24;
text(review,'VELVET NIGHT',48,28,42,'F8E6BF');
text(review,'MẪU V5 · CHỮ & CHẤT RÕ RÀNG · J / Q / K KHÔNG DÙNG TRANH NHÂN VẬT',50,88,17,'BEA6BF');
text(review,'01 / LÁ BÀI GỐC',48,146,20,'E8BE72');
const bases={},courts={};const suits=['H','D','C','S'];const ids=['270:39777','270:39788','270:39799','270:39810'];
for(let i=0;i<4;i++){
const c=await figma.getNodeByIdAsync(ids[i]);bases[suits[i]]=c;mutated.push(c.id,...c.findAll(()=>true).map(n=>n.id));
const face=c.children.find(n=>n.name==='Face');face.fills=[grad('FFFEF3','EADCC0')];face.cornerRadius=12;face.strokes=[solid('B9975B')];face.strokeWeight=1;
const edge=c.children.find(n=>n.name==='Inner border');edge.x=4;edge.y=4;edge.resize(88,92);edge.cornerRadius=9;edge.fills=[];edge.strokes=[solid('E0CCA7')];edge.strokeWeight=.7;
const sh=c.children.find(n=>n.name==='Contact shadow');sh.fills=[solid('9C7951')];sh.y=4;sh.cornerRadius=12;
const rank=c.children.find(n=>n.name==='Rank');rank.fontSize=34;rank.lineHeight={unit:'PIXELS',value:45};rank.textAutoResize='NONE';rank.resize(42,48);rank.x=7;rank.y=10;rank.textAlignHorizontal='CENTER';ink(rank,i<2?inkRed:inkBlack);
const suit=c.children.find(n=>n.name==='Suit/'+suits[i]);suit.resize(20,20);suit.x=18;suit.y=62;
for(const v of suit.findAll(n=>n.type==='VECTOR'))ink(v,i<2?inkRed:inkBlack);
const large=suit.clone();c.appendChild(large);created.push(large.id,...large.findAll(()=>true).map(n=>n.id));large.name='Suit focal / '+suits[i];large.rescale(1.65);large.x=54;large.y=32;
c.children.find(n=>n.name==='Foot ornament').visible=false;
c.effectStyleId=shadow.id;c.description='Bài số: hạng và chất xếp cùng cột trái. Chất lớn bên phải. Hearts/Diamonds đỏ; Clubs/Spades đen.';
const row=track(figma.createAutoLayout('HORIZONTAL',{name:'Specimen / '+suits[i],itemSpacing:16}));review.appendChild(row);row.x=48;row.y=190+i*126;row.fills=[];
const sample=c.createInstance();row.appendChild(sample);created.push(sample.id,...sample.findAll(()=>true).map(n=>n.id));sample.findOne(n=>n.type==='TEXT'&&n.name==='Rank').characters='10';
for(let j=0;j<3;j++){
const rankName=['J','Q','K'][j];const court=c.clone();review.appendChild(court);created.push(court.id,...court.findAll(()=>true).map(n=>n.id));
court.name='Rank='+rankName+', Suit='+suits[i];court.children.find(n=>n.name==='Rank').characters=rankName;
const courtFace=court.children.find(n=>n.name==='Face');courtFace.strokes=[grad('FFF0BC','92703D')];courtFace.strokeWeight=3;
const courtBorder=court.children.find(n=>n.name==='Inner border');courtBorder.strokes=[solid('B38B49')];courtBorder.strokeWeight=1;
const med=track(figma.createEllipse());court.insertChild(3,med);med.name='Royal foil medallion';med.resize(38,48);med.x=51;med.y=23;med.fills=[grad('F9E7B7','D6B675')];med.strokes=[solid('B18A49')];med.strokeWeight=.7;
for(let k=0;k<=j;k++){const line=rect(court,'Foil engraving '+(k+1),55+k*2,79-k*3,28-k*4,1,'A7864E');}
for(const [x,y] of [[9,9],[85,9],[9,89],[85,89]]){const d=rect(court,'Corner foil',x,y,3,3,'B79452');d.rotation=45;}
court.description='Hạng '+rankName+' — khung foil dày, huy hiệu chất nổi; không có minh họa nhân vật. Màu chất cố định đỏ/đen.';
courts[rankName+suits[i]]=court;
row.appendChild(court);
}
}
text(review,'10: mặt ngà sạch   •   J / Q / K: khung foil + huy hiệu nổi, giữ cùng vị trí đọc',48,712,16,'C5B3C9',480);
text(review,'02 / BÀN CHƠI 5 × 5',580,146,20,'E8BE72');
const src=await figma.getNodeByIdAsync('270:39858');const screen=src.clone();review.appendChild(screen);created.push(screen.id,...screen.findAll(()=>true).map(n=>n.id));screen.name='Velvet Night / Gameplay v5 / 5x5';screen.x=580;screen.y=190;
const board=screen.children.find(n=>n.name==='Board / 5 × 5');board.resize(444,464);
for(const n of board.children){if(n.type==='INSTANCE'){const row=Math.round((n.y-12)/85);n.y=12+row*89;}}
const boardCards=board.children.filter(n=>n.type==='INSTANCE'&&n.name.includes('/Card/'));
for(const [idx,r] of [[1,'10'],[3,'J'],[8,'Q'],[12,'K']]){
const n=boardCards[idx];const s=n.name.split('/').pop();if(r!=='10')n.swapComponent(courts[r+s]);n.findOne(n=>n.type==='TEXT'&&n.name==='Rank').characters=r;mutated.push(n.id);
}
text(review,'03 / POPUP & ĐẠO CỤ',1130,146,20,'E8BE72');
const popup=track(figma.createFrame());review.appendChild(popup);popup.name='Velvet Night / Victory v5';popup.x=1130;popup.y=190;popup.resize(550,650);popup.fills=[solid('211627')];popup.clipsContent=false;
rect(popup,'Panel depth',52,142,446,465,grad('7A5738','342031'),28);
const panel=rect(popup,'Panel enamel',48,128,454,465,grad('70486D','33213F'),28);panel.strokes=[grad('FFEDB2','94703D')];panel.strokeWeight=5;
const inset=rect(popup,'Inset foil',60,140,430,440,null,21);inset.strokes=[solid('B88C55')];inset.strokeWeight=1;
const trophy=rect(popup,'ART / Trophy / transparent',151,8,248,248,null);trophy.name='ART / Trophy / awaiting upload';
const content=track(figma.createAutoLayout('VERTICAL',{name:'Victory content',itemSpacing:10}));popup.appendChild(content);content.x=80;content.y=263;content.resize(390,280);content.fills=[];content.counterAxisAlignItems='CENTER';
text(content,'HOÀN THÀNH!',0,0,36,'FFF0CC');
text(content,'MỤC TIÊU ĐÃ ĐẠT',0,0,15,'CEB4D0');
text(content,'2.800',0,0,52,'FFFFFF');
text(content,'ĐIỂM',0,0,14,'DDC3DD');
const button=track(figma.createComponent());review.appendChild(button);button.name='Velvet Night/Button/Raised';button.resize(310,62);button.fills=[];button.x=48;button.y=1120;
rect(button,'Depth',0,6,310,56,'876028',18);const bf=rect(button,'Face',0,0,310,56,grad('FFE4A0','D4A64F'),18);bf.strokes=[solid('FFF0C1')];bf.strokeWeight=2;
const bt=text(button,'TIẾP TỤC',0,7,25,'452A35',310);bt.textAlignHorizontal='CENTER';
const bInst=button.createInstance();content.appendChild(bInst);created.push(bInst.id,...bInst.findAll(()=>true).map(n=>n.id));
const hammer=rect(review,'ART / Hammer / awaiting upload',1190,920,180,180,null);
text(review,'BÚA / VẬT THỂ CÓ KHỐI',1130,866,19,'E8BE72');text(review,'Asset minh họa booster; chức năng cần triển khai riêng.',1130,1120,16,'C5B3C9',470);
text(review,'04 / NÚT NỔI',48,1064,20,'E8BE72');
text(review,'Chữ, chất, khung và nút là layer chỉnh sửa được.\nCúp và búa: ảnh minh họa nền trong suốt.\nBản mẫu art — chưa tích hợp gameplay hoặc animation Unity.',48,1340,18,'C5B3C9',1550);
return {createdNodeIds:created,mutatedNodeIds:mutated,review:review.id,screen:screen.id,popup:popup.id,trophy:trophy.id,hammer:hammer.id,button:button.id,courts:Object.fromEntries(Object.entries(courts).map(([k,v])=>[k,v.id])),tokens:[inkRed.id,inkBlack.id]};
