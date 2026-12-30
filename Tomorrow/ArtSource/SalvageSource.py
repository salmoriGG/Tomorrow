from pathlib import Path
import subprocess, json, hashlib, concurrent.futures, time

root=Path(__file__).resolve().parent/'Salvage'
models='portable_generator bench_vice_01 industrial_microscope medical_box metal_toolbox adjustable_wrench pliers old_gas_mask circuit_board metal_jerrycan_green power_box_01 old_military_crate boombox rubber_boots bleach_bottle'.split()
materials='green_metal_rust weathered_pvc_tank brown_leather concrete_moss dirty_concrete cracked_concrete_wall stained_pine rusty_metal_05 denim_fabric_04 concrete_debris chipped_concrete dirty_tiles worn_concrete_floor brown_mud_dry weathered_brown_planks corrugated_iron_02'.split()


def get(p,url,md5=None):
    if not url.startswith(('https://api.polyhaven.com/files/','https://dl.polyhaven.org/file/ph-assets/')): raise ValueError(url)
    def valid(): return p.is_file() and (hashlib.md5(p.read_bytes()).hexdigest()==md5 if md5 else p.stat().st_size>500)
    if valid(): return
    for retry in range(3):
        status=subprocess.run(['curl','-fsSL','--proto','=https','--max-time','28',url,'-o',str(p)]).returncode
        if not status and valid(): return
        time.sleep(1+retry)
    raise IOError(p.name)


def catalog(name):
    path=root/(name+'.json')
    get(path,'https://api.polyhaven.com/files/'+name)
    d=json.loads(path.read_bytes())
    assets=[]
    if name in models:
        gltf=d['gltf']['1k']['gltf']
        assets.append((name+'.gltf',gltf))
        for rel,v in gltf['include'].items():
            if rel.endswith('.bin') or any(k in rel for k in ['_diff_','_nor_gl_','_arm_','_albedo_','_basecolor_']):
                assets.append((Path(rel).name,v))
    else:
        for k in ['Diffuse','nor_gl','arm']:
            assets.append((name+'_'+k+'.jpg',d[k]['1k']['jpg']))
    return assets


def fetch(item):
    name,record=item
    get(root/name,record['url'],record['md5'])
    print('Verified',name,flush=True)


if __name__=='__main__':
    root.mkdir(exist_ok=True)
    with concurrent.futures.ThreadPoolExecutor(6) as pool:
        queue=[]
        for task in concurrent.futures.as_completed([pool.submit(catalog,v) for v in models+materials]):
            queue.extend(task.result())
        for task in concurrent.futures.as_completed([pool.submit(fetch,v) for v in queue]): task.result()
    print('Complete:',len(queue))
