module.exports=function(T,L,key,root){
 const pi=Math.PI,h=pi/2,metal=0x989d97,brass=0xba905b,black=0x2f393c;
 function put(o,x,y,z,rx=0,ry=0,rz=0,base=root){o.position.set(x,y,z);o.rotation.set(rx,ry,rz);base.add(o);return o}
 function band(x,y,z,r,d,c,rx=h,base=root){return put(new T.Mesh(new T.TorusGeometry(r,d,12,64),L.mat(c,{m:.67,r:.33})),x,y,z,rx,0,0,base)}
 function bar(c,x,y,z,w,b,d,ry=0,base=root){return put(L.box(w,b,d,c,{rough:0,seg:1,m:.53}),x,y,z,0,ry,0,base)}
 function stem(c,x,y,z,r,d,base=root){return put(new T.Mesh(new T.CylinderGeometry(r,r,d,12,1),L.mat(c,{m:.6})),x,y,z,0,0,0,base)}
 function radial(n,f){for(let j=0;j<n;j++){let t=2*pi*j/n;f(Math.cos(t),Math.sin(t),t,j)}}
 if(key==='bottle'){
 radial(48,(a,b)=>stem(0xd7d1b9,a*.0746,.866,b*.0746,.0028,.083));
 for(let j=0;j<3;j++)band(0,.054+.015*j,0,.22,.004,0x754726);
 for(let j=0;j<2;j++)band(0,.764+.025*j,0,.082,.007,brass);
 }
 if(key==='coin'){
 for(let c of root.children)c.rotation.set(c.geometry.type==='TorusGeometry'?h:0,0,0);
 radial(96,(a,b,t)=>bar(brass,.26*a,.05,.26*b,.005,.048,.006,-t));
 radial(40,(a,b)=>stem(0xd9bd80,.194*a,.08,.194*b,.005,.007));
 radial(12,(a,b,t)=>bar(0xbe9b64,.136*a,.082,.136*b,.066,.009,.009,-t+.28));
 band(0,.078,0,.178,.004,brass);
 }
 if(key==='gearMesh'){
 for(let s of [-1,1]){band(0,0,.052*s,.096,.013,metal,0);band(0,0,.051*s,.262,.008,metal,0);radial(10,(a,b,t)=>{let o=stem(black,.197*a,.197*b,.054*s,.032,.009);o.rotation.x=h;band(.197*a,.197*b,.059*s,.032,.004,metal,0)})}}
 if(key==='chipPack'){
 for(let s of [-1,1])for(let j=0;j<9;j++){let z=-.151+j*.038;put(L.tube([[s*.203,.057,z],[s*.229,.054,z],[s*.239,.017,z],[s*.259,.012,z]],.0045,brass,{seg:14,radial:8,rough:0,m:.77}),0,0,0)}
 for(let j=0;j<10;j++)for(let k=0;k<10;k++)stem(brass,(j-4.5)*.034,.004,(k-4.5)*.034,.006,.01);
 }
 if(key==='seedBag'){
 for(let j=0;j<3;j++)band(0,.725+j*.014,0,.182,.007,0x735535);
 for(let s of [-1,1])put(L.tube([[.115,.74,.148],[.151+s*.022,.795,.221],[.201+s*.054,.639,.27],[.208+s*.066,.539,.247]],.009,0x9c7648,{seg:30,rough:.0001}),0,0,0);
 }
 if(key==='card'){
 let o=root.children[0];for(let s of [-1,1]){bar(brass,.301*s,.02,0,.013,.003,.91,0,o);bar(brass,0,.02,s*.451,.61,.003,.012,0,o)}
 band(0,.022,0,.189,.008,brass,h,o);radial(18,(a,b,t)=>bar(0xe6b564,.126*a,.021,.126*b,.092,.006,.012,.511-t,o));
 }
 if(key==='pen'){
 root.children[1].position.y=.46;root.children[3].position.y=.46;
 for(let j=0;j<12;j++)band(0,.46,-.343+j*.013,.044,.003,metal,0);
 }
 if(key==='tent'){
 for(let s of [-1,1])for(let j of [-1,1]){put(L.tube([[0,.966,s*.611],[.325*j,.486,s*.608],[.654*j,.054,s*.611],[.822*j,.017,s*.73]],.009,0xbfb395,{seg:36}),0,0,0);stem(metal,.816*j,.042,s*.73,.014,.083)}
 }
 if(key==='gem'){
 root.clear();let levels=[[.002,0],[.285,.238],[.309,.254],[.31,.277],[.284,.309],[.221,.365],[.175,.394],[.002,.396]];
 let verts=[],colors=[0x78a9c1,0x99ced4,0xc1dde7,0x6dafc4];
 for(let i=0;i<levels.length-1;i++)for(let j=0;j<32;j++){
 const at=(a,b)=>{let [r,y]=levels[a],t=2*pi*(b+a%2*.5)/32;return [r*Math.cos(t),y,r*Math.sin(t)]};
 let geom=new T.BufferGeometry();verts=[...at(i,j),...at(i+1,j),...at(i,j+1),...at(i,j+1),...at(i+1,j),...at(i+1,j+1)];geom.setAttribute('position',new T.Float32BufferAttribute(verts,3));geom.computeVertexNormals();root.add(new T.Mesh(geom,L.mat(colors[(i+3*j)%4],{r:.13,m:.35,side:T.DoubleSide})))
 }
 band(0,.259,0,.308,.003,0xb6daea);band(0,.272,0,.309,.003,0x9db3c8);
 }
 if(key==='ingot'){
 root.clear();
 const g=new T.BoxGeometry(.82,.24,.4,52,24,32),p=g.attributes.position;
 const lo=new T.Vector3(-.389,-.099,-.179),hi=lo.clone().negate();
 for(let k=0;k<p.count;k++){
 let q=new T.Vector3().fromBufferAttribute(p,k),u=q.clone().clamp(lo,hi),n=q.clone().sub(u).normalize(),v=u.addScaledVector(n,.021);
 let f=.00063*Math.sin(q.x*144+q.z*76)+.00061*Math.cos(q.z*118-q.y*82);
 if(q.y>.117)f-=.0031*Math.exp(-(((q.x+.18)*6)**2+(q.z*12)**2));
 v.addScaledVector(n,f);p.setXYZ(k,v.x*(1-.51*v.y),v.y+.122,v.z*(1-.37*v.y));
 }
 g.computeVertexNormals();put(new T.Mesh(g,L.mat(metal,{r:.37,m:.82})),0,0,0);
 }
 if(key==='blister'){
 for(let j=0;j<2;j++)for(let k=0;k<18;k++){let z=(k-8.5)*.034;bar(0x858885,-.16+j*.32,.085+.2*z,z,.005,.006,.019)}
 for(let j=0;j<5;j++){
 let x=-.32+j%3*.32,z=-.15+Math.floor(j/3)*.3;
 let o=band(x,.092+z*.2,z,.124,.005,metal,h-.2);o.scale.x=.72;
 }
 }
 if(key==='phone'){
 for(let k=0;k<7;k++){let o=stem(black,.117+.012*k,.057,.476,.004,.01);o.rotation.x=h}
 bar(black,0,.057,.477,.083,.018,.009);bar(metal,.244,.059,-.261,.008,.021,.097);bar(metal,.244,.059,-.114,.008,.021,.097);
 }
 if(key==='boxPack'){
 let o=root.children[0];bar(0x735337,0,.287,0,.008,.005,.393,0,o);for(let s of [-1,1])bar(0xcdbb96,.271*s,.286,0,.049,.005,.398,0,o)
 }
};
