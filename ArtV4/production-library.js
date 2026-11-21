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

let lib=p.children.find(n=>n.name==='05 · PRODUCTION / Assets & States');
if(lib)throw new Error('Production library exists '+lib.id);
lib=fr(p,'05 · PRODUCTION / Assets & States',3500,120,2900,2300,'bg');label(lib,'ASSET LIBRARY / VELVET NIGHT',40,30,2600,34);label(lib,'Nguồn ảnh · Bốn booster đúng luật · Blocker & trạng thái · Components dùng trong toàn bộ màn hình',42,82,2600,18,'muted');
const names=['hammer','joker','stone3Final','stone2Final','stone1Final','ice2','ice1','bomb','backWarm','backCool','chest','coin','collection','shop','lock','close','music','swapPieces','inkBackground','neonBackground'];
const assetMasters={};
for(const [i,name]of names.entries()){const c=track(figma.createComponent());lib.appendChild(c);c.name='Production/Art/'+name;c.resize(128,128);c.x=40+(i%10)*280;c.y=145+Math.floor(i/10)*220;c.fills=[];const slot=box(c,'Generated artwork',0,0,128,128,null);c.description='Illustrated '+name+'; transparent image, same art direction as approved trophy banner.';assetMasters[name]=c;label(lib,name,c.x,c.y+140,240,16,'muted');}
label(lib,'BOOSTER STATES / available · pressed · selected · empty · locked · invalid · using · cancel',40,635,2700,25);
const boosters={Undo:{icon:'Casual/Icon/Undo',unlock:4,price:60},Swap:{art:'swapPieces',unlock:12,price:80},Hammer:{art:'hammer',unlock:18,price:120},Joker:{art:'joker',unlock:23,price:150}};
const boosterComps={};
for(const [bi,[name,info]]of Object.entries(boosters).entries()){
label(lib,name+' · L'+info.unlock+' · '+info.price+' coin',40,700+bi*170,250,19);
const variants=[];
for(const [si,state]of ['Available','Pressed','Selected','Empty','Locked','Invalid','Using','Cancel'].entries()){
const c=track(figma.createComponent());lib.appendChild(c);c.name='State='+state;c.resize(114,96);c.fills=[];c.x=330+si*285;c.y=690+bi*170;
box(c,'Depth',0,6,114,65,'341744',17);border(box(c,'Face',0,state==='Pressed'?4:0,114,65,state==='Selected'?'8D55A1':gradient('A862CF','77369D'),17),state==='Selected'?'gold':'C89BE0',state==='Selected'?3:1.5);
if(info.art)inst(assetMasters[info.art],c,31,4,52);else inst(masters[info.icon],c,31,4,52);
if(state==='Invalid'||state==='Locked')c.opacity=.4;
pill(c,state==='Empty'?'+':state==='Locked'?'L'+info.unlock:state==='Cancel'?'HỦY':'3',81,48,32,state==='Selected'?'green':'panel');
label(c,state==='Empty'?info.price+' coin':state,0,76,114,12,'muted','CENTER');
c.description=name+' / '+state+'; opens L'+info.unlock+', '+info.price+' coin; not a rank-up booster.';variants.push(c);boosterComps[name+'_'+state]=c;
}
const set=figma.combineAsVariants(variants,lib);made.push(set.id);set.name='Production/Booster/'+name;set.x=310;set.y=690+bi*170;set.fills=[];for(const [i,c]of set.children.entries()){c.x=i*285;c.y=0;}
}
label(lib,'BLOCKER STATES / art nguồn + overlay và số đếm tách lớp',40,1430,2700,25);
const blockerComps={};
const states=[['Stone3','stone3Final'],['Stone2','stone2Final'],['Stone1','stone1Final'],['FaceDownWarm','backWarm'],['FaceDownCool','backCool'],['Ice2','ice2'],['Ice1','ice1'],['BombSafe','bomb'],['BombDanger','bomb']];
for(const [i,[name,key]]of states.entries()){
const c=track(figma.createComponent());lib.appendChild(c);c.name='Production/Blocker/'+name;c.resize(84,88);c.fills=[];c.x=50+i*300;c.y=1510;
if(name.startsWith('Ice')||name.startsWith('Bomb'))card(c,'S','10',2,0,80);
if(name.startsWith('Ice'))inst(assetMasters[key],c,0,0,84);
else if(name.startsWith('Bomb')){inst(assetMasters[key],c,43,1,38);label(c,name==='BombSafe'?'8':'3',58,17,18,14,name==='BombSafe'?'black':'red','CENTER');}
else inst(assetMasters[key],c,0,0,84);
blockerComps[name]=c;label(lib,name,c.x,c.y+107,240,15,'muted');
}
for(const [i,s]of ['H','D','C','S'].entries()){const c=track(figma.createComponent());lib.appendChild(c);c.name='Production/Sigil/'+s;c.resize(84,88);c.fills=[];c.x=50+i*220;c.y=1780;const floor=border(box(c,'Floor',0,0,84,84,'panel',16),'gold',2);const symbol=inst(masters['Casual/Suit/'+s],c,17,17,50);symbol.opacity=.8;blockerComps['Sigil'+s]=c;label(lib,'Ấn '+s,c.x,c.y+105,180,16,'muted');}
label(lib,'LUẬT ĐÃ NHẬN: Đá L16 · Úp L21 · Băng L26 · Ấn L31 · Bom L41',40,2040,2700,20,'gold');
label(lib,'Mốc & giá booster đúng tài liệu người dùng. Các giả định Joker / Bom / tính điểm Hammer được ghi riêng trong manifest.',40,2090,2700,18,'muted');
return {createdNodeIds:made,library:lib.id,assetMasters:Object.fromEntries(Object.entries(assetMasters).map(([k,c])=>[k,{id:c.id,slot:c.children[0].id}])),boosters:Object.fromEntries(Object.entries(boosterComps).map(([k,c])=>[k,c.id])),blockers:Object.fromEntries(Object.entries(blockerComps).map(([k,c])=>[k,c.id])),collection:collection.id};
