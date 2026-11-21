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

const assetMasters={};for(const [key,value]of Object.entries({"hammer":{"id":"323:40277","slot":"323:40278"},"joker":{"id":"323:40280","slot":"323:40281"},"stone3Final":{"id":"323:40283","slot":"323:40284"},"stone2Final":{"id":"323:40286","slot":"323:40287"},"stone1Final":{"id":"323:40289","slot":"323:40290"},"ice2":{"id":"323:40292","slot":"323:40293"},"ice1":{"id":"323:40295","slot":"323:40296"},"bomb":{"id":"323:40298","slot":"323:40299"},"backWarm":{"id":"323:40301","slot":"323:40302"},"backCool":{"id":"323:40304","slot":"323:40305"},"chest":{"id":"323:40307","slot":"323:40308"},"coin":{"id":"323:40310","slot":"323:40311"},"collection":{"id":"323:40313","slot":"323:40314"},"shop":{"id":"323:40316","slot":"323:40317"},"lock":{"id":"323:40319","slot":"323:40320"},"close":{"id":"323:40322","slot":"323:40323"},"music":{"id":"323:40325","slot":"323:40326"},"swapPieces":{"id":"323:40328","slot":"323:40329"},"inkBackground":{"id":"323:40331","slot":"323:40332"},"neonBackground":{"id":"323:40334","slot":"323:40335"}}))assetMasters[key]=await figma.getNodeByIdAsync(value.id);
const boosterMasters={};for(const [key,id]of Object.entries({"Undo_Available":"323:40339","Undo_Pressed":"323:40349","Undo_Selected":"323:40359","Undo_Empty":"323:40369","Undo_Locked":"323:40379","Undo_Invalid":"323:40389","Undo_Using":"323:40399","Undo_Cancel":"323:40409","Swap_Available":"323:40421","Swap_Pressed":"323:40429","Swap_Selected":"323:40437","Swap_Empty":"323:40445","Swap_Locked":"323:40453","Swap_Invalid":"323:40461","Swap_Using":"323:40469","Swap_Cancel":"323:40477","Hammer_Available":"323:40487","Hammer_Pressed":"323:40495","Hammer_Selected":"323:40503","Hammer_Empty":"323:40511","Hammer_Locked":"323:40519","Hammer_Invalid":"323:40527","Hammer_Using":"323:40535","Hammer_Cancel":"323:40543","Joker_Available":"323:40553","Joker_Pressed":"323:40561","Joker_Selected":"323:40569","Joker_Empty":"323:40577","Joker_Locked":"323:40585","Joker_Invalid":"323:40593","Joker_Using":"323:40601","Joker_Cancel":"323:40609"}))boosterMasters[key]=await figma.getNodeByIdAsync(id);
const blockerMasters={};for(const [key,id]of Object.entries({"Stone3":"323:40619","Stone2":"323:40623","Stone1":"323:40627","FaceDownWarm":"323:40631","FaceDownCool":"323:40635","Ice2":"323:40639","Ice1":"323:40651","BombSafe":"323:40663","BombDanger":"323:40676","SigilH":"323:40689","SigilD":"323:40695","SigilC":"323:40701","SigilS":"323:40707"}))blockerMasters[key]=await figma.getNodeByIdAsync(id);

