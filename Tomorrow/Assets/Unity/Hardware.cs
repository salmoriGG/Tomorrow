using UnityEngine;

namespace Tomorrow
{
    sealed partial class Model
    {
        public void Stud(int ink,float x,float y,float z,float r,int axis=0,float depth=.012f)
        {
            Vector3 p=V(x,y,z),n=axis==0?Vector3.back:axis==1?Vector3.up:axis==2?Vector3.right:axis==3?Vector3.left:Vector3.forward;
            var u=axis==1?Vector3.right:Vector3.up; var v=Vector3.Cross(n,u);
            Vector3 end=p+n*depth;
            for(int j=0;j<6;j++)
            {
                float a=j*Mathf.PI/3,b=(j+1)*Mathf.PI/3;
                Vector3 l=r*(u*Mathf.Cos(a)+v*Mathf.Sin(a)),h=r*(u*Mathf.Cos(b)+v*Mathf.Sin(b));
                Face(p+l,p+h,end+h*.92f,end+l*.92f,ink);
                Face(end,end+l*.92f,end+h*.92f,end,ink,true);
            }
        }
        public void Hoop(int ink,float x,float y,float z,float radius,float wire,int plane=0,int segments=32,float start=0,float extent=360)
        {
            Vector3 p=V(x,y,z),u=plane==2?Vector3.forward:Vector3.right,v=plane==1?Vector3.forward:Vector3.up,n=Vector3.Cross(u,v);
            segments=Mathf.Max(segments,24+detail*10);
            int steps=10+detail*3;
            for(int j=0;j<=segments;j++)
            {
                float a=(start+extent*j/segments)*Mathf.Deg2Rad;
                var dir=u*Mathf.Cos(a)+v*Mathf.Sin(a);
                for(int k=0;k<steps;k++)
                {
                    float b=k*Mathf.PI*2/steps;
                    var normal=dir*Mathf.Cos(b)+n*Mathf.Sin(b);
                    int t=vertices.Count;
                    Point(p+dir*radius+normal*wire,normal,Pigment(ink),Vector4.zero);
                    if(j==0) continue;
                    int next=k==steps-1?t-steps+1:t+1;
                    Tri(t-steps,t,next); Tri(t-steps,next,next-steps);
                }
            }
        }
        public void Flex(int ink,float r,Vector3 a,Vector3 b,Vector3 c,Vector3 d,int count=24)
        {
            Vector3 last=Vector3.zero;
            const int sides=10;
            for(int j=0;j<=count;j++)
            {
                float t=(float)j/count,s=1-t;
                Vector3 center=s*s*s*a+3*s*s*t*b+3*s*t*t*c+t*t*t*d;
                Vector3 v=s*s*(b-a)+2*s*t*(c-b)+t*t*(d-c);
                Vector3 normal=V(v.x,v.y,v.z).normalized;
                var u=j==0?Vector3.Cross(normal,Mathf.Abs(normal.y)>.94f?Vector3.right:Vector3.up).normalized:Vector3.ProjectOnPlane(last,normal).normalized;
                var side=Vector3.Cross(normal,u); last=u;
                for(int k=0;k<sides;k++)
                {
                    float angle=k*Mathf.PI*2/sides;
                    var cross=u*Mathf.Cos(angle)+side*Mathf.Sin(angle);
                    int at=vertices.Count;
                    Point(V(center.x,center.y,center.z)+r*cross,cross,Pigment(ink),Vector4.zero);
                    if(j==0) continue;
                    int next=k==sides-1?at-sides+1:at+1;
                    Tri(at-sides,next-sides,next); Tri(at-sides,next,at);
                }
            }
        }
    }
}
