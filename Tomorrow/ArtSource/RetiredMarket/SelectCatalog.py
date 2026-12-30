from pathlib import Path
from collections import Counter, defaultdict
import csv
import hashlib
import re

root = Path(__file__).resolve().parents[2]
folder = root / ('001' + '\u603b\u7269\u54c1')
source = folder / (folder.name + '.txt')
raw = source.read_text(encoding='utf-8-sig')
section = -1
rows = {}
counts = Counter()
sections = []
for number, line in enumerate(raw.splitlines(), 1):
    if line.startswith('====='):
        heading = line.strip('= ')
        if 'Brand Directory' in heading:
            break
        sections.append(heading)
        section += 1
        group = ''
    if line.startswith('\u3010'):
        group = line[1:].split('\u3011')[0]
    match = re.fullmatch(r'(\d{4})(?:-\d+)?\s+(.+?) / (.+)', line.strip())
    if section < 0 or not match:
        continue
    key, name, english = match.groups()
    rows.setdefault(key, (section, group, name, english, number))
    counts[key] += 1
assert len(rows) == 3670 and sum(counts.values()) == 6496 and len(sections) == 50

def classify(section, label):
    label = label.lower()
    if re.search(r'\b(drill|chainsaw|microscope|lathe|forklift|truck|printer|helicopter|excavator|robot|robotic|centrifuge|tractor|motorcycle|vehicle|machine|compressor|turbine|aircraft|bicycle|engine|telescope|scanner|loader|drone|analyzer|harvester|bulldozer|locomotive|refrigerator|crane|motorboat|satellite|submarine|pump|generator|camera|chandelier|scooter|airliner|car|chair|spacesuit|suv)\b', label):
        return 'C'
    if re.search(r'\b(bottle|capsules?|seeds?|sheet|ingot|coin|pills?|tablets?|syrup|injection|powder|ointment|juice|water|oil|tape|glue|yogurt|paper|milk|shampoo|lotion|cream|soap|rice|salt|flour|honey|roll|foil|paste|gel|tea|coffee|cheese|canned|cable|rope|brick|tiles?|sauce|bar|wine|beer|wipes?|book|ink|toner|toothpaste|batteries|bars|sticks|film|resin|steel|alloy|gas|fuel|grain|beans|disc|aluminum|cement|shower gel|pellets|detergent)\b', label):
        return 'A'
    if section in (0,2,7,26,27,29,34,38,46,48):
        return 'A'
    if section in (30,32,35,36,39,41,44,45):
        return 'C'
    return 'B'

buckets = defaultdict(list)
classes = {}
for key, (section, group, name, label, number) in rows.items():
    if section in (10,11,12,13):
        continue
    classes[key] = classify(section, label)
    buckets[section,group].append(key)

weights = {0:.25,2:.49,5:.74,7:.57,8:.57,9:.32,14:1.7,15:1.4,16:1.5,21:1.3,22:1.8,23:1.7,25:1.8,29:.36,34:.23,38:.49,46:.45,48:.55}
quotas = {g:1 for g in buckets}
for _ in range(2400-len(quotas)):
    g = max((g for g in buckets if quotas[g]<len(buckets[g])),key=lambda g:weights.get(g[0],1)*len(buckets[g])/(quotas[g]+.5))
    quotas[g] += 1
chosen = []
for g, keys in buckets.items():
    seen = Counter()
    def rank(key):
        label = rows[key][3].lower()
        head = re.sub(r'[^a-z ]','',re.sub(r'\([^()]*\)','',label)).strip().split()[-1:] or [key]
        repeat = seen[head[0]]
        seen[head[0]] += 1
        return (key!='2688',repeat,-min(4,counts[key]),hashlib.md5(key.encode()).hexdigest())
    chosen += sorted(keys,key=rank)[:quotas[g]]
assert len(chosen)==len(set(chosen))==2400 and '2688' in chosen
out=folder/'Tomorrow-2400.csv'
with out.open('w',encoding='utf-8-sig',newline='') as f:
    writer=csv.writer(f)
    writer.writerow(['Source ID','Section','Category','Name (ZH)','Name (EN)','Source rows','Model tier','Source line'])
    for key in sorted(chosen):
        section,group,name,label,number=rows[key]
        writer.writerow([key,sections[section],group,name,label,counts[key],classes[key],number])
with out.open(encoding='utf-8-sig') as f:
    result=list(csv.DictReader(f))
assert len(result)==2400 and all(r['Name (ZH)']==rows[r['Source ID']][2] for r in result)
print('Base IDs / entries / selected / sections / subgroups:',len(rows),sum(counts.values()),len(result),len(set(g[0] for g in buckets)),len(buckets))
print('Tiers:',Counter(classes[key] for key in chosen))
print('Selected physical names:',len(set(rows[k][2] for k in chosen)))
print('Drill:',next(x for x in result if x['Source ID']=='2688'))
