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
