const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
for(const style of ['ExtraBold','Bold','Regular'])await figma.loadFontAsync({family:'Baloo 2',style});
const made=[],changed=[];const track=n=>{made.push(n.id);return n};
const rgb=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});
const fill=h=>({type:'SOLID',color:rgb(h)});
const gradient=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...rgb(a),a:1}},{position:1,color:{...rgb(b),a:1}}]});
let collection=(await figma.variables.getLocalVariableCollectionsAsync()).find(c=>c.name==='Suit Merge / Production');
if(!collection)collection=figma.variables.createVariableCollection('Suit Merge / Production');
const allVars=await figma.variables.getLocalVariablesAsync();const tokenDefs={bg:'21132E',panel:'4B245D',panel2:'69347E',ivory:'FFF8E4',muted:'D1AFD8',gold:'F4CB70',green:'56CE63',edge:'9B68AD',red:'C62E27',black:'2A2A2A'};
const tokens={};for(const [name,hex]of Object.entries(tokenDefs)){let v=allVars.find(v=>v.variableCollectionId===collection.id&&v.name===name);if(!v){v=figma.variables.createVariable(name,collection,'COLOR');v.scopes=['FRAME_FILL','SHAPE_FILL','TEXT_FILL','STROKE_COLOR'];v.setValueForMode(collection.defaultModeId,rgb(hex));v.setVariableCodeSyntax('WEB','var(--suit-'+name+')');}tokens[name]=v;}
function paint(col){return tokens[col]?figma.variables.setBoundVariableForPaint(fill(tokenDefs[col]),'color',tokens[col]):fill(col);}
function fr(par,name,x,y,w,h,col){const n=track(figma.createFrame());par.appendChild(n);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.fills=col?[paint(col)]:[];n.clipsContent=false;return n}
function box(par,name,x,y,w,h,col,r=0){const n=track(figma.createRectangle());par.appendChild(n);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.cornerRadius=r;n.fills=col?[typeof col==='string'?paint(col):col]:[];return n}
function label(par,str,x,y,w,size=18,col='ivory',align='LEFT',regular=false){const n=track(figma.createText());par.appendChild(n);n.name=str.slice(0,50);n.fontName={family:'Baloo 2',style:regular?'Regular':'ExtraBold'};n.characters=str;n.fontSize=size;n.lineHeight={unit:'PERCENT',value:118};n.textAutoResize='HEIGHT';n.resize(w,n.height);n.x=x;n.y=y;n.fills=[paint(col)];n.textAlignHorizontal=align;return n}
function border(n,col='edge',weight=1){n.strokes=[paint(col)];n.strokeWeight=weight;return n}
function inst(comp,par,x,y,w){const n=comp.createInstance();par.appendChild(n);if(w)n.rescale(w/n.width);n.x=x;n.y=y;made.push(n.id,...n.findAll(()=>true).map(n=>n.id));return n}
const existingLib=await figma.getNodeByIdAsync('291:41613');
const masters=Object.fromEntries(existingLib.children.filter(n=>n.type==='COMPONENT').map(n=>[n.name,n]));
const bg=(await figma.getNodeByIdAsync('309:41968')).fills;
const victoryFill=(await figma.getNodeByIdAsync('291:42205')).fills;
function line(par,x,y,w,col='edge'){return box(par,'Divider',x,y,w,1,col)}
function pill(par,text,x,y,w=100,col='panel2'){const b=border(box(par,'Pill / '+text,x,y,w,32,col,16));label(par,text,x+5,y+6,w-10,14,'ivory','CENTER');return b}
function art(name,par,x,y,w=100){const c=assetMasters[name];if(!c)throw new Error('Unknown art '+name);return inst(c,par,x,y,w)}
function card(par,suit,rank,x,y,w=80){const c=masters['Casual/Card/'+(['J','Q','K'].includes(rank)?'Royal/':'Number/')+suit];const n=inst(c,par,x,y,w);const t=n.findOne(n=>n.type==='TEXT'&&n.name==='Rank');t.characters=rank;t.fontSize=(rank==='10'?44:48)*w/80;return n}
function button(par,text,x,y,w=380,tone='green'){const b=fr(par,'Button / '+text,x,y,w,64);box(b,'Depth',0,6,w,54,tone==='green'?'287446':'3C174F',17);border(box(b,'Face',0,0,w,55,tone==='green'?gradient('A0ED68','3FBB55'):gradient('A760CB','77369E'),17),tone==='green'?'D5F4AE':'DAB3EB',2);box(b,'Highlight',12,5,w-24,3,tone==='green'?'C5F5A0':'C99AE3',2);label(b,text,12,13,w-24,23,'ivory','CENTER');return b}
function panel(par,name,x,y,w,h,light=false){return border(box(par,name,x,y,w,h,light?gradient('F8EDFF','E5D0F0'):gradient('613073','3D1D50'),22),light?'C893DA':'edge',light?3:1)}

