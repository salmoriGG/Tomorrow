module.exports=function(verts,tris,center,span){
 const side=192,n=verts.length,scale=(side-4)/(span*1.74),base=side/2;
 const x=new Float32Array(n),y=x.slice(),z=x.slice(),blocked=x.slice(),weight=x.slice(),depth=new Float32Array(side*side);
 for(let j=0;j<16;j++){
  const az=j*2.39996323,b=(j+.5)/8-1,c=Math.sqrt(1-b*b),u=Math.cos(az),v=Math.sin(az);
  depth.fill(-1e6);
  for(let i=0;i<n;i++){
   let p=verts[i][0],a=(p.x-center.x)*scale,d=(p.y-center.y)*scale,e=(p.z-center.z)*scale;
   x[i]=base+a*v-e*u;y[i]=base+d*c-(a*u+e*v)*b;z[i]=d*b+(a*u+e*v)*c;
  }
  for(let i=0;i<tris.length;i+=3){
   let a=tris[i],d=tris[i+1],e=tris[i+2],ax=x[a],ay=y[a],dx=x[d]-ax,dy=y[d]-ay,ex=x[e]-ax,ey=y[e]-ay,det=dx*ey-ex*dy;
   if(Math.abs(det)<.0001)continue;
   let left=Math.ceil(Math.min(ax,x[d],x[e])),right=Math.max(ax,x[d],x[e]),top=Math.ceil(Math.min(ay,y[d],y[e])),bottom=Math.max(ay,y[d],y[e]);
   for(let r=top;r<=bottom;r++)for(let col=left;col<=right;col++){
    const f=((col-ax)*ey-(r-ay)*ex)/det,g=((r-ay)*dx-(col-ax)*dy)/det;
    if(f<0||g<0||f+g>1)continue;
    let at=r*side+col;depth[at]=Math.max(depth[at],z[a]+f*(z[d]-z[a])+g*(z[e]-z[a]));
   }
  }
  for(let i=0;i<n;i++){
   let normal=verts[i][1],dot=b*normal.y+c*(normal.x*u+normal.z*v);
   if(dot<=.12)continue;
   let delta=depth[Math.round(x[i])+side*Math.round(y[i])]-z[i];
   weight[i]+=dot;
   if(delta*dot>.87)blocked[i]+=dot/(1+.023*delta);
  }
 }
 for(let i=0;i<n;i++){
  const [p,,color]=verts[i],f=1-.36*blocked[i]/Math.max(.01,weight[i]);
  let a=p.x/span,b=p.y/span,c=p.z/span;
  let wear=.016*Math.sin(143*a+241*c+33*b)+.026*Math.sin(39*b+11*a)*Math.cos(47*c-19*a);
  let ink=0;
  for(let s of [16,8,0])ink|=Math.min(255,Math.round(((color>>s)&255)*(f+wear)))<<s;
  verts[i][2]=ink;
 }
};
