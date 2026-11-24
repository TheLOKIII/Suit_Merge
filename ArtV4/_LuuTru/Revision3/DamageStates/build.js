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
const shelf=await figma.getNodeByIdAsync('390:51469');const source=await figma.getNodeByIdAsync('390:51471'),innerArt=await figma.getNodeByIdAsync('390:51474'),outerArt=await figma.getNodeByIdAsync('377:50041');
const removed=[],states={};const paths={
A:'M 0 0 L 42 0 L 39 12 L 43 19 L 39 28 L 42 40 L 36 42 L 28 49 L 24 48 L 15 55 L 10 54 L 0 57 Z',
B:'M 42 0 L 84 0 L 84 58 L 75 57 L 68 52 L 62 52 L 54 46 L 47 46 L 42 40 L 39 28 L 43 19 L 39 12 Z',
C:'M 0 57 L 10 54 L 15 55 L 24 48 L 28 49 L 36 42 L 42 40 L 47 46 L 54 46 L 62 52 L 68 52 L 75 57 L 84 58 L 84 84 L 0 84 Z'};
const edgePaths={
A:'M 42 4 L 39 12 L 43 19 L 39 28 L 42 40 L 36 42 L 28 49 L 24 48 L 15 55 L 10 54 L 4 56',
B:'M 42 4 L 39 12 L 43 19 L 39 28 L 42 40 L 47 46 L 54 46 L 62 52 L 68 52 L 75 57 L 80 57',
C:'M 4 56 L 10 54 L 15 55 L 24 48 L 28 49 L 36 42 L 42 40 L 47 46 L 54 46 L 62 52 L 68 52 L 75 57 L 80 57'};
function stroke(par,name,d,col,w){const v=track(figma.createVector());par.appendChild(v);v.name=name;v.vectorPaths=[{windingRule:'NONZERO',data:d}];v.fills=[];v.strokes=[fill(col)];v.strokeWeight=w;v.strokeJoin='ROUND';return v;}
function piece(par,key){const mask=track(figma.createVector());par.appendChild(mask);mask.name='Mask / fragment '+key;mask.vectorPaths=[{windingRule:'NONZERO',data:paths[key]}];mask.fills=[fill('FFFFFF')];mask.strokes=[];const img=inst(source,par,0,0,84);img.name='Shared stone texture / '+key;
const gr=track(figma.group([mask,img],par));gr.name='Fragment '+key;mask.isMask=true;mask.maskType='VECTOR';
stroke(gr,'Exposed fracture edge / '+key,edgePaths[key],'635D6C',1.1);
gr.effects=[{type:'DROP_SHADOW',color:{r:.1,g:.06,b:.13,a:.38},offset:{x:0,y:1.2},radius:1.2,spread:0,visible:true,blendMode:'NORMAL'}];return gr;}
function buildStone(par,keys){return keys.map(k=>piece(par,k));}
for(const [key,id,parts]of [['Stone3','377:50059',['A','B','C']],['Stone2','377:50063',['B','C']],['Stone1','377:50067',['C']]]){
 const c=await figma.getNodeByIdAsync(id);for(const n of [...c.children]){removed.push(n.id);n.remove();}buildStone(c,parts);c.description='Same stone texture and fixed fragment masks; remaining fragments: '+parts.join(', ');c.exportSettings=[{format:'PNG',constraint:{type:'SCALE',value:4},suffix:'@4x'}];changed.push(c.id);states[key]={id:c.id,fragments:parts};
}
const core=track(figma.createComponent());shelf.appendChild(core);core.name='Velvet / Frozen core / layer 1';core.x=1550;core.y=550;core.resize(84,88);core.fills=[];
const coldCard=card(core,'S','10',2,0,80);coldCard.findOne(n=>n.type==='RECTANGLE'&&n.name==='Face').fills=[gradient('F1F9FA','DFEEF3')];inst(innerArt,core,0,0,84);
for(const [key,id]of [['Ice1','377:50091'],['Ice2','377:50079']]){const c=await figma.getNodeByIdAsync(id);for(const n of [...c.children]){removed.push(n.id);n.remove();}inst(core,c,0,0,84);if(key==='Ice2')inst(outerArt,c,0,0,84);c.description=key==='Ice2'?'Same frozen core plus removable outer crust.':'Frozen core after outer crust is removed.';c.exportSettings=[{format:'PNG',constraint:{type:'SCALE',value:4},suffix:'@4x'}];changed.push(c.id);states[key]={id:c.id,core:core.id,outerCrust:key==='Ice2'};}
for(const id of ['377:50029','377:50032','377:50044']){const n=await figma.getNodeByIdAsync(id);n.visible=false;n.name='ARCHIVE / independent damage illustration';changed.push(n.id);}
label(shelf,'ĐÁ · CÙNG 3 MẢNH, MẤT HẲN TỪNG MẢNH',35,95,1400,24,'gold');
for(const [i,key]of ['Stone3','Stone2','Stone1'].entries()){inst(await figma.getNodeByIdAsync(states[key].id),shelf,50+i*210,150,126);label(shelf,['3 HP · A+B+C','2 HP · mất A','1 HP · chỉ còn C'][i],30+i*210,310,170,18,'ivory','CENTER');}
const empty=border(box(shelf,'Cleared cell',680,150,126,126,'48245C',16),'7D578F',1);label(shelf,'Vỡ hết · ô trống',660,310,170,18,'ivory','CENTER');
label(shelf,'BĂNG · BỎ VỎ NGOÀI → BỎ FILM → TRẢ LẠI LÁ BÀI',35,410,1400,24,'gold');
inst(await figma.getNodeByIdAsync('377:50079'),shelf,50,475,126);inst(await figma.getNodeByIdAsync('377:50091'),shelf,260,475,126);card(shelf,'S','10',470,475,126);
for(const [i,t]of ['2 lớp · vỏ + film','1 lớp · đã mất vỏ','Tan hết · bài thường'].entries())label(shelf,t,30+i*210,635,180,18,'ivory','CENTER');
label(shelf,'BOM · THÂN LÁ MỜ ĐỒNG ĐỀU, SỐ ĐẾM TÁCH RIÊNG',35,750,1400,24,'gold');
for(const [i,key]of ['BombSafe','BombDanger','BombDanger'].entries()){const mc=await figma.getNodeByIdAsync(key==='BombSafe'?'377:50103':'377:50116');const tile=fr(shelf,'Bomb comparison '+i,50+i*210,815,126,132,'48245C');const ins=inst(mc,tile,0,0,126);if(i===2){const body=ins.children.find(n=>n.name==='Card body');body.opacity=.5;changed.push(body.id);}label(shelf,['Bình thường · 8','Nguy hiểm · 3','Chọn búa · số vẫn rõ'][i],25+i*210,975,190,18,'ivory','CENTER');}
const board=(await figma.getNodeByIdAsync('384:50898')).clone();shelf.appendChild(board);made.push(board.id,...board.findAll(()=>true).map(n=>n.id));board.rescale(.9);board.x=1050;board.y=820;
const kf=pairs=>({keyframes:pairs.map(([t,v])=>({timelinePosition:t,value:{type:'FLOAT',value:v},easing:{type:'EASE_OUT'}}))});
const liveStone=fr(shelf,'LIVE / stone loss',1050,150,84,88);const parts=buildStone(liveStone,['A','B','C']);
parts[0].manualKeyframeTracks={TRANSLATION_X:kf([[0,0],[.45,0],[.85,-28]]),TRANSLATION_Y:kf([[0,0],[.45,0],[.85,-20]]),OPACITY:kf([[0,1],[.45,1],[.85,0]])};
parts[1].manualKeyframeTracks={TRANSLATION_X:kf([[0,0],[1,0],[1.4,28]]),TRANSLATION_Y:kf([[0,0],[1,0],[1.4,-18]]),OPACITY:kf([[0,1],[1,1],[1.4,0]])};
parts[2].manualKeyframeTracks={TRANSLATION_Y:kf([[0,0],[1.65,0],[2.1,20]]),SCALE_X:kf([[0,1],[1.65,1],[2.1,.7]]),SCALE_Y:kf([[0,1],[1.65,1],[2.1,.7]]),OPACITY:kf([[0,1],[1.65,1],[2.1,0]])};
liveStone.rescale(1.5);label(shelf,'CHẠY TIMELINE · mất A → mất B → vỡ C',930,310,520,18,'muted','CENTER');
const liveIce=fr(shelf,'LIVE / two ice layers',1050,475,84,88);card(liveIce,'S','10',2,0,80);const inner=inst(core,liveIce,0,0,84);const outer=inst(outerArt,liveIce,0,0,84);
outer.manualKeyframeTracks={OPACITY:kf([[0,1],[.5,1],[.85,0]]),SCALE_X:kf([[0,1],[.5,1],[.85,1.08]]),SCALE_Y:kf([[0,1],[.5,1],[.85,1.08]])};
inner.manualKeyframeTracks={OPACITY:kf([[0,1],[1.5,1],[1.95,0]])};liveIce.rescale(1.5);
label(shelf,'CHẠY TIMELINE · vỏ mất trước, film tan sau',930,635,520,18,'muted','CENTER');
for(const t of shelf.timelines)if(t.duration<2.5)shelf.setTimelineDuration(t.id,2.5);
label(shelf,'Các bước dùng chung texture và đường cắt. Không tạo lại hình đá khác ở từng HP. Phần còn lại giữ nguyên hình, vị trí và ánh sáng.',35,1400,1800,21,'muted');
figma.viewport.scrollAndZoomIntoView([shelf]);return {createdNodeIds:made,mutatedNodeIds:changed,removedNodeIds:removed,states,core:core.id,paths,review:shelf.id,liveStone:liveStone.id,liveIce:liveIce.id};