const assetMasters={};for(const [key,value]of Object.entries({"hammer":{"id":"323:40277","slot":"323:40278"},"joker":{"id":"323:40280","slot":"323:40281"},"stone3Final":{"id":"323:40283","slot":"323:40284"},"stone2Final":{"id":"323:40286","slot":"323:40287"},"stone1Final":{"id":"323:40289","slot":"323:40290"},"ice2":{"id":"323:40292","slot":"323:40293"},"ice1":{"id":"323:40295","slot":"323:40296"},"bomb":{"id":"323:40298","slot":"323:40299"},"backWarm":{"id":"323:40301","slot":"323:40302"},"backCool":{"id":"323:40304","slot":"323:40305"},"chest":{"id":"323:40307","slot":"323:40308"},"coin":{"id":"323:40310","slot":"323:40311"},"collection":{"id":"323:40313","slot":"323:40314"},"shop":{"id":"323:40316","slot":"323:40317"},"lock":{"id":"323:40319","slot":"323:40320"},"close":{"id":"323:40322","slot":"323:40323"},"music":{"id":"323:40325","slot":"323:40326"},"swapPieces":{"id":"323:40328","slot":"323:40329"},"inkBackground":{"id":"323:40331","slot":"323:40332"},"neonBackground":{"id":"323:40334","slot":"323:40335"}}))assetMasters[key]=await figma.getNodeByIdAsync(value.id);
const boosterMasters={};for(const [key,id]of Object.entries({"Undo_Available":"323:40339","Undo_Pressed":"323:40349","Undo_Selected":"323:40359","Undo_Empty":"323:40369","Undo_Locked":"323:40379","Undo_Invalid":"323:40389","Undo_Using":"323:40399","Undo_Cancel":"323:40409","Swap_Available":"323:40421","Swap_Pressed":"323:40429","Swap_Selected":"323:40437","Swap_Empty":"323:40445","Swap_Locked":"323:40453","Swap_Invalid":"323:40461","Swap_Using":"323:40469","Swap_Cancel":"323:40477","Hammer_Available":"323:40487","Hammer_Pressed":"323:40495","Hammer_Selected":"323:40503","Hammer_Empty":"323:40511","Hammer_Locked":"323:40519","Hammer_Invalid":"323:40527","Hammer_Using":"323:40535","Hammer_Cancel":"323:40543","Joker_Available":"323:40553","Joker_Pressed":"323:40561","Joker_Selected":"323:40569","Joker_Empty":"323:40577","Joker_Locked":"323:40585","Joker_Invalid":"323:40593","Joker_Using":"323:40601","Joker_Cancel":"323:40609"}))boosterMasters[key]=await figma.getNodeByIdAsync(id);
const blockerMasters={};for(const [key,id]of Object.entries({"Stone3":"323:40619","Stone2":"323:40623","Stone1":"323:40627","FaceDownWarm":"323:40631","FaceDownCool":"323:40635","Ice2":"323:40639","Ice1":"323:40651","BombSafe":"323:40663","BombDanger":"323:40676","SigilH":"323:40689","SigilD":"323:40695","SigilC":"323:40701","SigilS":"323:40707"}))blockerMasters[key]=await figma.getNodeByIdAsync(id);

