using System;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        Product examining,lastListing;
        RenderTexture turntable;
        long displayedTick,receivedQuote;
        float angleX,angleY,magnify=1,lastListingTime;
        bool orbitItem,reframe,departments;
        string Maker(Product p) => translated?p.localBrand??p.brand:p.brand;
        string Family(Product p) => translated?p.localFamily??p.group:p.group;
        string Description(Product p) => translated?p.localDescription??p.description:p.description;
        void Examine(Product p,long received=0)
        {
            Sound(Foley.Inspect); examining=p; receivedQuote=received;
            lastListing=null; lastCargo=-1; drag=slider=-1; keys.Clear();
            angleX=angleY=0; magnify=1; orbitItem=false; reframe=true;
            GUI.FocusControl(null);
        }
        bool InspectCargo(int index)
        {
            if(!RepeatTap(index)) return false;
            var h=Inv.items[index];
            if(held==index) held=-1;
            Examine(h.Type,h.marketQuote);
            return true;
        }
        void DepartmentGrid(float x,float y)
        {
            Pane(R(x,y,1224,570),25);
            for(int i=0;i<=Catalog.Sections.Length;i++)
            {
                int k=i-1;
                float a=x+15+i%4*300,b=y+13+i/4*42;
                var r=R(a,b,292,37);
                Surface(r,14,section==k?Edge:Quiet,2,Swell(r));
                Label(R(a+12,b,270,37),k<0?T("allSections"):Category(Catalog.Sections[k]),14,section==k?Ice:Text,true);
                if(Touch(r)) { section=k; query=""; SearchCatalog(); departments=false; }
            }
        }
        void PriceTrace(Product p,Rect r)
        {
            if(!paint) return;
            long tick=displayedTick,low=long.MaxValue,high=0;
            for(int j=0;j<60;j++)
            {
                long value=p.Quote(tick-j);
                low=Math.Min(low,value); high=Math.Max(high,value);
            }
            Color hue=p.Quote(tick)>=p.Quote(tick-59)?Aqua:Coral;
            Surface(r,16,Slate,3);
            float bottom=r.yMax-18,span=r.width-32;
            for(int i=0;i<3;i++) Fill(R(r.x+16,bottom-i*(r.height-58)*.5f,span,1),Edge);
            float prev=0;
            for(int j=0;j<60;j++)
            {
                float amount=(float)(p.Quote(tick-59+j)-low)/Math.Max(1,high-low);
                float x=r.x+16+span*j/59,y=bottom-amount*(r.height-58);
                if(j!=0) Stroke(x-span/59,prev,x,y,hue,1.8f);
                if(j==59) Dot(x,y,7,hue);
                prev=y;
            }
            Label(R(r.x+16,r.y+6,155,24),T("priceTrace"),13,Dim,true);
            Label(R(r.x+148,r.y+6,r.width-164,24),Exchange.Price(low,true)+"   –   "+Exchange.Price(high,true)+" GP",13,Text,true,TextAnchor.MiddleRight);
        }
        void Listing(Event e)
        {
            if(paint) displayedTick=Exchange.Tick;
            over=true;
            Product p=examining;
            float x=(width-1156)*.5f,y=(height-654)*.5f+lift;
            Scrim(.67f);
            Pane(R(x,y,1156,60),25);
            Label(R(x+24,y+3,840,54),p.reference==0?T("retiredParcel"):p.sku+"    /    "+Category(p)+"    /    "+Family(p),17,Ice,true);
            if(Button(R(x+994,y+10,150,40),T("done")+"    Esc")) { Fold(()=>examining=null); return; }
            Pane(R(x,y+72,624,582),26);
            Pane(R(x+636,y+72,520,582),26);
            Rect stage=R(x+14,y+86,596,506);
            Surface(stage,21,Slate,5);
            if(Touch(stage)) orbitItem=true;
            if(!handDown) orbitItem=false;
            if(e.type==EventType.MouseDrag && orbitItem)
            {
                angleX-=e.delta.x*.47f/unit; angleY=Mathf.Clamp(angleY+e.delta.y*.42f/unit,-147,80);
                reframe=true; e.Use();
            }
            if(e.type==EventType.ScrollWheel && stage.Contains(pointer))
            {
                magnify=Mathf.Clamp(magnify*Mathf.Exp(-e.delta.y*.084f),.62f,3.6f); reframe=true; e.Use();
            }
            if(paint)
            {
                if(reframe || !turntable)
                {
                    turntable=view.Photograph(p,true,turntable,angleX,angleY,magnify);
                    reframe=false;
                }
                GUI.color=new Color(1,1,1,opacity);
                GUI.DrawTexture(stage,turntable,ScaleMode.ScaleToFit,true);
                GUI.color=Color.white;
            }
            Label(R(x+26,y+598,453,43),T("orbitProduct"),14,Dim);
            if(Button(R(x+484,y+602,121,37),T("resetView"))) { angleX=angleY=0; magnify=1; reframe=true; }
            float a=x+661;
            Label(R(a,y+88,469,56),Caption(p),Caption(p).Length>44?18:22,Text,true,TextAnchor.MiddleLeft,true);
            if(p.reference==0)
            {
                Copy(a,y+154,468,102,T("retiredNote"),Text,15);
                Line(a,y+280,468,T("gridSpace"),Size(p),Dim);
                if(receivedQuote>0) Line(a,y+312,468,T("arrivalPrice"),Exchange.Price(receivedQuote)+" GP",Ice);
                return;
            }
            Label(R(a,y+147,469,44),Maker(p),14,Ice,true,TextAnchor.UpperLeft,true);
            Copy(a,y+194,469,88,Description(p),Text,15);
            Fill(R(a,y+285,468,1),Edge);
            long current=p.Quote(displayedTick),previous=p.Quote(displayedTick-1);
            double change=(current/(double)previous-1)*100;
            Label(R(a,y+297,347,37),Exchange.Price(current)+" GP",22,Text,true);
            Label(R(a+351,y+298,117,36),change.ToString("+0.00;-0.00;0.00")+"%",17,current>=previous?Aqua:Coral,true,TextAnchor.MiddleRight);
            Line(a,y+340,468,T("basePrice"),Exchange.Price(p.reference)+" GP",Ice);
            Line(a,y+368,468,receivedQuote>0?T("arrivalPrice"):T("gridSpace"),receivedQuote>0?Exchange.Price(receivedQuote)+" GP":Size(p),Dim);
            PriceTrace(p,R(a,y+408,468,112));
            Copy(a,y+534,468,46,T("priceNote"),Dim,13);
            if(Button(R(a,y+588,468,46),T("buyFree")+"    /    "+Size(p),true)) Checkout(p);
        }
    }
}
