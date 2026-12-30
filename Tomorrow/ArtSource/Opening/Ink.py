from PIL import Image,ImageDraw,ImageOps,ImageFilter
import random, math, re, sys
from math import sin,cos,pi,sqrt
from contextlib import contextmanager
from pathlib import Path
import numpy as np

home=Path(__file__).resolve().parents[2]
fine='--fine' in sys.argv
if fine:sys.argv.remove('--fine')
out=home/('ArtSource/Opening/Plates' if fine else 'Assets/Resources/Opening')
out.mkdir(exist_ok=True)
S=2
W,H=1600,720
K=9
P=248
r=random.uniform
pick=random.choice

def begin(v=245):
    global im,d,mat
    im=Image.new('L',(W*S,H*S),v);d=ImageDraw.Draw(im);mat=(S,0,0,S,0,0)

def pt(x,y):
    a,b,c,e,u,v=mat
    return (round(a*x+c*y+u),round(b*x+e*y+v))

@contextmanager
def at(x,y,s=1,flip=False,tilt=0):
    global mat
    prior=mat
    a,b,c,e,u,v=mat;f=-s if flip else s;m,n=cos(tilt),sin(tilt)
    mat=((a*m+c*n)*f,(b*m+e*n)*f,(c*m-a*n)*s,(e*m-b*n)*s,*pt(x,y))
    yield
    mat=prior

def weight(w):return max(1,round(w*math.hypot(*mat[:2])))
def line(q,c=K,w=1):d.line([pt(x,y) for x,y in q],fill=c,width=weight(w),joint='curve')
def l(x,y,u,v,c=K,w=1):line([(x,y),(u,v)],c,w)
def poly(q,c=K,b=None,w=1):
    if c!=None:d.polygon([pt(x,y) for x,y in q],fill=c)
    if b!=None:line(q+[q[0]],b,w)
def rect(x,y,w,h,c=K,b=None,t=1):poly([(x,y),(x+w,y),(x+w,y+h),(x,y+h)],c,b,t)
def o(x,y,a,b=None,c=K,edge=None,w=1):
    if b==None:b=a
    if abs(mat[1])+abs(mat[2])<.01:
        x,y=pt(x,y);a,b=abs(mat[0])*a,abs(mat[3])*b
        d.ellipse((x-a,y-b,x+a,y+b),fill=c,outline=edge,width=weight(w));return
    poly([(x+a*cos(j*pi/32),y+b*sin(j*pi/32)) for j in range(64)],c,edge,w)
def path(q,c=K,b=None,w=1):
    p=[q[0]]
    for v in q[1:]:
        if len(v)==2:p.append(v);continue
        x,y=p[-1]
        for i in range(1,33):
            t=i/32;u=1-t
            if len(v)==4:p.append((u*u*x+2*u*t*v[0]+t*t*v[2],u*u*y+2*u*t*v[1]+t*t*v[3]))
            else:p.append((u**3*x+3*u*u*t*v[0]+3*u*t*t*v[2]+t**3*v[4],u**3*y+3*u*u*t*v[1]+3*u*t*t*v[3]+t**3*v[5]))
    if c!=None:poly(p,c)
    if b!=None:line(p,b,w)
def arc(q,c=K,w=1):path(q,None,c,w)
def hatch(x,y,n,dx,dy,lenx,leny,c=K,w=1):
    for j in range(n):
        t=r(.72,1.19);l(x+dx*j,y+dy*j,x+dx*j+t*lenx,y+dy*j+t*leny,c,w*r(.6,1.35))
def dust(n,c=P,size=2):
    for i in range(n):
        x,y=r(-5,1600),r(-5,720);a=r(.2,size)**1.13
        if i%3:o(x,y,a,a*.72,c)
        else:poly([(x,y),(x+a,y-a),(x+a*2.6,y-a),(x-a,y+a*1.8)],c)
def rays(x,y,n,c=K,a=80,b=800):
    for j in range(n):
        t=r(0,2*pi);z=r(a,b);v=r(.001,.005);u=r(b,b*2.2)
        poly([(x+z*cos(t),y+z*sin(t)),(x+u*cos(t-v),y+u*sin(t-v)),(x+u*cos(t+v),y+u*sin(t+v))],c)
