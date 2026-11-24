
await figma.setCurrentPageAsync(await figma.getNodeByIdAsync('270:39744'));
await figma.loadFontAsync({family:'Baloo 2',style:'ExtraBold'});
const made=[],changed=[],removed=[];
const fill=h=>({type:'SOLID',color:{r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255}});
const grad=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...fill(a).color,a:1}},{position:1,color:{...fill(b).color,a:1}}]});
function put(n,p,name,x,y,w,h){p.appendChild(n);n.name=name;n.x=x;n.y=y;n.resize(w,h);made.push(n.id);return n;}
function rect(p,name,x,y,w,h,col,r){const n=put(figma.createRectangle(),p,name,x,y,w,h);n.cornerRadius=r;n.fills=[fill(col)];return n;}
function text(p,t,x,y,w,size,col){const n=put(figma.createText(),p,t,x,y,w,size*1.4);n.fontName={family:'Baloo 2',style:'ExtraBold'};n.fontSize=size;n.characters=t;n.textAlignHorizontal='CENTER';n.lineHeight={unit:'PERCENT',value:100};n.fills=[fill(col)];return n;}
function vec(p,name,d,col,w){const n=figma.createVector();p.appendChild(n);made.push(n.id);n.name=name;n.vectorPaths=[{windingRule:'NONZERO',data:d}];n.fills=[];n.strokes=[fill(col)];n.strokeWeight=w;n.strokeCap='ROUND';n.strokeJoin='ROUND';return n;}
for(const [id,uiid,danger,num]of [['377:50103','390:51399',false,'8'],['377:50116','390:51412',true,'3']]){
 const master=await figma.getNodeByIdAsync(id),ui=await figma.getNodeByIdAsync(uiid);
 for(const n of [...ui.children]){removed.push(n.id);n.remove();}
 ui.name='Bomb / lit fuse + countdown';ui.x=44;ui.y=2;ui.resize(36,36);ui.clipsContent=false;ui.fills=[];
 vec(ui,'Fuse / braided brown or urgent red','M 20 10 C 20 3 12 10 9 4',danger?'CD3C35':'85583C',3.7);
 vec(ui,'Fuse / warm edge','M 20 8 C 18 4 13 9 10 4','E6B96D',1);
 const cap=rect(ui,'Bomb collar',16,6,9,7,danger?'A83F43':'6B4C59',2);cap.strokes=[fill('E6C394')];cap.strokeWeight=.7;
 const depth=put(figma.createEllipse(),ui,'Bomb body / depth',6,10,28,27);depth.fills=[fill('372233')];
 const bomb=put(figma.createEllipse(),ui,'Bomb body / round silhouette',6,8,28,27);
 bomb.fills=[grad(danger?'BE5662':'795469',danger?'712B42':'3B2C3D')];bomb.strokes=[fill('D9B398')];bomb.strokeWeight=1.1;
 vec(ui,'Shell glint','M 11 17 C 12 13 15 12 18 12','D5A4AB',1.4).opacity=.7;
 const spark=put(figma.createStar(),ui,'Burning fuse / spark',3,0,10,10);spark.pointCount=4;spark.innerRadius=.3;spark.fills=[fill(danger?'FFB73F':'E5AA4E')];spark.rotation=12;
 const core=put(figma.createEllipse(),ui,'Spark core',6.5,3.5,3,3);core.fills=[fill('FFF4C9')];
 text(ui,num,6,11,28,20,'FFF9DF').name='Counter';
 master.description='Bomb card: round charge body, collar and lit fuse form a readable bomb silhouette; countdown stays inside bomb. Brown fuse at 4–10, red fuse at ≤3. Body dim and bomb UI are separate.';
 master.exportSettings=[{format:'PNG',constraint:{type:'SCALE',value:4},suffix:'@4x'}];changed.push(master.id,ui.id);
}
const f=put(figma.createFrame(),figma.currentPage,'28 · VELVET / BOMB IDENTITY',30800,120,1000,560);f.fills=[fill('21142D')];f.clipsContent=false;
text(f,'BOM · NGÒI CHÁY + THÂN BOM + SỐ ĐẾM',30,25,940,28,'F1CB6D');
const ids=[];
for(const [i,id]of ['377:50103','377:50116','377:50116','377:50116'].entries()){
 const m=await figma.getNodeByIdAsync(id),n=m.createInstance();f.appendChild(n);made.push(n.id,...n.findAll(()=>true).map(c=>c.id));n.rescale(1.85);n.x=52+i*240;n.y=135;
 if(i===2){const body=n.children.find(c=>c.name==='Card body');body.opacity=.5;changed.push(body.id);}
 ids.push(n.id);
 text(f,['4–10 lượt · ngòi nâu','≤3 lượt · ngòi đỏ','Chọn búa · bom vẫn rõ','LIVE · nhịp cảnh báo'][i],25+i*240,325,215,19,'F4E8CB');
}
const live=await figma.getNodeByIdAsync(ids[3]);
const kf=p=>({keyframes:p.map(([t,v])=>({timelinePosition:t,value:{type:'FLOAT',value:v},easing:{type:'EASE_IN_AND_OUT'}}))});
live.manualKeyframeTracks={SCALE_X:kf([[0,1],[.3,1.035],[.6,1],[.9,1.035],[1.2,1],[1.5,1.035],[1.8,1]]),SCALE_Y:kf([[0,1],[.3,1.035],[.6,1],[.9,1.035],[1.2,1],[1.5,1.035],[1.8,1]])};
for(const t of f.timelines)if(t.duration<2)f.setTimelineDuration(t.id,2);
text(f,'Giữ nguyên số/chất của lá bài. Bộ đếm nằm trong thân bom, không còn là nhãn số rời.',45,435,910,21,'CDB7D3');
figma.viewport.scrollAndZoomIntoView([f]);
return {createdNodeIds:made,mutatedNodeIds:changed,removedNodeIds:removed,review:f.id,live:live.id};

