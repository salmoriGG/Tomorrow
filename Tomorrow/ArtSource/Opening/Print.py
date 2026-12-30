from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import wave,sys,subprocess,os
root=Path(__file__).resolve().parents[2];assets=root/'Assets/Resources';folder=assets/'Opening';reviews=root/'ArtSource/Reviews'
cuts=[list(map(int,line.split())) for line in (folder/'Reel.txt').read_text().splitlines()]
compact='--fine' in sys.argv
if compact:sys.argv.remove('--fine')
plates=Path(__file__).parent/'Plates' if compact else folder
frames=6 if compact else 24
span=sum(row[1] for row in cuts)
assert 0<span<300 and len(cuts)==38
with wave.open(str(folder/'Ash.wav')) as f:assert f.getnframes()==span*f.getframerate()
fonts=Path('C:/Windows/Fonts');cn=ImageFont.truetype(str(fonts/'msyh.ttc'),38);small=ImageFont.truetype(str(fonts/'msyhbd.ttc'),25);code=ImageFont.truetype(str(fonts/'consola.ttf'),23);logo=ImageFont.truetype(str(fonts/'georgiab.ttf'),102)
def table(path):
    lines=[l.split('=',1) for l in path.read_text(encoding='utf-8-sig').splitlines() if '=' in l];assert len(lines)==len(dict(lines));return dict(lines)
words=table(root/'LanguagePacks/zh-CN/strings.txt');en=table(assets/'English.txt');assert set(words)==set(en)
assert all(not 0x3400<=ord(i)<=0x9fff for i in ''.join(en.values()))
assert {row[0] for row in cuts}==set(range(32));assert [k for k in words if k.startswith('story') and k[5:].isdigit()]==[f'story{i:02}' for i in range(1,len(cuts)+1)]
for n,(key,seconds,ch,narr,a,b,x,y) in enumerate(cuts,1):
    assert 100<=min(a,b)<=max(a,b)<=180 and 0<=x<=100 and 0<=y<=100
    assert Image.open(plates/f'{key:02}.png').size==(1600,720)
    for language in [en,words]:
        lines=language[f'story{n:02}'].split('|');assert len(lines)<=2 and all(lines)
        for line in lines:assert cn.getlength(line)<1820,(n,cn.getlength(line),line)
        assert language[f'storyChapter{ch}'] and (narr==0 or language[f'storyVoice{narr}'])
print('Verified',len(cuts),'shots,',span,'seconds,',len(en),'keys per language',flush=True)

def page(i):
    key,seconds,ch,narr,a,b,x,y=cuts[i-1]
    art=Image.open(plates/f'{key:02}.png').convert('L');base=Image.new('L',(1920,1080),8);d=ImageDraw.Draw(base)
    d.text((55,31),words[f'storyChapter{ch}'],font=small,fill=210,anchor='lm');d.text((1867,33),f'T O M O R R O W    /    {i:02}   —   {len(cuts)}',font=code,fill=159,anchor='rm')
    lines=words[f'story{i:02}'].split('|')
    if narr:
        d.text((960,955),words[f'storyVoice{narr}'],font=small,fill=176,anchor='mm')
        for j,line in enumerate(lines):d.text((960,1000+48*j),line,font=cn,fill=246,anchor='mm')
    for frame in range(seconds*frames):
        t=(frame+.5 if compact else frame)/frames;f=t/seconds;z=100/(a+(b-a)*f*f*(3-2*f));u=1600*(1-z)*x*.01;v=720*(1-z)*y*.01
        pic=art.resize((1920,864),Image.Resampling.BILINEAR,box=(u,v,min(1600,u+1600*z),min(720,v+720*z)))
        if i in [2,10,13,16,23,28,30,31] and t<1.27:
            start=.39 if key in [22,24] else .54;pos=round(1920*(start+(1-start)*min(1,max(0,(t-.55)/.72))))
            if pos<1920:ImageDraw.Draw(pic).rectangle((pos,0,1920,864),fill=7)
        if not narr:ImageDraw.Draw(pic).text((960,255),lines[0],fill=246,anchor='mm',font=logo)
        fade=min(1,t/(.99 if i==1 else .23),(seconds-t)/(1.21 if i==len(cuts) else .21))
        if fade<1:pic=pic.point([round(7+fade*(k-7)) for k in range(256)])
        base.paste(pic,(0,63));d.rectangle((0,925,int(1919*f),927),fill=193)
        if compact:
            yield base.resize((768,432),Image.Resampling.LANCZOS)
            continue
        if frame==66 and i in (1,17,23,25,30,34,38):base.resize((960,540)).save(reviews/f'Opening-{i}.jpg',quality=94)
        yield base

if len(sys.argv)>1:
    target=reviews/'Tomorrow-Prologue-zh-CN.mp4'
    args=[sys.argv[1],'-y','-loglevel','error','-f','rawvideo','-pixel_format','gray','-video_size','1920x1080','-framerate',str(frames),'-i','pipe:0','-i',str(folder/'Ash.wav'),'-c:v','h264_nvenc','-preset','p4','-rc','vbr','-cq','19','-b:v','9M','-pix_fmt','yuv420p','-c:a','aac','-b:a','112k','-movflags','+faststart',str(target)]
    if compact:
        target=reviews/'Tomorrow-NewStar-zh-CN.mp4'
        args=[sys.argv[1],'-y','-loglevel','error','-f','rawvideo','-pixel_format','gray','-video_size','768x432','-framerate','9','-i','pipe:0','-i',str(plates/'Ash.wav'),'-c:v','h264_nvenc','-preset','p7','-rc','vbr','-multipass','fullres','-b:v','177k','-maxrate','280k','-bufsize','390k','-rc-lookahead','32','-bf','3','-g','108','-pix_fmt','yuv420p','-c:a','aac','-b:a','36k','-movflags','+faststart',str(target)]
        with wave.open(str(plates/'Ash.wav')) as f:assert f.getnframes()*3==span*2*f.getframerate()
    with subprocess.Popen(args,stdin=subprocess.PIPE) as encoder:
        for i in range(1,len(cuts)+1):
            for im in page(i):encoder.stdin.write(im.tobytes())
            print('Printed',i,flush=True)
        encoder.stdin.close()
    assert encoder.returncode==0 and (not compact or target.stat().st_size<5000000)
    print(target,flush=True)
