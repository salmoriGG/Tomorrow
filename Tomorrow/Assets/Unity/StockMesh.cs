using System.IO;
using UnityEngine;

namespace Tomorrow
{
    sealed partial class Model
    {
        static float Sample(int key,int lane)
        {
            unchecked
            {
                uint x=(uint)(key*747796405+lane*2891336453L);
                x=((x>>((int)(x>>28)+4))^x)*277803737;
                return (((x>>22)^x)&65535)/32767.5f-1;
            }
        }
        public static Mesh Cast(Product p)
        {
            var m=new Model();
            m.AppendStock(p,Vector3.zero,Quaternion.identity,1);
            return m.Finish(p.sku+" / "+p.model);
        }
        public void Loose(string key,float x,float y,float z,float size,float yaw,int seed=1)
        {
            var p=new Product { id=seed,source=seed,model=key,title=key };
            AppendStock(p,V(x,y,z),Quaternion.Euler(0,yaw,0),size);
        }
        void AppendStock(Product p,Vector3 offset,Quaternion rotation,float size)
        {
            var asset=Resources.Load<TextAsset>("Props/"+p.model);
            if(!asset) throw new InvalidDataException(p.model);
            using(var stream=new MemoryStream(asset.bytes,false))
            using(var file=new BinaryReader(stream))
            {
                int count=file.ReadInt32(),indices=file.ReadInt32();
                if(count<=0 || indices<=0 || indices%3!=0 || 8+count*16L+indices*4L!=stream.Length) throw new InvalidDataException(p.model);
                int start=vertices.Count;
                bool soft=p.model=="sack" || p.model=="pouch" || p.model=="jacket" || p.model=="shirt" || p.model=="vest" || p.model=="parka" || p.model=="seedBag" || p.model=="folded";
                float sx=soft?1+.054f*Sample(p.source,1):1;
                float sy=soft?1+.062f*Sample(p.source,2):1;
                float sz=soft?1+.047f*Sample(p.source,3):1;
                float taper=soft?.105f*Sample(p.id,4):0;
                float phase=Sample(p.id,6)*3,finish=Sample(p.id,8);
                Color dye=Color.HSVToRGB(.5f+.49f*Sample(p.id,13),.38f+.2f*finish,.67f+.14f*Sample(p.id,12));
                for(int j=0;j<count;j++)
                {
                    float x=file.ReadInt16()/30000f,y=file.ReadInt16()/30000f,z=file.ReadInt16()/30000f;
                    var n=new Vector3(file.ReadInt16(),file.ReadInt16(),file.ReadInt16()).normalized;
                    int ink=file.ReadInt32();
                    float bend=1+taper*(y-.5f);
                    float slope=taper/bend;
                    float fold=soft?.009f*Mathf.Sin(23*x+phase+4*y)*Mathf.Sin(y*13+phase):0;
                    Vector3 v=new Vector3(x*bend*sx,y*sy,z*bend*sz+fold);
                    n=new Vector3(n.x/(sx*bend),(n.y-slope*(x*n.x+z*n.z))/sy,n.z/(sz*bend)).normalized;
                    var c=Pigment(ink);
                    if(p.model=="ingot")
                    {
                        float grain=.97f+.035f*Mathf.Sin(147*y+53*x+13*z)+.024f*Mathf.Sin(90*z-21*x);
                        c=new Color32((byte)(210*grain),(byte)(172*grain),(byte)(85*grain),Chrome);
                    }
                    else if(p.sku==null && c.a!=Chrome && Mathf.Max(c.r,c.g,c.b)-Mathf.Min(c.r,c.g,c.b)>24)
                    {
                        var mixed=Color.Lerp(c,dye,.18f+.08f*finish);
                        mixed.a=c.a/255f; c=mixed;
                    }
                    Point(offset+rotation*v*size,rotation*n,c,Vector4.zero);
                }
                for(int j=0;j<indices;j++) triangles.Add(start+file.ReadInt32());
            }
        }
        public void Tailor(int id)
        {
            if(id<10000) return;
            float a=Sample(id,1),b=Sample(id,2);
            for(int i=0;i<vertices.Count;i++)
            {
                var q=vertices[i];
                vertices[i]=new Vector3(q.x*(1+.018f*a),q.y*(1+.024f*b),q.z*(1-.018f*a));
                var c=colors[i];
                if(c.a==Cloth || c.a==Plastic || c.a==Paint) colors[i]=new Color32((byte)(c.r*(.83f+.16f*a)),(byte)(c.g*(.86f+.12f*b)),c.b,c.a);
            }
        }
    }
}
