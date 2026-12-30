module.exports=function(k){
 const {T,L,group,metal,iron,black,brass,glass,add,box,rod,oval,pi,h}=k;
 function coat(c){return L.mat(c,{m:c===metal||c===brass?.78:c===iron?.51:.06,r:c===glass?.14:c===black?.78:.48})}
 function turn(c,x,y,z,points,axis='y',n=64){
  const path=points.map(([r,v])=>new T.Vector2(r,v));
  let o=new T.Mesh(new T.LatheGeometry(path,n),coat(c));
  return add(o,x,y,z,axis==='z'?h:0,0,axis==='x'?-h:0)
 }
 function plate(c,xy,z,d,b=.006){
  let path=new T.Shape(xy.map(([x,y])=>new T.Vector2(x,y)));
  let g=new T.ExtrudeGeometry(path,{depth:d,bevelThickness:b,bevelSize:b,bevelSegments:4,bevelEnabled:b>0});
  return add(new T.Mesh(g,coat(c)),0,0,z-d*.5)
 }
 function loft(c,slices,n=40){
  let v=[],idx=[];
  for(let [x,y,ry,rz,z=0,p=1] of slices)for(let j=0;j<n;j++){
   let a=j*pi*2/n,f=t=>Math.sign(t)*Math.abs(t)**p;
   v.push(x,y+ry*f(Math.cos(a)),z+rz*f(Math.sin(a)))
  }
  for(let k=0;k<slices.length-1;k++)for(let j=0;j<n;j++){
   const a=k*n+j,b=k*n+(j+1)%n;idx.push(a,b,a+n,b,b+n,a+n)
  }
  for(let i=1,last=(slices.length-1)*n;i<n-1;i++)idx.push(0,i+1,i,last,last+i,last+i+1);
  const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(v,3));g.setIndex(idx);g.computeVertexNormals();return add(new T.Mesh(g,coat(c)),0,0,0)
 }
 function cluster(fn,x,y,z,rx=0,ry=0,rz=0){let start=group.children.length;fn();let o=new T.Group();o.add(...group.children.slice(start));return add(o,x,y,z,rx,ry,rz)}
 Object.assign(k,{turn,plate,loft,cluster,coat});
 for(let file of ['Bench','Curios','Essentials','WorkshopForms','HomeForms','Produce','Transit','Wardrobe','Everyday'])if(require('./'+file+'.cjs')(k))return group;
 return null;
};
