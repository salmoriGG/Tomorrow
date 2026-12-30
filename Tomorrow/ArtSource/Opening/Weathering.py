from Ink import *

def scuff(x,y,w,h,n,c):
    for j in range(n):
        u,v=r(x,x+w),r(y,y+h);a=r(.5,3)
        poly([(u,v),(u+a,v-a),(u+a*r(1,4),v-1),(u+a*.21,v+a*.37)],c)

def cable(x,y,u,v,sag):
    arc([(x,y),((u+x)/2,y+sag,u,v)],K,5)
    arc([(x,y-3),((u+x)/2,y+sag-3,u,v-3)],137,1.3)
    for j in range(1,11):
        t=j/11;xx=x+(u-x)*t;yy=y*(1-t)**2+2*t*(1-t)*(y+sag)+t*t*v
        l(xx-1,yy-5,xx+2,yy+5,17,2.3)

def dial():
    rect(39,43,230,228,14,127,3)
    for s in range(5):o(154,157,103-14*s,103-14*s,None,39+s*4,4)
    for j in range(34):
        y=49+j*6.45;l(43,y,265,y,94,2.2);l(43,y+1.3,265,y+1.3,19,1.1)
        for k in range(29):l(46+k*7.6,y,46+k*7.6,y+3,51,1.4)
    for j in range(5):
        x=311+j*52
        for i in range(9):l(x+i*4.86,92,x+i*4.86,97+(5 if i==0 else 0),K,1)
    poly([(324,53),(388,53),(345,122),(311,122)],252);poly([(394,53),(409,53),(362,122),(352,122)],252)
    for i in range(56):l(309+i*4.55,62,309+i*4.55,69+(9 if i%5==0 else 0),K,1.2)
    l(414,49,414,128,K,3);poly([(409,52),(419,52),(414,61)],K)
    for x,y,size in [(347,212,51),(488,214,65)]:
        for j in range(35):
            t=(j/34*1.53+.739)*pi;l(x+cos(t)*(size+4),y+sin(t)*(size+4),x+cos(t)*(size+7+(j%5==0)*4),y+sin(t)*(size+7+(j%5==0)*4),240,1)
        o(x,y,size*.65,size*.65,None,23,3);o(x,y,size*.59,size*.59,None,145,1.42)
        for j in range(6):arc([(x-size*.46+j*3,y+size*.21),(x-size*.37+j*3,y+size*.46,x+j*3,y+size*.42)],111,1.1)
    for j in range(4):
        x=245+58*j;rect(x,-45,43,20,198,K,2);rect(x,-29,43,9,27);l(x+3,-42,x+38,-42,252,2)
    rect(55,-26,127,15,K);hatch(62,-23,17,6.5,0,2,7,169,1.3)
    with at(457,-111,1,False,.13):
        for i in range(6):
            x=i*9;rect(x,-16,9,32,163,26,1);l(x+2,-11,x+7,10,46,.93)
    for j in range(12):
        x=32+j*48;l(x,16,x+41,16,198,1);l(x,303,x+42,303,19,1.6)
    for j in range(13):
        y=j*18+12;l(653,y,724,y-36,8,6);l(653,y+4,724,y-33,113,1.24)
    scuff(15,14,568,7,89,K);scuff(19,276,579,33,191,35);scuff(17,16,578,281,114,175)
    for i in range(14):
        x=r(27,252);y=r(272,297);line([(x,y),(x+7,y-8),(x+11,y-10)],218,1.12)
    with at(82,262,1,False,-.123):
        poly([(0,0),(89,0),(95,3),(93,7),(96,11),(95,23),(0,23),(3,17)],183,61,.87)
        for j in range(4):l(16+14*j,6,18+14*j,17,46,2)
        l(10,14,72,5,28,1.5)

