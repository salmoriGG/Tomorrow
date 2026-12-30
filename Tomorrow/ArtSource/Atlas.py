import math
import sys
import numpy as np
import re
import struct
import zipfile
from collections import Counter
from pathlib import Path
from PIL import Image, ImageDraw

root=Path(__file__).resolve().parent
cols,rows=1728,864
scale=20
raster=Image.new('L',(360*scale,180*scale))
draw=ImageDraw.Draw(raster)

def shapes(name):
    with zipfile.ZipFile(root/'Geography'/(name+'.zip')) as z:
        data=z.read('ne_50m_'+name+'.shp')
        db=z.read('ne_50m_'+name+'.dbf')
    h,size=struct.unpack_from('<HH',db,8)
    index=0
    at=100
    while at<len(data):
        length=struct.unpack_from('>i',data,at+4)[0]*2
        buf=memoryview(data)[at+8:at+8+length]
        at+=length+8
        rank=int(db[h+size*index+1:h+size*index+1+db[48]].strip() or 99)
        index+=1
        if len(buf)<44: continue
        parts,count=struct.unpack_from('<ii',buf,36)
        offsets=struct.unpack_from('<'+'i'*parts,buf,44)+(count,)
        pts=list(struct.iter_unpack('<dd',buf[44+4*parts:44+4*parts+16*count]))
        for start,end in zip(offsets,offsets[1:]): yield rank,pts[start:end]

for name,fill in [('land',1),('lakes',2)]:
    for rank,pts in shapes(name):
        draw.polygon([((x+180)*scale,(90-y)*scale) for x,y in pts],fill=fill)

geo=root/'Geo'
sys.path.insert(0,str(geo/'packages'))
import h5py
with h5py.File(geo/'Elevation.grd','r') as f:
    z=f['z']
    print(z.shape,dict(z.attrs))
    values=z[:].astype(np.float32)*float(np.ravel(z.attrs.get('scale_factor',1))[0])
    if f['lat'][0]>0: values=values[::-1]
    assert values.shape==(1080,2160)
y,x=np.indices((rows,cols))
u=(x+.25+.5*(y%2))/cols
v=(y+.5)/rows
lat=180*v-90
def sample(bitmap,flip=True):
    return bitmap[((1-v if flip else v)*bitmap.shape[0]).astype(int),(u*bitmap.shape[1]).astype(int)]
elevation=sample(values,False).round().astype('<i2')
world=sample(np.asarray(raster))
color=sample(np.array(Image.open(geo/'cover.png'))[:,:,:3]).astype('i4')
code=color[:,:,0]*65536+color[:,:,1]*256+color[:,:,2]
cover=np.zeros_like(world)
for rgb,k in re.findall(r'ColorMapEntry rgb="([0-9,]+)"[^>]+sourceValue="([0-9]+)"',(geo/'MODIS_IGBP_Land_Cover_Type.xml').read_text()):
    r,g,b=map(int,rgb.split(','))
    cover[code==r*65536+g*256+b]=int(k)
land=world==1
elevation[land]=np.maximum(-410,elevation[land])
elevation[~land & (world==0)]=np.minimum(0,elevation[~land & (world==0)])
kind=np.full_like(world,2)
kind[np.isin(cover,[1,2,3,4,5])]=3
kind[(cover==2)&(abs(lat)<25)]=7
kind[np.isin(cover,[8,9])]=13
kind[(cover==6)|(cover==7)]=15
kind[(cover==16)&(abs(lat)<61)]=4
kind[(abs(lat)>59)&np.isin(cover,[6,7,10,16])]=9
kind[cover==11]=14
e=np.clip(elevation.astype('i4'),0,9000)
hood=[np.roll(e,(i,j),axis=(0,1)) for i in (-1,0,1) for j in (-1,0,1)]
highest=np.maximum.reduce(hood)
slope=highest-np.minimum.reduce(hood)
kind[(slope>=240)&(e>170)&(e<1200)&(kind!=7)]=5
kind[(e>=1200)&(slope<800)]=11
kind[((e>500)&(slope>=800))|((e>1800)&(slope>=600))]=6
kind[(cover==15)|(lat< -64)]=8
kind[(e==highest)&(slope>=920)&(e>=2000)]=12
kind[~land]=0
kind[(world==0)&(elevation> -250)]=1
kind[world==2]=10
river=np.zeros_like(world)
def locate(a,b):
    j=min(rows-1,max(0,int((b+90)*rows/180)))
    return min(cols-1,max(0,round((a+180)*cols/360-.25-.5*(j%2)))),j
for rank,pts in shapes('rivers_lake_centerlines'):
    last=None
    for a,b in pts:
        i,j=locate(a,b)
        if last==(i,j):continue
        if last:
            ix,jy=last
            k=next((k for k in range(6) if (ix+(1,jy%2,jy%2-1,-1,jy%2-1,jy%2)[k],jy+(0,1,1,0,-1,-1)[k])==(i,j)),None)
            if k!=None:
                if land[j,i]:river[j,i]|=1<<((k+3)%6)
                if land[jy,ix]:river[jy,ix]|=1<<k
        last=i,j
site=np.zeros_like(world)
for n,flag in enumerate((geo/'LegacySites.bin').read_bytes()[6::3]):
    if flag<2:continue
    i,j=locate((n%144+.25+.5*((n//144)%2))*2.5-180,(n//144+.5)*2.5-90)
    if land[j,i]:site[j,i]=flag
i,j=locate(115,35)
assert land[j,i]
site[j,i]=1
points=np.zeros(kind.shape,dtype=[('t','u1'),('r','u1'),('s','u1'),('z','<i2')])
points['t']=kind
points['r']=river
points['s']=site
points['z']=elevation
print(np.bincount(kind.ravel()),np.count_nonzero(river),elevation.min(),elevation.max())
assert len(np.unique(kind))==16 and elevation.max()>5000
(root.parent/'Assets/Resources/Earth.bytes').write_bytes(struct.pack('<HH',cols,rows)+points.tobytes())
