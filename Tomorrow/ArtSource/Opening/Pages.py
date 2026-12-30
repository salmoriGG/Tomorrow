from Places import *
from PIL import Image,ImageDraw

def frame(index):
    random.seed(9183+index);begin()
    def split(x,fn,slant=85):panel(x,-16,1900,752,fn,slant,12)
    def dustsky():sky(True);city(550,True);dust(1700,216,3)
    if index==0:
        random.seed(0);begin(175);rays(932,330,170,233,150,1300)
        face('Aveline',311,253,1.42,False,-.075,'warm');face('Ellie',1288,270,1.42,True,.079,'warm');face('Cole',800,305,1.57,False,.055)
    elif index==1:
        wall();beam(363,0,94,536);rect(0,505,1600,215,17);poly([(727,505),(891,505),(1238,720),(848,720)],206)
        radio(22,173,1.12);book(994,417,.896,.082);pencil(955,610,1.23,-.31,198);dust(600,P,1.46)
    elif index==2:
        wall();beam(-180,0,362,797);face('Ellie',421,335,2.11,False,-.214,'call');dust(250,P,1.42)
        def detail():
            rect(0,0,W,H,K);beam(963,0,136,141);dust(457,P,2)
            poly([(968,544),(1116,439),(1124,352),(1112,271),(1128,252),(1152,274),(1176,350),(1196,362),(1258,233),(1274,161),(1293,183),(1280,343),(1387,199),(1414,189),(1415,217),(1339,365),(1471,261),(1497,266),(1487,292),(1385,409),(1505,375),(1522,392),(1514,409),(1394,488),(1319,577),(1082,746)],46,248,3)
            poly([(1084,524),(1184,497),(1265,365),(1291,279),(1305,556),(1230,656)],209);hatch(1129,562,30,5,-4,93,-104,58,1)
        split(811,detail)
    elif index==3:
        glass();face('Elena',376,301,1.67,False,.163,'warm');face('Boy',1151,449,1.154,True,.18)
        poly([(0,604),(1600,563),(1600,720),(0,720)],K);book(505,597,1.06,-.058);pencil(658,644,.87,-.196)
    elif index==4:
        wall();rect(300,19,850,701,P);rays(748,315,97,199,213,718);face('Marcus',542,307,1.97,False,.14,'warm');face('Boy',1148,542,1.43,True,.128,'closed');dust(90,P)
    elif index==5:
        sky();city(456);rect(0,495,1600,225,173)
        for k in range(420):
            x,y=r(-132,1600),r(494,720);l(x,y,x+r(5,148),y,pick([P,19,130]),r(1,6))
        mast(252,614,1.29);forest(-60,733,36)
        def land():
            sky();o(1276,222,144,144,P);mountains(331,121);mountains(434,48);rect(0,496,1600,280,214)
            for k in range(290):
                x,y=r(559,1640),r(491,739);z=(y-491)/8+6
                line([(x,y),(x+z,y+z*.15),(x+z*1.6,y+z*.64)],K,r(.6,3))
            forest(774,558,24);forest(766,693,17);hatch(764,123,183,7,1,198,-54,106,1)
        split(824,land,181)
    elif index==6:
        rect(0,0,W,H,8)
        for a in [-1,1]:
            for j in range(10):
                x=800+a*(127+107*j);z=j*26;rect(x,0,86,H,23,144,2)
                for k in range(21):
                    y=k*36-4;rect(x+4,y,77,26,28,127,1);rect(x+12,y+4,54,12,7);o(x+72,y+8,2,2,P)
                    for i in range(8):rect(x+13+6*i,y+18,4,3,pick([251,188,13]))
        rays(800,358,169,96,121,1213)
        for j in range(20):o(804,363,86+j*13,86+j*13,None,pick([55,110,215]),1 if j%5 else 4)
        for j in range(57):
            t=j*.11;u=cos(t);v=sin(t);l(804+u*239,363+v*239,804+u*289,363+v*289,P,2)
        o(804,363,190,190,27,P,6);o(804,363,155,155,K,126,3);o(804,363,82,82,177,246,6);o(804,363,56,56,K);o(847,311,29,29,P)
    elif index==7:
        sky();city(478,True);dust(800,20,2);rect(0,595,1600,130,K)
        for z in range(3):
            for i in range(35):
                x=r(-96,1650);figure(x,646+71*z,r(.4,.67)+z*.3,3)
                if i%4==0:
                    h=r(153,342);l(x,531,x-4,h,K,5);rect(x-71,h-75,128,82,pick([P,175]),K,5);o(x-7,h-36,29,29,None,24,4);l(x-7,h-63,x-7,h-9,25,4);l(x-7,h-43,x-26,h-20,25,4);l(x-7,h-43,x+14,h-20,25,4)
        def loss():
            rect(0,0,W,H,11);rays(1191,311,245,87,96,941);flower(1088,331,1.59);dust(858,P,3)
            for i in range(24):
                x,y=r(933,1655),r(-51,741);path([(x,y),(x+58,y+13,x+59,y-47),(x+29,y-8,x,y)],P)
        split(919,loss,-162)
    elif index==8:
        glass();rect(0,433,W,296,46)
        for side in [-1,1]:
            for j in range(6):
                w=108+j**2*26;x=800+side*(90+j**2*9);y=391+j*j*7
                with at(x,y,w/366,side==-1):
                    rect(0,0,507,70,155,K,9);rect(-5,75,528,21,K);rect(75,-28,177,33,233,K,5)
                    for k in [1,431]:rect(k,-127,11,344,50,K,3);o(k+6,-127,11,11,K);l(k,-114,k+83,-114,K,8)
                    hatch(12,25,53,9,0,21,30,77,1)
        figure(786,570,.725);poly([(776,568),(813,568),(891,720),(725,720)],K);dust(405,P,1.3)
    elif index==9:
        rect(0,0,W,H,25);hatch(0,9,353,7,1,-130,410,112,1);book(62,134,1.37,-.067,1);pencil(214,628,1.5,-.735)
        def exam():
            rect(0,0,W,H,186);rays(1291,289,202,P,64,671);face('Student' if fine else 'Cole',1204,392,2.51,True,-.237)
        split(838,exam,151)
        def lens():
            rect(0,0,W,H,K);o(330,5,166,153,68,188,6);o(330,7,116,116,K,197,5);o(330,13,71,71,51,P,2);o(352,26,14,14,P)
        panel(-10,-10,677,162,lens,82,8)
    elif index==10:
        rect(0,0,W,H,K);rays(729,340,393,152,174,1015);dust(390,P,2)
        for j in range(7):o(763,347,272-j*8,272-j*8,229 if j==0 else None,37,3)
        for s in [-1,1]:
            arc([(753,510),(760+s*241,430,751+s*145,272,771+s*107,208)],28,6)
            for j in range(13):
                t=j*.169+.12;x=763+s*162*sin(t);y=346+164*cos(t)
                with at(x,y,.623,s==-1,t*s-1.28*s):
                    for k in [-1,1]:path([(0,0),(23,-5,41,k*42,84,k*31),(72,k*59,38,k*69,0,0)],K)
        for i in range(6):l(763+97*cos(i*pi/3),349+97*sin(i*pi/3),763+97*cos((i+2)*pi/3),349+97*sin((i+2)*pi/3),39,4)
        o(763,349,95,95,None,K,3)
    elif index==11:
        glass();face('Aveline',441,318,1.92,False,.033,'warm')
        def sister():
            rect(0,0,W,H,116);rays(1192,403,147,241,151,732);face('Ellie',1242,354,1.91,True,-.17,'call');dust(234,248,1.5)
        split(832,sister,-109)
    elif index==12:
        glass();rect(0,399,W,378,65);poly([(338,399),(753,399),(1187,720),(261,720)],P)
        for j in range(31):l(0,410+j*10,1600,410+j*10,49,1)
        cup(364,344,1.38);cup(885,292,1.17,133);cup(1213,401,1.59,234);pencil(537,645,.96,-.225);dust(199,P,1.5)
    elif index==13:
        sky(True);o(773,365,231,231,P);rays(773,369,446,P,99,1381)
        for j in range(145):
            t=r(0,1);y=360-t*481;x=773+r(-1,1)*(40+t*t*813);a=r(40,127)*(t+.4)
            o(x,y,a,a*.76,10,204,2);o(x-12,y-7,a*.897,a*.719,pick([16,26,51]))
        for j in range(28):
            x=r(40,1500);y=r(110,401);arc([(773,387),(x,y-206,x+r(-135,135),y+32)],P,r(.7,2))
        for j in range(129):
            y=r(-80,303);x=761+r(-1,1)*(123+((303-y)/366)**2*668);a=r(21,103)
            o(x,y,a,a*.87,21,61,2);o(x+3,y-9,a*.825,a*.77,pick([9,14,19,34]))
        for j in range(73):
            x=r(676,839);poly([(774,351),(x,284),(x+r(-113,102),r(115,286))],pick([P,204,62]))
        poly([(0,601),(363,470),(719,323),(800,342),(1056,451),(1600,592),(1600,720),(0,720)],K)
        for i in range(54):
            x=r(178,1372);poly([(r(711,818),r(328,378)),(x,548),(x+r(-32,39),567)],pick([61,111,242]))
        for j in range(80):tower(j*23-21,749,r(27,51),r(52,253),K)
        dust(644,P)
    elif index==14:
        dustsky();o(817,146,69,69,153,221,3);mountains(646,124);forest(-63,714,69);mast(1327,682,.994);dust(2701,P,2.53);dust(1300,K,2.5)
    elif index==15:
        rect(0,0,W,H,8);dust(1050,234,1.81);world(337,983,884);station(1096,254,.933)
        for j in range(3):
            with at(656-j*176,273+j*78,1-j*.226,False,-.794):
                poly([(-717,9),(-16,-7),(75,0),(-12,11)],P);poly([(0,0),(-44,-37),(28,-14),(84,0),(12,12),(-44,33)],193,K,2);l(0,0,71,0,K,3)
    elif index==16:
        rect(0,0,W,H,82);o(241,137,64,64,174);mountains(323,115);mountains(381,31);rect(0,412,W,332,144)
        for j in range(33):
            x=j*84-643;poly([(792+(x-805)*.18,411),(x,720),(x+28,720)],K)
        for j in range(80):grain(r(-78,1615),r(458,702),r(.15,.69))
        for j in [77,188,531,812,1222,1369]:grain(j,765,r(.86,1.7))
        dust(1378,P,2.77)
    elif index==17:
        dustsky();mountains(572,54);mountains(623,154);mast(193,631,1.07)
        for j in range(300):
            x,y=r(0,1600),r(617,723);l(x,y,x+r(5,131),y-4,pick([P,K]),r(.5,4))
        if fine:
            import Ink
            mist=Image.new('L',Ink.im.size,222)
            Ink.im.paste(Image.blend(Ink.im,mist,.41))
        for i,x in enumerate([454,827,1193]):
            s=[1.29,1.62,1.22][i];figure(x,634,s,[1,0,2][i],True);poly([(x-30,626),(x+43,626),(x-280,712),(x-370,707)],23)
        for j in range(445):
            x,y=r(0,1800),r(-22,768);l(x,y,x-r(6,123),y+14,pick([P,188,79]),r(.4,2.4))
        dust(1516,P,3)
    elif index in (18,31):
        wall();book(13,39,1.51,.051);pencil(318,515,1.396,-.638,219)
        def portion():
            rect(0,0,W,H,18);beam(1404,-100,82,-569)
            for j in range(3):
                x,y=[(1147,187),(1415,375),(1114,559)][j];o(x,y,155,135,198,K,4);o(x,y,139,120,8,54,7);o(x,y,103,84,72,148,3)
                if fine:
                    for z in [115,121,144,148]:o(x,y,z,z*.865,None,152 if z<140 else 35,1.73)
                    for p in range(57):
                        t=p*.11;l(x+123*cos(t),y+108*sin(t),x+132*cos(t),y+115*sin(t),111,1.7)
                    arc([(x-99,y+5),(x-89,y+78,x+32,y+91,x+54,y+65)],193,2)
                count=7 if index==31 else (10,11,0)[j]
                for k in range(count):
                    a=k*2.399+.63*j;rad=27*sqrt(k)
                    with at(x+cos(a)*rad,y+sin(a)*rad*.78,1,False,a*.73):
                        o(0,0,15,6,223,K,1.5);l(-10,-1,6,-2,251,1.2)
        split(886,portion,102)
    elif index==19:
        wall();face('Aveline',1096,259,1.68,True,-.19,'call');book(225,601,1.25,-.045);pencil(389,681,1.55,-.32,177)
        def close():
            rect(0,0,W,H,224);eye(239,304,4.3,True);hatch(-8,61,97,5,1,5,112,109,1);hatch(137,422,65,6,2,-28,110,47,1)
        panel(-61,45,558,573,close,102)
    elif index==20:
        wall();radio(781,241,1.144);face('Ellie',349,326,1.93,False,.069,'call');dust(472,P,1.22)
    elif index==21:
        rect(0,0,W,H,7);dust(1319,P,1.68);world(526,407,360);station(437,197,.5)
        for j in range(5):
            o(505,357,513+15*j,543+19*j,None,104,9)
        poly([(771,720),(1034,0),(1600,0),(1600,720)],26)
        for j in range(10):l(971+j*13,20,769+j*13,726,111,3)
        with at(1281,338,1,False,.53):
            rect(-24,-285,48,428,167,P,3);rect(-8,-275,13,382,239);o(0,151,95,156,164,P,4);o(-5,150,76,123,51,K,4);arc([(-45,204),(-85,76,33,21)],P,6)
        for j in range(17):o(r(1140,1375),r(335,573),r(2,7),c=P)
    elif index==22:
        sky(True);city(610,True);mast(1017,625,1.08);mast(423,714,.81);dust(2016,215,2.37)
        for i in range(1,7):o(1015,32,88*i,88*i,None,234,2 if i%2 else 5)
        def dial():
            rect(0,0,W,H,10);radio(-596,44,1.774)
        panel(-118,-30,659,800,dial,201)
    elif index==23:
        wall();face('Cole',384,346,2.07,False,-.112)
        def trace():
            rect(0,0,W,H,13)
            for j in range(0,720,31):l(608,j,1650,j,71,1)
            for j in range(690,1620,31):l(j,0,j,720,68,1)
            for k in range(2):
                y=239+k*227
                for x in range(612,1610,3):
                    a=1 if 1001<x<1391 else r(.2,1)*26*(2+cos(x*.054)+sin(x*.143));l(x,y-a,x,y+a,P,1.6)
                l(628,y,1600,y,P,2)
            for x in [1001,1391]:line([(x,574),(x,125),(x+17,125)],P,3)
            hatch(1001,597,40,10,0,0,16,174,2)
        split(688,trace,147)
    elif index==24:
        wall();face('Aveline',1165,381,2.26,True,-.019,'call');rect(0,528,527,212,12);radio(-122,217,.93)
        def inset():
            rect(0,0,W,H,P);hatch(0,0,102,9,0,-64,375,177,1.6);eye(281,146,3.1,False,True)
        panel(-120,-17,721,292,inset,86)
    elif index==25:
        rect(0,0,W,H,8);dust(970,225,1.3);world(1263,994,822);station(471,293,.964)
        for i in range(4):arc([(591+i*12,390),(770,135,1204,140,1473,441+i*14)],P,1.7)
        for j in range(38):
            u=r(513,1430);v=r(272,507);o(u,v,5,5,245);l(u,v,1024,352,218,.8)
    elif index==26:
        sky();o(815,359,235,235,P);rays(813,329,351,249,208,1231);mountains(426,149);mountains(473,101)
        for j in range(43):
            x=j*41;v=abs(x-811)*.36;tower(x,660,r(29,82),v+r(55,129),31,True)
        mountains(623,13);forest(-8,692,26);dust(337,P,1.9)
    elif index==27:
        wall();beam(472,0,246,280);face('Ellie',376,295,1.681,False,.112,'warm');face('Aveline',1258,299,1.621,True,.075,'closed');cup(801,568,1.33);dust(306,P,1.34)
    elif index==28:
        rect(0,0,W,H,24);book(157,137,1.722,-.093);pencil(663,637,2.92,-.334,154);cup(143,31,1.79);dust(118,K,2)
        for j in range(3):l(403+j*39,519,412+j*39,597,K,6)
    elif index==29:
        wall();rect(512,57,576,739,K,P,3);rect(536,73,528,712,69,P,4);rect(561,93,478,696,P);rays(827,490,185,208,152,1035)
        for j in range(2):
            with at(1078 if j else 529,75,1,j==1):
                poly([(0,0),(-398,-131),(-398,792),(0,578)],64,K,12)
                for i in range(9):l(-364+i*8,0,-364+i*8,753,K,5)
                o(-135,282,95,139,K,190,6);o(-135,282,76,118,51,169,4)
                for k in range(6):l(-135,282,-135+77*cos(k*pi/3),282+111*sin(k*pi/3),K,15)
                o(-135,282,28,37,85,K,5)
        for i,x in enumerate([633,813,967]):figure(x,657,[1.21,1.53,1.094][i],[1,0,2][i])
        dust(1058,P,1.7)
    elif index==30:
        rect(0,0,W,H,K);hatch(0,717,243,7,0,113,-93,61,1);poly([(0,702),(833,406),(1600,665),(1600,720),(0,720)],61)
        for j in range(461):
            x,y=r(-22,1600),r(580,741);l(x,y,x+r(3,75),y-r(1,13),pick([31,14,88]),r(.5,3))
        o(805,549,126,126,238);grain(748,664,.688);dust(420,P,1.4)
    else:raise ValueError(index)
    if fine:
        from Weathering import weather
        weather(index)
    finish(index)

if __name__=='__main__':
    for i in (map(int,sys.argv[1:]) if sys.argv[1:] else range(0 if fine else 1,32)):frame(i)
    if not all((out/f'{i:02}.png').exists() for i in range(32)):sys.exit()
    pic=Image.new('RGB',(1500,8*180), '#141414');p=ImageDraw.Draw(pic)
    for i in range(32):
        x=i%4*375;y=i//4*180;pic.paste(Image.open(out/f'{i:02}.png').resize((366,164)),(x,y));p.rectangle((x,y,x+20,y+17),'#151515');p.text((x+2,y),str(i),fill='white')
    pic.save(home/'ArtSource/Reviews'/('NewStar.jpg' if fine else 'Opening.jpg'),quality=91)
