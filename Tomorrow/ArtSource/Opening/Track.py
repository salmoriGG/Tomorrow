import wave
from pathlib import Path
import numpy as np

folder=Path(__file__).resolve().parents[2]/'Assets/Resources/Opening'
lengths=[int(l.split()[1]) for l in (folder/'Reel.txt').read_text().splitlines()]
marks=np.cumsum([0]+lengths);rate=24000
y=np.zeros(int(marks[-1]*rate),np.float64);rng=np.random.default_rng(9183)

def noise(t,hz):
    return np.interp(t*hz,np.arange(int(len(t)*hz/rate)+2),rng.standard_normal(int(len(t)*hz/rate)+2))

def fx(shot,pos,duration,level,kind):
    i=int((marks[shot-1]+pos)*rate);n=int(duration*rate);t=np.arange(n)/rate
    wind=kind in ('air','ash','room','static','engine')
    fade=min(duration*.36,2.5) if wind else .003
    env=np.minimum(1,t/fade)*np.minimum(1,(duration-t)/(fade if wind else .06))
    if kind=='rumble':
        a=noise(t,62)+.38*noise(t,127)+.1*noise(t,400);env*=np.exp(-t*4/duration)*np.minimum(1,t/.08)
    elif kind=='step':a=.56*noise(t,132)+.22*noise(t,1190)+.07*noise(t,5800);env*=np.exp(-t*6/duration)
    elif kind=='scratch':
        a=(noise(t,4400)-noise(t,2600)*.38)*(.5+noise(t,24)*.37);env*=np.sin(np.pi*t/duration)**.65
    elif kind=='static':a=(noise(t,8200)+.51*noise(t,3000))*(.91+.2*noise(t,13))
    elif kind=='click':a=noise(t,2900)+.6*np.sin(5230*t);env*=np.exp(-52*t)
    elif kind=='cup':
        a=sum(np.sin(t*2*np.pi*freq)*np.exp(-t*decay)*amp for freq,decay,amp in [(822,6,.63),(1376,10,.35),(2920,13,.14),(651,12,.3)])+.6*noise(t,2300)*np.exp(-t*50)
    elif kind=='steel':
        a=.53*noise(t,111)*np.exp(-t*5)+.14*noise(t,1800)*np.exp(-t*17)+sum(np.sin(t*2*np.pi*f)*np.exp(-t*d)*a for f,d,a in [(103,3,.28),(236,5,.26),(420,3,.11),(768,6,.08),(2143,9,.08)])
    elif kind=='engine':a=noise(t,89)*.62+noise(t,371)*.15+.23*np.sin(2*np.pi*t*56)*(1+.39*noise(t,10))
    else:
        a=noise(t,91)*.69+noise(t,295)*.32+noise(t,1301)*(.038 if kind=='room' else .107)
        a*=.7+.23*noise(t,.77)+.12*noise(t,2.2)
        if kind=='ash':a+=.18*noise(t,4944)*(.58+.23*noise(t,4))
    y[i:i+n]+=level*(a*env)[:len(y[i:i+n])]

def bed(start,end,level,kind):fx(start,0,marks[end]-marks[start-1],level,kind)
bed(1,3,.047,'room');bed(4,6,.034,'room');bed(7,11,.06,'air');bed(8,9,.044,'engine');bed(12,17,.041,'room');bed(18,22,.1,'ash');bed(23,27,.047,'air');bed(26,29,.022,'static');bed(33,38,.068,'air')
for j,dt in [(1,.19),(6,2.3),(6,2.75),(13,1.7),(22,2.47),(26,.17),(28,.2),(30,.22),(32,5.4),(35,.58),(37,1.51)]:fx(j,dt,.115,.162,'click')
for j in [4,5,12,13,14,23,25,36]:
    for k in range(10):fx(j,.58+k*.279+rng.random()*.1,.091+rng.random()*.17,.032+rng.random()*.048,'scratch')
for j in [7,10,17,22,37]:
    for k in range(7):fx(j,.28+k*.758,.57,.193 if j==22 else .085,'step')
for j in [17,23,25,35]:
    fx(j,1.26,.86,.154,'cup');fx(j,1.53,.98,.079,'cup')
for j,dt,d,v in [(18,.01,12,.44),(18,1.3,5,.22),(19,.28,7,.16),(20,.69,4,.133),(21,3.2,6,.083),(37,2.3,5,.16)]:fx(j,dt,d,v,'rumble')
for j,dt in [(6,3.07),(11,.2),(15,.32),(18,.015),(37,.1),(37,1.89),(37,4.15)]:fx(j,dt,1.78,.238 if j==37 else .136,'steel')
for j,dt,d in [(1,.04,2.5),(26,.18,3.2),(28,.1,2.6),(30,.04,1.35),(32,1.39,3.7)]:fx(j,dt,d,.052,'static')
y=np.tanh(y*1.69);y[-rate:]*=np.linspace(1,0,rate)
assert not y[int((marks[29]+1.39)*rate)+1:int((marks[31]+1.39)*rate)-1].any()
assert len(y)<rate*300 and .2<abs(y).max()<1
with wave.open(str(folder/'Ash.wav'),'wb') as stream:
    stream.setparams((1,2,rate,len(y),'NONE','not compressed'));stream.writeframes(np.rint(y*30000).astype('<i2').tobytes())
print('Foley',marks[-1],'seconds,',len(lengths),'shots, peak',abs(y).max())
