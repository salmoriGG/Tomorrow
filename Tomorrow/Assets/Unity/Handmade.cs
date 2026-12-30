using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    sealed partial class Model
    {
        public void Palm()
        {
            int nx=detail>0?64:32,nz=detail>0?88:44;
            var ink=Pigment(FinishAs(0x535E61,Plastic));
            int start=vertices.Count;
            for(int j=0;j<=nz;j++) for(int k=0;k<=nx;k++)
            {
                float u=2f*k/nx-1,t=(float)j/nz;
                float edge=Mathf.Sqrt(Mathf.Max(0,1-u*u));
                float x=u*(.0324f+.0022f*Mathf.Sin(t*3.14159f)-.004f*t*t);
                float z=-.009f+t*.059f+.011f*t*edge;
                float y=.017f+edge*(.0155f+.011f*Mathf.Sin(3.4f*t)-.009f*t*t)+.0014f*u;
                Point(V(x,y,z),Vector3.up,ink,new Vector4(u,t,0,0));
                int i=vertices.Count-1;
                if(j>0 && k>0) { Tri(i-nx-2,i-nx-1,i); Tri(i-nx-2,i,i-1); }
            }
            for(int j=0;j<=nz;j++) for(int k=0;k<=nx;k++)
            {
                int i=start+j*(nx+1)+k;
                normals[i]=Vector3.Cross(vertices[k<nx?i+1:i]-vertices[k>0?i-1:i],vertices[j<nz?i+nx+1:i]-vertices[j>0?i-nx-1:i]).normalized;
                if(j==nz && k>0)
                {
                    var a=vertices[i-1]; var b=vertices[i];
                    Face(a,b,new Vector3(b.x,.011f,b.z),new Vector3(a.x,.011f,a.z),FinishAs(0x414C50,Plastic));
                }
            }
        }
        public void Padded(int ink,float width,float length,float thickness,float bottom,int style)
        {
            int nx=detail>0?108:54,nz=detail>0?136:68;
            var color=Pigment(ink);
            int start=vertices.Count;
            for(int z=0;z<=nz;z++) for(int x=0;x<=nx;x++)
            {
                float u=x*2f/nx-1,v=z*2f/nz-1;
                float edge=Mathf.Max(0,(1-u*u)*(1-v*v));
                float crease=Mathf.Abs(Mathf.Sin(u*9.425f)*Mathf.Sin(v*12.566f));
                float puff=style==0?.47f+.53f*Mathf.Pow(edge,.31f):style==1?.56f+.24f*Mathf.Pow(crease,.31f)+.15f*Mathf.Sin(7*u+v*2)+.053f*Mathf.Cos(15*v+u*5):.158f+.84f*Mathf.Pow(edge,.45f);
                float dents=Mathf.Sin(35*u+3*v+Mathf.Sin(v*9))*Mathf.Cos(v*17-u*8);
                puff+=dents*(style==0?.012f:.038f)*(1-edge);
                float a=width*.5f*u*(1-.07f*Mathf.Pow(Mathf.Abs(v),12));
                float b=length*.5f*v*(1-.07f*Mathf.Pow(Mathf.Abs(u),12));
                Point(V(a,bottom+puff*thickness,b),Vector3.up,color,new Vector4(u,v,0,0));
                int k=vertices.Count-1;
                if(x>0 && z>0) { Tri(k-nx-2,k-nx-1,k); Tri(k-nx-2,k,k-1); }
            }
            for(int z=0;z<=nz;z++) for(int x=0;x<=nx;x++)
            {
                int k=start+z*(nx+1)+x;
                Vector3 dx=vertices[x<nx?k+1:k]-vertices[x>0?k-1:k];
                Vector3 dz=vertices[z<nz?k+nx+1:k]-vertices[z>0?k-nx-1:k];
                normals[k]=Vector3.Cross(dx,dz).normalized;
                if(z==0 && x<nx || z==nz && x<nx || (x==0 || x==nx) && z<nz)
                {
                    void Join(int other,bool flip)
                    {
                        Vector3 a=vertices[k],b=vertices[other];
                        if(flip) (a,b)=(b,a);
                        Face(a,b,new Vector3(b.x,bottom,b.z),new Vector3(a.x,bottom,a.z),ink);
                        if(detail>0) Rod(FinishAs(style==1?0x929F99:0xB3A794,Cloth),a.x,a.y,-a.z,b.x,b.y,-b.z,.003f,6);
                    }
                    if((z==0 || z==nz) && x<nx) Join(k+1,z==0);
                    if((x==0 || x==nx) && z<nz) Join(k+nx+1,x==nx);
                }
            }
        }
    }

    static class Handmade
    {
        static int Matte(int rgb) => FinishAs(rgb,Plastic);
        static int Fabric(int rgb) => FinishAs(rgb,Model.Cloth);
        public static Mesh Build(string key,bool fine,int id=0)
        {
            if(key=="Drill") return Drill.Create(fine?3:1,id);
            var m=new Model(fine?3:1);
            int grey=Matte(0x535E61),ivory=Matte(0xC2BCA7),rubber=FinishAs(0x20262A,Vinyl);
            switch(key)
            {
                case "FloorLight": Furniture.Build(m,Layout.FirstLamp); break;
                case "WallLight": Furniture.Build(m,Layout.WallStart); break;
                case "Mural": MarketGoods.Mural(m,fine); break;
                case "Neon": MarketGoods.Neon(m,fine); break;
                case "Poster": MarketGoods.Poster(m,fine); break;
                case "Ingredients": MarketGoods.Ingredients(m,fine); break;
                case "Meal": MarketGoods.Meal(m,fine); break;
                case "Mouse":
                    m.Box(rubber,0,.009f,0,.069f,.018f,.116f,bevel:.009f);
                    m.Box(grey,0,.017f,.017f,.064f,.025f,.074f,bevel:.012f);
                    m.Palm();
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Box(Matte(s<0?0xA69C86:0xB4AD9F),s*.016f,.026f,-.029f,.0306f,.017f,.057f,bevel:.007f);
                        m.Box(rubber,s*.0334f,.017f,.009f,.004f,.014f,.055f,bevel:.002f);
                        for(int i=0;i<10;i++) m.Box(Black,s*.035f,.018f,-.014f+.0046f*i,.0015f,.008f,.0013f,0,0,0);
                    }
                    m.Rod(Black,-.004f,.034f,-.029f,.004f,.034f,-.029f,.009f);
                    for(int k=0;k<8;k++) m.Box(Trim,0,.042f,-.033f+k*.0012f,.007f,.001f,.00039f);
                    m.Box(Gold,0,.0398f,.008f,.006f,.0026f,.009f,bevel:.001f);
                    m.Box(Black,0,.016f,-.058f,.011f,.005f,.002f);
                    break;
                case "Keyboard":
                    m.Box(rubber,0,.009f,0,.428f,.018f,.149f,bevel:.008f);
                    m.Box(grey,0,.018f,0,.425f,.014f,.147f,bevel:.005f);
                    m.Box(Black,-.001f,.026f,0,.413f,.003f,.134f);
                    for(int row=0;row<6;row++) for(int col=0;col<21;col++)
                    {
                        if(col==15 || row==5 && col>3 && col<10 || row==0 && col>16) continue;
                        bool space=row==5 && col==3;
                        int c=col==0 && row==0?Gold:row==0 || col>=16 || col==0 || col==14?grey:ivory;
                        float x=(col-10)*.01935f+(space?.058f:0);
                        float z=(row-2.5f)*.0205f-(row==0?.005f:0);
                        m.Box(c,x,.031f+.0004f*Mathf.Sin(43*col+row),z,space?.132f:.0179f,.011f,.0185f,Mathf.Sin(row*21+col)*.7f,0,fine?.0025f:0);
                        if(fine && (row*21+col)%13==5) m.Box(Matte(0x928E80),x-.005f,.0369f,z+.003f,.0027f,.0003f,.0007f,23);
                    }
                    for(int i=0;i<3;i++) m.Can(i==1?0x7A9269:Iron,.158f+i*.013f,.027f,-.055f,.002f,.001f);
                    break;
                case "Monitor":
                    m.Box(rubber,0,.011f,.006f,.252f,.022f,.183f,bevel:.009f);
                    m.Box(Steel,0,.107f,-.037f,.061f,.187f,.041f,bevel:.008f);
                    m.Box(grey,0,.276f,-.039f,.331f,.205f,.064f,bevel:.027f);
                    m.Box(Black,0,.273f,-.004f,.581f,.355f,.041f,bevel:.012f);
                    m.Box(Matte(0x0B1216),0,.276f,.017f,.561f,.329f,.007f);
                    m.Box(FinishAs(0x243645,Chrome),0,.278f,.021f,.55f,.317f,.004f);
                    m.Box(grey,0,.106f,.018f,.565f,.015f,.008f);
                    for(int i=0;i<6;i++) m.Box(Trim,.157f+i*.017f,.106f,.023f,.009f,.003f,.002f);
                    for(int i=0;i<25;i++) m.Box(rubber,(i-12)*.009f,.346f,-.071f,.004f,.032f,.004f);
                    for(int a=-1;a<=1;a+=2) for(int b=-1;b<=1;b+=2) m.Rod(Trim,a*.088f,.263f+b*.048f,-.072f,a*.088f,.263f+b*.048f,-.075f,.004f);
                    m.Cable(rubber,.004f,new Vector3(.11f,.205f,-.069f),new Vector3(.082f,.069f,-.103f),new Vector3(.038f,.026f,-.113f),new Vector3(-.094f,.025f,-.121f));
                    break;
                case "Mattress":
                    m.Box(Fabric(0xB5A995),0,.079f,0,1.211f,.158f,2.086f,bevel:.061f);
                    m.Padded(Fabric(0xD9CFB7),1.21f,2.07f,.057f,.133f,0);
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int n=0;n<2;n++) m.Rod(Fabric(0x7E918F),s*.598f,.044f+n*.08f,-.974f,s*.598f,.044f+n*.08f,.974f,.009f);
                        for(int k=-1;k<=1;k+=2) m.Box(Fabric(0x80938D),s*.61f,.081f,k*.49f,.021f,.039f,.237f,bevel:.008f);
                    }
                    break;
                case "Quilt":
                    m.Box(Fabric(0x495D57),0,.025f,0,1.207f,.05f,1.453f,bevel:.024f);
                    m.Padded(Fabric(0x607970),1.224f,1.471f,.097f,.029f,1);
                    m.Box(Fabric(0x83938A),0,.111f,-.626f,1.192f,.086f,.21f,1.2f,0,.038f);
                    for(int i=0;i<40;i++) m.Box(Fabric(0xB0B8A0),-.547f+i*.028f,.154f,-.593f+i*.00061f,.017f,.002f,.0025f);
                    break;
                case "Pillow":
                    m.Box(Fabric(0xA7A494),0,.028f,0,.727f,.056f,.443f,bevel:.025f);
                    m.Padded(Fabric(0xD1C9B5),.742f,.458f,.139f,.029f,2);
                    m.Box(Fabric(0x817D6E),.356f,.047f,0,.018f,.016f,.344f);
                    break;
                case "Chest": case "OpenChest":
                    int body=Matte(0x566455),rim=Matte(0x38443D);
                    m.Box(rim,0,.036f,0,.942f,.072f,.63f,bevel:.026f);
                    for(int a=-1;a<=1;a+=2)
                    {
                        m.Box(body,0,.218f,a*.312f,.952f,.385f,.038f,bevel:.014f);
                        m.Box(body,a*.46f,.216f,0,.041f,.391f,.619f,bevel:.016f);
                        m.Box(rim,0,.393f,a*.325f,.965f,.045f,.032f);
                        m.Box(rim,a*.467f,.394f,0,.044f,.045f,.673f);
                        m.Box(Black,a*.481f,.293f,0,.029f,.104f,.312f);
                        m.Box(Trim,a*.51f,.273f,0,.027f,.038f,.29f,bevel:.012f);
                        for(int j=-2;j<=2;j++) m.Box(rim,j*.183f,.215f,a*.336f,.033f,.264f,.024f,bevel:.009f);
                        for(int b=-1;b<=1;b+=2) m.Box(Black,a*.445f,.087f,b*.309f,.098f,.171f,.085f,bevel:.017f);
                        m.Box(Black,a*.277f,.366f,.351f,.113f,.125f,.033f);
                        m.Box(Trim,a*.277f,.352f,.372f,.075f,.066f,.021f,bevel:.006f);
                        m.Box(Iron,a*.277f,.354f,.384f,.049f,.033f,.006f,bevel:.003f);
                        for(int i=-1;i<=1;i+=2)
                        {
                            m.Stud(Steel,a*.277f+i*.028f,.327f,.384f,.004f,0,.002f);
                            m.Stud(Trim,a*.499f,.293f,i*.124f,.012f,a<0?3:2,.007f);
                            m.Rod(Iron,a*.277f+i*.024f,.414f,-.345f,a*.277f+i*.068f,.414f,-.345f,.018f);
                        }
                        m.Rod(Copper,a*.277f-.05f,.389f,.373f,a*.277f+.05f,.389f,.373f,.012f);
                    }
                    if(key=="Chest")
                    {
                        m.Box(rim,0,.438f,0,.992f,.066f,.699f,bevel:.019f);
                        m.Box(body,0,.475f,0,.897f,.029f,.592f,bevel:.012f);
                        for(int j=-2;j<=2;j++) m.Box(rim,j*.176f,.492f,0,.05f,.026f,.512f,bevel:.012f);
                    }
                    else m.Box(Black,0,.074f,0,.868f,.017f,.568f);
                    for(int j=0;j<15;j++) m.Box(Matte(0x8D9281),Mathf.Sin(j*62)*.396f,.116f+.162f*Mathf.Abs(Mathf.Sin(j*3.7f)),.332f,.022f,.002f,.002f,0,j*13);
                    break;
                default: return null;
            }
            m.Tailor(id);
            return m.Finish(key);
        }
    }
}
