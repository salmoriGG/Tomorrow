module.exports=function({name,T,group,metal:M,iron:I,black:B,cream:C,brass:G,red:R,green:V,blue:U,wood:W,tan,glass:S,orange:O,white,pi,h,box,oval,rod,can,ring,curl,disk,circle,both,turn,plate,loft,cluster}){
 const leaf=0x587637,deep=0x35502e,lime=0x98ac53,milk=0xede2c2,skin=0xc49758;
 function vein(c,x,y,z,r,angle,pitch){cluster(()=>{oval(c,0,r*.44,0,r*.209,r*.527,r*.042);curl(leaf,r*.013,[0,0,r*.027],[.006,r*.39,r*.039],[0,r*.893,r*.017])},x,y,z,pitch,angle,-.24)}
 function dimple(o,a,n,g){const p=o.geometry.attributes.position;for(let j=0;j<p.count;j++){let x=p.getX(j),y=p.getY(j),z=p.getZ(j),w=1+a*Math.sin(n*Math.atan2(z,x)+y*.37)+.01*Math.sin(13*x+6*y-9*z);p.setXYZ(j,x*w,y-Math.sign(y)*g*Math.exp(-9*(x*x+z*z)),z*w)}o.geometry.computeVertexNormals();return o}
 function fleck(c,y,r,b,n,a=.012){for(let j=0;j<n;j++){let k=j*2.399,t=(j+.5)*1.86/n-.93,q=Math.sqrt(1-t*t);oval(c,r*q*Math.cos(k),y+t*b,r*q*Math.sin(k),a,a*1.32,a)}}
 switch(name){
 case 'apple':case 'tomato':case 'pumpkin':case 'lemon':case 'orange':case 'kiwi':case 'potato':case 'melon':case 'onion':case 'garlic':{
 const [c,r,b,a,n,g]={apple:[0xa53322,.376,.361,.039,5,.201],tomato:[0xc13920,.41,.347,.054,7,.189],pumpkin:[0xbc5c1d,.438,.318,.081,12,.217],lemon:[0xebc553,.299,.408,.012,5,0],orange:[0xdc7b29,.373,.355,.01,10,.043],kiwi:[0x83663b,.312,.396,.016,7,0],potato:[0xb78953,.426,.292,.032,6,0],melon:[0x618340,.38,.436,.009,11,.04],onion:[0xb77542,.368,.351,.021,11,.103],garlic:[milk,.343,.302,.095,9,.19]}[name];
 dimple(oval(c,0,b,0,r,b,r),a,n,g);let y=b*(2-g);
 if(name==='melon'){for(let j=0;j<10;j++){let path=[];for(let k=0;k<20;k++){let v=-1.343+.141*k,t=j*.628+.029*Math.sin(k*1.7+j);path.push([Math.cos(t)*r*Math.cos(v),b+b*Math.sin(v),Math.sin(t)*r*Math.cos(v)*.999])}curl(deep,.013,...path)}}
 else if(['apple','tomato','pumpkin'].includes(name)){let count=name==='tomato'?6:name==='apple'?1:0;curl(name==='apple'?W:leaf,count?.019:.052,[0,y-.036,0],[.016,y+.081,.009],[.064,y+.151,-.023]);for(let i=0;i<count;i++)vein(leaf,0,y+.064,0,.243,i*1.047,count===1?.998:1.38)}
 else if(name==='garlic'||name==='onion'){can(c,0,y+.036,0,.112,.234,.032);for(let j=0;j<9;j++)rod(tan,[0,.061,0],[Math.sin(j*3)*.067,.026,Math.cos(j*7)*.066],.006)}
 else if(name==='potato'){fleck(0x85633d,b,r,b,17,.019)}
 else if(name==='lemon'){for(let s of both)oval(c,0,b+s*b*.942,0,.067,.065,.063)}else {can(W,0,y,0,.044,.028);if(name==='kiwi')fleck(0xa28050,b,r,b,81,.009)}break}
 case 'pineapple':{
 oval(0xb08739,0,.341,0,.241,.34,.241);for(let j=0;j<10;j++)circle(13,(a,b,t)=>{t+=j%2*.24;let y=.057+j*.061,r=.231*Math.sqrt(1-((y-.341)/.34)**2);oval(j%3===1?0xb88032:0xc29640,Math.cos(t)*r,y,Math.sin(t)*r,.051,.047,.051);oval(0x766330,Math.cos(t)*(r+.045),y+.009,Math.sin(t)*(r+.045),.013,.009,.012)});for(let j=0;j<19;j++)vein([leaf,lime,deep][j%3],0,.621,0,.3+.12*Math.sin(j*5),j*2.4,.111+.057*j);break}
 case 'avocado':case 'mango':{let av=name==='avocado';turn(av?0x4e6534:0xd69937,0,0,0,[[0,0],[.147,.019],[.214,.071],[.269,.177],[.287,.284],[.268,.424],[av?.189:.256,.594],[.143,.727],[.084,.779],[0,.791]]);can(W,0,.793,0,.024,.044);vein(leaf,0,.792,0,.175,2,1.327);break}
 case 'strawberry':{turn(0xbf3427,0,0,0,[[0,0],[.11,.059],[.248,.251],[.326,.429],[.322,.519],[.261,.606],[.134,.619],[0,.571]]);for(let i=0;i<8;i++)vein(i%2?leaf:deep,0,.616,0,.251,i*.785,1.773);for(let j=0;j<7;j++)circle(6+j*2,(a,b,t)=>{let r=[.116,.17,.225,.264,.295,.324,.326][j];oval(0xd8a965,r*Math.cos(t+.3*j),.069+j*.068,r*Math.sin(t+.3*j),.011,.022,.01)});break}
 case 'berries':case 'cherries':case 'lychee':{
 if(name==='cherries'){for(let s of both){dimple(oval(0x922032,s*.191,.198,.022*s,.193,.19,.191),.018,4,.16);curl(leaf,.01,[s*.191,.334,.022*s],[s*.131,.657,.066*s],[.031,.839,0])}vein(leaf,.033,.839,0,.262,.73,1.109);break}
 let l=name==='lychee';for(let i=0;i<5;i++)cluster(()=>{oval(l?0xae4d40:0x394767,0,0,0,.161,.153,.161);if(l)fleck(0xcd6955,0,.161,.153,99,.011);else {ring(0x282a40,0,.147,0,.046,.011,h);can(B,0,.153,0,.032,.009)}},[-.205,.113,.204,-.102,.006][i],i===4?.405:.15,[-.112,-.211,.094,.198,0][i],i*.45,i*.653,i*.27);break}
 case 'mushroom':case 'enoki':{
 let thin=name==='enoki',n=thin?34:3;for(let j=0;j<n;j++){let r=thin?.039:.128,t=j*2.399,d=thin?.039*Math.sqrt(j):.204;
 cluster(()=>{let b=thin?.624+.132*Math.sin(j*13):.457+.1*Math.sin(j*8);turn(milk,0,0,0,[[0,.006],[r*.674,.004],[r,.074],[r*.966,.235],[r*.65,b-.096],[r*.78,b],[0,b]],'y',20);oval(thin?C:0xb69573,0,b,0,r*1.38,r*.727,r*1.331)},Math.cos(t)*d,0,Math.sin(t)*d,.121*Math.sin(t),0,-.116*Math.cos(t))}break}
 case 'cucumber':case 'chili':case 'beans':{
 let green=name!=='chili',bean=name==='beans';for(let j=0;j<(bean?5:green?1:3);j++)cluster(()=>{
 let r=bean?.027:green?.104:.064;
 loft(bean?0x749143:green?deep:0xc74028,[[-.478,.061,r*.118,r*.107],[-.442,.052,r*.739,r*.754],[-.33,.023,r,r],[0,0,r*.964,r], [.256,.041,r*(green?.94:.636),r*(green?.99:.611)],[.363,.081,r*.729,r*.73],[.431,.126,r*.25,r*.23],[.439,.128,.003,.002]]);
 curl(leaf,.013,[-.428,.05,0],[-.495,.061,0],[-.563,.117,.018]);if(!green)oval(leaf,-.417,.04,0,.048,.061,.061);else if(!bean)for(let i=0;i<44;i++){let x=-.36+.016*i,t=i*2.399;oval(0x567337,x,x*x*.4+r*.991*Math.cos(t),r*Math.sin(t),.008,.007,.009)}
 },0,bean?.035:green?.1:.067,(j-(bean?2:green?0:1))*(bean?.069:.16),0,.041*Math.sin(j),.022*j);break}
 case 'cabbage':case 'leaf':case 'broccoli':case 'cauliflower':{
 let curd=name==='cauliflower',bud=curd||name==='broccoli';can(0x93a550,0,.213,0,.077,.401,.119);
 if(bud){for(let j=0;j<14;j++){let t=j*2.399,d=.073*Math.sqrt(j),x=d*Math.cos(t),z=d*Math.sin(t),y=.546-.039*Math.sqrt(j);rod(0x90a954,[0,.181,0],[x,y,z],.04,.068);for(let k=0;k<9;k++){let r=k*.011;oval(curd?milk:k%3?0x477438:0x688d48,x+Math.cos(k*2.399)*r,y+.045-.007*k,z+Math.sin(k*2.399)*r,.059,.061,.058)}}if(!curd)break}
 else if(name==='cabbage')oval(lime,0,.349,0,.286,.352,.281);
 for(let i=0;i<15;i++){let t=i*2.399;cluster(()=>{let r=.58+.081*Math.sin(i*3);const o=oval([leaf,lime,0x819848][i%3],0,r*.5,.131,.149,r*.528,.041);let p=o.geometry.attributes.position;for(let j=0;j<p.count;j++){let x=p.getX(j),y=p.getY(j);p.setZ(j,p.getZ(j)+3.416*(1-y*y)+x*x*.71+.23*Math.sin(y*17+i)*x*x)}o.geometry.computeVertexNormals();curl(milk,.014,[0,.011,.123],[0,r*.26,.272],[0,r*.55,.305],[0,r*.833,.246])},0,.023,0,name==='leaf'?.031*i:.009*i,t,.073*Math.cos(i))}break}
 case 'scallion':{for(let j=0;j<5;j++){let x=(j-2)*.068;rod(milk,[x,0,0],[x,.347,0],.032,.026);for(let s of both)rod(s<0?leaf:deep,[x,.304,0],[x*1.43,.931+.078*Math.sin(j*3+s),s*.091],.018,.006)}break}
 case 'ginger':{for(let [x,y,r,t] of [[0,.16,.286,.19],[-.192,.252,.157,1.353],[.16,.29,.207,.798],[.318,.209,.157,-.433],[-.357,.175,.107,.125]])dimple(oval(skin,x,y,0,r,.101,.119,t),.069,6,.05);break}
 case 'shrimp':case 'crayfish':{
 let big=name==='crayfish';for(let i=0;i<9;i++){let t=i*.303,r=.138-.009*i;oval(i%2?0xb35639:0xc86949,.31*Math.cos(t),r,.256*Math.sin(t),r,r,r*.997);if(i<6)for(let s of both)curl(0x9a472a,.008,[.31*Math.cos(t),r,.256*Math.sin(t)],[.36*Math.cos(t)+s*.082,.072,.271*Math.sin(t)-.04],[.35*Math.cos(t)+s*.112,.018,.252*Math.sin(t)-.085])}
 for(let s of both){oval(B,.317+.066*s,.202,-.09,.023,.023,.023);curl(R,.006,[.32,.149,-.035],[.329+s*.109,.197,-.24],[.317+s*.252,.088,-.49]);oval(R,-.29+s*.034,.06,.103,.062,.032,.097).rotation.y=s*.55;if(big){rod(R,[.309,.134,0],[.302+s*.216,.089,-.179],.029);oval(R,.302+s*.216,.089,-.224,.074,.063,.144);oval(R,.302+s*.164,.083,-.297,.041,.047,.104)}}break}
 default:return false;
 }return true;
};
