const p=await figma.getNodeByIdAsync('270:39744');await figma.setCurrentPageAsync(p);
const allText=p.findAllWithCriteria({types:['TEXT']});const fonts=new Map();for(const t of allText)for(const s of t.getStyledTextSegments(['fontName']))fonts.set(JSON.stringify(s.fontName),s.fontName);for(const f of fonts.values())await figma.loadFontAsync(f);
const ids=[],created=[];const touch=n=>{ids.push(n.id);return n};
const courts={"JH":"284:41165","QH":"284:41181","KH":"284:41198","JD":"284:41229","QD":"284:41245","KD":"284:41262","JC":"284:41293","QC":"284:41309","KC":"284:41326","JS":"284:41357","QS":"284:41373","KS":"284:41390"};
for(const instance of p.findAllWithCriteria({types:['INSTANCE']})){
if(!instance.name.startsWith('Velvet Night/Card/'))continue;
const rank=instance.findOne(n=>n.type==='TEXT'&&n.name==='Rank');if(!rank||!['J','Q','K'].includes(rank.characters))continue;
const suit=instance.name.split('/').pop();const key=rank.characters+suit;
if(courts[key]){const value=rank.characters;instance.swapComponent(await figma.getNodeByIdAsync(courts[key]));instance.name='Velvet Night/Card/'+suit;instance.findOne(n=>n.type==='TEXT'&&n.name==='Rank').characters=value;ids.push(instance.id,...instance.findAll(()=>true).map(n=>n.id));}
}
for(const id of ['270:39858','270:40107','284:41410']){
const screen=await figma.getNodeByIdAsync(id);const board=screen.children.find(n=>n.name==='Board / 5 × 5');if(board){touch(board).resize(444,464);const edge=board.children.find(n=>n.name==='Inner edge');if(edge)touch(edge).resize(434,454);for(const n of board.children){if(n.type==='INSTANCE'){const row=Math.round((n.y-12)/89);touch(n).y=12+row*89;}}}
for(const t of screen.children.filter(n=>n.type==='TEXT'&&n.characters.includes('KÉO ĐỂ GHÉP')))touch(t).y=727;
}
const popup=await figma.getNodeByIdAsync('284:41744');const content=popup.children.find(n=>n.name==='Victory content');touch(content).primaryAxisSizingMode='AUTO';content.clipsContent=false;
const trophy=touch(await figma.getNodeByIdAsync('284:41748'));trophy.name='ART / Trophy / transparent';
const hammer=touch(await figma.getNodeByIdAsync('284:41762'));hammer.name='ART / Hammer / transparent';
const booster=touch(await figma.getNodeByIdAsync('270:39840'));
for(const n of booster.children){if(n.type==='TEXT'){touch(n).visible=false;}}
const art=figma.createRectangle();booster.appendChild(art);created.push(art.id);art.name='Hammer / illustrated';art.resize(booster.width*.9,booster.height*.9);art.x=booster.width*.05;art.y=-booster.height*.04;art.fills=hammer.fills;
booster.clipsContent=false;booster.description='Búa Velvet Night — minh họa 2.5D riêng, nền trong suốt. Asset giao diện; chức năng booster chưa tích hợp gameplay.';
const review=await figma.getNodeByIdAsync('284:41148');
const inst=booster.createInstance();review.appendChild(inst);inst.x=1430;inst.y=980;created.push(inst.id,...inst.findAll(()=>true).map(n=>n.id));
const button=await figma.getNodeByIdAsync('284:41754');button.description='Nút vàng nổi. Trạng thái nhấn: mặt và chữ hạ 4px, bóng rút ngắn.';
const pressed=button.clone();review.appendChild(pressed);created.push(pressed.id,...pressed.findAll(()=>true).map(n=>n.id));pressed.name='Velvet Night/Button/Raised Pressed';pressed.x=48;pressed.y=1210;pressed.children.find(n=>n.name==='Face').y=4;const label=pressed.children.find(n=>n.type==='TEXT');label.y+=4;
const k=(time,value)=>({timelinePosition:time,value:{type:'FLOAT',value},easing:{type:'EASE_OUT'}});
popup.manualKeyframeTracks={OPACITY:{keyframes:[k(0,0),k(.18,1)]},SCALE_X:{keyframes:[k(0,.94),k(.28,1)]},SCALE_Y:{keyframes:[k(0,.94),k(.28,1)]}};
trophy.manualKeyframeTracks={OPACITY:{keyframes:[k(.12,0),k(.3,1)]},SCALE_X:{keyframes:[k(.12,.65),k(.42,1.06),k(.62,1)]},SCALE_Y:{keyframes:[k(.12,.65),k(.42,1.06),k(.62,1)]}};
content.manualKeyframeTracks={OPACITY:{keyframes:[k(.3,0),k(.55,1)]}};
ids.push(popup.id,content.id,trophy.id);
const footer=review.children.find(n=>n.type==='TEXT'&&n.characters.startsWith('Chữ, chất, khung'));
if(footer){touch(footer).characters='Chữ, chất, khung và nút là layer chỉnh sửa được. Cúp và búa: ảnh nền trong suốt.\nPopup có keyframe mở 0–620 ms trong Figma. Bản mẫu art, chưa tích hợp vào Unity.';}
figma.viewport.scrollAndZoomIntoView([review]);
return {createdNodeIds:created,mutatedNodeIds:ids,popupMotion:popup.manualKeyframeTracks,trophyMotion:trophy.manualKeyframeTracks,review:review.id,booster:booster.id,pressed:pressed.id};
