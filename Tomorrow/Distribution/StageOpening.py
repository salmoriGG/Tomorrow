from pathlib import Path
import re, shutil, subprocess, sys, tempfile, wave

project=Path(__file__).resolve().parents[1]
settings=(project/'ProjectSettings/ProjectSettings.asset').read_text(encoding='utf-8')
if not re.search(r'^  bundleVersion: \d+\.\d+\.\d+$',settings,re.M):
    raise SystemExit('The short opening requires a stable x.y.z version.')
source=project/'Assets/Resources/Opening'
plates=project/'ArtSource/Opening/Plates'
shots=[line.split() for line in (source/'Reel.txt').read_text().splitlines()]
images={shot[0]+'.png' for shot in shots}
with wave.open(str(plates/'Ash.wav')) as sound:
    if sound.getnframes()*3!=sound.getframerate()*2*sum(int(shot[1]) for shot in shots):
        raise SystemExit('Opening audio and shot list disagree.')

def skip(folder,names):
    return images|{'Ash.wav'} if Path(folder)==source else set()

with tempfile.TemporaryDirectory(prefix='Stable-',dir=project.parent/'UnityData/Temp') as work:
    for name in ['ProjectSettings','Packages','Assets']:
        shutil.copytree(project/name,Path(work)/name,ignore=skip)
    opening=Path(work)/'Assets/Resources/Opening'
    for name in images|{'Ash.wav'}:
        shutil.copyfile(plates/name,opening/name)
    print('Stable opening:',len(images),'plates,',len(shots),'shots',flush=True)
    subprocess.run([sys.argv[1],'-batchmode','-quit','-projectPath',work,'-buildTarget','Win64','-buildWindows64Player',project/'Build/Tomorrow.exe','-logFile',project/'Build/Editor.log'],check=True)
