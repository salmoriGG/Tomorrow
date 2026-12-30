using System;
using static Tomorrow.Facility;

namespace Tomorrow
{
    public enum Socket { Power,Data,Ethernet,Wireless,WaterLine,FuelLine,LiquidLine,Reservoir,Container,Peripheral,Bedding,TaskLight }
    public enum Flow { In,Out,Both }
    public enum Medium { Water,Fuel,Other,Hazard }
    public enum Route { Direct,Hose,Pipe }
    public readonly struct Port
    {
        public readonly Socket socket;
        public readonly Flow flow;
        public Port(Socket socket,Flow flow=Flow.In) { this.socket=socket; this.flow=flow; }
    }

    public static class Ports
    {
        static readonly Port power=new Port(Socket.Power),data=new Port(Socket.Data,Flow.Both),lan=new Port(Socket.Ethernet),wifi=new Port(Socket.Wireless),peripheral=new Port(Socket.Peripheral);
        static readonly Port water=new Port(Socket.WaterLine,Flow.Both),fuel=new Port(Socket.FuelLine,Flow.Both),fluid=new Port(Socket.LiquidLine,Flow.Both);
        static readonly Port[][] list={
            new[]{power,data,new Port(Socket.WaterLine),new Port(Socket.FuelLine),new Port(Socket.LiquidLine),new Port(Socket.TaskLight)},
            new[]{power,data,lan,wifi,peripheral},
            new[]{power,data,new Port(Socket.Ethernet,Flow.Out),new Port(Socket.Wireless,Flow.Out),new Port(Socket.WaterLine)},
            new[]{power,lan,wifi,peripheral},new[]{power,lan},new[]{data},Array.Empty<Port>(),new[]{new Port(Socket.Bedding)},
            new[]{new Port(Socket.WaterLine)},new[]{new Port(Socket.WaterLine)},new[]{new Port(Socket.WaterLine)},new[]{data,fluid},
            new[]{data,fluid,new Port(Socket.Reservoir,Flow.Both)},new[]{data,water},new[]{data,fuel},new[]{new Port(Socket.Container),data,new Port(Socket.WaterLine,Flow.Out),new Port(Socket.FuelLine,Flow.Out)},new[]{power},
            new[]{new Port(Socket.Power,Flow.Out),new Port(Socket.FuelLine)},
            new[]{power,new Port(Socket.Power,Flow.Out),lan,new Port(Socket.Ethernet,Flow.Out),data,water,fuel},new[]{power},
            new[]{power},new[]{power},new[]{data},new[]{power,data,new Port(Socket.WaterLine)},Array.Empty<Port>()
        };
        public static Port[] For(Facility kind) => list[(int)kind];
        public static bool Link(Facility a,Facility b)
        {
            if(a==b) return false;
            if(b==Rack || a==Rack)
            {
                Facility target=a==Rack?b:a;
                return target==Hub || target==Bench || target==Kitchen || target==Gear;
            }
            if(a==Hub || b==Hub)
            {
                Facility target=a==Hub?b:a;
                return target==Bench || target==Kitchen || target==Gear;
            }
            if(b==Bench) return Link(b,a);
            if(a==Bench) return b==Intel || b==Network || b==Sofa || b==Tank || b==Cart || b==Water || b==Fuel;
            return (a==Intel && b==Network) || (a==Network && b==Intel);
        }
        public static bool Accepts(Facility tank,Medium medium,Route route) =>
            (medium!=Medium.Hazard || route==Route.Pipe) && (tank==Tank || (tank==Water && medium==Medium.Water) || (tank==Fuel && medium==Medium.Fuel));
        public static int Capacity(Facility tank) => tank==Tank?550:tank==Water?1840:tank==Fuel?860:0;
        public static int Grid(Facility f) => f==Bench?6:f==Table || f==Cart?8:0;
        public static int SlotCount(Facility f) => f==Generator?6:f==Bench?2:f==Bed?3:f==Intel || f==Trade?6:0;
        public static bool TerminalReady(bool mouse,bool keyboard,bool monitor,bool network) => mouse && keyboard && monitor && network;
    }

    public static class Workshop
    {
        public const int MaxLevel=3,LinkLevel=2;
        public static int Lanes(int level) => Math.Min(MaxLevel,Math.Max(1,level));
        public static float Speed(int lighting,bool intel,bool sofa) => (lighting==0?.5f:1)*(1+(sofa?.05f:0)-(intel?.03f:0));
        public static bool CanLink(State s,int i,int j,bool dataCable) => dataCable && ((i!=0 && j!=0) || s.benchLevel>=LinkLevel) && Ports.Link(Layout.Kind(i),Layout.Kind(j)) && Layout.Adjacent(s.sites,i,j);
    }

    public interface IMarketGateway
    {
        void Register(string name,string optionalEmail);
        void Search(string query);
        void History();
        void Message(string uid,string text);
        void OpenExchange(string name,string uid);
        void Quote(string itemId);
    }
}
