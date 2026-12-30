using System.Collections.Generic;
using UnityEngine;

namespace Tomorrow
{
    sealed partial class Model
    {
        readonly int detail;
        public Model(int detail=2) { this.detail=detail; }
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Vector4> mapping = new List<Vector4>();
        readonly List<Color32> colors = new List<Color32>();
        readonly List<int> triangles = new List<int>();
        readonly Vector3[] ring = new Vector3[96];
        readonly Vector3[] cap = new Vector3[96];
        public const int Steel = 0x4B585E, Black = 0x20272B, Iron = 0x364146, Trim = 0x92918A, Bone = 0xD6CCAE;
        public const int Gold = 0xD8872D, Copper = 0x97552D, Olive = 0x687056, Wood = 0x976039, Rubber = 0x171D21;
        public const int Warm = 0x1FFCE84, Blue = 0x191DEFF, Led = 0x174FFBE, Red = 0x1FF673B;
        public const int Paint=16, Plate=17, Slab=18, Cement=19, Timber=20, Cloth=21, Rust=22, Enamel=23;
        public const int Water=4, Plastic=5, Chrome=6, Vinyl=7;
        public static int FinishAs(int tint,int surface) => (tint & 0xffffff) | surface << 24;
        static Vector3 V(float x, float y, float z) => new Vector3(x,y,-z);
        static Color32 Pigment(int ink)
        {
            int type=ink>>24;
            if(type==0)
            {
                switch(ink)
                {
                    case Steel: case Iron: type=Plate; break;
                    case Trim: type=Chrome; break;
                    case Wood: case 0xB38A56: case 0xA27851: case 0xC18E5D: type=Timber; break;
                    case Rubber: type=Vinyl; break;
                    case Copper: case 0xA05533: type=Rust; break;
                    case Gold: case Olive: case 0x788466: case 0x48594E: case 0x92A188: type=Paint; break;
                    default: type=Enamel; break;
                }
            }
            return new Color32((byte)(ink>>16),(byte)(ink>>8),(byte)ink,(byte)type);
        }
        void Point(Vector3 p, Vector3 n, Color32 c, Vector4 uv)
        {
            vertices.Add(p); normals.Add(n); colors.Add(c); mapping.Add(uv);
        }
        void Tri(int i,int j,int k) { triangles.Add(i); triangles.Add(j); triangles.Add(k); }
        void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int ink, bool tri=false, bool edge=false)
        {
            int i=vertices.Count;
            Vector3 n=Vector3.Cross(b-a,c-a).normalized;
            var color=Pigment(ink);
            float w=edge ? (b-a).magnitude : 0, h=edge ? (d-a).magnitude : 0;
            Point(a,n,color,new Vector4(0,0,w,h));
            Point(b,n,color,new Vector4(1,0,w,h));
            Point(c,n,color,new Vector4(1,1,w,h));
            Tri(i,i+1,i+2);
            if(tri) return;
            Point(d,n,color,new Vector4(0,1,w,h));
            Tri(i,i+2,i+3);
        }
        public void Label(int id,float x,float y,float z,float w,float h,float yaw=0,float lean=0)
        {
            var p=V(x,y,z);
            var rot=Quaternion.Euler(0,yaw,lean);
            var u=rot*Vector3.right*(w*.5f);
            var v=rot*Vector3.up*(h*.5f);
            Face(p-u+v,p+u+v,p+u-v,p-u-v,FinishAs(0xffffff,40+id));
        }
        public void TagTop(int id,float x,float y,float z,float w,float d,float yaw=0)
        {
            var p=V(x,y,z);
            var rot=Quaternion.Euler(0,yaw,0);
            var u=rot*Vector3.right*(w*.5f);
            var v=rot*Vector3.forward*(d*.5f);
            Face(p-u+v,p+u+v,p+u-v,p-u-v,FinishAs(0xffffff,40+id));
        }
        public void Box(int ink,float x,float y,float z,float w,float h,float d,float yaw=0,float lean=0,float bevel=-1)
        {
            Vector3 p=V(x,y,z);
            var rot=Quaternion.Euler(0,yaw,lean);
            var u=rot*Vector3.right; var v=rot*Vector3.up; var t=rot*Vector3.forward;
            float thin=Mathf.Min(w,Mathf.Min(h,d));
            float r=bevel<0?(thin<.048f?0:Mathf.Min(.032f,thin*.16f)):Mathf.Min(bevel,thin*.47f);
            int steps=r<=0?0:detail==0?2:detail==1?3:detail==2?5:7;
            if(r<.012f) steps=Mathf.Min(steps,3);
            int size=steps*2+2;
            var color=Pigment(ink);
            float Offset(int k,float half)
            {
                if(steps==0) return k==0?-half:half;
                float f=k<=steps?(k-steps)/(float)steps:(k-steps-1)/(float)steps;
                return (k<=steps?r-half:half-r)+Mathf.Tan(f*Mathf.PI*.25f)*r;
            }
            void Patch(Vector3 right,Vector3 up,Vector3 normal,float xh,float yh,float depth)
            {
                int start=vertices.Count;
                for(int j=0;j<size;j++) for(int i=0;i<size;i++)
                {
                    float x0=Offset(i,xh),y0=Offset(j,yh);
                    float x1=Mathf.Clamp(x0,r-xh,xh-r),y1=Mathf.Clamp(y0,r-yh,yh-r);
                    Vector3 n=r<=0?normal:(normal*r+right*(x0-x1)+up*(y0-y1)).normalized;
                    Vector3 q=p+normal*(depth-r)+right*x1+up*y1+r*n;
                    Point(q,n,color,new Vector4(.5f+x0/(2*xh),.5f+y0/(2*yh),2*xh,2*yh));
                    if(i==0 || j==0) continue;
                    int k=start+j*size+i;
                    Tri(k-size-1,k-size,k); Tri(k-size-1,k,k-1);
                }
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                Patch(u*sign,v,t*sign,w*.5f,h*.5f,d*.5f);
                Patch(v*sign,t,u*sign,h*.5f,d*.5f,w*.5f);
                Patch(t*sign,u,v*sign,d*.5f,w*.5f,h*.5f);
            }
        }
        public void Rod(int ink,float x,float y,float z,float endX,float endY,float endZ,float radius,int sides=10,float tip=-1)
        {
            var a=V(x,y,z); var b=V(endX,endY,endZ);
            var axis=(b-a).normalized;
            var u=Vector3.Cross(axis,Mathf.Abs(axis.y)>.95f?Vector3.right:Vector3.up).normalized;
            var v=Vector3.Cross(axis,u);
            if(tip<0) tip=radius;
            sides=Mathf.Clamp(Mathf.Max(sides,(radius<.045f?10:radius<.12f?16:24)+detail*(radius<.045f?4:radius<.12f?9:22)),6,ring.Length);
            for(int i=0;i<sides;i++)
            {
                float angle=2*Mathf.PI*i/sides;
                var r=u*Mathf.Cos(angle)+v*Mathf.Sin(angle);
                ring[i]=a+radius*r; cap[i]=b+tip*r;
            }
            var slope=axis*((radius-tip)/(b-a).magnitude);
            for(int i=0;i<sides;i++)
            {
                int j=(i+1)%sides, k=vertices.Count;
                Face(ring[i],ring[j],cap[j],cap[i],ink);
                if(sides>=8)
                {
                    normals[k]=normals[k+3]=((ring[i]-a).normalized+slope).normalized;
                    normals[k+1]=normals[k+2]=((ring[j]-a).normalized+slope).normalized;
                }
                Face(a,ring[j],ring[i],a,ink,true); Face(b,cap[i],cap[j],b,ink,true);
            }
        }
        public void Can(int ink,float x,float y,float z,float radius,float h,int sides=12) => Rod(ink,x,y,z,x,y+h,z,radius,sides);
        public void Cable(int ink,float r,params Vector3[] points)
        {
            for(int i=1;i<points.Length;i++)
            {
                var p=points[i-1]; var q=points[i];
                Rod(ink,p.x,p.y,p.z,q.x,q.y,q.z,r,8);
            }
        }
        public void Textile(int ink,float y,float z,float halfWidth,float length,float drop,float puff,int ribs)
        {
            const int nx=48,nz=64;
            var color=Pigment(FinishAs(ink,Cloth));
            int start=vertices.Count;
            for(int j=0;j<=nz;j++) for(int i=0;i<=nx;i++)
            {
                float u=i*2f/nx-1, v=(float)j/nz, a=Mathf.Abs(u), t=Mathf.Clamp01((a-.82f)/.18f);
                float x=halfWidth*(u*1.12f-Mathf.Sign(u)*t*t*.12f);
                float stitch=Mathf.Abs(Mathf.Sin(v*ribs*Mathf.PI));
                float edge=Mathf.Pow(Mathf.Max(.0001f,(1-u*u)*v*(1-v)*4),.32f);
                float wrinkle=.007f*Mathf.Sin(v*17+u*5);
                float h=y+puff*edge+wrinkle-drop*t*t+.016f*Mathf.Sqrt(stitch);
                x+=t*.013f*Mathf.Sin(37*v+u);
                Point(V(x,h,z+(v-.5f)*length+.012f*Mathf.Cos(u*5)),Vector3.up,color,new Vector4((u+1)*.5f,v,0,0));
                int k=vertices.Count-1;
                if(i>0 && j>0) { Tri(k-nx-2,k-nx-1,k); Tri(k-nx-2,k,k-1); }
            }
            for(int j=0;j<=nz;j++) for(int i=0;i<=nx;i++)
            {
                int k=start+j*(nx+1)+i;
                Vector3 du=vertices[i==nx?k:k+1]-vertices[i==0?k:k-1];
                Vector3 dv=vertices[j==nz?k:k+nx+1]-vertices[j==0?k:k-nx-1];
                normals[k]=Vector3.Cross(du,dv).normalized;
            }
        }
        public void RecessWallHardware()
        {
            const float relief=.12f;
            for(int i=0;i<vertices.Count;i++)
            {
                var v=vertices[i];
                if(v.z>=0) continue;
                v.z*=relief;
                vertices[i]=v;
                var n=normals[i];
                n.z/=relief;
                normals[i]=n.normalized;
            }
        }
        public Mesh Finish(string name)
        {
            var mesh=new Mesh { name=name };
            if(vertices.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetUVs(0,mapping); mesh.SetColors(colors); mesh.SetTriangles(triangles,0);
            mesh.RecalculateBounds(); mesh.UploadMeshData(true);
            vertices.Clear(); normals.Clear(); mapping.Clear(); colors.Clear(); triangles.Clear();
            return mesh;
        }
    }
}
