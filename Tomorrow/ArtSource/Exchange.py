from pathlib import Path
from collections import Counter, defaultdict
import csv, re, zlib

src = Path(__file__).resolve().parent
root = src.parent
local = root / 'LanguagePacks' / 'zh-CN'
assets = root / 'Assets' / 'Resources'
def lines(file):
    return file.read_text(encoding='utf-8-sig').splitlines()

def write(file, rows):
    file.write_text(''.join('\t'.join(map(str, row)) + '\n' for row in rows), encoding='utf8')

sections, groups, rules = [], [], []
for line in lines(src / 'Departments.tsv'):
    if not line[-1].isdigit():
        sections.append(line)
    else:
        group, form, price = line.rsplit(' ', 2)
        groups.append((len(sections)-1, group, form, int(price)))
for line in lines(src / 'Profiles.txt'):
    dept, form, price, pattern = line.split('|', 3)
    rules.append((range(50) if dept == '*' else set(map(int, dept.split(','))), form, float(price), re.compile(pattern, re.I)))
assert len(groups) == 240 and len(sections) == 50
selection = {int(r['Source ID']):r for r in csv.DictReader(next(root.parent.glob('001*/Tomorrow-2400.csv')).open(encoding='utf-8-sig'))}
sizes = {}
for row in lines(src / 'RetiredMarket' / 'English.tsv'):
    code, w, h, *_ = row.split('\t')
    sizes[int(code)] = (int(w), int(h))
assert len(selection) == 2400 and sizes.keys() == selection.keys()
fits = {}
for line in lines(src/'SelectedFits.txt'):
    model, price, *ids = line.split()
    for key in map(int,ids):
        assert key not in fits and key in selection, key
        fits[key] = (model,float(price))
shapes = {}
for line in lines(src/'Silhouettes.txt'):
    model, *ids = line.split()
    assert model.isascii() and model.isalnum() and model[0].islower() and ids
    for code in map(int,ids):
        assert code not in shapes and code in selection, code
        shapes[code] = model
featured = {2234:('Mattress',590),2280:('Monitor',229),2281:('Keyboard',65),2282:('Mouse',36),2297:('Pillow',33),2298:('Quilt',125),2349:('Chest',48)}
assert shapes.keys().isdisjoint(featured)
reserved = {3001,3002,3003,3004,3005,3101,3102}
rows, translated = [], []
core, rare = [part.split() for part in (src/'Edition.txt').read_text(encoding='ascii').strip().split('\n\n')]
edition = {}
for item in core+rare:
    sku, _, model = item.partition(':')
    assert sku not in edition and (not model or re.fullmatch('[a-z][a-zA-Z0-9]*',model)), item
    edition[sku] = model
assert len(core)==336 and len(rare)==29
packed = {}
for line in lines(src/'Footprints.txt'):
    shape, *keys = line.split()
    assert re.fullmatch('[1-8]x[1-8]',shape) and keys
    for key in keys:
        assert key not in packed, key
        packed[key] = tuple(map(int,shape.split('x')))
