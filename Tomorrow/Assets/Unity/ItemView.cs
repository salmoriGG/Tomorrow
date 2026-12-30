using UnityEngine;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        MeshRenderer sample,plinth;
        Mesh displayMesh,sceneMesh;
        bool inspecting;
        float priorPitch,priorYaw,priorZoom;
        Vector3 priorCenter;
        void AddSample()
        {
            sceneMesh=Drill.Create(0);
            displayMesh=Drill.Create(3);
            sample=Part(sceneMesh);
            sample.transform.SetParent(props[0].transform,false);
            sample.transform.localPosition=new Vector3(-.047f,1.003f,.82f);
            var m=new Model(0);
            m.Box(Model.FinishAs(0x626C72,Model.Slab),0,-.02f,0,92,.04f,92,bevel:0);
            plinth=Part(m.Finish("Inspection surface"));
            plinth.enabled=false;
            plinth.transform.position=new Vector3(100,0,0);
            Debug.Log($"Item 2688 triangles: scene {sceneMesh.GetIndexCount(0)/3}, detail {displayMesh.GetIndexCount(0)/3}");
        }
        public void Inspect(bool show)
        {
            if(show==inspecting) return;
            inspecting=show; plinth.enabled=show;
            sample.GetComponent<MeshFilter>().sharedMesh=show?displayMesh:sceneMesh;
            if(show)
            {
                priorPitch=pitch; priorYaw=yaw; priorCenter=center; priorZoom=zoom;
                sample.transform.SetParent(root.transform,false);
                sample.transform.localPosition=new Vector3(100,0,0);
                sample.transform.localScale=Vector3.one*10;
                center=new Vector3(99.65f,1.18f,0); yaw=29; pitch=16; zoom=1.77f;
            }
            else
            {
                center=priorCenter; yaw=priorYaw; pitch=priorPitch; zoom=priorZoom;
                sample.transform.SetParent(props[0].transform,false);
                sample.transform.localScale=Vector3.one;
                sample.transform.localPosition=new Vector3(-.047f,1.003f,.82f);
            }
            SnapCamera(); film.Transition();
        }
    }

    public sealed partial class HideoutHost
    {
        bool inspecting;
        void InspectItem()
        {
            Cancel(); inspecting=!inspecting; view.Inspect(inspecting);
        }
        void ItemPanel()
        {
            Pane(R(19,18-lift,412,59),26);
            Glyph(Mark.Box,49,47-lift,22,Ice);
            Label(R(70,18-lift,110,59),"2688    /   01",14,Aqua,true);
            Label(R(182,18-lift,235,59),T("drill"),19,Text,true);
            var done=R(width-186,19-lift,164,48);
            Pane(Grow(done,4,4),25);
            if(Button(done,T("done")+"   Esc")) Fold(InspectItem);
            Rect help=R(width*.5f-302,height-74+lift,604,51);
            Pane(help,24);
            Center(help,T("inspectHelp"),14,Text,true);
        }
    }
}
