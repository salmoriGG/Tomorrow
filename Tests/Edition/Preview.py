from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import subprocess,os,csv
base=Path(__file__).parent
out=Path('Tomorrow/ArtSource/Reviews')
items=list(csv.DictReader(Path('Tomorrow/ArtSource/Edition.tsv').open(encoding='utf8'),delimiter='\t'))
byname={a['Model']:a for a in items}
keys='cameraProp lighter gasMask toolChest instantCamera antikythera sextant quadruped submersible cryostat tokamak thruster'.split()
def render(names,angle,elev):
    subprocess.run(['node',base/'Review.cjs',*names],check=True,env=dict(os.environ,ANGLE=str(angle),ELEV=str(elev)))
    return Image.open(base/'sheet.png').convert('RGB')
def sheet(keys,cols,filename,heading,sub,angle,elev):
    source=render(keys,angle,elev)
    rows=(len(keys)+cols-1)//cols
    img=Image.new('RGB',(48+cols*259,113+rows*249),'#151d20');draw=ImageDraw.Draw(img)
    def label(x,y,t,size,color,bold=False,zh=False):
        file='msyh'+('bd' if bold else '')+'.ttc' if zh else 'arial'+('bd' if bold else '')+'.ttf'
        draw.text((x,y),t,font=ImageFont.truetype('C:/Windows/Fonts/'+file,size),fill=color,anchor='lm')
    label(28,34,'TOMORROW',26,'#e4e6df',True);label(224,35,'/    '+heading,17,'#d2aa75',True);label(29,68,sub,14,'#97adae')
    for i,key in enumerate(keys):
        a=byname[key];x=28+(i%cols)*259;y=96+i//cols*249;u=i%6*213;v=i//6*213
        tile=source.crop((u,v,u+213,v+186));panel=Image.new('RGB',(248,186));panel.paste(tile,(18,0));panel.paste(tile.crop((0,0,1,186)).resize((18,186)),(0,0));panel.paste(tile.crop((212,0,213,186)).resize((17,186)),(231,0));img.paste(panel,(x,y))
        draw.rectangle((x,y+186,x+247,y+237),fill='#232e31');label(x+12,y+212,a['SKU'],14,'#e4b57b',True);label(x+64,y+211,a['zh-CN'],16 if len(a['zh-CN'])<11 else 13,'#f0f1eb',True,True)
    img.save(out/filename)
sheet(keys,4,'Edition365.png','MARKET   /   365','SELECTED OBJECTS     +     MESH PREVIEW     /     336 CORE     +     29 SPECIAL',-28,29)
sheet([a['Model'] for a in items if a['Selection']=='Special'],6,'Special29.png','SPECIAL   /   29','OBJECT STUDIES     +     MESH PREVIEW     /     SOURCE SKU',32,32)
