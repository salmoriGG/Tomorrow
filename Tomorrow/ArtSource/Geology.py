from pathlib import Path
import json,re,math
from collections import defaultdict,Counter
root=Path(__file__).resolve().parent
ore=root/'Ore'
known=defaultdict(set)
related=defaultdict(set)
metal='Li Na K Rb Cs Fr Be Mg Ca Sr Ba Ra Sc Y Ti Zr Hf V Nb Ta Cr Mo W Mn Tc Re Fe Ru Os Co Rh Ir Ni Pd Pt Cu Ag Au Zn Cd Hg Al Ga In Tl Sn Pb Bi Po La Ce Pr Nd Pm Sm Eu Gd Tb Dy Ho Er Tm Yb Lu Ac Th Pa U Np Pu Am Cm Bk Cf Es Fm Md No Lr Rf Db Sg Bh Hs Mt Ds Rg Cn Nh Fl Mc Lv'.split()
names='lithium sodium potassium rubidium cesium francium beryllium magnesium calcium strontium barium radium scandium yttrium titanium zirconium hafnium vanadium niobium tantalum chromium molybdenum tungsten manganese technetium rhenium iron ruthenium osmium cobalt rhodium iridium nickel palladium platinum copper silver gold zinc cadmium mercury aluminum gallium indium thallium tin lead bismuth polonium lanthanum cerium praseodymium neodymium promethium samarium europium gadolinium terbium dysprosium holmium erbium thulium ytterbium lutetium actinium thorium protactinium uranium'.split()
assert metal[len(names)-1]=='U'
lookup=dict(zip(names,metal))
lookup.update({k.lower():k for k in metal} | {'bauxite':'Al','aluminium':'Al','limestone':'Ca','potash':'K','barite':'Ba','baryte':'Ba','halite':'Na','chromite':'Cr','magnesite':'Mg','uraninite':'U','zircon':'Zr','pge':'PGE','pgm':'PGE','ree':'REE','coal':'Coal','caesium':'Cs'})
assoc={'Cu':'Re Mo Au Ag','Zn':'Cd In Ga Tl','Pb':'Ag Bi','Al':'Ga Sc','Mo':'Re','PGE':'Pt Pd Os Ir Rh Ru','REE':'Y La Ce Pr Nd Sm Eu Gd Tb Dy Ho Er Tm Yb Lu','Co':'Ni','Zr':'Hf','U':'Ra Ac Pa','Li':'Rb Cs Ta Be','K':'Rb','Th':'Ra','Ni':'Co Pt Pd','Sn':'In Nb Ta','Ti':'V Sc','Ba':'Sr'}
def cell(lon,lat):
    j=max(0,min(863,int((lat+90)*4.8)))
    i=round((lon+180)*4.8-.25-.5*(j%2))%1728
    return i+1728*j
def add(lon,lat,labels):
    if not labels or not (-180<=lon<=180 and -90<=lat<=90):return
    k=cell(lon,lat)
    known[k].update(labels)
    for code in labels:related[k].update(assoc.get(code,'').split())
seen=set()
for path in sorted(ore.glob('ore*.json')):
    for f in json.loads(path.read_bytes())['features']:
        a=f['attributes'];g=f['geometry'];seen.add(a['OBJECTID'])
        raw=(a['COMMODITY'] or '').lower().replace('rare earth','ree').replace('platinum group','pge')
        add(g['x'],g['y'],{lookup[s] for s in re.findall('[a-z]+',raw) if s in lookup and s not in ('and','as','in','at','with')})
assert len(seen)==3161
for stem in ('oil','coal'):
    features=json.loads((ore/stem).read_bytes())['features']
    for f in features:
        if not f.get('geometry') or f['geometry']['type']!='Point':continue
        lon,lat=f['geometry']['coordinates'][:2]; p=f['properties'];name=p['name'].lower()
        if stem=='coal':k={'Coal'}
        else:
            k=set()
            if 'oil' in name or p.get('prod-oil'):k.add('Oil')
            if 'gas' in name or p.get('prod-gas'):k.add('Gas')
            if not k:k.add('HC')
        add(lon,lat,k)
    print(stem,len(features))
keys=sorted(set(related)|set(known))
symbols=' '.join(metal)
lines=[symbols]
for k in keys:
    lines.append(str(k)+'|'+ ' '.join(sorted(known[k]))+'|'+' '.join(sorted(related[k]-known[k])))
(root.parent/'Assets/Resources/Deposits.txt').write_bytes(('\n'.join(lines)+'\n').encode())
print(len(keys),sorted(set(metal)-set().union(*known.values(),*related.values())))
