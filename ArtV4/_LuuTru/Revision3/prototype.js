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
const oldBlockers={"Ice2Overlay":"365:47504","Ice1Overlay":"365:47509","BombSafeOverlay":"365:47512","BombDangerOverlay":"365:47516","Stone3":"323:40619","Stone2":"323:40623","Stone1":"323:40627","FaceDownWarm":"323:40631","FaceDownCool":"323:40635","Ice2":"323:40639","Ice1":"323:40651","BombSafe":"323:40663","BombDanger":"323:40676","SigilH":"323:40689","SigilD":"323:40695","SigilC":"323:40701","SigilS":"323:40707"};const removed=[];const out={};
const lib=fr(p,'23 · VELVET R3 / MATERIALS & CONTROLS',25200,120,2400,1900,'bg');label(lib,'VELVET R3 · BỀ MẶT / KHAY CHIA BÀI / ĐIỀU HƯỚNG',30,25,2300,28,'gold');
const slots={};for(const [i,key]of ['Stone3','Stone2','Stone1','BackWarm','BackCool','Ice2','Ice1','BombSafe','BombDanger','QuietBG','MainDock'].entries()){
 const c=track(figma.createComponent());lib.appendChild(c);c.name='VelvetR3/Art/'+key;c.x=30+i%6*250;c.y=100+Math.floor(i/6)*220;c.resize(key==='QuietBG'?84:128,key==='QuietBG'?180:key==='MainDock'?64:128);c.fills=[];const s=box(c,'Artwork',0,0,c.width,c.height,null);slots[key]={id:c.id,slot:s.id};label(lib,key,c.x,c.y+c.height+10,240,15,'muted');
}
const blockers={};for(const [i,key]of ['Stone3','Stone2','Stone1','FaceDownWarm','FaceDownCool','Ice2','Ice1','BombSafe','BombDanger','SigilH','SigilD','SigilC','SigilS'].entries()){
 const c=track(figma.createComponent());lib.appendChild(c);c.name='VelvetR3/Blocker/'+key;c.x=30+i%7*250;c.y=600+Math.floor(i/7)*190;c.resize(84,88);c.fills=[];
 if(key.startsWith('Stone')||key.startsWith('FaceDown'))inst(await figma.getNodeByIdAsync(slots[key.replace('FaceDown','Back')].id),c,0,0,84);
 else if(key.startsWith('Ice')||key.startsWith('Bomb')){const base=card(c,'S','10',2,0,80);inst(await figma.getNodeByIdAsync(slots[key].id),c,0,0,84);if(key.startsWith('Bomb')){const t=label(c,key==='BombSafe'?'8':'3',53,3,27,20,'FFF8E4','CENTER');t.name='Counter';}}
 else{const floor=border(box(c,'Etched floor base',0,0,84,84,gradient('4C315B','33213F'),11),'8F7358',1);const ring=track(figma.createEllipse());c.appendChild(ring);ring.x=12;ring.y=12;ring.resize(60,60);ring.fills=[gradient('74506C','3E2C49')];ring.opacity=.6;ring.strokes=[fill('AC8C66')];ring.strokeWeight=1;const mc=await figma.getNodeByIdAsync({H:'270:39785',D:'270:39796',C:'270:39807',S:'270:39818'}[key.slice(-1)]);const mark=inst(mc,c,25,23,34);mark.opacity=.55;for(let j=0;j<4;j++){const tick=box(c,'Seal edge '+j,6+(j%2)*65,6+Math.floor(j/2)*65,7,7,gradient('DCC296','886646'),2);tick.opacity=.7;}}
 blockers[key]=c.id;label(lib,key,c.x,c.y+100,240,15,'muted');
}
const boosterIcons=['302:42032','323:40328','323:40277','323:40280'],boosters={};
for(const [i,name]of ['Undo','Swap','Hammer','Joker'].entries()){
 const c=track(figma.createComponent());lib.appendChild(c);c.name='VelvetR3/Booster/'+name;c.x=30+i*250;c.y=1060;c.resize(96,80);c.fills=[];
 box(c,'Depth',0,5,96,65,'3F2053',18);border(box(c,'Enamel face',0,0,96,65,gradient('A365BF','693C8D'),18),'CDA2DC',1.5);box(c,'Rim highlight',12,4,72,2,'D5B2E5',1);
 inst(await figma.getNodeByIdAsync(boosterIcons[i]),c,18,-1,60);const dot=track(figma.createEllipse());c.appendChild(dot);dot.x=75;dot.y=51;dot.resize(22,22);dot.fills=[gradient('FFF0C8','D6BB82')];dot.strokes=[fill('8A684C')];dot.strokeWeight=1;label(c,'3',76,54,20,13,'4E345D','CENTER');boosters[name]=c.id;label(lib,name,c.x,c.y+95,200,15,'muted');
}
const navs={};for(const [si,active]of ['Shop','Home','Collection'].entries()){
 const c=track(figma.createComponent());lib.appendChild(c);c.name='Selected='+active;c.x=30+si*760;c.y=1320;c.resize(460,104);c.fills=[];
 box(c,'Tray depth',0,19,460,78,'A17A56',23);border(box(c,'Ivory navigation base',0,13,460,79,gradient('FFF5DD','E2CBA4'),23),'FFF7DF',2);
 const row=track(figma.createAutoLayout('HORIZONTAL'));c.appendChild(row);row.name='Shop · Home · Collection';row.x=8;row.y=0;row.resize(444,100);row.primaryAxisSizingMode='FIXED';row.counterAxisSizingMode='FIXED';row.itemSpacing=0;row.fills=[];
 for(const [j,tab]of ['Shop','Home','Collection'].entries()){
 const cell=fr(row,'Tab / '+tab,0,0,148,100);const selected=tab===active;if(selected){box(cell,'Raised tab depth',12,3,124,88,'B89162',22);border(box(cell,'Raised tab',12,-2,124,88,gradient('FFF9E5','EAD3A6'),22),'FFF8DE',2);box(cell,'Selected indicator',49,86,50,4,'9250AD',2);}
 const mc=await figma.getNodeByIdAsync({Shop:'323:40316',Home:'302:42041',Collection:'323:40313'}[tab]);const icon=inst(mc,cell,selected?42:51,selected?3:24,selected?64:46);
 if(selected){label(cell,{Shop:'SHOP',Home:'HOME',Collection:'BỘ SƯU TẬP'}[tab],10,67,128,tab==='Collection'?12:15,'663078','CENTER');icon.manualKeyframeTracks={SCALE_X:{keyframes:[{timelinePosition:0,value:{type:'FLOAT',value:.9}},{timelinePosition:.12,value:{type:'FLOAT',value:1.1},easing:{type:'EASE_OUT'}},{timelinePosition:.22,value:{type:'FLOAT',value:1},easing:{type:'EASE_OUT'}}]},SCALE_Y:{keyframes:[{timelinePosition:0,value:{type:'FLOAT',value:.9}},{timelinePosition:.12,value:{type:'FLOAT',value:1.1},easing:{type:'EASE_OUT'}},{timelinePosition:.22,value:{type:'FLOAT',value:1},easing:{type:'EASE_OUT'}}]}};}
 }
 navs[active]=c.id;
}
const navSet=track(figma.combineAsVariants(await Promise.all(Object.values(navs).map(id=>figma.getNodeByIdAsync(id))),lib));navSet.name='VelvetR3 / Navigation';
const section=track(figma.createSection());p.appendChild(section);section.name='24 · VELVET R3 / PROTOTYPE TO REVIEW';section.x=25200;section.y=2300;section.resizeWithoutConstraints(2900,1500);section.fills=[fill('21132E')];
const sceneDefs=[['Home','324:40398'],['Game','329:42754'],['Shop','324:40595'],['Collection','324:40802']];const screens={};
for(const [i,[key,id]]of sceneDefs.entries()){const n=(await figma.getNodeByIdAsync(id)).clone();section.appendChild(n);n.x=35+i*570;n.y=110;n.clipsContent=true;made.push(n.id,...n.findAll(()=>true).map(n=>n.id));n.name='Velvet R3 / '+key;screens[key]=n;}
label(section,'VELVET NIGHT · HOME / GAMEPLAY / TAB ĐANG CHỌN',35,25,2800,32,'gold');
for(const [key,screen]of Object.entries(screens)){if(key==='Game')continue;for(const old of screen.children.filter(n=>n.name==='Navigation')){removed.push(old.id);old.remove();}const nav=inst(await figma.getNodeByIdAsync(navs[key]),screen,20,950,460);nav.name='Navigation / active '+key;}
const home=screens.Home;for(const n of [...home.children])if(n.name==='Chapter progress'||(n.type==='TEXT'&&n.characters==='GHÉP 3 LÁ CÙNG HẠNG')){removed.push(n.id);n.remove();}
const play=home.children.find(n=>n.name==='Button / CHƠI · MÀN 09');play.x=60;play.y=680;play.rescale(380/play.width);
const endless=home.children.find(n=>n.name==='Button / CHẾ ĐỘ VÔ TẬN');endless.x=100;endless.y=792;endless.rescale(300/endless.width);
const hero=home.children.find(n=>n.name==='Home / animated card table');hero.rescale(1.04);hero.x=-10;hero.y=292;
const use=screens.Collection.children.find(n=>n.name==='Button / ĐANG DÙNG');use.rescale(.82);use.x=(500-use.width)/2;use.y=877;for(const r of screens.Collection.children.filter(n=>n.type==='RECTANGLE'&&n.name.startsWith('Collection theme')))r.resize(140,112);for(const t of screens.Collection.children.filter(n=>n.type==='TEXT'&&['Velvet Night','Thủy Mặc','Midnight Neon'].includes(n.characters)))t.y=815;
const game=screens.Game;
for(const n of [...game.children])if((n.type==='TEXT'&&['GHÉP 3 LÁ CÙNG HẠNG','LÁ ĐANG CẦM','TIẾP THEO','Joker chỉ dùng khi đang cầm lá đơn'].includes(n.characters))||n.name==='Booster bar / correct four'){removed.push(n.id);n.remove();}
const board=game.children.find(n=>n.name==='Board / 5x5');
const map=Object.fromEntries(Object.entries({"Stone3":"323:40619","Stone2":"323:40623","Stone1":"323:40627","FaceDownWarm":"323:40631","FaceDownCool":"323:40635","Ice2":"323:40639","Ice1":"323:40651","BombSafe":"323:40663","BombDanger":"323:40676","SigilH":"323:40689","SigilD":"323:40695","SigilC":"323:40701","SigilS":"323:40707"}).map(([key,id])=>[id,blockers[key]]));
for(const ins of board.findAllWithCriteria({types:['INSTANCE']}).filter(n=>{let a=n.parent;while(a&&a!==board){if(a.type==='INSTANCE')return false;a=a.parent;}return true;})){const mc=await ins.getMainComponentAsync();if(mc&&map[mc.id]){ins.swapComponent(await figma.getNodeByIdAsync(map[mc.id]));changed.push(ins.id);}}
const current=game.children.filter(n=>n.type==='INSTANCE'&&n.name.includes('Card/Number/')&&n.width>70);
const next=game.children.find(n=>n.type==='INSTANCE'&&n.name.includes('Card/Number/')&&n.width<70);
const well=fr(game,'Hand station / current piece',30,754,310,151);inst(await figma.getNodeByIdAsync(slots.MainDock.id),well,0,0,310);
for(const [i,n]of current.entries()){well.appendChild(n);n.rescale(88/n.width);n.x=63+i*96;n.y=22;n.manualKeyframeTracks={TRANSLATION_Y:{keyframes:[{timelinePosition:0,value:{type:'FLOAT',value:0}},{timelinePosition:.35,value:{type:'FLOAT',value:-7},easing:{type:'EASE_OUT'}},{timelinePosition:.7,value:{type:'FLOAT',value:0},easing:{type:'EASE_OUT'}}]}};changed.push(n.id);}
for(let i=0;i<3;i++){const dot=track(figma.createEllipse());well.appendChild(dot);dot.x=143+i*10;dot.y=133;dot.resize(4,4);dot.fills=[fill('B89AC4')];dot.opacity=.6;}
const nextWell=fr(game,'Draw station / next piece',370,775,106,116);border(box(nextWell,'Inset next well',0,0,106,116,gradient('382344','23152C'),18),'755783',1);
inst(await figma.getNodeByIdAsync(blockers.FaceDownCool),nextWell,23,13,59).rotation=-5;inst(await figma.getNodeByIdAsync(blockers.FaceDownCool),nextWell,19,11,59).rotation=4;
nextWell.appendChild(next);next.rescale(64/next.width);next.x=21;next.y=10;changed.push(next.id);
const arrow=track(figma.createVector());game.appendChild(arrow);arrow.name='Next flows into hand';arrow.vectorPaths=[{windingRule:'NONZERO',data:'M 357 812 L 347 822 L 357 832 M 365 812 L 355 822 L 365 832'}];arrow.fills=[];arrow.strokes=[fill('B49A72')];arrow.strokeWeight=2;arrow.opacity=.65;
const bar=track(figma.createAutoLayout('HORIZONTAL'));game.appendChild(bar);bar.name='Booster dock / icons only';bar.x=28;bar.y=950;bar.resize(444,80);bar.primaryAxisSizingMode='FIXED';bar.counterAxisSizingMode='FIXED';bar.itemSpacing=20;bar.fills=[];
for(const key of ['Undo','Swap','Hammer','Joker']){const b=inst(await figma.getNodeByIdAsync(boosters[key]),bar,0,0,96);if(key==='Joker')b.opacity=.4;}
async function link(n,dest){await n.setReactionsAsync([{trigger:{type:'ON_CLICK'},actions:[{type:'NODE',destinationId:dest,navigation:'NAVIGATE',transition:{type:'DISSOLVE',easing:{type:'EASE_OUT'},duration:.2},resetScrollPosition:true}]}]);changed.push(n.id);}
await link(play,game.id);
for(const [key,screen]of Object.entries(screens)){if(key==='Game')continue;const nav=screen.children.find(n=>n.type==='INSTANCE'&&n.name.startsWith('Navigation /'));for(const cell of nav.findAll(n=>n.type==='FRAME'&&n.name.startsWith('Tab / '))){const tab=cell.name.slice(6);if(tab!==key)await link(cell,screens[tab].id);}}
out.screens=Object.fromEntries(Object.entries(screens).map(([k,n])=>[k,n.id]));out.slots=slots;out.blockers=blockers;out.boosters=boosters;out.navs=navs;out.section=section.id;out.library=lib.id;
figma.viewport.scrollAndZoomIntoView([screens.Home,screens.Game]);return {createdNodeIds:made,mutatedNodeIds:changed,removedNodeIds:removed,...out};
