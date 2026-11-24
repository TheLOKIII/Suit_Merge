const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);await figma.loadFontAsync({family:'Baloo 2',style:'ExtraBold'});
const made=[],mut=[],removed=[];const rgb=h=>({r:parseInt(h.slice(0,2),16)/255,g:parseInt(h.slice(2,4),16)/255,b:parseInt(h.slice(4,6),16)/255});
function plate(par,name,x,y,w,h){const n=figma.createRectangle();par.insertChild(0,n);made.push(n.id);n.name=name;n.x=x;n.y=y;n.resize(w,h);n.cornerRadius=16;n.fills=[{type:'SOLID',color:rgb('43204F'),opacity:.95}];n.strokes=[{type:'SOLID',color:rgb('966D9D')}];n.strokeWeight=1;return n}
for(const id of ['291:41704','291:41945','316:40172']){
const screen=await figma.getNodeByIdAsync(id);const hud=screen.children.find(n=>n.name.startsWith('HUD /'));
const endless=id==='316:40172';
for(const n of [...hud.children].filter(n=>['Header glass','Divider','MỤC TIÊU MÀN','ENDLESS','CHƠI ĐỂ VƯỢT KỶ LỤC'].includes(n.name))){removed.push(n.id);n.remove();}
const pause=hud.children.find(n=>n.name==='Pause / secondary');screen.appendChild(pause);pause.x=428;pause.y=39;if(id==='291:41945')screen.insertChild(screen.children.findIndex(n=>n.name==='Dimmed board'),pause);mut.push(pause.id);
plate(hud,'Level badge',0,15,112,59);plate(hud,'Score capsule',124,7,245,75);
const level=hud.children.find(n=>n.type==='TEXT'&&n.characters===(endless?'VÔ TẬN':'MÀN'));
const value=hud.children.find(n=>n.type==='TEXT'&&n.characters==='09');
level.x=0;level.y=endless?35:24;level.resize(112,level.height);level.textAlignHorizontal='CENTER';level.fontSize=endless?16:11;mut.push(level.id);
if(value){value.x=0;value.y=40;value.resize(112,value.height);value.textAlignHorizontal='CENTER';value.fontSize=25;mut.push(value.id);}
const scoreLabel=hud.children.find(n=>n.type==='TEXT'&&n.characters==='ĐIỂM');scoreLabel.x=142;scoreLabel.y=17;mut.push(scoreLabel.id);
const score=hud.children.find(n=>n.type==='TEXT'&&n.characters==='1.450');score.x=142;score.y=34;score.fontSize=35;mut.push(score.id);
if(!endless){
const tray=hud.children.find(n=>n.name==='Goal tray');tray.y=119;tray.resize(452,91);mut.push(tray.id);
const label=hud.children.find(n=>n.type==='TEXT'&&n.characters==='ĐẠT 2.800 ĐIỂM');label.characters='ĐIỂM MỤC TIÊU';mut.push(label.id);
}else{
const num=hud.children.find(n=>n.type==='TEXT'&&n.characters==='1.450 / 2.800');num.characters='Tiến độ vượt kỷ lục';num.y=174;mut.push(num.id);
}
hud.name='Thông tin màn & mục tiêu';mut.push(hud.id);
}
return {createdNodeIds:made,mutatedNodeIds:mut,removedNodeIds:removed};
