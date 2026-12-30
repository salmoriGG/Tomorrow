from SalvageSource import root, models, materials
from PIL import Image
import numpy as np
import struct,json

out=root.parent.parent/'Assets/Resources'
files=[]

def matrix(n):
    if 'matrix' in n: return np.array(n['matrix']).reshape(4,4).T
    m=np.eye(4)
    x,y,z,w=n.get('rotation',(0,0,0,1))
    m[:3,:3]=np.array([[1-2*y*y-2*z*z,2*x*y-2*w*z,2*x*z+2*w*y],[2*x*y+2*w*z,1-2*x*x-2*z*z,2*y*z-2*w*x],[2*x*z-2*w*y,2*y*z+2*w*x,1-2*x*x-2*y*y]])*np.array(n.get('scale',(1,1,1)))
    m[:3,3]=n.get('translation',(0,0,0))
    return m


def read_model(name,index):
    data=json.loads((root/(name+'.gltf')).read_bytes())
    buffers=[(root/v['uri']).read_bytes() for v in data['buffers']]
    def values(id):
        a=data['accessors'][id]
        view=data['bufferViews'][a['bufferView']]
        dtype=np.dtype({5126:'<f4',5125:'<u4',5123:'<u2',5121:'u1'}[a['componentType']])
        n={'SCALAR':1,'VEC3':3,'VEC2':2}[a['type']]
        return np.ndarray((a['count'],n),buffer=buffers[view['buffer']],dtype=dtype,offset=view.get('byteOffset',0)+a.get('byteOffset',0),strides=(view.get('byteStride',n*dtype.itemsize),dtype.itemsize))
    parts=[]
    def walk(i,parent):
        node=data['nodes'][i]
        mat=parent@matrix(node)
        for child in node.get('children',[]): walk(child,mat)
        if 'mesh' not in node: return
        for prim in data['meshes'][node['mesh']]['primitives']:
            slot=prim.get('material',0)
            if name=='rubber_boots' and slot==0: continue
            if name=='portable_generator' and slot==1: continue
            material=15 if name=='boombox' and slot==1 else index
            attr=prim['attributes']
            xyz=values(attr['POSITION'])@mat[:3,:3].T+mat[:3,3]
            normal=values(attr['NORMAL'])@np.linalg.inv(mat[:3,:3])
            normal/=np.maximum(.00001,np.linalg.norm(normal,axis=1,keepdims=True))
            uv=values(attr['TEXCOORD_0'])
            tri=values(prim['indices']).astype('<i4').reshape(-1,3)
            if np.linalg.det(mat[:3,:3])>=0: tri=tri[:,[0,2,1]]
            parts.append((np.hstack((xyz,normal,uv)),tri,material))
    for node in data['scenes'][data.get('scene',0)]['nodes']: walk(node,np.eye(4))
    pts=np.vstack([v[:,:3] for v,_,_ in parts]); lo=pts.min(axis=0); hi=pts.max(axis=0); size=hi-lo
    print(name, size.round(3),sum(len(i) for _,i,_ in parts),'faces')
    buf=bytearray(struct.pack('<3fi',*size,len(parts)))
    for v,i,m in parts:
        v[:,:3]-=(lo+hi)*.5
        v[:,1]+=size[1]*.5
        v[:,[2,5]]*=-1
        assert np.max(i)<len(v) and np.isfinite(v).all()
        buf+=struct.pack('<3i',m,len(v),i.size)+v.astype('<f4').tobytes()+i.astype('<i4').tobytes()
    return buf


def atlas(name,names,geo):
    color=Image.new('RGB',(4096,4096)); layer=Image.new('RGBA',color.size)
    for k,key in enumerate(names):
        def tex(s):
            if geo:
                if key=='boombox_speakers' and s=='nor_gl': return np.ones((992,992,3),dtype='uint8')*[128,128,255]
                path=root/(key+'_'+('diff' if s=='Diffuse' else s)+'_1k.jpg')
            else: path=root/(key+'_'+s+'.jpg')
            return np.asarray(Image.open(path).convert('RGB').resize((992,992),Image.Resampling.LANCZOS))
        c=tex('Diffuse'); arm=tex('arm'); n=tex('nor_gl')
        rgb=np.clip(c.astype('f')*(.35+.65*arm[:,:,0:1]/255),0,255).astype('uint8')
        for target,tile in ((color,rgb),(layer,np.dstack((n[:,:,:2],arm[:,:,1],arm[:,:,2])).astype('uint8'))):
            padded=np.pad(tile,((16,16),(16,16),(0,0)),mode='edge' if geo else 'wrap')
            target.paste(Image.fromarray(padded),(k%4*1024,k//4*1024))
    color.save(out/(name+'.png'),compress_level=2)
    layer.save(out/(name+'Finish.png'),compress_level=2)
    color.thumbnail((704,704));color.save(root/(name+'Review.jpg'),quality=92)


for idx,key in enumerate(models): files.append(read_model(key,idx))
(out/'Fittings.bytes').write_bytes(struct.pack('<i',len(files))+b''.join(files))
atlas('Foundry',[{'rubber_boots':'rubber_boots_dirty','bleach_bottle':'bleach_bottle_01'}.get(i,i) for i in models]+['boombox_speakers'],True)
atlas('Patina',materials,False)
