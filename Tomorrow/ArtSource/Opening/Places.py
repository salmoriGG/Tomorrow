from Ink import *
if fine:import Weathering as detail

def sky(dark=False):
    rect(0,0,W,H,73 if dark else 235)
    for j in range(46):
        x,y=r(-500,1600),r(-40,550);w=r(113,660);h=r(12,87)
        c=pick([54,46,105,117] if dark else [203,217,251,239]);poly([(x,y),(x+w,y),(x+w*.25,y-h*.5)],c)
        for i in range(12):o(x+r(.18,.75)*w,y-h*.22,r(.061,.239)*w,r(.12,.65)*h,c)
    for j in range(120):
        x,y=r(-230,1610),r(0,540);l(x,y,x+r(31,328),y,pick([P,K]),r(.4,1.4))

def tower(x,y,w,h,c=K,ruin=False):
    rect(x,y-h,w,h,c);rect(x+w*.76,y-h,w*.24,h,min(248,c+26))
    if ruin:
        for i in range(9):
            a=x+w*r(.01,.99);l(a,y-h+r(-43,2),a,y-h+25,K,1.4);rect(a,y-h-r(0,26),w*.11,r(29,61),c)
    else:
        rect(x+.2*w,y-h-.14*w,.46*w,.16*w,c);l(x+.49*w,y-h-.14*w,x+w*.49,y-h-r(0,w),c,2)
    step=max(w*.151,7)
    for j in range(int(h/step)):
        for k in range(5):
            if r(0,1)<(.23 if ruin else .71):rect(x+w*(.042+.148*k),y-h+step*(j+.25),w*.09,step*r(.1,.57),min(250,c+pick([38,65,123])))
    if w>60:
        l(x+w*.756,y-h,x+w*.756,y,c,2);hatch(x+w*.81,y-h,int(h/5),0,5,w*.09,-3,c,1)
    if fine:detail.skyline(x,y,w,h,ruin)

def city(y=525,ruin=False):
    for lay,c in enumerate([166,96,21]):
        x=-55
        while x<W:
            w=r(25,108);h=r(41,235+54*lay)
            tower(x,y+lay*35,w,h,c,ruin);x+=w+r(-5,15)
    rect(0,y+68,1600,660,20)

def mast(x,y,s):
    with at(x,y,s):
        poly([(-82,0),(-8,-520),(8,-520),(82,0)],None,K,7)
        for j in range(11):
            w=80-6.5*j;z=-47*j
            l(-w,z,w-6,z-47,K,4);l(w,z,-w+6,z-47,K,3)
        for j in range(3):
            z=-465+j*70;w=120+j*16
            poly([(-w,z),(-24,z-32),(24,z-32),(w,z)],None,K,6)
            for q in [-1,1]:
                for i in range(6):rect(q*w-7,z+i*5,14,3)
                arc([(q*w,z+28),(q*w+340,z+252,q*w+740,z-60)],K,2)
        l(0,-507,0,-605,K,7)

def glass():
    sky();city(604);rect(0,0,1600,41);rect(0,562,1600,210)
    for j in range(7):
        x=38+291*j;rect(x,0,19,625);l(x+25,0,x+25,625,K,3)
    rect(0,142,1600,18);hatch(0,555,170,10,0,13,-82,33,1.5)

def mountains(y,c):
    x=-47;v=y;q=[(x,770)]
    while x<1666:
        x+=r(3,14);v=min(y+76,max(y-87,v+r(-16,16)));q.append((x,v))
    poly(q+[(1680,780)],c)

def wall():
    rect(0,0,1600,720,59)
    for i in range(5):
        x=401*i-38;rect(x,0,393,720,pick([34,87,119]));rect(x+7,0,3,720,166)
        for j in range(11):
            for z in [x+24,x+366]:o(z,j*74+27,6,6,41,171,2)
    for j in range(71):
        x,y=r(-30,1600),r(10,740);hatch(x,y,random.randint(3,17),4,-2,6,-r(5,91),42,1.2)
    for j in range(10):arc([(-230,j*14-86),(519,153+j*12,620,r(50,370),1709,-66+j*6)],K,r(4,15))
    for j in [81,1350,1498]:
        rect(j,0,41,720,22,K,4);rect(j+4,0,5,720,177)
        for y in [267,292,638]:rect(j-9,y,59,13,126,K,3)
    if fine:detail.locker()

