const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const base=path.resolve(__dirname,'../..');
const THREE=require(path.join(base,'Tools/Catalog/node_modules/three'));
const html=fs.readFileSync(process.argv[2],'utf8');
if(crypto.createHash('sha256').update(html).digest('hex')!=='c0e146d008eae9bab37a63e4c12380b4e4451ab5a7d83217a29d5ec9da61fd58')throw Error('Recheck source geometry before updating');
const cut=(a,b)=>html.slice(html.indexOf(a),html.indexOf(b));
let source=cut('const TAU =','function canvasTex(')+`function canvasTex(){return null} function labelPlane(){return G()} function labelSquare(){return G()} function carbonTex(){return null}`+cut('function bottle(','function place(');
source=source.replace('v: 1 }','v: .56 }').replaceAll('curveSeg ?? 5','curveSeg ?? 14').replaceAll('bevelSeg ?? 2','bevelSeg ?? 7').replace('rt, rb, h, seg, 2','rt, rb, h, Math.max(32,Math.ceil(seg*2.4)), 5').replace('pts, seg)','pts, Math.ceil(seg*4.2))').replace('o.radial ?? 7','o.radial ?? 16').replace('o.seg ?? 24','o.seg ?? 80');
source=source.replace('r, seg, Math.max(8, Math.round(seg * 0.75))','r, Math.max(48,seg*3), Math.max(28,seg*1.5)').replace('points.length * 5','points.length * 9').replaceAll('o.rough ?? 0.006','o.rough ?? 0.002');
source=source.replace('0.075, 0.22, 5, 12','0.075, 0.22, 18, 40').replace('0.18, 0, 0, 0, 0.25, 0.015','0.18, 0, 0, 0, 0, 0.004').replace('torus(0.086, 0.012','torus(0.075, 0.005').replace('Math.PI / 2, 0, 0.25, 0.02','Math.PI / 2, 0, 0, 0.001');
source=source.replace('IcosahedronGeometry(r, detail)','IcosahedronGeometry(r, Math.max(3,detail))');
const names=Array.from(cut('function bottle(','function place(').matchAll(/\n?  ?function (\w+)\(/g),m=>m[1]).filter(n=>!['k0','bottleSmall'].includes(n));
names.unshift('bottle');
const param={bottle:[0x986139,0xddd9cc],can:[0x4e8792],boxPack:[.8,.57,.39,0xb7925e],capsule:[0x973d31]};
const library=Function('THREE',source+'; return {reseed,mat,box,rbox,lathe,tube,'+names.join(',')+'}')(THREE);
const assets=path.resolve(__dirname,'../Assets/Resources');
const folder=process.argv[3]?path.resolve(process.argv[3]):path.join(assets,'Props');
fs.mkdirSync(folder,{recursive:true});
const market=fs.readFileSync(path.join(assets,'Market.txt'),'utf8').trim().split('\n').map(r=>r.split('\t')[3]);
const station=fs.readFileSync(path.join(assets,'../Unity/StationKit.cs'),'utf8');
const loose=Array.from(station.matchAll(/\.Loose\(([^,]+),/g),m=>Array.from(m[1].matchAll(/"(\w+)"/g),p=>p[1])).flat();
const required=[...new Set([...market.filter(n=>/^[a-z]/.test(n)),...loose])].sort();
if(market.length!==365||new Set(market).size!==365||!loose.includes('firstAid'))throw Error('Check catalog and station dependencies');
let faces=0;
for(const name of required){
  library.reseed(9183+names.indexOf(name));
  const revised=require('./FormKit.cjs')(THREE,library,name,true);
  const root=revised || (names.includes(name)?library[name](...(param[name]||[])):require('./FormKit.cjs')(THREE,library,name));
  if(name==='blister'){
    for(let j=0;j<5;j++){
      const tab=root.children[j*2+2],x=-.32+j%3*.32,z=-.15+Math.floor(j/3)*.3;
      tab.rotation.set(Math.PI/2,0,0);tab.scale.setScalar(.62);
      tab.position.set(x,.139+z*.2,z-.1116);
      root.children[j*2+1].position.set(x,.093+z*.2,z);
    }
  }
  if(!revised)require('./FinishForms.cjs')(THREE,library,name,root);
  root.updateMatrixWorld(true);
  const verts=[],tris=[],index=new Map(),bounds=new THREE.Box3();
  root.traverse(obj=>{
    if(!obj.isMesh||obj.material.isMeshBasicMaterial||obj.geometry.type==='PlaneGeometry')return;
    const geo=obj.geometry.clone().applyMatrix4(obj.matrixWorld),p=geo.attributes.position,n=geo.attributes.normal;
    const color=obj.material.color.getHex();
    const textile=/^(jacket|shirt|vest|parka|pants|folded|tent|backpack|sack|cap|brace|sneaker|sofa|boot)$/;
    const tag=obj.material.metalness>.38?6:textile.test(name)?21:color===0x926443?20:obj.material.roughness>.65?7:5;
    const ids=[];
    for(let i=0;i<p.count;i++){
      const a=new THREE.Vector3().fromBufferAttribute(p,i),b=new THREE.Vector3().fromBufferAttribute(n,i).normalize();
      if(!Number.isFinite(a.length()+b.length()))throw Error(name);
      bounds.expandByPoint(a);
      const key=[...a,...b,color,tag].map(x=>Math.round(x*1e5)).join('/');
      if(!index.has(key)){index.set(key,verts.length);verts.push([a,b,color,tag])}
      ids.push(index.get(key));
    }
    const idx=geo.index?.array||ids.map((_,i)=>i);
    for(let i=0;i<idx.length;i+=3){
      const a=ids[idx[i]],b=ids[idx[i+1]],c=ids[idx[i+2]];
      if(a===b||a===c||b===c)continue;
      tris.push(a,c,b);
      if(obj.material.side===THREE.DoubleSide)tris.push(a,b,c);
    }
  });
  if(!verts.length||!tris.length)throw Error(name);
  const center=bounds.getCenter(new THREE.Vector3()),size=bounds.getSize(new THREE.Vector3());
  require('./ContactBake.cjs')(verts,tris,center,Math.max(...size));
  center.y=bounds.min.y;
  const out=Buffer.alloc(8+verts.length*16+tris.length*4);
  let off=0;function int(v){out.writeUInt32LE(v>>>0,off);off+=4}
  int(verts.length);int(tris.length);
  for(const [a,b,c,t] of verts){
    a.sub(center).divideScalar(Math.max(...size));
    for(const f of [a.x,a.y,-a.z,b.x,b.y,-b.z]){out.writeInt16LE(Math.round(f*30000),off);off+=2}
    int(c|(t<<24));
  }
  tris.forEach(int);faces+=tris.length/3;
  fs.writeFileSync(path.join(folder,name+'.bytes'),out);
}
console.log(required.length,faces);