const root=fr(p,'07 · GAMEPLAY / Popups & Tutorials',3500,9400,3500,6500,'bg');label(root,'GAMEPLAY · POPUP · TUTORIAL',40,25,3300,34);label(root,'Mỗi popup minh họa đúng tình huống. Bốn booster: Undo60 · Swap80 · Hammer120 · Joker150.',40,80,3300,18,'muted');
const screens={};
function sc(key,title,i){const s=fr(root,key+' / '+title,40+(i%6)*570,150+Math.floor(i/6)*1230,500,1080);s.fills=bg;s.cornerRadius=24;s.clipsContent=true;label(root,key+' · '+title,s.x,s.y-30,500,18,'gold');screens[key]=s;return s}
function popup(s,title,body,primary,secondary,artKey){const dim=box(s,'Backdrop dim',0,0,500,1080,'191025',24);dim.opacity=.65;panel(s,'Popup body',35,335,430,475,true);if(artKey)art(artKey,s,165,180,170);label(s,title,55,380,390,31,'panel','CENTER');label(s,body,65,445,370,21,'panel2','CENTER',true);button(s,primary,70,635,360);if(secondary)button(s,secondary,70,715,360,'purple');return s}
let s=sc('19','Pause',0);popup(s,'TẠM DỪNG','Bàn chơi được giữ nguyên.','TIẾP TỤC','CÀI ĐẶT');button(s,'CHƠI LẠI',70,840,360,'purple');button(s,'VỀ HOME',70,925,360,'purple');
s=sc('20','Xác nhận bỏ ván',1);popup(s,'RỜI VÁN CHƠI?','Tiến độ của ván đang chơi sẽ mất.','Ở LẠI','RỜI VÁN');
s=sc('21','Thua · Hết bài',2);popup(s,'HẾT BÀI','Bạn đã dùng hết deck.\nMục tiêu còn thiếu: tạo một lá 9.','CHƠI LẠI','CHỌN MÀN','backCool');
s=sc('22','Endless · Game over',3);popup(s,'KẾT THÚC VÁN','Không còn ô để đặt bài.\nĐiểm: 2.800 · Kỷ lục: 3.450','CHƠI LẠI','VỀ HOME','backWarm');
s=sc('23','Kỷ lục mới',4);popup(s,'KỶ LỤC MỚI!','4.250 ĐIỂM\nBạn vừa vượt thành tích trước.','CHƠI TIẾP','VỀ HOME','chest');
s=sc('24','Khối đôi hết chỗ',5);popup(s,'KHỐI ĐÔI HẾT CHỖ','Không còn hai ô trống kề nhau.\nĐổi Next đơn hoặc dùng búa nếu hợp lệ.','ĐỔI VỚI NEXT','DÙNG HAMMER');card(s,'S','8',155,210,85);card(s,'H','8',245,210,85);button(s,'BỎ CUỘC',70,855,360,'purple');
s=sc('25','Không có lối cứu',6);popup(s,'KHÔNG CÒN CHỖ','Next đang là khối đôi.\nPhá một ô cũng không tạo được cặp trống.','CHƠI LẠI','VỀ HOME');card(s,'C','J',155,210,85);card(s,'D','J',245,210,85);
s=sc('26','Booster hết lượt',7);popup(s,'MUA THÊM UNDO?','Hoàn tác cả lượt trước.\nGiá: 60 coin','MUA 60 COIN','ĐỂ SAU');inst(masters['Casual/Icon/Undo'],s,180,195,140);
s=sc('27','Booster bị chặn',8);popup(s,'CHƯA THỂ DÙNG JOKER','Joker chỉ dùng với lá đơn.\nHãy đặt khối đôi hiện tại trước.','ĐÃ HIỂU',null,'joker');card(s,'C','5',160,215,80);card(s,'S','5',245,215,80);
s=sc('28','Mở khóa booster',9);popup(s,'SWAP ĐÃ MỞ!','Màn 12 · Đổi nguyên Piece hiện tại\nvới Next, không tốn lượt.','THỬ NGAY','ĐỂ SAU','swapPieces');
s=sc('29','Thiếu coin mua booster',10);popup(s,'CHƯA ĐỦ COIN','Hammer giá 120 coin.\nBạn có 80 coin · còn thiếu 40.','QUAY LẠI','VỀ SHOP','coin');
s=sc('30','Thưởng Level',11);popup(s,'HOÀN THÀNH!','MÀN 09\n2.800 ĐIỂM · +20 COIN','MÀN TIẾP THEO','CHỌN MÀN','chest');
const tutorialData=[
['Ghép cùng hạng','Đặt lá 8 cạnh hai lá 8 để ghép.\nChất khác nhau vẫn ghép được.',null],
['Khối đôi','Chạm để xoay. Cần hai ô trống kề nhau.\nLá 1 xử lý trước, rồi đến lá 2.',null],
['Hiệu ứng Rô','Nhóm đồng chất Rô đã mở\nnhân ba điểm của lần ghép.',null],
['Hiệu ứng Chuồn','Nhóm đồng chất Chuồn tạo thêm\nmột lá cùng hạng mới ở ô trống.',null],
['Hiệu ứng Bích','Tác động vùng 3 × 3 quanh ô neo.\nÔ neo giữ lá vừa được tạo.',null],
['Hiệu ứng Cơ','Hạng mới tăng theo số lá trong nhóm.\nJoker được tính vào số lá.',null],
['Undo · L4','Hoàn tác cả lượt và hiệu ứng.\nKhông dùng sau lượt có bom nổ.',null],
['Swap · L12','Đổi Current với Next, đơn hoặc đôi.\nKhông tốn lượt, không giảm Bom.','swapPieces'],
['Hammer · L18','Phá đá, phá băng, lật lá úp hoặc xóa lá.\nKhông dùng lên Bom hay ô trống.','hammer'],
['Joker · L23','Đổi lá đơn đang cầm thành Joker.\nJoker không làm mất đồng chất.','joker'],
['Đá · L16','Merge kề gây 1 sát thương.\nBích gây 2. Hammer phá ngay.','stone3Final'],
['Lá úp · L21','Merge kề sẽ lật lá.\nLưng ấm: Cơ/Rô · lạnh: Chuồn/Bích.','backWarm'],
['Băng · L26','Merge kề làm mất một lớp.\nHết băng sẽ kiểm tra ghép ngay.','ice2'],
['Ô ấn · L31','Merge lẫn chất trên ấn nhận hiệu ứng ấn.\nNhóm đồng chất giữ nguyên ấn.',null],
['Bom · L41','Mỗi lượt giảm một, kể cả khối đôi.\nGhép Bom hoặc dùng Bích để gỡ.','bomb']
];
for(const [j,[title,body,key]]of tutorialData.entries()){const i=12+j;const s=sc(String(31+j),title,i);panel(s,'Tutorial',28,120,444,790,true);label(s,title.toUpperCase(),50,155,400,27,'panel','CENTER');if(key)art(key,s,150,240,200);else{card(s,'H','8',90,275,90);card(s,'D','8',200,275,90);card(s,'S','8',310,275,90);}label(s,body,50,500,400,22,'panel2','CENTER');if(j===0){card(s,'H','9',205,620,90);}if(j===6)inst(masters['Casual/Icon/Undo'],s,190,630,120);if(j===13)inst(blockerMasters.SigilD,s,195,620,110);button(s,'ĐÃ HIỂU',60,800,380);}
return {createdNodeIds:made,root:root.id,screens:Object.fromEntries(Object.entries(screens).map(([k,v])=>[k,v.id]))};
