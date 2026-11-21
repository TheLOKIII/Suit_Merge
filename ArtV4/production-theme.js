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

const themeArt={};for(const [k,v]of Object.entries({"InkUndo":{"id":"329:40846","slot":"329:40847"},"InkSwap":{"id":"329:40849","slot":"329:40850"},"InkHammer":{"id":"329:40852","slot":"329:40853"},"InkJoker":{"id":"329:40855","slot":"329:40856"},"InkStone":{"id":"329:40858","slot":"329:40859"},"InkBack":{"id":"329:40861","slot":"329:40862"},"InkBomb":{"id":"329:40864","slot":"329:40865"},"InkIce":{"id":"329:40867","slot":"329:40868"},"InkVictory":{"id":"329:40870","slot":"329:40871"},"NeonUndo":{"id":"329:40874","slot":"329:40875"},"NeonSwap":{"id":"329:40877","slot":"329:40878"},"NeonHammer":{"id":"329:40880","slot":"329:40881"},"NeonJoker":{"id":"329:40883","slot":"329:40884"},"NeonStone":{"id":"329:40886","slot":"329:40887"},"NeonBack":{"id":"329:40889","slot":"329:40890"},"NeonBomb":{"id":"329:40892","slot":"329:40893"},"NeonIce":{"id":"329:40895","slot":"329:40896"},"NeonVictory":{"id":"329:40898","slot":"329:40899"}}))themeArt[k]=await figma.getNodeByIdAsync(v.id);
const skinLib=await figma.getNodeByIdAsync('329:40843');skinLib.resize(2900,3150);
const cardSheet=await figma.getNodeByIdAsync('329:40901');cardSheet.y=3400;changed.push(cardSheet.id);
const gp=await figma.getNodeByIdAsync('329:41362');gp.y=5000;changed.push(gp.id);
const themeResults={};
for(const [ti,theme]of ['Ink','Neon'].entries()){
const name=theme==='Ink'?'Thủy Mặc':'Midnight Neon';
let mode=collection.modes.find(m=>m.name===name);if(!mode){const id=collection.addMode(name);mode={modeId:id,name};}
const values=theme==='Ink'?{bg:'E9E5CC',panel:'F4E6C6',panel2:'D8C69D',ivory:'3E4C3D',muted:'65715C',gold:'98632D',green:'54956B',edge:'A79B72',red:'C62E27',black:'2A2A2A'}:{bg:'151A3E',panel:'182C4C',panel2:'274E6C',ivory:'EAFBFF',muted:'A4CBD7',gold:'E7C960',green:'39BFB8',edge:'5698B4',red:'C62E27',black:'2A2A2A'};
for(const [k,v]of Object.entries(values))tokens[k].setValueForMode(mode.modeId,rgb(v));
const map={},cards={},boosters={};
for(const c of existingLib.children.filter(n=>n.type==='COMPONENT'&&n.name.startsWith('Casual/Card/'))){
const t=c.clone();skinLib.appendChild(t);made.push(t.id,...t.findAll(()=>true).map(n=>n.id));t.name=name+'/'+c.name;t.x=40+Object.keys(cards).length*180;t.y=1240+ti*130;t.description='Theme '+name+'; fixed red/black suits, diagonal rank/suit layout.';
const face=t.children.find(n=>n.name==='Face');face.fills=[theme==='Ink'?gradient('FFFBE8','ECD9B4'):gradient('F3FFFF','DDDDF5')];face.strokes=[fill(theme==='Ink'?'B99A66':'75CCD8')];face.strokeWeight=1.5;face.cornerRadius=theme==='Ink'?8:10;
if(theme==='Neon'){const l=box(t,'Neon edge inlay',44,7,25,1,'75CCD8',0);}else box(t,'Paper edge stitch',6,54,1,16,'B99A66',0);
map[c.id]=t;cards[c.name]=t.id;
}
const iconMap={'hammer':'Hammer','joker':'Joker','swapPieces':'Swap','stone3Final':'Stone','stone2Final':'Stone','stone1Final':'Stone','backWarm':'Back','backCool':'Back','bomb':'Bomb','ice1':'Ice','ice2':'Ice'};
for(const [old,prop]of Object.entries(iconMap))map[assetMasters[old].id]=themeArt[theme+prop];
map[masters['Casual/Icon/Undo'].id]=themeArt[theme+'Undo'];
for(const [key,c]of Object.entries(boosterMasters)){
const t=c.clone();skinLib.appendChild(t);made.push(t.id,...t.findAll(()=>true).map(n=>n.id));t.name=name+'/Booster/'+key;
const [booster,state]=key.split('_');const bi=['Undo','Swap','Hammer','Joker'].indexOf(booster),si=['Available','Pressed','Selected','Empty','Locked','Invalid','Using','Cancel'].indexOf(state);
t.x=40+si*300;t.y=1580+ti*660+bi*145;
for(const ins of t.findAllWithCriteria({types:['INSTANCE']})){const mc=await ins.getMainComponentAsync();if(mc&&map[mc.id]){ins.swapComponent(map[mc.id]);}}
for(const n of t.children.filter(n=>n.type==='RECTANGLE'&&n.name==='Face')){n.fills=[theme==='Ink'?gradient('E7D6A8','C5AA75'):gradient('385E7F','223854')];n.strokes=[fill(theme==='Ink'?'B9965E':'62D4E9')];}
map[c.id]=t;boosters[key]=t.id;
}
const baseHash=bg.find(f=>f.type==='IMAGE')?.imageHash;
const newBg=assetMasters[theme==='Ink'?'inkBackground':'neonBackground'].children[0].fills.find(f=>f.type==='IMAGE');
const oldVictoryHash=victoryFill.find(f=>f.type==='IMAGE')?.imageHash;
const newVictory=themeArt[theme+'Victory'].children[0].fills.find(f=>f.type==='IMAGE');
async function skin(n){
if(n.type==='INSTANCE'){const mc=await n.getMainComponentAsync();if(mc&&map[mc.id]){const rank=n.findOne(q=>q.type==='TEXT'&&q.name==='Rank')?.characters;n.swapComponent(map[mc.id]);if(rank){const t=n.findOne(q=>q.type==='TEXT'&&q.name==='Rank');if(t)t.characters=rank;}return;}}
if('fills'in n&&Array.isArray(n.fills)){let changedPaint=false;const fs=n.fills.map(f=>{if(f.type==='IMAGE'&&f.imageHash===baseHash&&newBg){changedPaint=true;return {...newBg,scaleMode:'FILL'};}if(f.type==='IMAGE'&&f.imageHash===oldVictoryHash&&newVictory){changedPaint=true;return {...newVictory,scaleMode:'FIT'};}return f;});if(changedPaint)n.fills=fs;
if(n.type==='RECTANGLE'&&!n.fills.some(f=>f.type==='IMAGE')&&['Face','Body','Popup body','Theme details','Heading','Setting / Âm thanh','Setting / Nhạc nền'].includes(n.name)&&!n.name.includes('Card')){n.fills=[theme==='Ink'?gradient('FFF7DD','E4D0A3'):gradient('294561','152840')];}
}
if(n.type==='TEXT'&&theme==='Ink'){if(n.parent?.name.startsWith('Button /'))n.fills=[fill('FFFBEA')];else if(n.parent?.name.includes('Popup')||n.parent?.type==='FRAME'){const paints=n.fills;if(paints.some(f=>f.type==='SOLID'&&!f.boundVariables?.color))n.fills=[fill('4C573E')];}}
if('children'in n)for(const child of n.children)await skin(child);
}
const roots=[];
for(const [ri,sourceId]of ['324:40356','327:40592'].entries()){
const source=await figma.getNodeByIdAsync(sourceId);const cloned=source.clone();p.appendChild(cloned);made.push(cloned.id,...cloned.findAll(()=>true).map(n=>n.id));cloned.name=(11+ti*2+ri)+' · '+name+' / '+(ri?'Popups & Tutorials':'Main flow');cloned.x=10800+ti*3700;cloned.y=120+ri*6700;cloned.setExplicitVariableModeForCollection(collection,mode.modeId);await skin(cloned);roots.push(cloned.id);
}
const gallery=fr(p,(15+ti)+' · '+name+' / Gameplay & Victory',10800+ti*3700,13600,1700,1300,'bg');gallery.setExplicitVariableModeForCollection(collection,mode.modeId);label(gallery,name+' / ASSET & MOTION PREVIEW',35,25,1600,30);
const src=await figma.getNodeByIdAsync('329:41739');const game=src.clone();gallery.appendChild(game);made.push(game.id,...game.findAll(()=>true).map(n=>n.id));game.x=35;game.y=120;await skin(game);
const victory=(await figma.getNodeByIdAsync('291:41945')).clone();gallery.appendChild(victory);made.push(victory.id,...victory.findAll(()=>true).map(n=>n.id));victory.x=605;victory.y=120;await skin(victory);
for(const [i,prop]of ['Undo','Swap','Hammer','Joker'].entries())inst(themeArt[theme+prop],gallery,1180,150+i*220,145);
themeResults[theme]={mode:mode.modeId,cards,boosters,roots,gallery:gallery.id,game:game.id,victory:victory.id};
}
return {createdNodeIds:made,mutatedNodeIds:changed,themes:themeResults};
