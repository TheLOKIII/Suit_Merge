const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
await figma.loadFontAsync({family:'Baloo 2',style:'ExtraBold'});
const made=[],mut=[];const rgb=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});const fill=h=>({type:'SOLID',color:rgb(h)});const grad=(a,b)=>({type:'GRADIENT_LINEAR',gradientTransform:[[0,1,0],[-1,0,1]],gradientStops:[{position:0,color:{...rgb(a),a:1}},{position:1,color:{...rgb(b),a:1}}]});
const lib=await figma.getNodeByIdAsync('291:41613'),rev=await figma.getNodeByIdAsync('291:41607');
for(const c of lib.children.filter(n=>n.type==='COMPONENT'&&n.name.startsWith('Casual/Card/'))){
const t=c.children.find(n=>n.name==='Rank');t.x=18;t.y=30;t.resize(58,49);t.fontSize=48;t.lineHeight={unit:'PIXELS',value:49};t.textAutoResize='NONE';t.textAlignHorizontal='RIGHT';t.textAlignVertical='CENTER';
const suits=c.children.filter(n=>n.name.startsWith('Suit/'));suits[0].rescale(25/suits[0].width);suits[0].x=7;suits[0].y=6;suits[1].visible=false;
for(const n of c.children.filter(n=>n.name==='Royal corner accent')){n.x=43;n.resize(23,2);n.y=9;if(c.children.filter(a=>a.name==='Royal corner accent').indexOf(n)===1)n.visible=false;}
mut.push(c.id,...c.findAll(()=>true).map(n=>n.id));
}
for(const ins of rev.findAllWithCriteria({types:['INSTANCE']})){if(!ins.name.startsWith('Casual/Card/'))continue;const t=ins.findOne(n=>n.type==='TEXT'&&n.name==='Rank');if(t){t.fontSize=(t.characters==='10'?44:48)*(ins.width/80);mut.push(t.id);}}
for(const t of rev.children.filter(n=>n.type==='TEXT')){if(t.characters==='SỐ Ở TRUNG TÂM'){t.characters='CHẤT TRÊN · HẠNG DƯỚI';t.fontSize=18;mut.push(t.id);}if(t.characters.startsWith('SUIT MERGE /')){t.characters='SUIT MERGE / CASUAL v7';mut.push(t.id);}}
function rect(par,name,x,y,w,h,col,r=0){const n=figma.createRectangle();par.appendChild(n);made.push(n.id);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.cornerRadius=r;n.fills=[typeof col==='string'?fill(col):col];return n}
function text(par,str,x,y,w,size,col){const n=figma.createText();par.appendChild(n);made.push(n.id);n.fontName={family:'Baloo 2',style:'ExtraBold'};n.characters=str;n.fontSize=size;n.resize(w,n.height);n.x=x;n.y=y;n.textAlignHorizontal='CENTER';n.fills=[fill(col)];return n}
const paths={
Play:'M 17 9 Q 14 7 14 12 L 14 38 Q 14 43 18 40 L 39 27 Q 43 25 39 22 Z',
Pause:'M 12 10 L 20 10 L 20 40 L 12 40 Z M 30 10 L 38 10 L 38 40 L 30 40 Z',
Undo:'M 16 16 L 16 6 L 3 21 L 17 33 L 17 23 C 39 17 42 37 30 43 C 52 44 53 6 16 16 Z',
Swap:'M 7 12 L 33 12 L 33 5 L 47 18 L 33 30 L 33 23 L 7 23 Z M 43 31 L 17 31 L 17 24 L 3 37 L 17 49 L 17 42 L 43 42 Z',
Upgrade:'M 10 40 L 20 40 L 20 23 L 12 23 L 25 8 L 38 23 L 30 23 L 30 40 L 40 40 L 40 46 L 10 46 Z',
Home:'M 3 24 L 25 5 L 47 24 L 41 24 L 41 44 L 29 44 L 29 30 L 21 30 L 21 44 L 9 44 L 9 24 Z',
Sound:'M 5 19 L 15 19 L 28 8 L 28 42 L 15 31 L 5 31 Z M 34 14 C 45 17 45 33 34 36 L 34 30 C 39 27 39 23 34 20 Z',
Settings:'M 20 4 L 30 4 L 32 11 L 38 14 L 45 12 L 50 22 L 44 27 L 43 33 L 46 39 L 38 46 L 31 42 L 25 43 L 20 49 L 10 44 L 11 36 L 7 31 L 1 29 L 2 18 L 10 16 L 14 11 L 14 5 Z M 25 17 C 14 17 14 34 25 34 C 36 34 36 17 25 17 Z'
};
const icons={};
for(const [i,[name,path]] of Object.entries(paths).entries()){
const existing=lib.children.find(n=>n.name==='Casual/Icon/'+name);if(existing){icons[name]=existing;continue;}
const c=figma.createComponent();lib.appendChild(c);made.push(c.id);c.name='Casual/Icon/'+name;c.resize(50,54);c.x=30+i*120;c.y=350;c.fills=[];
for(const [layer,col,dy] of [['Shadow','795398',3],['Face','FFF7D4',0]]){const v=figma.createVector();c.appendChild(v);made.push(v.id);v.name=layer;v.vectorPaths=[{windingRule:'EVENODD',data:path}];v.fills=[fill(col)];v.y+=dy;}
c.description='Editable dimensional casual icon, cream face and purple depth.';icons[name]=c;
}
for(const b of rev.findAll(n=>n.type==='FRAME'&&n.name.startsWith('Button /'))){
const primary=b.name.includes('TIẾP TỤC');const face=b.children.find(n=>n.name==='Face'),depth=b.children.find(n=>n.name==='Depth'),high=b.children.find(n=>n.name==='Top highlight');depth.y=8;depth.resize(b.width,55);depth.fills=[fill(primary?'156C45':'5D2384')];face.fills=[grad(primary?'98EF58':'C77BF3',primary?'36BC57':'8D40C6')];face.strokes=[fill(primary?'DFFF9F':'E4B6FF')];face.strokeWeight=2.5;
high.fills=[fill(primary?'C8FF8C':'E6B8FF')];high.resize(b.width-30,4);high.x=15;
const t=b.children.find(n=>n.type==='TEXT');if(primary){t.fontSize=27;t.x=35;t.resize(b.width-88,t.height);t.y=12;const icon=icons.Play.createInstance();b.appendChild(icon);icon.rescale(.52);icon.x=b.width-55;icon.y=13;made.push(icon.id,...icon.findAll(()=>true).map(n=>n.id));}
else{t.visible=false;const name=b.name.includes('UP')?'Upgrade':b.name.includes('ĐỔI')?'Swap':'Undo';const icon=icons[name].createInstance();b.appendChild(icon);icon.rescale(.76);icon.x=(b.width-icon.width)/2;icon.y=6;made.push(icon.id,...icon.findAll(()=>true).map(n=>n.id));text(b,name==='Upgrade'?'TĂNG HẠNG':name==='Swap'?'ĐỔI BÀI':'HOÀN TÁC',0,70,b.width,13,'F4DAFF');b.clipsContent=false;}
mut.push(b.id,...b.findAll(()=>true).map(n=>n.id));
}
rev.resize(1490,1650);
text(rev,'04 / ICON GIAO DIỆN',40,1285,1400,21,'FFDA72');
for(const [i,[name,comp]] of Object.entries(icons).entries()){
const x=50+i*174;rect(rev,'Icon well / '+name,x,1350,120,100,grad('A85DDD','71309F'),22);const n=comp.createInstance();rev.appendChild(n);n.x=x+35;n.y=1370;made.push(n.id,...n.findAll(()=>true).map(n=>n.id));text(rev,name,x-10,1465,140,16,'D8BFE6');
}
const footer=rev.children.find(n=>n.type==='TEXT'&&n.characters.startsWith('Bản mẫu'));footer.y=1560;mut.push(footer.id);
figma.viewport.scrollAndZoomIntoView([rev]);
return {review:rev.id,createdNodeIds:made,mutatedNodeIds:mut,iconCount:Object.keys(icons).length};
