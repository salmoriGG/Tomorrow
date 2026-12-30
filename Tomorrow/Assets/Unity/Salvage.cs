using System.IO;
using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    sealed partial class Model
    {
        public enum Part { Engine, Vice, Scope, Aid, Toolbox, Spanner, Pliers, Mask, Board, FuelTin, Breaker, Crate, Radio, Boots, Cleaner }
        static byte[] foundry;
        static int[] records;
        void OpenFittings()
        {
            foundry=Resources.Load<TextAsset>("Fittings").bytes;
            using var stream=new MemoryStream(foundry,false);
            using var reader=new BinaryReader(stream);
            records=new int[reader.ReadInt32()];
            for(int i=0;i<records.Length;i++)
            {
                records[i]=(int)stream.Position;
                stream.Position+=12;
                int groups=reader.ReadInt32();
                for(int j=0;j<groups;j++)
                {
                    reader.ReadInt32(); int count=reader.ReadInt32(),indices=reader.ReadInt32();
                    stream.Position+=count*32+indices*4;
                }
            }
        }
        public void Fit(Part part,float x,float y,float z,float factor=1,float yaw=0,float roll=0,float pitch=0)
        {
            if(foundry==null) OpenFittings();
            using var stream=new MemoryStream(foundry,false);
            using var reader=new BinaryReader(stream);
            stream.Position=records[(int)part];
            Vector3 Vec() => new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
            var dims=Vec(); var rot=Quaternion.Euler(pitch,yaw,roll);
            Vector3 anchor=V(x,y,z);
            if(roll!=0 || pitch!=0) anchor-=rot*Vector3.up*(dims.y*factor*.5f);
            int groups=reader.ReadInt32();
            for(int j=0;j<groups;j++)
            {
                int id=reader.ReadInt32(),count=reader.ReadInt32(),size=reader.ReadInt32(),start=vertices.Count;
                var col=new Color32(255,255,255,(byte)(64+id));
                for(int k=0;k<count;k++)
                {
                    var v=anchor+rot*Vec()*factor; var n=rot*Vec();
                    Point(v,n,col,new Vector4(reader.ReadSingle(),1-reader.ReadSingle(),0,0));
                }
                for(int k=0;k<size;k++) triangles.Add(start+reader.ReadInt32());
            }
        }
    }

    static class Salvage
    {
        static int Paper => FinishAs(0xC5B898,Enamel);
        static int Green => FinishAs(0x5D6B52,Paint);
        static void Logbook(Model m,float x,float y,float z,float yaw)
        {
            m.Box(Green,x,y+.009f,z,.224f,.02f,.29f,yaw,bevel:.004f);
            m.Box(Paper,x+.01f,y+.023f,z,.195f,.011f,.263f,yaw);
            var q=Quaternion.Euler(0,yaw,0);
            for(int j=0;j<11;j++)
            {
                Vector3 b=q*new Vector3(-.025f+(j%3)*.011f,0,.096f-j*.017f);
                m.Box(j==0?Copper:Steel,x+b.x,y+.03f,z-b.z,j%4==0?.085f:.14f,.001f,j==0?.008f:.002f,yaw);
            }
            m.Rod(Black,x+.062f,y+.036f,z-.077f,x+.123f,y+.036f,z+.076f,.005f);
        }
        static void Tape(Model m,float x,float y,float z,int color)
        {
            for(int k=0;k<3;k++) m.Hoop(color,x,y+.011f+.011f*k,z,.047f,.0115f,1,32);
            m.Hoop(Paper,x,y+.036f,z,.036f,.004f,1,32);
        }
        public static void Dress(Model m,int id)
        {
            var kind=Layout.Kind(id);
            var rng=new System.Random(1037+id*719);
            float Range(float a,float b) => Mathf.Lerp(a,b,(float)rng.NextDouble());
            switch(kind)
            {
                case Facility.Bench:
                    m.Fit(Part.Vice,.824f,.986f,-.628f,1.59f,83);
                    m.Fit(Part.Toolbox,-.811f,.986f,.347f,1.34f,-87);
                    m.Fit(Part.Spanner,-.808f,1.008f,-.64f,1.45f,27,0,90);
                    m.Fit(Part.Pliers,-.684f,1.006f,-.453f,1.6f,-28,0,90);
                    m.Fit(Part.Mask,1.024f,.018f,-1.182f,.733f,18);
                    Tape(m,-.842f,.986f,-.087f,Black);
                    for(int j=0;j<5;j++) m.Hoop(Copper,.762f,1.004f+j*.017f,.851f,.173f+j*.004f,.013f,1,31,-17,331);
                    m.Box(Gold,.638f,1.039f,.729f,.068f,.121f,.061f,12);
                    Logbook(m,-.768f,.989f,.997f,7.3f);
                    break;
                case Facility.Intel:
                    m.Fit(Part.Radio,-.233f,.955f,-1.627f,.807f,-4);
                    m.Fit(Part.Spanner,.784f,.976f,-.269f,.97f,77,0,90);
                    Logbook(m,-.891f,.948f,-.484f,-9);
                    break;
                case Facility.Trade:
                    m.Fit(Part.Board,-.812f,.952f,-.667f,1.03f,7.1f);
                    m.Fit(Part.Toolbox,.623f,.005f,.248f,.97f,23);
                    Tape(m,-.798f,1.288f,-1.244f,Gold);
                    break;
                case Facility.Exchange:
                    m.Fit(Part.Board,.038f,.923f,-.487f,.631f,-7);
                    break;
                case Facility.Network:
                    m.Fit(Part.Board,.113f,.979f,1.759f,.677f,-9);
                    m.Fit(Part.Toolbox,-.709f,.004f,.194f,1.214f,8);
                    m.Fit(Part.Breaker,.654f,.009f,.279f,1.17f,-11);
                    Tape(m,.347f,.979f,1.331f,tealTape);
                    break;
                case Facility.Lab:
                    m.Fit(Part.Scope,-.739f,.997f,.808f,2.11f,-12);
                    Logbook(m,.081f,.993f,1.191f,-17);
                    m.Fit(Part.Mask,1.656f,.011f,-.363f,1.055f,24);
                    m.Fit(Part.Aid,1.114f,1.006f,-1.628f,1.029f,-6);
                    break;
                case Facility.Washroom:
                    m.Fit(Part.Cleaner,.173f,.902f,1.394f,1.44f,21);
                    m.Fit(Part.Boots,-.931f,.089f,1.073f,1.24f,34);
                    m.Fit(Part.Cleaner,-1.743f,.302f,-1.398f,1.25f,-32);
                    break;
                case Facility.Medical:
                    m.Fit(Part.Aid,1.529f,2.225f,1.079f,1.257f,-8);
                    m.Fit(Part.Cleaner,1.371f,2.222f,.127f,1.39f,23);
                    Logbook(m,1.685f,1.005f,-1.157f,8);
                    m.Fit(Part.Aid,-.961f,.028f,1.616f,1.06f,4);
                    break;
                case Facility.Bed:
                    m.Fit(Part.Boots,.924f,.003f,.637f,1.09f,-53);
                    m.Fit(Part.Crate,-.06f,.009f,.353f,.736f,6);
                    m.Fit(Part.Mask,-.753f,.043f,-.986f,.93f,-42);
                    break;
                case Facility.Sofa:
                    m.Fit(Part.Radio,-.127f,.692f,-.627f,.729f,67);
                    Logbook(m,-.247f,.686f,.623f,-28);
                    break;
                case Facility.Table:
                    m.Fit(Part.Aid,-.104f,.005f,-.094f,.782f,11);
                    m.Fit(Part.Boots,.411f,.001f,-.069f,.803f,-27);
                    break;
                case Facility.Tank:
                    m.Fit(Part.FuelTin,-.623f,.009f,-.584f,.79f,33);
                    break;
                case Facility.Water:
                    if(id==13) m.Fit(Part.Cleaner,.514f,.014f,1.133f,1.33f,-9);
                    if(id==15) Tape(m,.624f,.22f,.763f,Black);
                    break;
                case Facility.Fuel:
                    if(id==17 || id==20) m.Fit(Part.FuelTin,.469f,.005f,-.54f,.898f,37);
                    else if(id==18) m.Fit(Part.Pliers,-.172f,1.655f,-.235f,1.082f,46,0,90);
                    break;
                case Facility.Generator:
                    m.Fit(Part.FuelTin,-.49f,.197f,-.606f,.812f,1);
                    break;
                case Facility.Rack:
                    for(int j=0;j<3;j++)
                    {
                        float z=Range(-2.111f,2.015f),x=(j==0?1:-1)*.978f;
                        m.Box(j==1?Gold:Green,x,.143f+(j+id)%4*.803f,z,.037f,.106f,Range(.086f,.312f),bevel:0);
                    }
                    if(id==24)
                    {
                        m.Rod(Iron,.937f,2.471f,-2.176f,1.102f,2.471f,-2.176f,.018f);
                        m.Fit(Part.Mask,1.062f,1.313f,-2.176f,1.029f,53);
                    }
                    if(id%3==1) m.Fit(Part.Boots,.492f,.006f,2.347f,.784f,7);
                    break;
            }
        }
        static int tealTape => FinishAs(0x347B7B,Vinyl);
    }
}
