const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
await figma.loadFontAsync({family:'Baloo 2',style:'ExtraBold'});
const made=[],mut=[],removed=[];const C=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});const f=h=>({type:'SOLID',color:C(h)});const g=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...C(a),a:1}},{position:1,color:{...C(b),a:1}}]});
function frame(par,name,x,y,w,h){const n=figma.createFrame();par.appendChild(n);made.push(n.id);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.fills=[];n.clipsContent=false;return n}
function box(par,name,x,y,w,h,paint,r){const n=figma.createRectangle();par.appendChild(n);made.push(n.id);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.cornerRadius=r;n.fills=[typeof paint==='string'?f(paint):paint];return n}
function txt(par,str,x,y,w,size,col){const n=figma.createText();par.appendChild(n);made.push(n.id);n.name=str;n.fontName={family:'Baloo 2',style:'ExtraBold'};n.characters=str;n.fontSize=size;n.lineHeight={unit:'PERCENT',value:110};n.textAutoResize='HEIGHT';n.resize(w,n.height);n.x=x;n.y=y;n.fills=[typeof col==='string'?f(col):col];n.textAlignHorizontal='CENTER';return n}
const lib=await figma.getNodeByIdAsync('291:41613'),review=await figma.getNodeByIdAsync('291:41607');
for(const id of ['270:39785','270:39796','270:39807','270:39818']){const n=await figma.getNodeByIdAsync(id);lib.appendChild(n);n.x=560+(['270:39785','270:39796','270:39807','270:39818'].indexOf(id))*110;n.y=60;n.name=n.name.replace('Velvet Night/','Casual/');mut.push(n.id);}
const pauseComp=await figma.getNodeByIdAsync('302:42029');
for(const id of ['291:41704','291:41945']){
const s=await figma.getNodeByIdAsync(id);
for(const n of [...s.children].filter(n=>['SUIT MERGE','Pause face','Ⅱ','MÀN 09','1.450','ĐIỂM','Pause bar','Illustrated pause'].includes(n.name))){removed.push(n.id);n.remove();}
const hud=frame(s,'HUD / Logo · Màn · Điểm · Pause',0,0,500,175);
if(id==='291:41945'){const i=s.children.findIndex(n=>n.name==='Dimmed board');s.insertChild(i,hud);}
const plaque=frame(hud,'Logo / SUIT MERGE',28,16,350,72);
box(plaque,'Plaque depth',0,6,350,65,'53256E',20);
const gold=box(plaque,'Golden rim',0,0,350,64,g('FFDE78','E89B25'),20);gold.strokes=[f('FFF1B1')];gold.strokeWeight=2;
box(plaque,'Purple enamel',5,5,340,53,g('C459E7','8832BA'),15);
const logo=txt(plaque,'SUIT MERGE',25,7,300,38,g('FFFBE7','FFE482'));logo.strokes=[f('67268C')];logo.strokeWeight=1;logo.strokeAlign='OUTSIDE';logo.effects=[{type:'DROP_SHADOW',color:{...C('5E217E'),a:1},offset:{x:0,y:3},radius:0,spread:0,visible:true,blendMode:'NORMAL'}];
for(const x of [12,331]){const d=box(plaque,'Gold stud',x,26,7,7,'FFECA0',2);d.rotation=45;}
const pause=frame(hud,'Pause / high contrast',408,19,64,66);
box(pause,'Depth',0,7,64,57,'17698D',18);const pb=box(pause,'Cyan face',0,0,64,57,g('86E9FF','29AAD8'),18);pb.strokes=[f('FFF4C7')];pb.strokeWeight=3;box(pause,'Highlight',9,6,46,3,'C6F7FF',2);
const pi=pauseComp.createInstance();pause.appendChild(pi);pi.rescale(43/pi.width);pi.x=10;pi.y=5;made.push(pi.id,...pi.findAll(()=>true).map(n=>n.id));
const row=figma.createAutoLayout('HORIZONTAL',{name:'Counters / level and score',itemSpacing:12});hud.appendChild(row);made.push(row.id);row.x=28;row.y=106;row.fills=[];row.clipsContent=false;
for(const [w,label,value] of [[142,'MÀN','09'],[290,'ĐIỂM','1.450']]){
const slot=frame(row,'Counter / '+label,0,0,w,62);box(slot,'Depth',0,5,w,58,'47205F',16);
const well=box(slot,'Ivory face',0,0,w,58,g('FFFBE5','F4E4BE'),16);well.strokes=[f('D6A7EA')];well.strokeWeight=2;
txt(slot,label,10,7,w===142?55:75,13,'A37B9F');txt(slot,value,w===142?66:90,10,w===142?65:180,34,'672987');
}
}
review.name='01 · Thiết kế hiện tại / Casual';review.x=160;review.y=120;
lib.name='02 · Components / Cards · Suits · Icons';lib.x=1750;lib.y=120;
const art=await figma.getNodeByIdAsync('309:41968');art.name='03 · Background / ảnh nguồn';art.x=1750;art.y=850;
for(const t of review.children.filter(n=>n.type==='TEXT')){for(const seg of t.getStyledTextSegments(['fontName']))await figma.loadFontAsync(seg.fontName);if(t.characters.startsWith('SUIT MERGE /')){t.characters='SUIT MERGE / THIẾT KẾ HIỆN TẠI';t.fontSize=32;mut.push(t.id);}if(t.characters.startsWith('Bản mẫu')){t.characters='Thiết kế hiện tại · Components và ảnh nguồn ở bên phải · Chưa tích hợp Unity';mut.push(t.id);}}
for(const id of ['270:39745','270:39772','270:40584','270:41396','272:41145','284:41148']){const n=await figma.getNodeByIdAsync(id);if(n&&n.parent.id===p.id){removed.push(n.id);n.remove();}}
mut.push(review.id,lib.id,art.id);
figma.viewport.scrollAndZoomIntoView([review]);
return {createdNodeIds:made,mutatedNodeIds:mut,removedNodeIds:removed,page:p.id,remaining:p.children.map(n=>({id:n.id,name:n.name})),review:review.id};
