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

const extra={};for(const [k,v]of Object.entries({"logoFrame":{"id":"329:40837","slot":"329:40838"},"defeatHeader":{"id":"329:40840","slot":"329:40841"}}))extra[k]=await figma.getNodeByIdAsync(v.id);
const screenIds={"10":"324:40919","11":"324:40939","12":"324:40959","13":"324:40982","14":"324:40996","15":"324:41014","16":"324:41027","17":"324:41040","18":"324:41054","01":"324:40359","02":"324:40398","03":"324:40442","04":"324:40495","05":"324:40559","06":"324:40595","07":"324:40723","08":"324:40802","09":"324:40896"};
const popupIds={"19":"327:40595","20":"327:40621","21":"327:40637","22":"327:40655","23":"327:40673","24":"327:40691","25":"327:40728","26":"327:40764","27":"327:40784","28":"327:40813","29":"327:40831","30":"327:40849","31":"327:40867","32":"327:40909","33":"327:40943","34":"327:40977","35":"327:41011","36":"327:41045","37":"327:41079","38":"327:41117","39":"327:41129","40":"327:41141","41":"327:41153","42":"327:41165","43":"327:41177","44":"327:41189","45":"327:41228"};
for(const id of Object.values(screenIds)){const s=await figma.getNodeByIdAsync(id);
for(const b of s.findAll(n=>n.type==='FRAME'&&n.name.startsWith('Button /'))){const t=b.children.find(n=>n.type==='TEXT');if(t&&b.width<190){t.fontSize=b.width<130?14:17;t.textAutoResize='HEIGHT';changed.push(t.id);}}
}
for(const key of ['01','02']){const s=await figma.getNodeByIdAsync(screenIds[key]);const plaque=s.children.find(n=>n.name==='Logo plaque');const y=key==='01'?310:190;
for(const n of [...s.children].filter(n=>n===plaque||(n.type==='TEXT'&&['SUIT','MERGE'].includes(n.characters)))){n.remove();}
const logo=box(s,'Illustrated logo',40,y-65,420,230,null);logo.fills=extra.logoFrame.children[0].fills;
const title=label(s,'SUIT MERGE',70,y+75,360,36,'ivory','CENTER');title.effects=[{type:'DROP_SHADOW',color:{...rgb('582070'),a:1},offset:{x:0,y:3},radius:0,spread:0,visible:true,blendMode:'NORMAL'}];
}
for(const [key,kind]of [['21','defeat'],['22','defeat'],['23','victory'],['30','victory']]){const s=await figma.getNodeByIdAsync(popupIds[key]);for(const n of s.children.filter(n=>n.type==='INSTANCE'&&n.name.startsWith('Production/Art/'))){n.visible=false;changed.push(n.id);}
const img=box(s,'Result header / '+kind,20,175,460,230,null);img.fills=kind==='victory'?victoryFill:extra.defeatHeader.children[0].fills;
const title=s.children.find(n=>n.type==='TEXT'&&['HẾT BÀI','KẾT THÚC VÁN','KỶ LỤC MỚI!','HOÀN THÀNH!'].includes(n.characters));if(title){title.x=70;title.y=327;title.resize(360,title.height);title.fontSize=27;title.fills=[paint('ivory')];title.effects=[{type:'DROP_SHADOW',color:{...rgb('542369'),a:1},offset:{x:0,y:2},radius:0,spread:0,visible:true,blendMode:'NORMAL'}];changed.push(title.id);}
}
const accepted=await figma.getNodeByIdAsync('291:41704');const win=await figma.getNodeByIdAsync('291:41945');const endless=(await figma.getNodeByIdAsync('316:40169')).children.find(n=>n.type==='FRAME');
for(const s of [accepted,win,endless]){
const old=s.children.find(n=>n.name==='Power-up controls / visual sample');if(old)old.remove();
const bar=fr(s,'Booster bar / correct four',34,962,432,100);if(s===win)s.insertChild(s.children.findIndex(n=>n.name==='Dimmed board'),bar);
for(const [j,name]of ['Undo','Swap','Hammer','Joker'].entries()){inst(boosterMasters[name+'_'+(name==='Undo'?'Available':'Locked')],bar,j*110,0,102);label(bar,['HOÀN TÁC','ĐỔI NEXT','BÚA','JOKER'][j],j*110,86,102,11,'ivory','CENTER');}
}
const setting=await figma.getNodeByIdAsync(screenIds['05']);for(const n of setting.children.filter(n=>n.type==='TEXT'&&n.characters==='Rung phản hồi')){n.characters='Ngôn ngữ';changed.push(n.id);}const oldLang=setting.children.find(n=>n.name==='Language');if(oldLang){oldLang.visible=false;changed.push(oldLang.id);}for(const n of setting.children.filter(n=>n.type==='TEXT'&&n.y===600)){n.visible=false;changed.push(n.id);}
return {createdNodeIds:made,mutatedNodeIds:changed};