const lib=await figma.getNodeByIdAsync('323:40274');
const extra={};
for(const [i,key]of ['logoFrame','defeatHeader'].entries()){const c=track(figma.createComponent());lib.appendChild(c);c.name='Production/Art/'+key;c.resize(128,128);c.x=1100+i*280;c.y=1780;c.fills=[];const slot=box(c,'Generated artwork',0,0,128,128,null);extra[key]={id:c.id,slot:slot.id};label(lib,key,c.x,c.y+145,240,16,'muted');}
const themes={};const themeLib=fr(p,'08 · THEME LIBRARY / Thủy Mặc & Midnight Neon',7200,120,2900,2200,'bg');label(themeLib,'THEME ART / GIỮ CHUNG NÉT VẼ, THAY TẠO HÌNH',40,30,2700,32);
for(const [ti,theme]of ['Ink','Neon'].entries()){
label(themeLib,theme==='Ink'?'THỦY MẶC / GIẤY · GỖ · NGỌC':'MIDNIGHT NEON / KÍNH · MẠCH · HOLOGRAM',40,100+ti*700,2700,26,'gold');
for(const [i,prop]of ['Undo','Swap','Hammer','Joker','Stone','Back','Bomb','Ice','Victory'].entries()){
const key=theme+prop,c=track(figma.createComponent());themeLib.appendChild(c);c.name='Production/Theme/'+key;c.resize(128,128);c.x=40+i*310;c.y=170+ti*700;c.fills=[];const slot=box(c,'Generated artwork',0,0,128,128,null);themes[key]={id:c.id,slot:slot.id};label(themeLib,prop,c.x,c.y+145,260,17,'muted');
}
}
const cardSheet=fr(p,'09 · CARDS / Full deck & interaction states',7200,2500,1600,1300,'bg');label(cardSheet,'48 LÁ THƯỜNG / 2–K × 4 CHẤT',35,25,1500,31);
const ranks=['2','3','4','5','6','7','8','9','10','J','Q','K'];
for(const [r,suit]of ['H','D','C','S'].entries())for(const [c,rank]of ranks.entries())card(cardSheet,suit,rank,35+c*126,100+r*130,90);
label(cardSheet,'TRẠNG THÁI / selected · invalid · ghost · merge · blocked',35,680,1500,24,'gold');
for(const [i,state]of ['Selected','Invalid','Ghost','Merge','Blocked'].entries()){const n=card(cardSheet,'H','10',50+i*300,760,110);if(state==='Ghost')n.opacity=.4;const b=border(box(cardSheet,state,45+i*300,755,120,125,null,15),state==='Invalid'?'red':state==='Blocked'?'muted':'gold',3);label(cardSheet,state,35+i*300,910,160,19,'muted','CENTER');}
const gameplayRoot=fr(p,'10 · GAMEPLAY / Boards · Blockers · Targeting',7200,4000,2900,2800,'bg');label(gameplayRoot,'BÀN CHƠI / ĐỦ KÍCH THƯỚC & TÌNH HUỐNG',40,25,2700,33);
const gameScreens={};
for(const [i,title]of ['Level / 4 × 4','Level / 5 × 5 + Blockers','Hammer / Chọn mục tiêu','Joker / Khối đôi không hợp lệ','Khối đôi / Preview hợp lệ'].entries()){
const s=(await figma.getNodeByIdAsync('291:41704')).clone();gameplayRoot.appendChild(s);made.push(s.id,...s.findAll(()=>true).map(n=>n.id));s.x=40+(i%5)*570;s.y=150;s.name=title;label(gameplayRoot,title,s.x,110,500,19,'gold');gameScreens[title]=s.id;
const b=s.children.find(n=>n.name==='Board / 5x5');for(const n of [...b.children]){n.remove();}
const count=i===0?4:5;const cellSize=i===0?94:80,step=cellSize+5;
for(let r=0;r<count;r++)for(let c=0;c<count;c++){const x=12+c*step,y=12+r*step;box(b,'Cell '+r+','+c,x,y,cellSize,cellSize+2,'panel',12);if((r+c)%3!==0)card(b,['H','D','C','S'][(r+c)%4],['5','8','10','J','Q'][r%5],x,y,cellSize);}
if(i>0){
for(const [key,x,y]of [['Stone3',12,12],['Stone2',97,12],['Stone1',182,12],['FaceDownWarm',12,182],['FaceDownCool',97,182],['Ice2',182,182],['Ice1',267,182],['BombDanger',352,182],['SigilD',267,352]]){const n=inst(blockerMasters[key],b,x,y,80);if(i===2&&key==='BombDanger')n.opacity=.35;}
}
const row=s.children.find(n=>n.name==='Power-up controls / visual sample');if(row){row.remove();}
const bar=fr(s,'Booster bar / correct four',34,962,432,100);
for(const [j,name]of ['Undo','Swap','Hammer','Joker'].entries()){const key=name+'_'+(i===2&&name==='Hammer'?'Selected':i===3&&name==='Joker'?'Invalid':i===0&&name!=='Undo'?'Locked':'Available');inst(boosterMasters[key],bar,j*110,0,102);label(bar,['HOÀN TÁC','ĐỔI NEXT','BÚA','JOKER'][j],j*110,86,102,11,'ivory','CENTER');}
if(i===2){panel(s,'Targeting instruction',28,745,444,48);label(s,'Chọn ô hợp lệ · Bom bị chặn',40,758,420,16);button(s,'HỦY CHỌN',150,873,200,'purple');}
if(i===3){label(s,'Joker chỉ dùng khi đang cầm lá đơn',30,746,440,17,'muted','CENTER');}
}
label(gameplayRoot,'Ghi chú luật: Hammer không chọn Bom/ô trống; Joker bị chặn khi Current là đôi. Mỗi sự kiện chỉ tác động blocker đúng số lần quy định.',40,1300,2700,20,'muted');
return {createdNodeIds:made,extra,themes,themeLib:themeLib.id,cardSheet:cardSheet.id,gameplayRoot:gameplayRoot.id,gameScreens};
