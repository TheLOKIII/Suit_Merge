const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
await figma.loadFontAsync({family:'Baloo 2',style:'ExtraBold'});await figma.loadFontAsync({family:'Baloo 2',style:'Bold'});
const made=[],removed=[],mut=[];const rgb=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});const f=h=>({type:'SOLID',color:rgb(h)});const g=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...rgb(a),a:1}},{position:1,color:{...rgb(b),a:1}}]});
function fr(par,name,x,y,w,h){const n=figma.createFrame();par.appendChild(n);made.push(n.id);n.name=name;n.resize(w,h);n.x=x;n.y=y;n.fills=[];n.clipsContent=false;return n}
function rect(par,name,x,y,w,h,col,r){const n=figma.createRectangle();par.appendChild(n);made.push(n.id);n.name=name;n.resize(w,h);n.x=x;n.y=y;n.cornerRadius=r;n.fills=[typeof col==='string'?f(col):col];return n}
function text(par,str,x,y,w,size,col,align='LEFT'){const n=figma.createText();par.appendChild(n);made.push(n.id);n.fontName={family:'Baloo 2',style:'ExtraBold'};n.characters=str;n.fontSize=size;n.lineHeight={unit:'PERCENT',value:110};n.textAutoResize='HEIGHT';n.resize(w,n.height);n.x=x;n.y=y;n.fills=[f(col)];n.textAlignHorizontal=align;return n}
const pauseComp=await figma.getNodeByIdAsync('302:42029');
function clean(s){for(const n of [...s.children].filter(n=>n.name.startsWith('HUD /')||['Goal panel','TẠO LÁ 9','0 / 1','Mục tiêu / hai điều kiện'].includes(n.name))){removed.push(n.id);n.remove();}}
function hud(s,endless=false){
const h=fr(s,'HUD / '+(endless?'Endless':'Level'),24,25,452,220);
if(s.children.some(n=>n.name==='Dimmed board'))s.insertChild(s.children.findIndex(n=>n.name==='Dimmed board'),h);
const top=rect(h,'Header glass',0,0,452,86,g('512565','351747'),20);top.strokes=[f('96629F')];top.strokeWeight=1;
text(h,endless?'VÔ TẬN':'MÀN',18,18,105,13,'D8B4DC');
text(h,endless?'ENDLESS':'09',18,38,110,endless?17:28,'FFF0CB');
rect(h,'Divider',130,18,1,49,'785381',0);
text(h,'ĐIỂM',151,13,205,12,'D8B4DC');text(h,'1.450',151,32,205,38,'FFF4D8');
const pause=fr(h,'Pause / secondary',390,18,44,48);
rect(pause,'Depth',0,3,44,43,'241131',13);const face=rect(pause,'Face',0,0,44,42,g('76518A','533164'),13);face.strokes=[f('CCAFCC')];face.strokeWeight=1.5;
const icon=pauseComp.createInstance();pause.appendChild(icon);icon.rescale(28/icon.width);icon.x=8;icon.y=6;made.push(icon.id,...icon.findAll(()=>true).map(n=>n.id));
if(endless){
const panel=rect(h,'Personal best panel',0,105,452,98,g('50215F','3B194D'),18);panel.strokes=[f('80528F')];panel.strokeWeight=1;
text(h,'KỶ LỤC',20,121,180,12,'DAB4DD');text(h,'2.800',20,143,180,29,'EFCF84');
text(h,'CHƠI ĐỂ VƯỢT KỶ LỤC',205,126,224,13,'F4E2F3','RIGHT');
rect(h,'Track',205,158,224,7,'281237',3);rect(h,'Progress',205,158,116,7,g('E9BA62','C88B46'),3);
text(h,'1.450 / 2.800',205,174,224,12,'CDA6D3','RIGHT');
}else{
const panel=rect(h,'Goal tray',0,105,452,105,g('673078','472054'),18);panel.strokes=[f('9A64A6')];panel.strokeWeight=1;
text(h,'MỤC TIÊU MÀN',16,116,270,12,'E1BDDD');
const badge=rect(h,'Target rank card',16,141,49,55,g('FFFCEB','F0E0B9'),10);badge.strokes=[f('FFF8DC')];badge.strokeWeight=1;
text(h,'9',17,145,47,38,'694077','CENTER');
text(h,'TẠO LÁ 9',78,140,160,16,'FFF0D9');text(h,'0 / 1',78,165,80,23,'FFFFFF');
rect(h,'Goal divider',229,141,1,53,'9963A1',0);
text(h,'ĐẠT 2.800 ĐIỂM',246,142,188,14,'FFF0D9');
rect(h,'Score track',246,171,188,8,'30143F',4);rect(h,'Score fill',246,171,97,8,g('F6CC74','D5A14C'),4);
text(h,'1.450 / 2.800',246,185,188,11,'DDC1E0','RIGHT');
}
return h;
}
for(const id of ['291:41704','291:41945']){const s=await figma.getNodeByIdAsync(id);clean(s);hud(s);mut.push(s.id);}
let end=p.children.find(n=>n.name==='04 · Gameplay / Vô tận');
if(!end){end=fr(p,'04 · Gameplay / Vô tận',2400,120,580,1220);end.fills=[f('20142D')];text(end,'CHẾ ĐỘ VÔ TẬN',40,25,500,24,'FFF0D9');text(end,'Điểm hiện tại & kỷ lục · số liệu minh họa',40,65,500,15,'C7A4D3');const src=await figma.getNodeByIdAsync('291:41704');const s=src.clone();end.appendChild(s);s.name='Gameplay / Endless';s.x=40;s.y=110;made.push(s.id,...s.findAll(()=>true).map(n=>n.id));clean(s);hud(s,true);}
const review=await figma.getNodeByIdAsync('291:41607');
const note=review.children.find(n=>n.type==='TEXT'&&n.characters.startsWith('Background &'));if(note){for(const seg of note.getStyledTextSegments(['fontName']))await figma.loadFontAsync(seg.fontName);note.characters='HUD theo chế độ · Mục tiêu rõ bằng lá bài & tiến độ · Pause là thao tác phụ';mut.push(note.id);}
figma.viewport.scrollAndZoomIntoView([await figma.getNodeByIdAsync('291:41704')]);
return {createdNodeIds:made,removedNodeIds:removed,mutatedNodeIds:mut,endless:end.id};
