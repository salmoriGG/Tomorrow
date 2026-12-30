module.exports=function kit(T,L,name,revision=false){
 const group=new T.Group(),tau=Math.PI*2,pi=Math.PI,h=pi/2;
 const metal=0x9da6a3,iron=0x414c52,black=0x21272a,cream=0xe1dac4,brass=0xb38950,red=0x9f4832,green=0x536f61,blue=0x447488,wood=0x926443,tan=0xc19968,glass=0x25444c,orange=0xd08a39,white=0xe2e6dc;
 const vec=a=>new T.Vector3(...a);
 function add(obj,x,y,z,rx=0,ry=0,rz=0){obj.position.set(x,y,z);obj.rotation.set(rx,ry,rz);group.add(obj);return obj}
 function material(c){return L.mat(c,{m:c===metal||c===brass?.82:c===iron?.53:.09,r:c===glass?.15:c===black?.81:.49})}
 function box(c,x,y,z,w,d,b,r=.025,rz=0,rx=0,ry=0){let o=r?L.rbox(w,d,b,Math.min(r,w*.4,d*.4),c,{rough:.0006,bevel:Math.min(b*.16,r*.48),curveSeg:r>=.02?9:6,bevelSeg:r>=.02?5:4}):L.box(w,d,b,c,{rough:0,seg:1});o.material=material(c);return add(o,x,y,z,rx,ry,rz)}
 function oval(c,x,y,z,a,b,d,rz=0){let o=add(new T.Mesh(new T.SphereGeometry(1,48,32),material(c)),x,y,z,0,0,rz);o.scale.set(a,b,d);return o}
 function rod(c,a,b,r,s=r,n=28){let u=vec(a),v=vec(b),m=u.clone().lerp(v,.5);let o=add(new T.Mesh(new T.CylinderGeometry(s,r,u.distanceTo(v),n,2),material(c)),...m);o.quaternion.setFromUnitVectors(new T.Vector3(0,1,0),v.sub(u).normalize());return o}
 function can(c,x,y,z,r,d,s=r,n=64){return rod(c,[x,y-d/2,z],[x,y+d/2,z],r,s,n)}
 function ring(c,x,y,z,r,t,rx=0,ry=0,s=1){let o=add(new T.Mesh(new T.TorusGeometry(r,t,16,64),material(c)),x,y,z,rx,ry);o.scale.y=s;return o}
 function curl(c,r,...pts){return add(L.tube(pts,r,c,{radial:16,seg:56,rough:.0008,m:c===metal?.8:.13}),0,0,0)}
 function disk(c,x,y,z,r,t){return rod(c,[x,y,z-t/2],[x,y,z+t/2],r,r,48)}
 function circle(n,f){for(let j=0;j<n;j++)f(Math.cos(tau*j/n),Math.sin(tau*j/n),tau*j/n,j)}
 function screws(x,y,z,w,d){for(let i of [-1,1])for(let j of [-1,1]){let a=x+i*w/2,b=y+j*d/2;disk(metal,a,b,z,.014,.009);box(iron,a,b,z+.006,.019,.003,.002,0,i*.75+j)}}
 function grip(x,y,z,r,d){can(black,x,y,z,r,d);for(let i=0;i<14;i++)can(i===2?red:iron,x,y-d*.4+i*d*.063,z,r+.004,.009)}
 function wheel(x,y,z,r){ring(black,x,y,z,.79*r,.2*r);disk(iron,x,y,z,r*.62,r*.27);ring(metal,x,y,z,r*.55,r*.047);disk(brass,x,y,z,r*.17,r*.45);circle(8,(a,b,t)=>{box(metal,x+a*r*.36,y+b*r*.36,z+Math.sign(z)*r*.148,r*.37,r*.075,r*.04,0,t);disk(cream,x+a*r*.21,y+b*r*.21,z+Math.sign(z)*r*.17,r*.036,.015)});circle(36,(a,b,t)=>box(iron,x+a*r*.99,y+b*r*.99,z,r*.024,r*.062,r*.17,0,t))}
 function face(x,y,z,w,d){box(black,x,y,z,w,d,.056);box(glass,x,y,z+.035,w*.89,d*.82,.023);for(let k=0;k<9;k++)box(k<6?green:orange,x+w*(k-4)*.08,y-d*.22,z+.05,w*.048,d*.09,.008,0);screws(x,y,z+.03,w*.93,d*.78)}
 function vents(x,y,z,n,w){for(let i=0;i<n;i++)box(black,x,y-.026*i,z,w,.012,.013,.005)}
 function legs(w,d,y,c=iron){for(let i of [-1,1])for(let j of [-1,1]){rod(c,[i*w,0,j*d],[i*(w-.025),y,j*d],.027,.038);can(black,i*w,.015,j*d,.039,.03)}}
 function cap(x,y,z,r,d,c){can(c,x,y,z,r,d);circle(38,(a,b,t)=>can(c,x+a*r,y,z+b*r,r*.027,d*.84,undefined,8));ring(iron,x,y-d/2,z,r*.98,.005,h);can(cream,x,y+d*.51,z,r*.79,.006)}
 function bottle(){let tiny=name==='vial',wide=name==='jar'||name==='tin',spray=name==='spray'||name==='pumpBottle',r=wide?.37:tiny?.24:.26,b=wide?.52:.79,c=tiny?0x805034:name==='tin'?metal:spray?blue:cream;
 can(c,0,b*.5,0,r,b);can(c,0,b+.046,0,r,.092,wide?r*.93:r*.48);can(metal,0,b+.102,0,wide?r*.89:r*.48,.05);ring(c,0,.025,0,r*.97,.018,h);ring(c,0,b,0,r*.98,.014,h);
 can(tiny?cream:green,0,b*.48,0,r+.002,b*.51);for(let k of [.25,.32,.68])can(k===.25?orange:cream,0,b*k,0,r+.004,.014);cap(0,b+.177,0,wide?r*1.015:tiny?r*.61:r*.49,.105,tiny?blue:iron);
 if(spray){can(cream,0,1.052,0,.05,.12);box(cream,-.075,1.143,0,.43,.094,.143);rod(iron,[-.25,1.14,0],[-.33,1.138,0],.045);if(name==='spray'){box(blue,-.08,1.105,0,.48,.17,.17);curl(red,.023,[-.21,1.08,0],[-.22,.996,0],[-.326,.87,0])}}}
 function bag(){let soft=name==='sack'||name==='pouch',cloth=name==='backpack',flat=name==='wrap'||name==='tissue',c=cloth?green:flat?cream:name==='sack'?tan:blue;
 if(soft){let g=new T.SphereGeometry(1,96,64),p=g.attributes.position;for(let i=0;i<p.count;i++){let x=p.getX(i),y=p.getY(i),z=p.getZ(i),f=Math.max(.0001,Math.sqrt(1-y*y));let fold=.012*Math.sin(23*x+2*y)*Math.abs(y)**3+.006*Math.sin(14*y-6*x);p.setXYZ(i,.36*x/f**.91,.5+y*.46,.2*z*(1-.5*Math.abs(y))+fold)}g.computeVertexNormals();add(new T.Mesh(g,material(c)),0,0,0);for(let y of [.06,.94]){box(c,0,y,0,.67,.081,.033,.01);for(let k=0;k<32;k++)box(cream,k*.02-.31,y,.019,.013,.007,.005,0,.11)}for(let y of [.3,.335,.68]){let pts=[];for(let j=-10;j<=10;j++){let x=j*.032,v=(y-.5)/.46;pts.push([x,y+.01*Math.sin(j/3),.2*Math.sqrt(Math.max(0,1-v*v))*Math.sqrt(1-(x/.36)**2)*(1-.5*Math.abs(v))+.004])}curl(y===.3?red:cream,.008,...pts)}return}
 if(flat){box(c,0,.165,0,.81,.32,.5,.06);for(let s of [-1,1])box(tan,s*.408,.165,0,.025,.251,.47,.012);if(name==='tissue'){oval(iron,0,.326,0,.21,.01,.055);for(let k=0;k<4;k++)box(white,0,.414,-.015*k,.31-k*.02,.18,.008,.012,.08*k)}else for(let k of [-1,1])box(red,k*.253,.165,0,.041,.327,.506,.01);return}
 box(c,0,.46,0,.64,.87,.34,.115);box(c,0,.32,.206,.538,.405,.122,.07);box(tan,0,.437,.278,.491,.037,.02);curl(black,.029,[-.121,.88,0],[-.081,.98,0],[.093,.981,0],[.12,.875,0]);for(let s of [-1,1]){curl(black,.041,[.18*s,.787,-.17],[.242*s,.55,-.303],[.249*s,.191,-.24],[.214*s,.124,-.151]);box(black,.16*s,.61,.203,.064,.48,.041);box(metal,.16*s,.54,.23,.085,.092,.028);box(black,.16*s,.54,.25,.056,.055,.013);for(let k=0;k<21;k++)box(tan,.18*s,.412+.017*k,.228,.012,.009,.007,0)}}
 const both=[-1,1];
 if(revision)return require('./Refit.cjs')({T,L,name,group,metal,iron,black,cream,brass,red,green,blue,wood,tan,glass,orange,white,pi,h,add,box,oval,rod,can,ring,curl,disk,circle,screws,grip,wheel,face,vents,legs,cap,both});
 if(['vial','jar','tin','spray','pumpBottle'].includes(name))bottle();
 else if(['sack','pouch','wrap','tissue','backpack'].includes(name))bag();
 else if(name==='tube'||name==='lipstick'||name==='pipette'||name==='flashlight'||name==='driver'){
 let r=name==='tube'?.19:name==='lipstick'?.12:name==='flashlight'?.11:.067;grip(0,.31,0,r,.59);can(brass,0,.621,0,r*1.03,.066);
 if(name==='tube'){can(cream,0,.47,0,.14,.79,.211);box(cream,0,.88,0,.417,.06,.066,.01);can(blue,0,.28,0,.163,.057);cap(0,.076,0,.132,.14,iron)}
 else if(name==='lipstick'){can(brass,0,.741,0,.109,.203);can(red,0,.887,0,.087,.23);oval(red,0,1,0,.086,.035,.087,.32)}
 else if(name==='flashlight'){can(iron,0,.737,0,r,.21,.185);can(black,0,.88,0,.19,.14);ring(metal,0,.956,0,.165,.014,h);can(cream,0,.953,0,.152,.01);disk(red,0,.51,.115,.043,.02)}
 else{can(metal,0,.89,0,.026,.49,name==='driver'?.026:.008);if(name==='driver')box(iron,0,1.148,0,.079,.071,.013,.005);else{can(blue,0,.02,0,.046,.174);can(cream,0,-.077,0,.076,.045);face(0,.24,.062,.111,.181)}}}
 else if(['roll','spool','filter','drum','ring'].includes(name)){
 let r=name==='ring'?.35:name==='spool'?.23:.31;
 if(name==='ring'){ring(brass,0,.364,0,r,.04);ring(brass,0,.364,.032,r,.022);add(new T.Mesh(new T.OctahedronGeometry(.136,1),material(0x9bc5ca)),0,.785,0);circle(6,(a,b)=>can(brass,a*.093,.757,b*.093,.014,.135))}
 else if(name==='roll'){ring(cream,0,.22,0,.242,.064,h);for(let k=0;k<16;k++)ring(k%4?cream:tan,0,.04+k*.021,0,.231,.071,h);can(tan,0,.204,0,.164,.414);can(iron,0,.415,0,.149,.01)}
 else{let drum=name==='drum',wire=name==='spool';can(drum?blue:wire?iron:cream,0,.44,0,r,.84);for(let y of [.026,.854])can(iron,0,y,0,wire?.35:r+.022,.052);
 if(drum){for(let y of [.091,.261,.626,.786])ring(metal,0,y,0,r,.015,h);cap(-.132,.905,.107,.065,.044,metal)}
 else if(wire){for(let i=0;i<31;i++)ring(i===25?iron:brass,0,.078+i*.024,0,r,.016,h);curl(brass,.012,[0,.39,.24],[.23,.38,.25],[.423,.076,.221],[.55,.02,.301])}
 else circle(56,(a,b,t)=>box(tan,a*r,.45,b*r,.056,.749,.009,0,0,0,-t))}}
 else if(['wrench','pliers','hammer','scalpel','forceps','scissors','shovel','broom','glove','bolt'].includes(name)){
 if(name==='bolt'){can(metal,0,.411,0,.107,.712);can(iron,0,.811,0,.21,.16,.21,6);can(metal,0,.896,0,.131,.013,.131,6);for(let k=0;k<23;k++)ring(metal,0,.081+k*.025,0,.108,.011,h+.04)}
 else if(name==='glove'){oval(green,0,.36,0,.231,.308,.085);box(black,0,.13,0,.43,.174,.15);for(let k=0;k<4;k++){let x=(k-1.5)*.111;oval(green,x,.683-Math.abs(k-1)*.034,0,.062,.249-Math.abs(k-1)*.02,.069,-x*.37);for(let i=0;i<3;i++)box(iron,x,.65+i*.032,.066,.076,.011,.009,0)}oval(green,-.26,.437,0,.079,.19,.065,.58)}
 else if(name==='scissors'||name==='pliers'||name==='forceps'){
 for(let s of both){rod(metal,[s*.12,.29,0],[-s*.042,.671,s*.017],.028);rod(metal,[-s*.042,.668,s*.017],[s*(name==='scissors'?-.105:-.014),1,s*.016],.047,.009);if(name==='pliers')curl(red,.043,[s*.065,.463,0],[s*.13,.3,0],[s*.151,.04,0]);else{ring(name==='scissors'?black:metal,s*.127,.181,0,.092,.026,0,0,1.38);for(let k=0;k<7;k++)box(iron,s*.071,.394+k*.014,s*.017,.037,.005,.023,0)}}disk(brass,0,.559,0,.049,.093);disk(iron,0,.559,.051,.027,.01)}
 else if(name==='wrench'){box(metal,0,.5,0,.124,.713,.069);box(iron,0,.5,.036,.082,.529,.012);ring(metal,0,.159,0,.109,.041);curl(metal,.056,[-.144,.99,0],[-.107,.831,0],[.074,.811,0],[.151,.922,0]);circle(12,(a,b,t)=>box(metal,.08*a,.159+.08*b,0,.025,.022,.067,0,t))}
 else{grip(0,.21,0,.054,.43);can(name==='hammer'||name==='shovel'?wood:metal,0,.64,0,.041,.55);
 if(name==='hammer'){box(iron,0,.88,0,.397,.139,.136);rod(metal,[-.204,.88,0],[-.26,.88,0],.073);box(iron,.222,.86,0,.17,.069,.13,.012,-.41)}
 if(name==='scalpel'){box(metal,.024,.875,0,.102,.36,.017,.031,-.062);oval(white,.058,.966,0,.024,.121,.01,-.165)}
 if(name==='shovel'){box(iron,0,.944,0,.344,.354,.051,.084);box(metal,0,.941,.034,.304,.304,.02,.071);rod(brass,[0,.74,.034],[0,1.035,.044],.051,.018)}
 if(name==='broom'){box(blue,0,.85,0,.582,.117,.134);for(let k=0;k<35;k++)rod(tan,[(k-17)*.015,.886,0],[(k-17)*.02,1.087,.027*Math.sin(k)],.016)}}}
 else if(['goggles','headphones','scope'].includes(name)){
 if(name==='scope'){curl(black,.029,[-.21,.68,0],[-.302,.216,0],[.047,.045,0],[.31,.401,0],[.22,.68,0]);grip(-.21,.758,0,.056,.224);can(metal,.22,.704,0,.041,.105,.093);can(glass,.22,.762,0,.066,.019);face(-.21,.864,0,.27,.162)}
 else if(name==='goggles'){for(let s of both){oval(glass,s*.229,.21,0,.203,.151,.067);ring(iron,s*.229,.21,0,.201,.032,0,0,.743);curl(black,.026,[.418*s,.236,0],[.446*s,.192,-.24],[.286*s,.21,-.473],[0,.22,-.492])}box(black,0,.232,0,.109,.081,.055)}
 else{curl(iron,.044,[-.356,.354,0],[-.342,.711,0],[0,.915,0],[.34,.721,0],[.356,.357,0]);curl(black,.06,[-.281,.741,0],[0,.861,0],[.281,.741,0]);for(let s of both){oval(black,.342*s,.27,0,.111,.236,.191);ring(metal,.424*s,.27,0,.138,.019,0,h,1.25);ring(iron,.26*s,.27,0,.132,.053,0,h,1.27);box(brass,.356*s,.516,0,.049,.141,.112)}}}
 else if(['radio','meter','socket','component','router'].includes(name)){
 let flat=name==='router',w=flat?.88:.48,b=flat?.234:.814;box(name==='meter'?orange:iron,0,b/2,0,w,b,.253,.053);screws(0,b/2,.131,w-.078,b-.089);
 if(name==='socket'){for(let i of [0,1]){disk(cream,0,.233+i*.337,.13,.148,.03);for(let s of both)box(black,s*.058,.233+i*.337,.151,.026,.096,.012,.009)}}
 else if(name==='component'){for(let s of both)for(let i=0;i<8;i++)curl(metal,.012,[s*.22,.105+.084*i,0],[s*.307,.101+.084*i,0],[s*.336,.101+.084*i,-.171]);disk(brass,-.114,.652,.13,.052,.024)}
 else if(flat){for(let s of both)rod(black,[.32*s,.198,-.081],[.43*s,.765,-.084],.031,.018);for(let i=0;i<8;i++){box(black,(i-3.5)*.088,.115,.137,.074,.056,.025,.008);disk(i===1?orange:green,(i-3.5)*.087,.165,.149,.01,.01)}}
 else{face(0,.59,.137,.398,.222);if(name==='radio'){rod(black,[-.147,.798,0],[-.165,1.245,0],.027,.014);cap(.12,.851,0,.052,.086,black);vents(0,.411,.134,6,.342);for(let i=0;i<12;i++)box(i===3?red:metal,(i%4-1.5)*.084,.224-Math.floor(i/4)*.068,.146,.067,.048,.024,.01)}else{disk(black,0,.279,.14,.131,.05);box(iron,0,.279,.199,.054,.2,.071,.02,-.581);circle(19,(a,b,t)=>box(cream,.161*a,.279+.161*b,.134,.029,.011,.01,0,t));for(let s of both)disk(s===1?red:black,s*.117,.074,.133,.028,.032)}}}
 else return require('./LargeForms.cjs')({T,L,name,group,metal,iron,black,cream,brass,red,green,blue,wood,tan,glass,orange,white,pi,h,add,box,oval,rod,can,ring,curl,disk,circle,screws,grip,wheel,face,vents,legs,cap,both});
 return group;
};
