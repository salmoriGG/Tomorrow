from pathlib import Path
import csv,hashlib,struct,numpy as np,re,sys
root=Path('Tomorrow');art=root/'ArtSource';assets=root/'Assets/Resources';tmp=Path(__file__).parent
props=Path(sys.argv[1]) if len(sys.argv)>1 else assets/'Props'
def rows(p):
    with p.open(encoding='utf-8-sig') as f:return list(csv.reader(f,delimiter='\t'))
def byid(p):return {r[0]:r for r in rows(p)}
old=byid(tmp/'Original.tsv');local=byid(tmp/'Local.tsv');en=byid(assets/'Market.txt');zh=byid(root/'LanguagePacks/zh-CN/market.txt');edition=rows(art/'Edition.tsv')[1:]
assert len(old)==len(local)==2407 and len(en)==len(zh)==len(edition)==365
assert list(en)==list(zh)==[r[2] for r in edition] and len(set(old)-set(en))==2042
assert [r[0] for r in edition]==['Core']*336+['Special']*29
assert {int(r[4]) for r in en.values()}==set(range(47))
for _,sku,key,title,name,section,form,w,h in edition:
    a,b=en[key],old[key]
    assert a[4:]==b[4:] and a[1:3]==[w,h] and 1<=int(w)<=8 and 1<=int(h)<=8 and zh[key]==local[key] and [a[7],a[6],zh[key][2],a[5],a[3]]==[sku,title,name,section,form],key
assert en['1219'][1:3]==['2','2'] and {('1','1'),('8','8'),('1','6'),('2','3')}<={tuple(v[1:3]) for v in en.values()}
models={r[3] for r in en.values()};assert len(models)==365
market={k for k in models if k[0].islower()}
station=set()
for p in (root/'Assets/Unity').glob('*.cs'):
    for expr in re.findall(r'\.Loose\(([^,]+),',p.read_text(encoding='utf8')):station.update(re.findall('"(\\w+)"',expr))
keys=market|station
assert keys=={p.stem for p in props.glob('*.bytes')},keys^{p.stem for p in props.glob('*.bytes')}
vertices=faces=stock=0;unique={};minface=10**8
for k in sorted(keys):
    buf=(props/(k+'.bytes')).read_bytes();n,i=struct.unpack_from('<2I',buf)
    assert len(buf)==8+n*16+i*4 and i%3==0 and n and i,k
    a=np.frombuffer(buf,dtype='<i2',count=8*n,offset=8).reshape((-1,8)).astype('i4');t=np.frombuffer(buf,dtype='<u4',offset=8+n*16)
    assert t.max()<n and a[:,1].min()==0 and (abs(a[:,:3])<=30000).all(),k
    assert 29999<=np.ptp(a[:,:3],axis=0).max()<=30001 and np.ptp(a[:,:3],axis=0).min()>0,k
    assert np.all(np.isin(a[:,7]>>8,[5,6,7,20,21])),k
    sig=hashlib.sha256(a[:,:3].tobytes()).hexdigest()
    assert sig not in unique,(k,unique.get(sig));unique[sig]=k
    faces+=i//3;vertices+=n;minface=min(minface,i//3)
    if k in market:stock+=i//3
assert hashlib.sha256((root/'Build/Saves/hideout.v8.json').read_bytes()).hexdigest()=='c59e701dff412791722b7eb5c3989b9b924866f3ccb3d85d7d219c889d012620'
print('PASS: 336 + 29, 2042 retired, 47 sections, all translations, IDs, quotes and save unchanged; new footprints verified')
print('PASS:',len(market),'baked products,',365-len(market),'native,',station-market,'station only;',len(unique),'unique position buffers,',vertices,'vertices,',faces,'faces including stations,',stock,'product faces, minimum',minface)
