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
const removed=[];
const home=await figma.getNodeByIdAsync('377:50295');
const hudIds=['377:50296','377:50297','377:50298','377:50299'];
for(const n of [...home.children])if(!hudIds.includes(n.id)){removed.push(n.id);n.remove();}
home.name='Velvet R4 / Home / card stage';
const library=fr(p,'29 · VELVET / HOME MATERIALS & COMPONENTS',30800,820,1900,850,'bg');
const assetDims={Table:[500,333],Ribbon:[360,120],Button:[390,90],NavBase:[500,144]};
const assets={},slots={};
for(const [i,key]of Object.keys(assetDims).entries()){const [w,h]=assetDims[key];const c=track(figma.createComponent());library.appendChild(c);c.name='VelvetR4/Art/'+key;c.x=25+i*460;c.y=70;c.resize(w,h);c.fills=[];c.description='Generated '+key+' material artwork. Text and interactive UI are native layers outside this image.';const slot=box(c,'Image / '+key,0,0,w,h,null);assets[key]=c;slots[key]=slot.id;label(library,key,c.x,25,400,19,'gold');}
function component(name,x,y,w,h){const c=track(figma.createComponent());library.appendChild(c);c.name=name;c.x=x;c.y=y;c.resize(w,h);c.fills=[];return c;}
const logo=component('VelvetR4/Brand/Aligned royal fan',30,460,360,210);
for(const [s,r,x,y,rot]of [['D','J',99,16,10],['S','Q',149,2,0],['H','K',199,7,-10]]){const c=card(logo,s,r,x,y,62);c.rotation=rot;c.name='Logo / '+r+' / 62px';}
inst(assets.Ribbon,logo,0,80,360);
const title=label(logo,'SUIT MERGE',40,115,280,34,'ivory','CENTER');title.name='Logo title / balanced scale';
logo.description='Three equal 62px native cards and consistent rank/suit proportions. Title remains editable. Ribbon contains no lettering.';
const buttons={};
for(const [i,kind]of ['Play','Endless'].entries())for(const [j,state]of ['Default','Pressed'].entries()){
 const w=kind==='Play'?390:320,h=kind==='Play'?90:74;
 const c=component('VelvetR4/Button/'+kind+'/'+state,430+i*480,460+j*140,w,h);
 const face=fr(c,'Press surface',0,state==='Pressed'?5:0,w,h);
 inst(assets.Button,face,0,0,w);
 if(state==='Pressed'){face.opacity=.92;face.rescale(.985);face.x=(w-face.width)/2;}
 if(kind==='Play'){
  inst(await figma.getNodeByIdAsync('270:39785'),face,20,30,23).opacity=.8;
  inst(await figma.getNodeByIdAsync('270:39818'),face,w-44,30,23).opacity=.8;
  label(face,'CHƠI · MÀN 09',55,28,w-110,25,'ivory','CENTER');
 }else{
  const mini1=card(face,'S','8',15,19,25);mini1.rotation=8;
  const mini2=card(face,'D','8',24,19,25);mini2.rotation=-6;
  label(face,'VÔ TẬN',65,17,w-126,22,'ivory','CENTER');
  label(face,'Kỷ lục · 2.800',65,42,w-126,13,'muted','CENTER');
  label(face,'∞',w-47,24,30,28,'gold','CENTER');
 }
 c.description='Playing-card paper edge, gold bevel and felt label; '+state+' press state. Editable suit marks and text.';buttons[kind+state]=c;
}
const navs={};
for(const [index,active]of ['Shop','Home','Collection'].entries()){
 const nav=component('VelvetR4/Navigation/Active'+active,1390,400+index*145,500,144);
 inst(assets.NavBase,nav,0,0,500);
 const row=track(figma.createAutoLayout());nav.appendChild(row);row.name='Shop · Home · Collection';row.resize(474,124);row.x=13;row.y=10;row.layoutMode='HORIZONTAL';row.primaryAxisSizingMode='FIXED';row.counterAxisSizingMode='FIXED';row.itemSpacing=0;row.fills=[];
 for(const [i,key]of ['Shop','Home','Collection'].entries()){
  const selected=key===active,w=158;
  const item=fr(row,'Tab / '+key+(selected?' / active':''),0,0,w,124);item.layoutSizingHorizontal='FIXED';item.layoutSizingVertical='FIXED';
  if(selected){
   const glow=track(figma.createEllipse());item.appendChild(glow);glow.name='Warm selected light';glow.x=25;glow.y=78;glow.resize(108,23);glow.fills=[paint('gold')];glow.opacity=.23;
   border(box(item,'Raised stage step',27,75,104,23,gradient('754272','3C224A'),10),'gold',1);
   box(item,'Selected footlight',61,114,36,3,'gold',2);
  }
  const y=selected?24:34,sz=selected?53:45;
  if(key==='Home'){
    const table=inst(assets.Table,item,43,y+6,72);table.name='Home / miniature card stage';
    const a=card(item,'D','8',61,y+17,15),b=card(item,'S','8',78,y+17,15);a.name='Home / miniature card';b.name='Home / miniature card';
  }else inst(await figma.getNodeByIdAsync(key==='Shop'?'323:40316':'323:40313'),item,(158-sz)/2,y,sz).name=key+' / illustrated icon';
  label(item,key==='Collection'?'BỘ SƯU TẬP':key==='Shop'?'SHOP':'HOME',9,selected?92:94,140,selected?14:12,selected?'ivory':'muted','CENTER');
 }
 nav.description='Stage footer integrated into the scene. Shop left, Home center, Collection right. Selected icon raised, warm inset light, gold footlight.';navs[active]=nav;
}
const brand=inst(logo,home,70,108,360);brand.name='Home / aligned logo';
const scene=fr(home,'Home / grounded merge demonstration',0,320,500,333);
inst(assets.Table,scene,0,0,500);
const well=border(box(scene,'Recessed card bay / felt',127,105,246,96,gradient('3B164F','562366'),17),'B58155',1);well.opacity=.94;
for(const x of [138,220,302]){const sh=box(scene,'Card contact shadow',x-1,119,72,79,'251332',10);sh.opacity=.6;}
const cards=fr(scene,'Three 8 cards / resting inside table',0,0,500,333);
const cs=[];for(const [i,s]of ['D','S','H'].entries()){const c=card(cards,s,'8',138+i*82,115,68);cs.push(c);}
const nine=card(scene,'D','9',220,115,68);nine.name='Merge result / 9';nine.opacity=0;
const main=inst(buttons.PlayDefault,home,55,674,390);
const endless=inst(buttons.EndlessDefault,home,90,792,320);
const nav=inst(navs.Home,home,0,936,500);
async function link(n,dest){await n.setReactionsAsync([{trigger:{type:'ON_CLICK'},actions:[{type:'NODE',destinationId:dest,navigation:'NAVIGATE',transition:{type:'DISSOLVE',easing:{type:'EASE_OUT'},duration:.2},resetScrollPosition:true}]}]);changed.push(n.id);}
await link(main,'377:50397');
for(const n of nav.findAll(n=>n.type==='FRAME'&&n.name.startsWith('Tab / '))){if(n.name.startsWith('Tab / Shop'))await link(n,'377:50761');if(n.name.startsWith('Tab / Collection'))await link(n,'377:50889');}
const kf=a=>({keyframes:a.map(([t,v])=>({timelinePosition:t,value:{type:'FLOAT',value:v},easing:{type:'EASE_IN_AND_OUT'}}))});
cs[0].manualKeyframeTracks={TRANSLATION_X:kf([[0,-24],[.5,0],[1.65,0],[2.05,82],[2.4,82],[4.1,82],[4.5,0],[5,0]])};
cs[2].manualKeyframeTracks={TRANSLATION_X:kf([[0,24],[.5,0],[1.65,0],[2.05,-82],[2.4,-82],[4.1,-82],[4.5,0],[5,0]])};
cards.manualKeyframeTracks={OPACITY:kf([[0,1],[1.9,1],[2.18,0],[4,0],[4.5,1],[5,1]])};
nine.manualKeyframeTracks={OPACITY:kf([[0,0],[2.05,0],[2.3,1],[3.8,1],[4.2,0],[5,0]]),SCALE_X:kf([[0,1],[2.05,.86],[2.4,1.04],[2.65,1],[5,1]]),SCALE_Y:kf([[0,1],[2.05,.86],[2.4,1.04],[2.65,1],[5,1]])};
for(const t of home.timelines)if(t.duration<5)home.setTimelineDuration(t.id,5);
changed.push(home.id,...cs.map(c=>c.id),cards.id,nine.id);
return {createdNodeIds:made,mutatedNodeIds:changed,removedNodeIds:removed,slots,assets:Object.fromEntries(Object.entries(assets).map(([k,n])=>[k,n.id])),logo:logo.id,buttons:Object.fromEntries(Object.entries(buttons).map(([k,n])=>[k,n.id])),navs:Object.fromEntries(Object.entries(navs).map(([k,n])=>[k,n.id])),home:home.id,scene:scene.id,main:main.id,endless:endless.id,nav:nav.id,library:library.id};


