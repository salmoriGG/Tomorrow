module.exports=function({name,T,group,metal:M,iron:I,black:B,cream:C,brass:G,red:R,green:V,blue:U,wood:W,tan,glass:S,orange:O,white,pi,h,box,oval,rod,can,ring,curl,disk,circle,screws,grip,wheel,face,vents,legs,cap,both,turn,plate,loft,cluster,add,coat}){
 function seam(x,y,z,r,c){let path=[];for(let j=0;j<=64;j++){let t=j*pi/32,l=.715*Math.cos(t*2);path.push([x+r*Math.cos(l)*Math.cos(t),y+r*Math.sin(l),z+r*Math.cos(l)*Math.sin(t)])}curl(c,.007,...path)}
 function sphere(c,x,y,z,r){return add(new T.Mesh(new T.SphereGeometry(r,88,56),coat(c)),x,y,z)}
 function keys(x,y,z,w,n){box(B,x,y,z,w,.021,.148);for(let j=0;j<n;j++){let xx=x+w*((j+.5)/n-.5);box(C,xx,y+.016,z,w/n*.93,.017,.136,0);if(![2,6].includes(j%7)&&j<n-1)box(B,xx+w/n*.46,y+.031,z-.024,w/n*.55,.024,.084,0)}}
 switch(name){
 case 'solarPanel':{
 for(let s of both){box(I,.46*s,.022,0,.097,.044,.618);rod(M,[.46*s,.04,-.236],[.46*s,.487,-.236],.019);rod(M,[.46*s,.04,.224],[.46*s,.258,.224],.019);rod(I,[.46*s,.039,.214],[.46*s,.443,-.216],.013)}
 cluster(()=>{box(M,0,0,0,1.24,.059,.81,.014);box(I,0,.026,0,1.209,.017,.773);for(let j=0;j<12;j++)for(let i=0;i<8;i++){let x=(j-5.5)*.1,z=(i-3.5)*.096;box((j*19+i)%7?0x284669:0x354d6b,x,.036,z,.097,.005,.093,0);for(let s of both)box(M,x+.019*s,.039,z,.0016,.001,.091,0)}box(I,0,-.059,0,.216,.073,.117)},0,.404,0,.463);curl(B,.009,[.036,.36,0],[.073,.216,.107],[.323,.129,.124],[.461,.25,.146]);break}
 case 'steth':{for(let s of both){curl(M,.012,[.096*s,.891,0],[.207*s,.951,0],[.243*s,.824,0],[.177*s,.707,0]);rod(B,[.081*s,.878,0],[.124*s,.908,0],.024,.017);curl(I,.019,[.178*s,.711,0],[.137*s,.566,0],[.043*s,.49,0],[0,.452,0])}curl(B,.023,[0,.474,0],[-.044,.196,0],[.054,.057,0],[.309,.067,0],[.451,.221,0],[.41,.388,.046]);disk(M,.402,.458,.056,.104,.064);disk(I,.402,.458,.091,.092,.021);ring(M,.402,.458,.103,.092,.009);break}
 case 'pliers':case 'needleNose':case 'snips':case 'sideCutters':{
 let long=name==='needleNose',short=name==='sideCutters',snip=name==='snips';
 for(let s of both){let z=s*.014;curl(I,.027,[.141*s,.099,z],[.074*s,.479,z],[0,.602,z],[-.052*s,.656,z]);curl(snip?V:R,.049,[.15*s,.037,z],[.144*s,.231,z],[.097*s,.409,z],[.079*s,.466,z]);for(let j=0;j<6;j++)box(B,s*(.148-j*.005),.119+j*.042,z+.044,.047,.009,.009,0,.214*s);
 let q=snip?[[0,.615],[.109,.66],[.134,.773],[.086,.895],[-.022,.941],[.046,.828],[.032,.749]]:short?[[0,.594],[.074,.606],[.085,.717],[.006,.794]]:[[.006,.601],[.084,.606],[.081,.691],[long?.021:.046,long?1:.851],[.006,long?1:.851],[.006,.749],[.036,.706],[.037,.668],[.005,.651]];
 plate(snip&&s===1?I:M,q.map(([x,y])=>[x*s,y]),snip?z:.001,snip?.025:.061,.003);if(!snip&&!short)for(let j=0;j<7;j++)box(I,s*.023,.757+.013*j,.033,.026,.004,.002,0)}disk(I,0,.591,0,.085,.076);disk(M,0,.591,.043,.052,.023);disk(I,0,.591,.058,.027,.011);break}
 case 'broom':case 'mop':case 'brush':{
 let mop=name==='mop',brush=name==='brush';can(brush?C:W,0,.668,0,.026,.822);can(I,0,.301,0,.047,.117);can(V,0,1.034,0,.034,.135);ring(I,0,1.123,0,.034,.009);
 if(brush){can(C,0,.168,0,.031,.276);for(let j=0;j<11;j++)circle(18,(a,b)=>rod(j%4?U:C,[0,.05+.018*j,0],[.096*a,.03+.02*j,.096*b],.009,.007,7))}
 else if(mop){can(V,0,.249,0,.09,.093,.054);for(let j=0;j<54;j++){let t=j*2.399,r=.085+j%6*.024;curl(j%5?C:tan,.009,[.062*Math.cos(t),.237,.062*Math.sin(t)],[.103*Math.cos(t),.061,.104*Math.sin(t)],[r*Math.cos(t+.18),.014,r*Math.sin(t+.18)])}}
 else{box(V,0,.223,0,.438,.094,.119);for(let j=-18;j<=18;j++)for(let s=-2;s<=2;s++)rod((j+s)%5?tan:W,[.011*j,.194,.019*s],[.014*j,.014+.005*Math.sin(j*31+s),.025*s],.006,.008,6)}break}
 case 'dustpan':{box(V,0,.034,0,.697,.039,.571);box(I,0,.017,.294,.69,.024,.05);box(V,0,.146,-.268,.697,.224,.048);for(let s of both)box(V,s*.333,.101,0,.026,.139,.553,.006,0,.216);rod(M,[0,.091,-.263],[0,.957,-.367],.022);rod(B,[0,.809,-.35],[0,1.018,-.374],.033);break}
 case 'comb':{box(I,0,.258,0,.944,.108,.059,.042);for(let i=0;i<32;i++)rod(I,[-.431+i*.019,.239,0],[-.431+i*.019,.01,0],.008,.004,9);break}
 case 'earplugs':{for(let s of both){turn(O,.157*s,0,0,[[0,.01],[.102,.01],[.13,.042],[.109,.313],[.063,.401],[0,.414]]);can(B,s*.157,.028,0,.043,.071)}curl(U,.012,[-.157,.012,0],[-.44,.019,.157],[-.138,.009,.47],[.34,.024,.389],[.157,.014,0]);break}
 case 'ball':case 'soccer':case 'tennis':case 'pingPong':case 'volley':{
 const r=.37;sphere(name==='ball'?0xad562d:name==='tennis'?0xa2b24a:C,0,r,0,r);
 if(name==='ball'){ring(B,0,r,0,r,.007);ring(B,0,r,0,r,.007,h);for(let s of both)ring(B,.217*s,r,0,.299,.007,0,h)}
 if(name==='tennis')seam(0,r,0,r,white);
 if(name==='volley'){for(let j=0;j<3;j++)cluster(()=>seam(0,0,0,r,j===1?O:U),0,r,0,j*1.047,0,j*1.047)}
 if(name==='soccer'){
 const geo=new T.IcosahedronGeometry(1,0),p=geo.attributes.position,vs=[],adj=[];
 for(let i=0;i<p.count;i+=3){let ids=[];for(let j=0;j<3;j++){let v=new T.Vector3().fromBufferAttribute(p,i+j),k=vs.findIndex(x=>x.distanceTo(v)<.001);if(k<0){k=vs.push(v)-1;adj.push(new Set())}ids.push(k)}for(let a of ids)for(let b of ids)if(a!==b)adj[a].add(b)}
 function at(a,b,t){return vs[a].clone().lerp(vs[b],t).normalize()}
 function point(v){return v.clone().multiplyScalar(r+.002).add(new T.Vector3(0,r,0)).toArray()}
 for(let i=0;i<vs.length;i++){const a=vs[i],u=at(i,[...adj[i]][0],.333),v=a.clone().cross(u).normalize();u.addScaledVector(a,-u.dot(a)).normalize();let neighbors=[...adj[i]].sort((x,y)=>Math.atan2(v.dot(vs[x]),u.dot(vs[x]))-Math.atan2(v.dot(vs[y]),u.dot(vs[y]))),verts=[];
 for(let j=0;j<5;j++){let b=neighbors[j],c=neighbors[(j+1)%5],m=at(i,b,1/3),n=at(i,c,1/3);if(i<b)curl(I,.003,...[0,1,2,3,4,5].map(t=>point(at(i,b,(1+t/5)/3))));function spot(x,y){return point(a.clone().multiplyScalar(1-(x+y)/6).addScaledVector(m,x/6).addScaledVector(n,y/6).normalize())}for(let x=0;x<6;x++)for(let y=0;y<6-x;y++){verts.push(...spot(x,y),...spot(x+1,y),...spot(x,y+1));if(x+y<5)verts.push(...spot(x+1,y),...spot(x+1,y+1),...spot(x,y+1))}}
 let g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(verts,3));g.computeVertexNormals();add(new T.Mesh(g,coat(I)),0,0,0)}
 }break}
 case 'paddle':{oval(tan,0,.632,0,.299,.342,.026);for(let s of both)oval(s>0?R:B,0,.632,.021*s,.296,.335,.018);box(W,0,.19,0,.128,.379,.081);box(tan,0,.19,.044,.041,.379,.008);break}
 case 'rabbit':{
 oval(white,-.083,.24,0,.344,.236,.221);oval(white,.216,.404,0,.19,.175,.161);oval(C,-.397,.253,0,.095,.088,.095);oval(0xbc796c,.405,.383,0,.024,.016,.019);
 for(let s of both){let o=oval(white,.119,.681,.076*s,.067,.227,.05,.371);o.rotation.x=.22*s;oval(0xd7a290,.151,.708,.09*s,.034,.166,.039,.376).rotation.x=.21*s;oval(B,.326,.455,.112*s,.024,.028,.02);oval(white,-.171,.143,.147*s,.163,.139,.106);oval(C,-.048,.041,.172*s,.156,.039,.062);oval(white,.165,.15,.111*s,.062,.138,.067,.18);oval(C,.212,.037,.119*s,.079,.034,.052)}break}
 case 'pet':{oval(0x8d613c,-.053,.516,0,.376,.163,.155);oval(I,-.097,.587,0,.299,.113,.158);rod(W,[.184,.523,0],[.326,.769,0],.137,.111);oval(W,.351,.801,0,.142,.154,.128);oval(I,.473,.763,0,.123,.077,.093);oval(B,.569,.79,0,.045,.033,.063);curl(W,.042,[-.357,.574,0],[-.502,.587,0],[-.571,.327,.071],[-.67,.251,.097]);for(let s of both){oval(B,.433,.846,s*.094,.019,.021,.017);rod(W,[.315,.863,.072*s],[.251,1.071,.131*s],.073,.009);for(let j of both){let x=.241*j-.04;oval(W,x,.409,.102*s,.097,.167,.069);rod(tan,[x,.393,.1*s],[x-.039,.193,.121*s],.062,.038);rod(tan,[x-.039,.193,.121*s],[x,.049,.122*s],.039,.032);oval(tan,x+.035,.04,.122*s,.077,.038,.043)}}break}
 case 'duck':case 'goose':{let tall=name==='goose',y=tall?.786:.5;oval(C,0,.247,0,.401,.189,.19);curl(C,.074,[.209,.274,0],[.313,.406,0],[.294,y,0]);oval(C,.321,y,0,.124,.118,.109);oval(O,.469,y-.032,0,.119,.028,.079);for(let s of both){oval(white,-.067,.28,s*.133,.308,.117,.069,-.169);oval(B,.384,y+.026,s*.088,.015,.015,.012);can(O,0,.023,s*.081,.019,.096);oval(O,.031,.019,s*.081,.089,.018,.061)}break}
 case 'roundFruit':case 'dragonFruit':case 'durian':{
 let green=name==='durian',pink=name==='dragonFruit';sphere(green?0x928d42:pink?0xc3425e:0xa17c50,0,.35,0,.342);can(W,0,.667,0,.021,.108);let n=green?418:pink?42:0;for(let i=0;i<n;i++){let y=(i+.5)*2/n-1,d=Math.sqrt(1-y*y),a=i*2.399;function at(r,t=0){return [Math.cos(a)*r*d,.35+r*y+t,Math.sin(a)*r*d]}if(green)rod(0x97994d,at(.328),at(.399+.011*Math.cos(i*4)),.029,.002,6);else{let a=at(.34),b=at(.392,.092);rod(0xa94e42,a,b,.049,.004,11);rod(0x769045,at(.371,.054),b,.024,.002,11)}}break}
 case 'lumber':{for(let i=0;i<3;i++){box(i===1?W:tan,0,.09+i*.164,0,1.295,.161,.431,.007,0,0,(i-1)*.029);for(let k=0;k<13;k++)box(W,0,.17+i*.164,(k-6)*.031,1.264,.003,.002,0,0,0,Math.sin(k)*.014)}break}
 case 'cigar':{rod(0x744128,[-.534,.068,0],[.521,.068,0],.065);oval(W,-.536,.068,0,.028,.064,.064);rod(G,[-.437,.068,0],[-.298,.068,0],.068);rod(R,[-.403,.068,0],[-.337,.068,0],.07);break}
 case 'keyboardDeck':{box(C,0,.058,0,1.046,.106,.452,.024);for(let i=0;i<6;i++)for(let j=-9;j<=9;j++){if(j===6||i===5&&j>=-5&&j<=0)continue;let space=i===5&&j===-6;box(i===0||j===-9||j>5?M:white,j*.051+(space?.153:0),.126,.056*i-.14,space?.352:.047,.042,.051,.006)}break}
 case 'handheld':{box(C,0,.462,0,.601,.909,.143,.065);box(I,0,.68,.073,.491,.372,.025);box(0x8e9c61,0,.691,.092,.333,.272,.014);for(let j=0;j<2;j++){box(B,-.138,.317,.091,j?.191:.062,j?.059:.188,.037);disk(R,.094+.103*j,.316+j*.042,.084,.041,.044)}vents(.159,.18,.077,4,.143);break}
 case 'retroConsole':{box(C,0,.14,0,1.031,.279,.613);box(I,0,.287,-.104,.561,.013,.129);box(B,0,.296,-.104,.491,.009,.063);for(let j=0;j<16;j++)box(I,-.192+j*.027,.198,.311,.014,.127,.009,0);for(let s of both)box(s===1?R:I,.379*s,.28,.121,.112,.043,.131);break}
 case 'instrument':{oval(R,0,.174,0,.208,.173,.049);oval(R,0,.32,0,.14,.133,.047);for(let s of both)oval(R,.117*s,.352,0,.06,.111,.047,-.36*s);box(W,0,.657,0,.079,.691,.059);box(I,0,.628,.032,.081,.578,.013);box(tan,.019,.979,0,.108,.176,.048,.028,-.184);for(let j=0;j<6;j++){rod(M,[-.033+j*.013,.149,.064],[-.033+j*.013,.984,.032],.0017,.0017,6);disk(M,j%2?.084:-.044,.938+j*.021,0,.016,.069)}for(let i=0;i<19;i++)box(M,0,.393+.017*i+.00047*i*i,.04,.078,.004,.003,0);for(let j=0;j<3;j++)box(C,0,.163+j*.062,.053,.135,.029,.019);break}
 case 'piano':{for(let x of [-.446,.446])for(let z of [-.165,.178])box(B,x,.237,z,.059,.469,.062);box(I,0,.426,0,1.021,.14,.521);box(B,0,.697,-.102,1.039,.454,.313);box(B,0,.931,-.103,1.086,.032,.354);keys(0,.501,.169,.989,39);for(let j=-1;j<=1;j++)box(G,j*.059,.048,.164,.032,.024,.161);box(B,0,.069,.057,.278,.079,.125);box(B,0,.234,0,.233,.399,.106);break}
 default:return false;
 }return true;
};