def beam(x,y,w,h,c=P):poly([(x,y),(x+w,y),(x+h+w*3.2,720),(x+h,720)],c)

def finish(index):
    global im
    a=np.asarray(im.resize((W,H),Image.Resampling.LANCZOS),dtype=np.float32)
    y,x=np.ogrid[:H,:W]
    plate=(np.cos((x+.38*y)*1.12)+np.cos((y-.38*x)*1.12))*.5
    g=np.random.default_rng(700+index)
    grain=g.normal(0,4,(H,W));m=np.maximum(0,np.minimum(1,a/94))*np.maximum(0,np.minimum(1,(255-a)/86))
    if fine:
        screen=(np.cos((x+.36*y)*1.59)+np.cos((y-.36*x)*1.59))*.5
        a+=grain*.79+np.where(screen>1-a/129,74,-78)*m*.86
        a-=np.maximum(0,((x-801)/904)**2+((y-360)/462)**2-.46)*17
    else:a=a+grain+((plate>(.92-a/140))*120-a*.48)*m
    a=np.clip(a,3,254).astype('uint8');im=Image.fromarray(a)
    im.save(out/f'{index:02}.png',compress_level=3)

def panel(x,y,w,h,fn,slant=0,gap=8):
    global im,d,mat
    dst=im;tmp=Image.new('L',dst.size,255);im=tmp;d=ImageDraw.Draw(im);fn()
    im=dst;d=ImageDraw.Draw(im);mask=Image.new('L',im.size,0)
    q=[(x+slant,y),(x+w+slant,y),(x+w,y+h),(x,y+h)]
    ImageDraw.Draw(mask).polygon([pt(*v) for v in q],255);im.paste(tmp,(0,0),mask);line(q+[q[0]],P,gap)

def eye(x,y,s=1,shut=False,female=False):
    if fine:
        from Etching import iris
        return iris(x,y,s,shut,female)
    with at(x,y,s):
        path([(-63,-37),(-38,-57,1,-43,44,-34),(55,-40),(43,-28),(-6,-33,-32,-49,-63,-37)])
        if shut:
            path([(-62,-5),(-24,13,6,12,39,1),(21,21,-30,16,-62,-5)]);arc([(-52,1),(-12,29,27,9)],K,1);return
        path([(-52,-1),(-26,-22,5,-22,35,-2),(16,18,-28,19,-52,-1)],255)
        o(3,-3,16,17,K);o(4,3,11,10,89);o(6,-3,9,12,K);o(10,-9,4,4,255);o(-3,6,2,2,P)
        path([(-67,-14),(-50,-7),(-24,-25,10,-25,40,1),(0,-16,-20,-16,-50,2),(-58,-4)])
        arc([(-49,-22),(-27,-34,13,-28,32,-8)],K,1.8);arc([(-49,3),(-12,24,31,4)],K,1.8)
        arc([(-33,17),(-13,25,1,19)],54,1)
        if female:
            for i in range(6):l(-48+i*5,-3-i*2,-62+i*6,-13-i*2,K,1.8)
        else:hatch(-56,11,7,4,1,-6,10,53,1)

