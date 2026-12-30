using UnityEngine;
using System.Collections.Generic;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        readonly Dictionary<int,string[]> deposits=new Dictionary<int,string[]>();
        string[] elements;
        int metalPage=-1;
        void LoadDeposits()
        {
            if(elements!=null) return;
            var lines=Resources.Load<TextAsset>("Deposits").text.Split('\n');
            elements=lines[0].Split(' ');
            for(int i=1;i<lines.Length;i++)
            {
                string[] entry=lines[i].Split('|');
                if(entry.Length==3) deposits[int.Parse(entry[0])]=entry;
            }
        }
        internal void SampleDeposits(Color32[] target,int side,int x,int y,int step,int cols,int rows,int width)
        {
            foreach(int k in deposits.Keys)
            {
                int a=k%width-x,b=k/width-y;
                if(a<0 || b<0 || a>=cols*step || b>=rows*step) continue;
                int i=a/step+b/step*side;
                Color32 shade=MineralTint(k);
                if(shade.a>target[i].a) target[i]=shade;
            }
        }
        Color MineralTint(int index)
        {
            if(!deposits.TryGetValue(index,out var record)) return Color.clear;
            string s=record[1];
            if(s.Contains("Oil") || s.Contains("Gas") || s.Contains("HC") || s.Contains("Coal")) return new Color32(255,136,69,246);
            if(s.Contains("Au") || s.Contains("Ag") || s.Contains("Pt") || s.Contains("PGE")) return new Color32(255,224,92,247);
            return new Color32(60,234,232,235);
        }
        string MineralNames(string text) => text.Replace("Oil",T("oreOil")).Replace("Gas",T("oreGas")).Replace("Coal",T("oreCoal")).Replace("HC",T("oreHC"));
        void MineralCard(float x,float y,float w,int index)
        {
            Surface(R(x,y,w,169),19,Quiet);
            int last=(elements.Length-1)/32;
            Label(R(x+14,y+9,190,32),T(metalPage<0?"oreTitle":"oreList"),15,Text,true);
            if(Button(R(x+w-132,y+8,119,31),metalPage<0?T("oreList"):metalPage==last?T("back"):T("oreNext"))) metalPage=metalPage==last?-1:metalPage+1;
            if(metalPage>=0)
            {
                for(int j=0;j<32 && metalPage*32+j<elements.Length;j++)
                {
                    string sym=elements[metalPage*32+j];
                    Center(R(x+9+40*(j%8),y+45+22*(j/8),39,22),sym,14,Ice,true);
                }
                Label(R(x+13,y+138,w-25,24),T("oreNoMine"),12,Dim);
                return;
            }
            if(deposits.TryGetValue(index,out var row))
            {
                Dot(x+18,y+59,9,MineralTint(index));
                Copy(x+31,y+48,w-41,43,MineralNames(row[1]),Ice,15);
                Copy(x+14,y+91,w-27,51,row[2].Length>0?T("orePossible")+"   "+row[2]:T("oreOnly"),Dim,13);
            }
            else Copy(x+14,y+55,w-30,72,T("oreBlank"),Dim,14);
            Label(R(x+14,y+139,w-22,24),"USGS   /   Global Energy Monitor",12,Dim,true);
        }
    }
}
