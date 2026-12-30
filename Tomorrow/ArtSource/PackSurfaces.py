from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFont

source = Path(__file__).resolve().parent
out = source.parent / 'Assets' / 'Resources'
sets = ['rusty_painted_metal', 'metal_plate_02', 'concrete_floor_worn_02', 'concrete_wall_004', 'wood_table_worn', 'denim_fabric', 'rusty_metal_02', 'blue_metal_plate']
color = Image.new('RGB', (4096, 2048))
mask = Image.new('RGBA', color.size)
rng = np.random.default_rng(9183)
for i, key in enumerate(sets):
    def load(channel):
        return np.asarray(Image.open(source / f'{key}_{channel}.jpg').convert('RGB').resize((992,992)), dtype=np.float32)/255
    base, normal, arm = load('Diffuse'), load('nor_gl'), load('arm')
    luma = base @ [0.25,0.65,0.1]
    median = np.median(luma)
    gray = (luma - median) * [1.45,1.9,2.1,2,1.6,1.35,1.1,2.05][i] + .64
    rgb = gray[:,:,None] + (base-luma[:,:,None])*[.11,.55,.44,.5,1.15,.04,.9,.12][i]
    rgb *= (.54+.46*arm[:,:,0:1])
    maps = np.dstack((normal[:,:,:2], np.clip(arm[:,:,1],.08,.98), arm[:,:,0]))
    for atlas, data in [(color,rgb), (mask,maps)]:
        tile = np.pad((np.clip(data,0,1)*255).astype('uint8'), ((16,16),(16,16),(0,0)), mode='wrap')
        atlas.paste(Image.fromarray(tile), (i%4*1024,i//4*1024))
color.save(out/'Surfaces.png')
mask.save(out/'Relief.png')

labels = Image.new('RGB',(2048,1024))
cream,coal,amber,rust,olive = '#dbd3b5','#22292a','#e4a02e','#a84c31','#515548'
fontdir=Path('C:/Windows/Fonts')
def text(d,xy,s,size,ink=coal,face='bahnschrift',anchor='lm'):
    font=ImageFont.truetype(str(fontdir/(face+'.ttf')),size)
    d.text(xy,s,font=font,fill=ink,anchor=anchor)
for i in range(16):
    bg=[cream,amber,coal,cream,olive,coal,cream,rust,coal,cream,cream,cream,coal,olive,cream,amber][i]
    ink=coal if bg in (amber,cream) else cream
    tile=Image.new('RGB',(512,256),bg)
    d=ImageDraw.Draw(tile)
    d.rectangle((6,6,505,249),outline=ink,width=4)
    if i==0:
        text(d,(30,83),'01',149,coal,'impact');text(d,(215,69),'SHELTER',61);text(d,(222,131),'BLOCK   /   E',38);d.rectangle((25,172,487,228),fill=coal);text(d,(256,201),'R E C O N S T R U C T I O N',28,cream,'bahnschrift','mm')
    elif i in (1,15):
        d.polygon([(35,187),(113,44),(191,187)],outline=coal,width=10);d.polygon([(112,92),(90,134),(112,134),(100,169),(142,119),(119,119),(130,92)],fill=coal)
        text(d,(208,77),'DANGER',71,coal,'impact');text(d,(210,150),'HIGH VOLTAGE',38);text(d,(210,201),'ISOLATE BEFORE SERVICE',22)
    elif i in (2,4,6,8,9,10,11,12,13,14):
        title,caption={2:('GX  4800','AUXILIARY   /   230 V'),4:('A - 17','PERSONAL STORAGE'),6:('H2O','PURIFIED   WATER'),8:('GASOLINE','FUEL   /   CLASS  3'),9:('01','LOCKER   A'),10:('02','LOCKER   B'),11:('03','LOCKER   C'),12:('S  -  04','SERVICE   PANEL'),13:('FIELD KIT','SUPPLIES    /    12 KG'),14:('FILTER  8','CARTRIDGE   /   A')}[i]
        text(d,(256,87),title,91 if i==8 else 102,ink,'impact','mm');d.rectangle((36,159,475,165),fill=ink);text(d,(256,205),caption,36,ink,'bahnschrift','mm')
    elif i==3:
        text(d,(23,45),'TYPE   61 M   /   INSPECTED',31);text(d,(24,202),'S/N  09183 - 00170',34,coal,'consolab')
        for x in range(26,487,6): d.rectangle((x,82,x+int(rng.integers(1,6)),161),fill=coal)
    elif i==5:
        d.ellipse((137,9,375,247), fill=cream,outline='#737573',width=8)
        for j,a in enumerate(np.linspace(2.37,7.05,31)):
            x,y=np.cos(a),np.sin(a);r=73 if j%5==0 else 87
            d.line((256+x*r,128+y*r,256+100*x,128+100*y),fill=coal if j<25 else rust,width=4)
        d.line((256,128,302,64),fill=rust,width=8);d.ellipse((248,120,264,136),fill=coal);text(d,(256,177),'V',34,coal,'bahnschrift','mm')
    elif i==7:
        d.rectangle((40,101,193,148),fill=cream);d.rectangle((93,48,140,201),fill=cream);text(d,(226,98),'FIRST',77,cream,'impact');text(d,(229,175),'A I D',53,cream)
    f=np.asarray(tile,dtype=np.float32)
    wear=rng.random((256,512)); f[wear>.966]*=.46
    for j in range(75):
        x,y=rng.integers(0,498),rng.integers(0,250);f[y:y+2,x:x+int(rng.integers(1,21))]*=.55
    labels.paste(Image.fromarray(f.astype('uint8')),(i%4*512,i//4*256))
labels.save(out/'Markings.png')