def face(kind,x,y,s=1,flip=False,tilt=0,mood='still'):
    with at(x,y,s,flip,tilt):
        woman=kind in ['Ellie','Aveline','Elena'];bob=kind=='Ellie';boy=kind=='Boy';dad=kind=='Marcus';cole=kind in ('Cole','Student') or boy
        coat=212 if kind in ['Aveline','Elena'] else 28 if not bob else 143
        if bob:path([(-133,-35),(-163,58,-124,146,-177,213),(-74,206,19,217,127,151),(136,-14)],142,K,5)
        if woman and not bob:
            o(-147,1,79,74,K);o(-172,-7,64,64,K);arc([(-211,42),(-290,-73,-109,-106,-103,8)],K,2)
            for i in range(13):arc([(-206+r(-15,20),29+r(0,20)),(-263+i*3,-53,-150,-103+i*4,-121,-32)],83,1.7)
        path([(-98,60),(-80,143,-113,183),(-303,268),(-372,446),(370,460),(284,310),(33,199),(38,91)],K,K,4)
        path([(-92,92),(-82,147,-97,187),(-21,278),(48,250),(34,143)],162,K,4)
        path([(-76,91),(41,108),(36,218),(-8,200),(-59,160)],K)
        if not bob:
            path([(-84,143),(-234,212,-335,219,-412,357),(-455,552),(422,553),(357,395,316,295,262,279),(70,192),(47,238),(6,286)],coat,K,6)
            path([(-111,146),(-228,189),(-139,223),(-187,246),(42,394),(-34,288)],63 if not woman else P,K,5)
            path([(-90,133),(-158,131),(-145,199),(-19,273),(13,325),(-16,261)],coat,K,5)
            path([(36,191),(92,181),(142,242),(91,239),(114,287),(20,378),(67,266)],coat,K,5)
            path([(91,239),(157,242),(199,290),(169,278),(276,403),(97,303)],K)
            path([(-221,231),(-329,290,-286,305,-338,385),(-346,298),(-308,257)],K)
            arc([(-158,163),(-137,188,-51,248)],P,2);hatch(-198,253,21,6,4,-23,26,64,1.6)
            if kind=='Aveline':o(121,218,11,11,K);o(121,218,6,6,225)
            for j in range(9):l(-268+j*7,250-j*2,-305+j*6,283-j*4,P if not woman else K,1.5)
        else:
            path([(-193,180),(-371,304),(-433,460),(408,460),(295,271),(107,174)],coat,K,5)
            path([(-159,111),(-247,156,-174,210,-194,229),(-180,271,-55,298,-10,331),(50,388),(96,312),(196,254,187,201,136,182),(106,129),(3,210)],K,K,6)
            for i in range(11):arc([(-167,155+i*5),(-89,243+i*3,19,203+i*13,135,183+i*6)],72 if i%3 else 135,r(1,3))
            path([(8,269),(133,225),(196,262),(123,443),(21,404),(74,298)],K);hatch(103,293,11,7,-2,-22,73,77,2)
        if fine:
            from Etching import portrait,locks,clothes
            clothes(kind);portrait(kind,mood)
        else:
            jaw=106 if dad else 81 if cole and not boy else 64
            path([(-122,-30),(-126,-156,21,-193,94,-115),(133,-85,121,-35,124,-14),(128,6,119,19,125,32),(145,61),(126,68),(125,90),(115,104),(114,130),(108,151,jaw,139 if boy else 161),(13,135 if dad else 120,-60,98,-73,61),(-103,70),(-129,25,-122,-30)],241,K,4)
            path([(-98,-44),(17,-110),(103,-70),(68,-43),(14,-61),(-12,-8),(-45,-22),(-46,38),(-16,100),(30,141),(-64,80),(-88,17)],179)
            path([(-93,-34),(-37,-78),(51,-67),(5,-54),(-21,-6),(-42,-17),(-59,45),(-50,75),(-99,47)],66)
            path([(76,-29),(103,-10),(95,14),(120,59),(100,54),(94,61),(87,32)],190)
            arc([(85,6),(89,23,89,31,100,44)],K,1.6);path([(87,59),(95,55),(103,62),(115,60),(102,66)])
            arc([(111,64),(119,68,125,64)],K,1.5)
            o(-85,26,29,39,202,K,4);arc([(-100,21),(-99,-5,-68,1,-77,26),(-92,25,-84,43,-75,44)],K,3)
            o(-99,30,4,9,K);hatch(-49,42,16,5,4,-12,15,65,1.15)
            if not dad:eye(24,8,1.13 if bob or boy else .93 if woman else .87,mood=='closed',woman)
            eye(109,4,.444,mood=='closed',woman)
            if mood=='warm':
                arc([(61,85),(86,100,118,88)],K,2.7);arc([(90,100),(104,101,111,98)],83,1.3)
            elif mood=='call':path([(58,92),(79,79,108,86,122,85),(112,103,95,103,58,92)]);l(81,90,109,90,P,2)
            else:
                path([(61,94),(83,85,97,90,121,87),(102,94),(94,92)]);arc([(86,103),(96,107,107,102)],K,1.6)
            if bob:
                for i in range(12):o(r(-4,58),r(37,49),r(.65,1.4),c=95)
        if dad:
            path([(-4,124),(56,163,90,172,108,137),(73,151),(16,120)],64)
            for i in range(90):
                u=r(10,102);v=112+u*.42+r(-22,7);l(u,v,u+2,v-6,39,r(.6,1.6))
            l(-81,-11,101,-36,K,8);path([(-22,-23),(61,-34),(66,7),(52,48,-27,35,-22,-23)],K);arc([(-15,-14),(-3,29,38,20,57,8)],108,1.8)
            for j in range(3):arc([(-28,-49-j*7),(12,-61-j*6,83,-51-j*9)],81,1.4)
        if fine and (cole or bob):locks(kind)
        elif cole:
            path([(-135,86),(-119,53),(-158,61),(-145,8),(-174,23),(-158,-61),(-185,-57),(-120,-118),(-162,-126),(-78,-150),(-101,-177),(-20,-172),(0,-213),(13,-178),(82,-196),(71,-176),(137,-162),(101,-153),(157,-102),(125,-105),(153,-51),(105,-87),(121,-26),(75,-65),(62,-19),(41,-52),(3,-10),(12,-54),(-48,-3),(-38,-47),(-62,43),(-79,-8),(-113,-13),(-102,21),(-114,53)],K)
            for i in range(44):
                q=r(-140,122);v=-161+q*q*.0024;arc([(q,v+r(-23,19)),(q+r(-49,32),v+18,q+r(-60,11),v+r(40,96))],pick([24,39,74,120]),r(.5,1.7))
            path([(-139,-92),(-58,-183,2,-152),(-35,-143),(-10,-139),(-70,-120),(-55,-135)],78)
            arc([(-80,-141),(-45,-179,105,-186,148,-83)],K,2);arc([(-6,-97),(-44,-55,-34,-34,-68,7)],K,2)
        elif bob:
            path([(-145,199),(-125,90,-204,-82,-98,-149),(-25,-201,100,-182,130,-100),(151,-61,142,-4,153,31),(119,-9),(93,-64),(108,-13),(70,-57),(72,-20),(40,-56),(30,-19),(16,-66),(-22,39,-48,111,11,198),(-61,189),(-114,149)],202,K,4)
            path([(-118,-91),(-112,44,-82,112,-22,186),(-98,158),(-127,111)],68)
            path([(-86,-144),(6,-223,135,-133,122,-78),(68,-113),(89,-74),(15,-124),(-54,-97),(-17,-126)],P)
            for j in range(22):
                u=-142+j*5;arc([(u,-70+r(-42,32)),(u+14,51,u+6,123,u+r(-30,75),171+r(-38,38))],pick([50,70,124,250]),r(.65,2.3))
            for i in range(2):l(-104,-39+10*i,-60,-57+10*i,K,5)
        else:
            path([(-144,24),(-211,-122,-84,-177,19,-170),(96,-164,151,-123,135,-43),(116,-58),(101,-90),(67,-119),(20,-69,-68,-77,-71,19),(-103,-15),(-122,8)],K)
            for j in range(18):arc([(75-j*3,-126-j*2),(8,-93-j*3,-92,-134-j,r(-172,-120),r(-56,2))],pick([57,89,132]),r(.5,2))
            if not dad:
                arc([(63,-146),(-18,-48,-73,-89,-47,54)],K,5);arc([(67,-146),(26,-55,-69,-92,-35,85)],K,1.5);arc([(-96,61),(-146,133,-92,147,-153,198)],K,3);o(-82,61,5,8,P,K,2)
            else:
                for i in range(21):l(-121+2*i,-54+i*.2,-98+i*2,-3-i*2,80,1.6)
        if fine and not (cole or bob):locks(kind)
        if kind=='Elena':
            for i in range(7):o(-127+11*sin(i*3),83+i*18,22-i,28,K,127,2)
        if kind=='Aveline':arc([(-158,13),(-106,54,-205,140,-140,188)],K,2)

if __name__=='__main__':
    random.seed(0);begin(175);rays(932,330,170,233,150,1300)
    face('Aveline',311,253,1.42,False,-.075,'warm');face('Ellie',1288,270,1.42,True,.079,'warm');face('Cole',800,305,1.57,False,.055);finish(0)
