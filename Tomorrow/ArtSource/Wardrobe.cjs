module.exports=function({name,group,metal:M,iron:I,black:B,cream:C,brass:G,red:R,green:V,blue:U,wood:W,tan,glass:S,orange:O,white,pi,h,box,oval,rod,can,ring,curl,disk,circle,screws,grip,wheel,face,vents,legs,cap,both,turn,plate,loft,cluster}){
 switch(name){
 case 'watch':case 'digitalWatch':{
 let smart=name==='digitalWatch';for(let s of both){let count=smart?1:6;for(let j=0;j<count;j++){
 let y=.25+j*.071,d=smart?.485:.067;
 if(smart){box(B,0,.443*s,0,.24,d,.056,.027);if(s>0){for(let t of both)box(M,t*.131,.661,0,.02,.156,.042);box(M,0,.737,0,.279,.021,.039);box(M,0,.684,.023,.019,.126,.018)}else for(let i=0;i<7;i++)oval(I,0,-.313-.052*i,.028,.021,.013,.006)}
 else {box(M,0,s*y,0,.247,d,.059,.012);box(I,0,s*y,.033,.107,d,.008,.004);box(G,0,s*y,.039,.088,d*.926,.014,.007);disk(I,0,s*y,.046,.004,.002);rod(I,[-.127,s*(y+.03),0],[.127,s*(y+.03),0],.011)}}
 for(let t of both)box(smart?I:M,t*.139,s*.209,0,.043,.12,.065,.019,t*s*.12)}
 if(smart){box(I,0,0,0,.403,.48,.101,.066);box(B,0,0,.054,.371,.445,.028,.067);for(let i=0;i<3;i++){let points=[];for(let j=0;j<31-i*5;j++){let t=j*.176-1;points.push([(.131-.03*i)*Math.cos(t),(.131-.03*i)*Math.sin(t),.071])}curl([R,0x83ac64,U][i],.01,...points)}box(M,.203,.083,0,.028,.108,.047)}
 else {disk(M,0,0,0,.239,.097);disk(S,0,0,.049,.211,.014);ring(G,0,0,.055,.222,.014);ring(M,0,0,.058,.186,.003);circle(60,(a,b,t,i)=>box(i%5?C:G,.17*a,.17*b,.059,i%5?.013:.037,i%5?.003:.011,.005,0,t));for(let [a,r,c,z] of [[.531,.155,C,.067],[2.56,.114,G,.073],[-1.18,.176,R,.08]])box(c,.384*r*Math.cos(a),.384*r*Math.sin(a),z,r*1.21,c===R?.004:.012,.006,0,a);disk(G,0,0,.079,.017,.017);rod(G,[.221,0,0],[.273,0,0],.035);for(let j=0;j<5;j++)ring(I,.245+.006*j,0,0,.035,.002,0,h)}break}
 case 'sneaker':case 'boot':case 'dressShoe':case 'skate':case 'sandal':{
 let boot=name==='boot'||name==='skate',dress=name==='dressShoe',slip=name==='sandal',skate=name==='skate',sole=boot||dress?I:C,c=boot?0x785337:dress?0x42302b:V;
 let base=[[-.51,.086,.021,.063],[-.485,.076,.048,.133],[-.425,.069,.059,.172],[-.29,.066,.056,.174],[-.118,.063,.046,.15],[.009,.055,.043,.166],[.197,.056,.041,.198],[.348,.062,.04,.188],[.449,.087,.038,.141],[.492,.11,.029,.099],[.51,.116,.018,.033]];
 cluster(()=>{
 loft(sole,base);loft(B,base.map(([x,y,r,z])=>[x,y-r*.771,r*.32,z*.996]));
 for(let j=1;j<10;j++){let [x,y,r,z]=base[j];box(I,x,y-r-.001,0,.035,.012,z*1.394,.005,0,0,j%2?.116:-.193)}
 if(slip){for(let s of both)curl(R,.025,[.284,.092,.01],[.258,.183,.016],[.127,.168,.107*s],[-.074,.087,s*.143]);return}
 loft(c,[[-.498,.19,.098,.081],[-.451,.221,.151,.145],[-.332,.218,.161,.159],[-.234,.192,.132,.15],[-.148,.219,.161,.134],[-.076,.246,.186,.14],[.036,.211,.167,.151],[.162,.165,.114,.181],[.281,.152,.082,.176],[.394,.149,.077,.148],[.463,.143,.052,.083],[.477,.133,.033,.024]]);
 if(boot){box(c,-.311,.415,0,.345,.381,.302,.081,-.035);box(I,-.306,.594,0,.361,.074,.316,.061);for(let j=0;j<2;j++)box(W,-.312,.472+j*.061,0,.351,.023,.314,.011)}
 let y=boot?.63:.357;oval(B,-.312,y,0,.15,.021,.126);ring(boot?W:I,-.314,y+.004,0,.155,.024,h,0,.809);
 for(let s of both){if(!dress)curl(boot?W:C,.017,[-.448,.221,s*.139],[-.279,.164,.157*s],[-.127,.181,.138*s],[.051,.26,.149*s],[.136,.235,.174*s]);curl(I,.009,[-.481,.14,.114*s],[-.31,.127,.166*s],[-.092,.115,.144*s],[.186,.105,.186*s],[.401,.127,.149*s]);}
 for(let i=0;i<6;i++){let x=-.133+.059*i,y=[.411,.436,.416,.381,.345,.294][i];for(let s of both){oval(boot?G:I,x,y-.025,s*.094,.016,.011,.016);curl(dress?B:tan,.008,[x,y-.047,s*.094],[x+.024,y+.012,0],[x+.053,y-.045,-s*.095])}}
 if(boot)for(let j=0;j<3;j++)rod(tan,[-.137,.441+j*.054,-.103],[-.137,.464+j*.054,.102],.009);
 },0,skate?.249:0,0);
 if(skate){box(I,0,.237,0,.914,.094,.078);for(let j=-1;j<=2;j++)wheel(j*.231-.118,.114,0,.113)}break}
 case 'jacket':case 'shirt':case 'parka':case 'vest':{
 let vest=name==='vest',shirt=name==='shirt',long=name==='parka',c=vest?O:shirt?C:V,d=long?.94:.712;
 let body=turn(c,0,0,0,[[0,.02],[.242,.02],[.247,.059],[.217,d*.41],[.236,d*.75],[.261,d-.063],[.196,d-.012],[.102,d+.036],[.086,d+.011],[0,d-.017]],'y',72);body.scale.z=.537;
 for(let y of [.04,d+.038])ring(I,0,y,0,y<.1?.244:.112,.015,h,0,y<.1?.537:.72);
 oval(B,0,d+.037,0,.107,.016,.073);for(let s of both){
 if(!vest)cluster(()=>{
 let b=shirt?.243:d*.805;rod(c,[0,-b,0],[0,0,0],shirt?.105:.067,.102);oval(c,0,0,0,.102,.091,.097);can(shirt?C:I,0,-b,0,shirt?.105:.068,.043);for(let j=0;j<(long?6:2);j++)ring(c,0,-b*(long?.153+j*.151:.866+.046*j),0,shirt?.105:long?.098-.005*j:.072,.004,h)},.241*s,d-.101,0,.061,0,s*(shirt?.53:.277));
 if(!shirt){box(c,.119*s,.23,.104,.134,.148,.041,.012,.041*s,0,.262*s);box(vest?C:V,.119*s,.289,.127,.146,.044,.024,.006,.041*s,0,.262*s);disk(G,.111*s,.287,.143,.009,.005)}
 if(long&&s===1){for(let j=0;j<7;j++)ring(0x475d51,0,.105+j*.104,0,.234-.014*Math.sin(j*.68),.008,h,0,.534)}
 }
 if(vest)for(let j=0;j<2;j++)ring(C,0,.339+j*.114,0,.23,.022,h,0,.52);
 curl(I,.007,[0,.03,.138],[0,d*.37,.117],[0,d*.65,.121],[0,d-.067,.142],[0,d+.04,.078]);for(let j=0;j<7;j++)disk(shirt?white:G,.012,.085+j*(d-.094)/7,.136,.01,.016);break}
 case 'shuttlecock':{
 oval(C,0,.109,0,.112,.109,.112);can(white,0,.165,0,.111,.094);ring(V,0,.193,0,.114,.012,h);circle(16,(a,b,t)=>{rod(C,[.095*a,.193,.095*b],[.271*a,.667,.271*b],.006);let o=oval(white,.235*a,.583,.235*b,.014,.148,.056,-.343);o.rotation.order='YXZ';o.rotation.y=-t});for(let j=0;j<3;j++)ring(C,0,.322+j*.041,0,.142+j*.015,.009,h);break}
 case 'lighter':{box(M,0,.336,0,.532,.669,.191,.053);box(I,0,.47,0,.531,.013,.194,0);box(M,-.27,.44,0,.038,.134,.131);for(let j=0;j<5;j++)box(I,-.271,.418+.014*j,0,.042,.004,.132,0);break}
 case 'charger':{box(C,0,.364,0,.568,.704,.509,.091);for(let s of both)box(M,.119*s,.876,0,.044,.364,.162,.006);for(let j=0;j<2;j++){box(I,0,.236+j*.216,.251,.242,.084,.018,.036);box(U,0,.236+j*.216,.264,.16,.016,.011,.005)}break}
 default:return false;
 }return true;
};