assert packed.keys() == edition.keys() and packed['1219'] == (2,2)
special = {item.split(':')[0] for item in rare}
seq = defaultdict(set)
section = group = -1
raw = lines(next(root.parent.glob('001*/*.txt')))
for n, line in enumerate(raw):
    if line.startswith('====='):
        section += 1
        if section == 50:
            break
        heading = line.strip('= ').split(' / ')[0].split('\uff5c')[-1]
    if line.startswith('\u3010'):
        group += 1
        sub = line[1:line.index('\u3011')]
    match = re.match(r'^(\d{4})(?:-(\d))?  (.+?) / (.+)$', line)
    if not match:
        continue
    base, variant, name, title = match.groups()
    code = int(base)
    if code not in selection or variant:
        continue
    record = selection[code]
    assert title == record['Name (EN)'] and name == record['Name (ZH)'] and n+1 == int(record['Source line']), (code, title, n)
    sku = base
    identity = code + 10000 if code in reserved else code
    maker = raw[n+1].split('\uff1a',1)[1].strip()
    brand = maker.split('\uff08')[0]
    if not re.search('[a-zA-Z]',brand):
        brand = maker
    brand = re.sub('[\u3000-\u9fff\uff00-\uffef]+',' ',brand).strip(' /,;:-\u00b7')
    brand = re.sub(r'\s+', ' ', brand).strip()
    description = raw[n+2].split('\uff1a',1)[1].strip()
    m = re.search(r'\s+([^\u3400-\u9fff]+)$', description)
    intro, note = m[1].strip(), description[:m.start()].strip()
    assert brand and intro and note and groups[group][0] == section, (n, maker, description)
    _, family, model, price = groups[group]
    terms = title
    for sectors, key, anchor, regex in rules:
        if section in sectors and regex.search(terms):
            model, price = key, anchor or price
            break
    if code in fits:
        model, price = fits[code]
    if code in featured:
        model, price = featured[code]
    if '(Generic)' in title:
        price *= .38
    seed = zlib.crc32((base + model).encode())
    factor = (.81 + (seed % 389)/1000) * (.92 + zlib.crc32(brand.encode()) % 173/1000)
    if brand in ('Apple','Leica','Rolex','Hermès','Sony','Hasselblad','Chanel','GE Healthcare'):
        factor *= 1.27
    cents = max(1, round(price * factor * 100))
    if cents > 100000:
        cents = round(cents, 3-len(str(cents)))
    model = shapes.get(code, model)
    w, h = sizes[code]
    seq[group].add(model)
    rows.append([identity,w,h,model,section if section<10 else section-4,sections[section],title,sku,brand,family,intro,cents,group,code])
    translated.append([identity,heading,name,maker,sub,note])
assert len(rows) == 2400 and {r[-1] for r in rows} == selection.keys() and len(seq) == 226
for i, line in enumerate(lines(src/'House.tsv')):
    code,w,h,model,_,section,title,note = line.split('\t')
    rows.append([int(code),w,h,model,46,'Shelter',title,'H'+code,'',section,note,[68,33,95,29,13,6,14][i]*100,240,int(code)])
for line in lines(local/'house.tsv'):
    code,heading,title,note = line.split('\t')
    translated.append([int(code),heading,title,'',heading,note])
assert len(set(r[0] for r in rows)) == 2407 and all(x[0] == y[0] for x,y in zip(rows,translated))
assert not any(re.search('[\u3400-\u9fff]',str(row)) for row in rows)
catalog = {r[7]:(r,t) for r,t in zip(rows,translated)}
assert len(catalog)==2407 and edition.keys() <= catalog.keys()
rows, translated, report = [], [], []
seq.clear()
for sku, model in edition.items():
    r,t = catalog[sku]
    r[1:3] = packed[sku]
    if model:
        r[3] = model
    seq[r[12]].add(r[3])
    rows.append(r)
    translated.append(t)
    report.append(('Special' if sku in special else 'Core',sku,r[0],r[6],t[2],r[5],r[3],r[1],r[2]))
assert len({r[3] for r in rows})==365, Counter(r[3] for r in rows).most_common(8)
assert {r[4] for r in rows}==set(range(47))
assert set(featured)|reserved <= {r[0] for r in rows}
write(src/'Edition.tsv',[('Selection','SKU','Save ID','English','zh-CN','Section','Model','Width','Height')]+report)
write(assets/'Market.txt',rows)
write(local/'market.txt',translated)
write(src/'Coverage.tsv',[(i,groups[i][1] if i<len(groups) else 'Shelter',len(forms),' '.join(sorted(forms))) for i,forms in sorted(seq.items())])
print('Rows',len(rows),'core',len(core),'special',len(rare),'groups',len(seq))