def figure(x,y,s=1,kind=0,wind=False,flip=False):
    with at(x,y,s,flip):
        c=[22,189,73,9][kind];co=K if kind!=1 else 71
        poly([(-28,-126),(-25,-62),(-36,-10),(-37,-2),(-9,-2),(-8,-16),(-1,-74),(9,-10),(10,-2),(40,-2),(39,-10),(28,-19),(25,-101),(33,-136)],K)
        path([(-29,-5),(-15,-45,-15,-83)],None,132,2)
        path([(-24,-245),(-57,-233,-38,-192,-57,-155),(-53,-126),(-36,-119),(-32,-164),(-37,-86),(36,-98),(29,-151),(37,-115),(53,-122),(41,-222,31,-242,19,-242)],c,K,4)
        path([(-34,-230),(-23,-194),(-37,-128),(-31,-182),(-51,-151)],K);path([(28,-222),(22,-135),(40,-105),(58,-114),(47,-133)],K)
        rect(-19,-261,36,36,17);o(0,-268,26,32,25,K,2)
        if kind==0:poly([(-27,-256),(-35,-280),(-24,-276),(-31,-293),(-17,-291),(-11,-304),(1,-295),(19,-302),(16,-295),(34,-282),(21,-280),(28,-264)],K)
        if kind==1:o(-14,-279,18,17,K);o(-28,-271,13,12,K)
        if kind==2:
            path([(-32,-241),(-26,-277,-31,-301,0,-301),(29,-301,26,-276,36,-242),(2,-234,-18,-240,-32,-241)],215,K,3)
            hatch(-16,-262,7,6,0,4,19,77,1)
        path([(-29,-243),(-35,-225),(-6,-210),(27,-234),(21,-249)],K,104,1.5)
        if wind:
            path([(-10,-225),(-78,-254,-74,-210,-129,-239),(-85,-187,-62,-236,-25,-208)],K if kind!=2 else 187,K,2)
            rect(-36,-209,63,69,39,K,3);rect(-32,-207,54,23,69,17,3);rect(-12,-196,12,25,K);hatch(-28,-168,5,3,0,12,-15,140,1)
        else:arc([(-33,-204),(-16,-180,28,-174)],co,2)
        line([(-19,-243),(-42,-226),(-48,-168)],201,2);l(27,-211,39,-146,148,1.5);l(28,-83,30,-24,96,2)
        if fine:detail.expedition(kind,wind)

def world(x,y,radius):
    o(x,y,radius,radius,119,251,5)
    for i in range(1130):
        a=r(-1,1);b=r(-1,1)
        if a*a+b*b>.996:continue
        z=sqrt(1-a*a-b*b);k=sin(7*a+2*b)+sin(12*b-3*a)+.42*cos(23*a+16*b)+.25*cos(38*a-32*b)
        xx=x+a*radius;yy=y+b*radius
        if k>.09:
            u=radius*r(.011,.107)*z
            path([(xx-u,yy),(xx-u*.49,yy-u*.77,xx+u,yy+u*.32),(xx+u*.17,yy-u*.29,xx,yy+u*.34)],216 if k>.5 else 161)
        if i%3==0:
            u=radius*r(.015,.173)*z;arc([(xx-u,yy),(xx,yy-u*.35,xx+u,yy-u*.22)],P,r(.8,5))
    o(x,y,radius,radius,None,P,6)
    path([(x-radius,y),(x-radius,y+radius*.55,x-radius*.45,y+radius,x,y+radius),(x+radius*.551,y+radius,x+radius,y+radius*.55,x+radius,y),(x+radius*.69,y+radius*.63,x-radius*.69,y+radius*.48,x-radius,y)],K)

def forest(x,y,n):
    for j in range(n):
        h=r(31,198);u=x+r(0,1600)
        l(u,y,u+5,y-h,K,4)
        for k in range(6):
            t=r(-.6,.6);z=y-h*r(.4,.82);line([(u,z),(u+h*t*.27,z-h*.098),(u+h*t*.34,z-h*.216)],K,2)

def radio(x,y,s=1):
    with at(x,y,s):
        poly([(0,0),(127,-67),(735,-67),(617,0)],116,K,6);poly([(617,0),(735,-67),(735,257),(617,321)],27,K,5)
        hatch(627,16,25,0,11,82,-46,79,2)
        rect(0,0,617,321,40,K,6);rect(10,12,597,299,143,215,2);rect(18,20,580,282,78,K,4)
        for i in range(5):l(142+i*14,-51,367+i*15,-51,K,3)
        line([(113,-27),(113,-112),(543,-112),(543,-27)],K,32);l(132,-122,524,-122,188,4)
        l(605,-45,732,-442,K,12);l(609,-46,736,-442,198,3);rect(579,-63,64,37,K)
        rect(37,41,236,233,14,186,3)
        for j in range(18):
            rect(45,48+12.3*j,219,6,82);l(46,49+j*12.3,262,49+j*12.3,149)
        rect(293,41,287,94,K,P,3);rect(306,54,261,68,232)
        for i in range(53):l(313+i*4.7,62,313+i*4.7,69+(12 if i%5==0 else 0),K,1.5)
        for j in [74,95,106,115]:l(315,j,558,j,64)
        l(412,49,412,128,K,5)
        for a,b,t in [(347,212,51),(488,214,65)]:
            o(a,b,t,t,K,161,3);o(a-3,b,t*.81,t*.81,60,164,2)
            for i in range(39):
                u=i*pi/19.5;l(a+t*.82*cos(u),b+t*.82*sin(u),a+t*.99*cos(u),b+t*.99*sin(u),157,2)
            l(a-t*.09,b-t*.32,a-t*.25,b-t*.77,P,4)
        for i in [33,584]:
            for j in [31,288]:o(i,j,6,6,K);l(i-3,j-3,i+2,j+2,172,2)
        arc([(702,211),(778,287,778,401,1078,226)],K,19)
        if fine:detail.dial()

