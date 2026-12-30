from pathlib import Path
import re,csv
from collections import Counter
root=Path(__file__).resolve().parents[1]
rows=list(csv.DictReader(next(root.parent.glob('001*/Tomorrow-2400.csv')).open(encoding='utf-8-sig')))
sections=list(dict.fromkeys(r['Section'] for r in rows))
labels='Pharmaceuticals|Medical devices|Materials|Machinery|Electronics|Agriculture|Laboratory|Valuables|Collectibles|Antiques|Food and drink|Personal care|Home|Clothing|Baby and toys|Pets|Office|Vehicles|Tools|Outdoors|Fitness|Emergency|Health|Books and audio|Chips|Aero materials|Aerospace|Energy|Robotics|Computing|Biotech|Marine|Manufacturing|Smart home|Raw materials|Industrial tools|Automation|Process equipment|Supplies|Components|Power|Transport|Health technology|Lifestyle|Mining|Consumer goods'.split('|')
defaults='blister firstAid ingot machine pcb seedBag microscope gem card vase boxPack bottle appliance jacket blocks petBowl notebook car boxPack wateringCan dumbbell helmet blister book chipPack carbonSheet plane battery robot serverRack bottle submersible machine sensor ingot machine plc reactor boxPack chipPack transformer plane firstAid handbag ore watch'.split()
assert len(sections)==len(defaults)==len(labels)
custom={2282:('Mouse',1,1),2281:('Keyboard',1,1),2280:('Monitor',2,3),2234:('Mattress',4,5),2298:('Quilt',2,3),2297:('Pillow',1,2),2349:('Chest',6,6),2688:('Drill',2,2)}
patterns='''steth:stethosc
syringe:syringe|injector
thermometer:thermometer
brace:brace|splint|support bandage
monitor:monitor|display|television|oscilloscope
capsule:capsule
blister:tablet[s ]|pills|lozenge
bottle:injection|vial|solution|syrup|oil$|milk|juice|bottle|water$|sauce|liquor|wine|coffee|shampoo|cleanser|gel$|sanitizer|beer|vinegar|yogurt|honey|cream$|lotion|liquid|drink$|soda$|glue|disinfectant|alcohol|whisky|perfume oil
battery:battery|power bank|batteries
can:canned|tin can|cola|canister
phone:smartphone|mobile phone|cell phone|iphone
laptop:laptop|macbook|notebook computer
speaker:loudspeaker|speaker
cameraProp:camera|camcorder|projector
serverRack:server|mainframe|workstation
plc:controller|programmable logic
sensor:sensor|detector|alarm|thermostat
pcb:circuit board|motherboard|pcb|graphics card|memory module
chipPack:processor|chip|integrated circuit|cpu|gpu
wafer:wafer|silicon disc
solarPanel:solar panel|photovoltaic
windTurbine:wind turbine|wind generator
robotArm:robotic arm|industrial robot|manipulator
printer3d:3d printer|additive manufactur
laserCutter:laser cut|cutting machine
pump:pump|motor$
compressor:compressor
transformer:transformer
heatExchanger:heat exchanger
conveyor:conveyor
bearing:bearing
gearMesh:gear|sprocket
pipe:pipe|tubing|tube$|hose
faucet:faucet|tap$|valve
brickStack:brick|cement|concrete|tile$
grindingWheel:disc|wheel$|abrasive
weldRods:welding|wire|rod$
blade:blade|propeller
ore:ore$|coal|stone$|mineral|rock$
carbonSheet:fiber|sheet|fabric|foil|film$|leather$|plate$
gasCylinder:cylinder|gas$|oxygen tank
oilBarrel:oil drum|barrel|crude oil
coin:coin|medal|currency
stamp:stamp|postage
biDisk:jade
vase:vase|pottery|porcelain|ceramic|jar$|urn$
ding:bronze|tripod
ingot:ingot|gold bar|silver bar|bullion
watch:watch|wristband
perfume:perfume|fragrance
sneaker:shoe|sneaker|boots?|sandals?|slipper
cap:hat$|cap$|beanie
handbag:bag$|purse|wallet|backpack
suitcase:luggage|suitcase|toolbox|storage case
teddy:plush|teddy|doll|stuffed
babyBottle:baby bottle|feeding bottle
bread:bread|bun$|cake|pastry|biscuit|cookie|croissant
soap:soap|sponge
toothbrush:toothbrush|hairbrush
sofa:sofa|chair|couch|seat$|bed$
lamp:lamp|light$|lantern
notebook:diary|notebook|sketchbook
pen:pen$|pencil|marker$
stapler:stapler
book:book|dictionary|magazine|manual$|novel$
vinyl:vinyl record|phonograph
dvd:dvd|blu-ray|compact disc
ball:ball$|football|soccer|basketball
helmet:helmet|hard hat
extinguisher:extinguisher
tent:tent$|shelter
bike:bicycle|motorcycle|bike$
tire:tire|tyre
engine:engine|gearbox|transmission
satellite:satellite
rocket:rocket|launch vehicle
kayak:kayak|canoe
seedBag:seeds?|grain|sack|flour|rice$|sugar|salt$
wheat:wheat|barley|oats
pottedPlant:plant$|seedling|sapling|flower$
petri:dish|petri
bioreactor:bioreactor|fermenter
microscope:microscope
sonar:sonar|radar
smartSpeaker:smart speaker|smart audio'''
rules=[(n,re.compile(r'\b(?:'+pattern+')',re.I)) for n,pattern in (line.split(':') for line in patterns.splitlines())]
english=[];local=[];keys=Counter()
for row in rows:
    idx=int(row['Source ID']);section=sections.index(row['Section']);label=row['Name (EN)'].strip();zh=row['Name (ZH)'].strip()
    if idx in custom:
        key,w,h=custom[idx]
        if idx==2349: zh='\u50a8\u7269\u7bb1'
        if idx==2298: zh='\u88ab\u8925'
    else:
        key=next((k for k,p in rules if p.search(label)),defaults[section])
        w,h={'A':(1,1),'B':(1,2),'C':(2,3)}[row['Model tier']]
        if key in 'chipPack capsule blister coin stamp gem pen soap bearing card'.split():w=h=1
        if key in 'car machine plane submersible robotArm sofa serverRack'.split():w,h=3,4
        if key=='monitor':w,h=2,3
        assert (root/'Assets/Resources/Props'/f'{key}.bytes').is_file(),key
    assert not re.search('[\u4e00-\u9fff]',label),label
    keys[key]+=1
    english.append(f'{idx}\t{w}\t{h}\t{key}\t{section}\t{labels[section]}\t{label}')
    local.append(f'{idx}\t{row["Section"].split(" / ")[0].split(chr(65372))[-1]}\t{zh}')
assert len(english)==len(set(row['Source ID'] for row in rows))==2400
(root/'Assets/Resources/Market.txt').write_text('\n'.join(english),encoding='utf-8')
(root/'LanguagePacks/zh-CN/market.txt').write_text('\n'.join(local),encoding='utf-8')
print(len(english),'products,',len(keys)-len(custom),'imported families,',len(custom),'dedicated meshes')
