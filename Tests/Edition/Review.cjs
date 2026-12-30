const fs=require('fs'),dir='Tomorrow/Assets/Resources/Props/',out='UnityData/Temp/Edition/';
const names=process.argv.length>2?process.argv.slice(2):fs.readdirSync(dir).filter(n=>n.endsWith('.bytes')).map(n=>n.slice(0,-6));
const cols=names.length>80?14:Math.min(6,names.length),cell=names.length>80?236:426,rows=Math.ceil(names.length/cols),W=cols*cell,H=rows*cell;
const img=Buffer.alloc(W*H*3),depth=new Float32Array(W*H).fill(-1000);
for(let i=0;i<depth.length;i++){let c=47+Math.floor((i/W%cell)/cell*23);img[i*3]=c;img[i*3+1]=c+6;img[i*3+2]=c+9}
for(const [i,key] of names.entries()){
 const b=fs.readFileSync(dir+key+'.bytes'),N=b.readInt32LE(),M=b.readInt32LE(4),v=new Float32Array(N*6);
 const a=(+process.env.ANGLE||-28)*Math.PI/180,d=(+process.env.ELEV||26)*Math.PI/180,c=Math.cos(a),s=Math.sin(a),e=Math.cos(d),f=Math.sin(d);
 let l=10,r=-10,t=10,bt=-10;
 for(let j=0;j<N;j++){
 let k=j*16+8,x=b.readInt16LE(k)/30000,y=b.readInt16LE(k+2)/30000,z=-b.readInt16LE(k+4)/30000,X=x*c-z*s,Y=f*(x*s+z*c)-e*y,Z=y*f+e*(x*s+z*c);
 l=Math.min(l,X);r=Math.max(r,X);t=Math.min(t,Y);bt=Math.max(bt,Y);
 let u=b.readInt16LE(k+6)/30000,w=b.readInt16LE(k+8)/30000,h=-b.readInt16LE(k+10)/30000,shade=.49+.63*Math.max(0,u*.24+w*.86+h*.45)+.35*Math.max(0,-u*.87+w*.29-h*.36),shine=(b[k+15]==6?73:32)*Math.pow(Math.max(0,-.14*u+.689*w+.708*h),14);
 v.set([X,Y,Z,...[14,13,12].map(ch=>Math.min(255,b[k+ch]*shade+shine))],j*6)
 }
 let scale=cell*.754/Math.max(r-l,bt-t);
 for(let k=0;k<v.length;k+=6){v[k]=(v[k]-(l+r)*.5)*scale+(i%cols+.5)*cell;v[k+1]=(v[k+1]-(t+bt)*.5)*scale+(Math.floor(i/cols)+.449)*cell}
 for(let k=8+N*16;k<b.length;k+=12){let p=b.readInt32LE(k)*6,q=b.readInt32LE(k+4)*6,m=b.readInt32LE(k+8)*6,ax=v[p],ay=v[p+1],bx=v[q],by=v[q+1],cx=v[m],cy=v[m+1],D=(by-cy)*(ax-cx)+(cx-bx)*(ay-cy);if(D<=.00001)continue;
 for(let y=Math.ceil(Math.min(ay,by,cy));y<=Math.max(ay,by,cy);y++)for(let x=Math.ceil(Math.min(ax,bx,cx));x<=Math.max(ax,bx,cx);x++){
 const u=((by-cy)*(x-cx)+(cx-bx)*(y-cy))/D,w=((cy-ay)*(x-cx)+(ax-cx)*(y-cy))/D,h=1-u-w;if(u<0||w<0||h<0)continue;let z=u*v[p+2]+w*v[q+2]+h*v[m+2],b=y*W+x;if(z<depth[b])continue;depth[b]=z;for(let n=0;n<3;n++)img[b*3+n]=u*v[p+3+n]+w*v[q+3+n]+h*v[m+3+n];
 }
 }
}
fs.writeFileSync(out+'sheet.ppm',Buffer.concat([Buffer.from('P6\n'+W+' '+H+'\n255\n'),img]));
require('child_process').execFileSync('python',['-c',`from PIL import Image,ImageDraw,ImageFont
im=Image.open('${out}sheet.ppm').resize((${W/2},${H/2}),Image.Resampling.LANCZOS)
d=ImageDraw.Draw(im)
f=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',13)
for i,n in enumerate(${JSON.stringify(names)}): d.text(((i%${cols}+.5)*${cell/2},(i//${cols}+.922)*${cell/2}),n,fill='white',font=f,anchor='mm')
im.save('${out}sheet.png')`]);