def book(x,y,s=1,tilt=-.11,mode=0):
    with at(x,y,s,False,tilt):
        rect(-22,-22,691,448,K);rect(-8,-4,660,421,145,K,4);rect(0,0,646,406,P,K,3)
        for j in range(16):l(29,47+22*j,625,47+22*j,158,1.2)
        for i in [59,177,503,552]:l(i,22,i,387,132,2)
        for k in range(13):o(15,43+26*k,5,5,K);arc([(-26,43+26*k),(-11,29+26*k,16,44+26*k)],92,4)
        if mode==1:
            for i in range(15):
                x=r(298,370);y=r(130,237);a=r(65,130);o(x,y,a,a,None,K,1)
            for j in range(5):poly([(78+20*j,303),(289,36+j*5),(530,306-j*12)],None,K,2)
        else:
            for i in range(8):
                for j in [96,201,270,530]:
                    for k in range(4):l(j+k*7,59+i*22,j+k*7-2,71+i*22,34,2)
                    if i%3!=1:l(j-7,70+i*22,j+33,59+i*22,K,2)
        hatch(569,370,9,6,0,5,-33,81,1)
        if fine:detail.ledger(mode)

def pencil(x,y,s=1,angle=-.4,n=395):
    with at(x,y,s,False,angle):
        poly([(0,0),(68,-20),(n,-20),(n,17),(68,17)],184,K,3);poly([(0,0),(32,-9),(33,10)],K)
        rect(64,-19,n-64,9,K);rect(64,3,n-64,14,42);l(67,-6,n,-6,250,2)
        for j in [n-35,n-23,n-12]:rect(j,-19,6,35,K)
        l(34,0,64,-10,93);l(34,0,66,4,65)
        if fine:detail.graphite(n)

def cup(x,y,s=1,c=213):
    with at(x,y,s):
        o(18,124,153,23,K);o(90,49,46,51,K);o(95,49,28,32,121)
        path([(-88,0),(-80,110),(-65,145,66,145,80,110),(88,0)],c,K,5)
        poly([(-83,5),(-76,110),(-49,126),(-54,8)],65);hatch(-42,117,10,5,1,11,-38,68,1)
        o(0,1,90,23,P,K,5);o(0,1,80,17,62);o(0,6,69,10,K);arc([(-42,2),(4,-6,51,4)],211,2)
        for j in [16,113]:arc([(-85,j),(-36,j+26,54,j+20,82,j)],44,2)
        for j in range(12):o(r(38,67),r(26,63),r(.6,2.1),c=21)
        if fine:detail.enamel(c)

def grain(x,y,s=1):
    with at(x,y,s):
        arc([(0,0),(-6,-105,32,-217,73,-332)],K,4)
        for i in range(13):
            a=33+2.6*i;b=-201-i*8.5;z=(i%2*2-1)*14
            path([(a,b),(a+z,b,a+z*1.4,b-27),(a+1,b-12,a,b)],K);l(a+z,b-21,a+z*2.7,b-66,K,1)
        path([(2,-44),(16,-115,73,-157,94,-187),(66,-137,48,-140,2,-44)],29)

def flower(x,y,s=1):
    with at(x,y,s):
        arc([(0,0),(104,16,207,-12,377,47)],K,7);path([(138,4),(187,-57,232,-24,291,-64),(226,-9,199,3,138,4)],K)
        for i in range(14):
            with at(0,0,1,False,i*pi/7):
                path([(0,0),(13,-13,12,-72,48,-73),(79,-28,30,-23,0,0)],P,K,2);l(13,-9,39,-56,92,1.6)
        o(0,0,18,18,K)

def station(x,y,s):
    with at(x,y,s,False,-.24):
        for a in [-1,1]:
            rect(-445,-10,890,22,107,K,3)
            for j in range(2):
                u=a*(182+j*155)-70;rect(u,-132,140,261,31,P,4)
                for i in range(10):l(u+14*i,-132,u+14*i,128,148,1.6)
                for i in range(17):l(u,-129+15*i,u+140,-129+15*i,174,2)
        rect(-47,-172,94,332,127,P,3);rect(-42,-166,19,318,238);o(0,-171,46,18,P,K,4)
        for j in range(8):rect(-59,-143+j*37,118,12,K,P,2)
        o(0,0,167,77,None,K,33);o(0,0,167,77,None,179,27);o(0,0,166,80,None,P,5)
        rect(-113,-24,223,50,92,P,2);o(0,0,62,62,47,P,6);o(0,0,38,38,K,P,2)
        for i in range(32):
            t=pi*i/16;l(144*cos(t),63*sin(t),184*cos(t),83*sin(t),K,3)
        l(0,-180,0,-247,P,5)
        if fine:detail.truss()
