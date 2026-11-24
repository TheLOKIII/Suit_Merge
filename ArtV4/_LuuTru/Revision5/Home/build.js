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
const removed=[],home=await figma.getNodeByIdAsync('377:50295');
for(const n of [...home.children]){removed.push(n.id);n.remove();}
home.name='Velvet R5 / Home / player first';home.clipsContent=true;
const lib=fr(p,'31 · VELVET R5 / HOME SOURCES',33300,120,1700,700,'bg');
const assets={},slots={};for(const [i,key]of ['Hero','Endless','Avatar'].entries()){
 const c=track(figma.createComponent());lib.appendChild(c);c.name='VelvetR5/Art/'+key;c.resize(key==='Hero'?500:110,key==='Hero'?333:110);c.x=30+i*550;c.y=70;c.fills=[];c.description=key==='Hero'?'Perspective-painted cards integrated with felt, all one hero illustration.':'Generated illustrated '+key+' icon.';
 slots[key]=box(c,'Artwork / '+key,0,0,c.width,c.height,null).id;assets[key]=c;label(lib,key,c.x,25,400,20,'gold');
}
const header=fr(home,'Home / player HUD',0,0,500,110);
const shade=box(header,'Quiet top band',0,0,500,108,gradient('241033','3E174F'));shade.opacity=.86;
const profile=fr(header,'Profile / guest',20,30,222,62);
border(box(profile,'Profile surface',0,0,222,62,gradient('5D356B','301C40'),20),'A980B1',1);
inst(assets.Avatar,profile,3,3,56);label(profile,'Người chơi',69,10,143,19,'ivory');label(profile,'Khách',69,36,143,13,'muted');
const coin=fr(header,'Coin wallet',258,30,148,62);border(box(coin,'Wallet face',0,0,148,62,gradient('FFF1C4','DAB16C'),18),'FFF3CD',1.5);
inst(await figma.getNodeByIdAsync('323:40310'),coin,6,10,41);label(coin,'640',47,15,88,26,'44243F','CENTER');
const settings=fr(header,'Settings / touch target',422,30,58,62);border(box(settings,'Button face',0,0,58,62,gradient('F8E9BB','CFA361'),18),'FFF3D0',1.4);inst(await figma.getNodeByIdAsync('302:42047'),settings,9,12,40);
const brand=inst(await figma.getNodeByIdAsync('400:52083'),home,130,132,240);brand.name='Home / restrained brand';
const hero=inst(assets.Hero,home,0,302,500);hero.name='Home / painted card table';
const actions=fr(home,'Home / game modes',40,672,420,106);
const play=fr(actions,'Mode / level play',0,0,300,96);border(box(play,'Felt surface',0,0,300,96,gradient('6C347F','3F1A54'),23),'B78A68',1.4);
const deck=fr(play,'Play / dealt cards',15,15,70,65);const ca=card(deck,'D','8',3,4,43);ca.rotation=8;const cb=card(deck,'S','9',22,7,43);cb.rotation=-7;
const triangle=track(figma.createPolygon());deck.appendChild(triangle);triangle.name='Play triangle';triangle.pointCount=3;triangle.resize(22,23);triangle.x=40;triangle.y=24;triangle.rotation=-90;triangle.fills=[paint('gold')];triangle.strokes=[fill('7F4D2A')];triangle.strokeWeight=1;
label(play,'MÀN 09',99,30,179,26,'ivory','CENTER');
const endless=fr(actions,'Mode / endless',320,0,100,96);border(box(endless,'Quiet mode surface',0,0,100,96,gradient('4E285F','30173F'),23),'8B657E',1);inst(assets.Endless,endless,4,2,92);
const navIds={Shop:'400:52185',Home:'400:52220',Collection:'400:52255'},dest={Shop:'377:50761',Home:home.id,Collection:'377:50889'};
for(const [active,id]of Object.entries(navIds)){
 const nav=await figma.getNodeByIdAsync(id);for(const n of [...nav.children]){removed.push(n.id);n.remove();}nav.resize(500,112);nav.name='VelvetR5/Navigation/'+active;nav.fills=[];
 const floor=box(nav,'Scene floor',0,0,500,112,gradient('30133F','1F102E'));floor.opacity=.95;
 const edge=box(nav,'Floor seam',22,0,456,1,'gold');edge.opacity=.3;
 const row=track(figma.createAutoLayout());nav.appendChild(row);row.name='Persistent tabs';row.resize(474,106);row.x=13;row.y=4;row.layoutMode='HORIZONTAL';row.primaryAxisSizingMode='FIXED';row.counterAxisSizingMode='FIXED';row.fills=[];row.itemSpacing=0;
 for(const key of ['Shop','Home','Collection']){
  const on=active===key;const tab=fr(row,'Tab / '+key,0,0,158,106);tab.layoutSizingHorizontal='FIXED';tab.layoutSizingVertical='FIXED';
  const light=box(tab,'Selection wash',32,7,94,84,'panel2',18);light.opacity=on?.27:0;
  const icon=inst(await figma.getNodeByIdAsync(key==='Shop'?'323:40316':key==='Home'?'302:42041':'323:40313'),tab,on?53:57,on?11:17,on?52:44);icon.name='Tab icon';icon.opacity=on?1:.65;
  label(tab,key==='Shop'?'SHOP':key==='Home'?'HOME':'BỘ SƯU TẬP',6,75,146,13,on?'ivory':'muted','CENTER');
  const foot=box(tab,'Selected footlight',63,99,32,3,'gold',2);foot.opacity=on?1:0;
 }
 nav.description='Compact scene floor. Fixed position, same hierarchy and names across scenes for Smart Animate. Selected icon raises 6px and grows 44→52px; no floating plaque or arch.';changed.push(id);
}
const nav=inst(await figma.getNodeByIdAsync(navIds.Home),home,0,968,500);nav.name='Persistent navigation';
async function link(n,d){await n.setReactionsAsync([{trigger:{type:'ON_CLICK'},actions:[{type:'NODE',destinationId:d,navigation:'NAVIGATE',transition:{type:'SMART_ANIMATE',easing:{type:'EASE_IN_AND_OUT'},duration:.38},resetScrollPosition:true}]}]);changed.push(n.id);}
for(const [key,id]of Object.entries(dest)){
 const screen=await figma.getNodeByIdAsync(id);let n=key==='Home'?nav:screen.children.find(n=>n.name.startsWith('Navigation /'));
 if(key!=='Home'){if(n){removed.push(n.id);n.remove();}n=inst(await figma.getNodeByIdAsync(navIds[key]),screen,0,968,500);n.name='Persistent navigation';}
 for(const tab of n.findAll(n=>n.type==='FRAME'&&n.name.startsWith('Tab / '))){const target=dest[tab.name.slice(6)];if(target&&target!==id)await link(tab,target);}
 changed.push(screen.id);
}
await link(play,'377:50397');
const archive=await figma.getNodeByIdAsync('401:52089');archive.visible=false;archive.name='ARCHIVE / Home R4 review';changed.push(archive.id);
return {createdNodeIds:made,mutatedNodeIds:changed,removedNodeIds:removed,home:home.id,lib:lib.id,slots,assets:Object.fromEntries(Object.entries(assets).map(([k,n])=>[k,n.id])),profile:profile.id,coin:coin.id,settings:settings.id,brand:brand.id,hero:hero.id,play:play.id,endless:endless.id,nav:nav.id,navIds};