def ledger(mode):
    for j in range(5):l(2,405+j*2,647,405+j*2,pick([39,124,202]),1)
    poly([(581,404),(645,340),(644,404)],157,64,1.6);poly([(581,404),(593,349),(646,339)],225,48,1.4)
    for i in range(6):l(591+i*6,379-i*6,596+i*6,391-i*6,87,1)
    scuff(0,1,21,408,156,147);scuff(1,367,561,36,69,173)
    with at(413,260,.88,False,-.11):
        for j in range(32):
            t=r(0,6.24);z=r(.12,1.33)
            arc([(92*cos(t),89*sin(t)),(95*cos(t+z*.45),92*sin(t+z*.45),92*cos(t+z),89*sin(t+z))],pick([217,194,208]),r(.5,1.9))
        for i in range(19):o(r(-76,99),r(-62,76),r(.45,2.9),c=203)
    if mode:return
    for i in range(8):
        for x,w in [(69,20),(133,39),(318,46),(407,74),(571,38)]:
            y=64+22*i
            if r(0,1)<.15:continue
            line([(x+j*2,y+r(-4,4)) for j in range(w//2)],pick([24,61,122]),1.21)
    l(63,235,618,235,44,1.7);l(63,239,618,239,80,.86)
    with at(532,12,1,False,.228):
        for j in [0,6]:arc([(j-7,32),(j-8,58,j+14,57,j+13,34),(j+13,0),(j+11,-9,j-7,-8,j-7,0),(j-7,32)],56,2.4)

def graphite(n):
    for i in range(9):l(34,r(-4,4),r(48,68),r(-15,14),87,.64)
    for j in range(14):
        x=r(67,n-15);y=r(-19,11);l(x,y,x+r(1,12),y+.82,pick([78,159,249]),1)
    poly([(62,-17),(70,-17),(66,0),(61,5),(65,12),(63,15),(59,12),(62,1)],124)
    for i in range(4):l(n-37+i*7,-17,n-37+i*7,11,191,1.3)

def enamel(c):
    arc([(-74,9),(-26,24,52,26,77,5)],P,2.25)
    arc([(94,17),(141,8,136,65,119,78)],241,4)
    path([(-5,25),(2,25),(10,101),(-2,101)],249)
    path([(38,22),(56,26),(54,107),(46,116)],167)
    for i in range(14):
        x=r(-60,41);v=126-x*x*.0028;poly([(x,v),(x+6,v-r(1,8)),(x+10,v)],51)
    scuff(-77,31,28,62,40,189);scuff(-31,77,56,35,17,127)
    path([(-42,20),(-33,26),(-18,23),(-19,28),(-39,31)],28)
    for i in range(5):l(-44+i*3,29,-34+i*3,37,37,.8)

def cracks(x,y,scale=1):
    with at(x,y,scale):
        q=[(0,0)]
        for i in range(14):
            x,y=q[-1];q.append((x+r(-13,22),y+r(4,23)))
            if i%4==1:line([(x,y),(x-8,y+6),(x-23,y+7),(x-42,y+24)],20,1.4)
        line([(x+2,y+3) for x,y in q],163,1.25);line(q,15,2)

def locker():
    for j in range(66):
        x,y=r(0,W),r(36,H);scuff(x,y,40,30,13,pick([20,151]));
        if j%8==0:cracks(x,y,r(.34,.9))
    for x in [245,1199]:
        with at(x,174,1,False,.023):
            rect(-62,-23,135,187,29,K,7);rect(-57,-17,111,158,96,K,3)
            for j in [-43,40]:
                for i in [-6,127]:o(j,i,6,6,K,159,1.35);l(j-3,i-3,j+3,i+3,204,1.6)
            for i in range(6):rect(-32, i*9,62,4,26)
            for j in range(3):
                rect(-42+28*j,63,24,51,47,K,2);rect(-39+28*j,74+(j%2)*11,18,15,208,K,2)
                l(-31+28*j,144,-31+28*j,171,K,11)
            scuff(-48,-8,99,119,65,20)
        cable(x-23,334,x-171,38,221);cable(x+41,342,x+209,23,303)
    for j in range(3):
        x=644+j*74;rect(x,0,19,99,107,8,3);rect(x-4,69,27,17,34,156,2)
        cable(x+7,93,x+201,0,255-j*45)
    for i in range(7):rect(1484,412+i*29,68,14,13,121,2)

def skyline(x,y,w,h,ruin):
    t=y-h
    if w>56:
        for j in range(4):l(x+3+j*4,y,x+3+j*4,t,42,.77)
        for j in range(1,int(h/33)):
            v=t+33*j;rect(x-2,v,w+3,3,27);l(x,v+3,x+w,v+3,125,1.1)
    if not ruin:
        if r(0,1)<.25:
            for j in range(4):l(x+9+j*5,t,x+9+j*5,t-r(22,57),33,1.4)
        return
    for i in range(7):
        u=x+r(1,w);v=t+r(-24,7);line([(u,v),(u-4,v-17),(u+r(-22,21),v-28)],26,r(.81,1.84))
    if w<42:return
    poly([(x+w*.44,t-1),(x+w*.92,t-18),(x+w*.87,t+35),(x+w*.45,t+21),(x+w*.58,t+14)],10)
    for i in range(5):l(x+w*.5+i*4,t+31,x+w*.8+i*3,t-r(9,36),65,1.8)
    if r(0,1)>.48:
        for j in range(3):arc([(x,t+j*7),(x+69,t+72+j*18,x+189,t-36)],12,1.6)
    cracks(x+w*.61,t+12,.5)

def expedition(kind,wind):
    if wind:
        rect(-30,-177,51,33,46,K,2.8);sew=161
        for i in range(9):l(-24+i*5,-168,-22+i*5,-168,sew,1.2)
        for i in [-27,13]:
            rect(i,-203,7,67,21,K,1);rect(i,-163,7,9,None,164,1)
        for j in range(4):l(-26,-136+j*3,14,-138+j*3,135,1.12)
        rect(-38,-134,68,19,83,K,2);o(-36,-124,9,9,129,K,2);o(-36,-124,5,5,None,K,1)
        for i in [-22,15]:rect(i,-135,6,22,K)
        rect(28,-195,13,41,132,12,2);rect(29,-193,11,3,42)
        l(37,-196,43,-248,23,2.6)
    for side in [-1,1]:
        x=side*21;line([(x,-68),(x-10,-42),(x+5,-48),(x-5,-20)],104,1.12)
        for i in range(5):l(x-7,-19+i*2,x+3,-19+i*2,96,.85)
    for i in range(14):
        x=-37+i*4;l(x,-103,x+5,-106,159,.81)
    if kind==2:
        for j in range(14):arc([(-24+j*3,-287),(-16+j*3,-286,-29+j*4,-247)],81,.86)
    else:arc([(-19,-261),(-2,-242,16,-260)],127,1.32)

def truss():
    for q in [-1,1]:
        with at(0,0,1,q<0):
            for j in range(25):
                x=115+j*13;rect(x,-6,9,12,49,205,1)
            for j in [153,305]:
                rect(j,-146,11,283,116,K,2);l(j+3,-143,j+3,133,248,2)
                for k in range(12):rect(j+1,-115+k*19,9,6,24)
            rect(186,-32,71,59,54,240,2);rect(189,-29,64,17,170,12,1)
            for i in range(6):rect(189+i*11,-7,6,26,211,K,1)
            arc([(224,-33),(241,-91,33,-81,18,-142)],220,1.53)
            for i in range(9):l(60+i*11,36,55+i*11,49,197,1.5)
            for j in [0,13]:arc([(43,-63),(113,-126-j,96,34+j,129,52)],P,1.61)
    for j in range(8):o(42*cos(j*pi/4),42*sin(j*pi/4),4,4,192,8,1)
    for i in range(18):rect(-34+i*3,-173,1.5,33,K)

def shutters():
    for j in [0,1]:
        with at(1078 if j else 529,75,1,j==1):
            for i in range(14):
                y=i*42;rect(-85,y,48,20,28,13,1.8);l(-84,y,-35,y,205,1.2)
                o(-56,y+10,5,5,117,K,2)
            for i in range(20):
                t=i*pi/10;x=-135+91*cos(t);y=282+136*sin(t);o(x,y,4,4,34,P,1.3)
            for i in range(7):
                x=-289+i*32;poly([(x,34),(x+16,40),(x+7,69),(x-12,63)],186,K,2)
            rect(-249,447,144,33,41,K,2);l(-246,449,-109,449,P,2)
            for i in range(3):rect(-237+i*42,454,31,19,87,K,1.2)
            scuff(-269,0,230,570,611,18);scuff(-298,88,201,493,281,162)
            for i in [142,380]:rect(-297,i,55,68,22,128,3);rect(-292,i+8,22,50,113,11,3)

def ground(y,amt):
    for j in range(amt):
        u=r(-62,1644);v=r(y,741);s=r(3,33)*(v-y+19)/(750-y)
        poly([(u-s*1.7,v+4),(u,v-s*.48),(u+s*.66,v-s*.32),(u+s,v),(u+s*.4,v+3)],pick([18,33,59]),K,.85)
        l(u-s*.51,v-s*.29,u+s*.59,v-s*.36,164,1.12)

def weather(index):
    if index==29:shutters()
    if index in (14,16,17,26):ground(658,184)
    if index in (1,3,12,28):
        for j in range(43):
            x=r(-11,1611);y=r(627,720);l(x,y,x+r(6,116),y+r(-3,4),pick([33,154]),.85)
    if index in (6,10):
        for j in range(116):
            t=j*pi/58;u=763 if index==10 else 804;v=347 if index==10 else 363;a=257 if index==10 else 183
            b=a-(13 if j%4==0 else 6);l(u+a*cos(t),v+a*sin(t),u+b*cos(t),v+b*sin(t),76 if index==10 else 204,1.92)
    if index in (13,14,17):
        for i in range(112):
            x=r(0,1600);y=r(0,720);s=r(2,9)
            poly([(x-s,y),(x,y-s*.65),(x+s*1.3,y-s*.82),(x,y+s*.53)],pick([17,29,242]))
    if index==30:
        for i in range(44):
            x=r(0,1600);y=r(9,492);s=r(1,4);l(x-s*1.5,y,x+s*1.5,y,210,.94);l(x,y-s*2,x,y+s*2,244,1.13)
