Shader "Tomorrow/Shelter"
{
    Properties
    {
        _Surfaces("Surfaces",2D)="gray" {}
        _Relief("Relief",2D)="gray" {}
        _Markings("Markings",2D)="white" {}
        _Foundry("Fittings",2D)="white" {}
        _FoundryFinish("Fitting normals and finish",2D)="gray" {}
        _Patina("Surface layers",2D)="gray" {}
        _PatinaFinish("Surface normals and finish",2D)="gray" {}
        _InstanceSeed("Part number",Float)=0
        _Contact("Ground shadow",2D)="white" {}
        _Artwork("Local print",2D)="white"{}
        _Lamp("Emitter",Float)=1
        _Wear("Weathering",Float)=1
        _Dye("Dye",Vector)=(1,1,1,1)
        _Stock("Hand finish",Float)=0
        _Lens("Lens",Vector)=(1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile_local _ SHELTER_DECOR
            #pragma multi_compile_local _ SHELTER_RAYS
            #pragma require inlineraytracing : SHELTER_RAYS
            #include "UnityCG.cginc"
            #include "Visibility.hlsl"
            sampler2D _Surfaces,_Relief,_Markings,_Contact,_Radiance;
            float4 _Dye;
            float _Stock;
            float _Lamp,_Focus,_Grid,_Preview,_Darkness,_Diffuse,_Validity;
            float4 _Area;
            float _ShadowQuality, _Detail;
            float2 _Span;
            float4 _Lights[16],_Tints[16],_Directions[16];
            float4 _Lens;
            sampler2D _Artwork;
            float _Wear;
            #include "Penumbra.hlsl"
            #include "Decoration.hlsl"
            #include "Concrete.hlsl"
            #include "Weather.hlsl"
            float _FloorDensity;
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; float4 uv:TEXCOORD0; };
            struct Output { float4 clip:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float4 color:COLOR; float2 label:TEXCOORD2; float2 uv:TEXCOORD3; float3 tangent:TEXCOORD4; };
            Output vert(Input v)
            {
                Output o;
                o.clip=UnityObjectToClipPos(v.vertex);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.color=float4(GammaToLinearSpace(v.color.rgb),v.color.a);
                o.label=v.uv.xy;
                float3 axis=abs(v.normal);
                float3 u=axis.x>axis.z && axis.x>axis.y ? float3(0,0,1) : float3(1,0,0);
                float3 b=axis.y>max(axis.x,axis.z) ? float3(0,0,-1) : float3(0,1,0);
                o.uv=float2(dot(v.vertex.xyz,u),dot(v.vertex.xyz,b));
                o.tangent=mul((float3x3)unity_ObjectToWorld,u);
                return o;
            }
            [earlydepthstencil]
            float4 frag(Output i):SV_Target
            {
                float tag=round(i.color.a*255);
                float3 p=i.world,n=normalize(i.normal),v=normalize(UNITY_MATRIX_V[2].xyz);
                float3 base=i.color.rgb*_Dye.rgb;
                if(tag==8) return float4(base*(.64+.23*saturate(dot(n,v)))+.019,1);
                if(tag==1 || tag==2)
                {
                    float glow=lerp(.014,2.85,_Lamp);
                    return float4((tag==2?_Lens.rgb:base)*glow,1);
                }
                float tile=(tag>=16 && tag<=23)?tag-16:7;
                float2 uv=i.uv/(tile==2?4.1:tile==3?4.4:tile==5?1.04:2.6)+.37;
                float2 scale=float2(.2421875,.484375);
                float2 pos=(float2(fmod(tile,4),1-floor(tile*.25))+.015625)*float2(.25,.5)+frac(uv)*scale;
                float bias=lerp(1.35,.72,_Detail/3);
                float2 dx=ddx(uv)*scale*bias,dy=ddy(uv)*scale*bias;
                float3 tex=tex2Dgrad(_Surfaces,pos,dx,dy).rgb;
                float3 relief=tex2Dgrad(_Relief,pos,dx,dy).rgb;
                float strength=tile==2?.51:tile==3?.55:tag<16?.46:.68;
                base*=lerp(1,clamp(tex*2.55,.35,1.63),strength);
                float3 geo=n;
                n=normalize(n+(i.tangent*(relief.x-.5)+cross(n,i.tangent)*(relief.y-.5))*strength*.67);
                float gloss=(tag==4 || tag==6)?.94:tile==5?.01:tile==2?.2:tile==3?.045:.37;
                gloss*=1.25-relief.b*.59;
                if((tag==18 && p.x<48) || tag==19) CastSurface(i.uv,p.y,tag==18,i.tangent,base,n,gloss);
                if(tag>=40 && tag<64)
                {
                    float id=tag-40;
                    float2 label=(float2(fmod(id,4),3-floor(id/4))+float2(i.label.x,1-i.label.y)*.974+.013)*.25;
                    base=tex2D(_Markings,label).rgb*.63;
                }
                if(tag==90) base=tex2D(_Artwork,i.label).rgb;
                bool metal=tag==6 || tag==16 || tag==17 || tag==22 || tag==23;
                if(metal)
                {
                    float2 rustUV=i.uv*.54+float2(.17,.29)+frac(unity_ObjectToWorld._m03_m23*.19);
                    float2 sampleUV=float2(.50390625,.0078125)+frac(rustUV)*scale;
                    float3 oxide=tex2Dgrad(_Surfaces,sampleUV,ddx(i.uv)*scale*.54,ddy(i.uv)*scale*.54).rgb;
                    float pit=_Wear*smoothstep(.29,.58,oxide.r-oxide.b+.12*(.48-oxide.g));
                    base=lerp(base,float3(.24,.069,.023)*(.45+oxide.r),pit*.69);
                    gloss=lerp(.87,.13,pit);
                    float2 trimEdge=min(i.label,1-i.label);
                    float edgeWear=(1-smoothstep(.002,.046,min(trimEdge.x,trimEdge.y)))*smoothstep(.36,.74,relief.g)*_Wear;
                    float stria=smoothstep(.71,.91,castNoise(i.uv*float2(14,183)))*smoothstep(.51,.69,relief.r);
                    base=lerp(base,float3(.43,.401,.33),saturate(edgeWear*.36+.12*stria));
                    gloss*=.76+.38*relief.g;
                    base+=float3(.064,.076,.092)*gloss*(1-saturate(dot(n,v)));
                }
                if(_Stock>.5)
                {
                    float2 grain=i.uv*float2(4.1,4.6);
                    float2 grainPos=float2(.506,.507)+frac(grain)*scale;
                    float3 fiber=tex2Dgrad(_Relief,grainPos,ddx(grain)*scale,ddy(grain)*scale).rgb;
                    float abrasion=smoothstep(.59,.87,fiber.x)*smoothstep(.45,.89,relief.y);
                    base*=.9+.23*fiber.y;
                    base=lerp(base,base*.66+.125,abrasion*.55);
                    n=normalize(n+i.tangent*(fiber.x-.5)*.22);
                    gloss*=.65+.58*fiber.b;
                }
                float wet=0;
                if(tag>=64 && tag<90) fitting(tag-64,i.label,p,geo,base,n,gloss);
                else if(tag<40 && p.x<48) patina(tag,i.uv,p,geo,i.tangent,base,n,gloss,wet);
                float3 diffuse=0,shine=0;
                bool ground=p.y<.012 && geo.y>.9 && tag==18 && p.x<48 && abs(p.z)<=_Span.y*.5;
                float2 lightUV=p.xz/_Span+.5;
                float4 indirect=tex2Dlod(_Radiance,float4(lightUV,0,ground?0:clamp(3.5+p.y*1.4,3.5,7)));
                float lod=log2(max(_FloorDensity,1));
                float4 soft=tex2Dlod(_Radiance,float4(lightUV,0,max(0,lod-2.38)));
                float4 broad=tex2Dlod(_Radiance,float4(lightUV,0,lod-.24));
                float contact=saturate(.33*indirect.a+.42*soft.a+.25*broad.a);
                float3 spillLight=broad.rgb/(1+broad.rgb);
                float3 footprintLight=soft.rgb*.39+broad.rgb*.61;
                float3 reflectedFloor=float3(.0035,.0041,.0046)+float3(.041,.038,.034)*footprintLight/(.97+footprintLight);
                if(ground)
                {
                    float3 irradiance=lerp(indirect.rgb,soft.rgb,.17+.33*contact);
                    diffuse=irradiance*(.97+.35*(relief.x+relief.y-1));
                    shine=irradiance*gloss*(.015+.16*pow(1-saturate(dot(n,v)),3));
                    if(wet>.003)
                    {
                        float3 mirror=reflect(-v,n);
                        float2 sampleAt=lightUV+mirror.xz*1.51/_Span;
                        float3 lamp=tex2Dlod(_Radiance,float4(sampleAt,0,2.3)).rgb;
                        shine+=wet*(lamp*.083+float3(.014,.019,.022))*(.31+pow(1-saturate(dot(n,v)),2));
                    }
                }
                float3 reflected=reflect(-v,n);
                float grazing=1-saturate(dot(n,v));
                float fresnel=grazing*grazing; fresnel*=fresnel;
                [loop] for(int k=0;k<(ground || p.x>48?0:16);k++)
                {
                    float3 d=_Lights[k].xyz-p;
                    float d2=dot(d,d)+.001;
                    float fall=1-d2*_Lights[k].w;
                    if(fall<=0 || _Tints[k].w==0) continue;
                    float3 l=d*rsqrt(d2);
                    float cone=smoothstep(.395,.77,dot(-l,_Directions[k].xyz));
                    if(cone<=0) continue;
                    float energy=fall*fall*_Tints[k].w*cone/(1.06+d2);
                    float ndl=saturate(dot(n,l));
                    float geometric=saturate(dot(geo,l));
                    if(energy*geometric>.002)
                    {
                        float shade=softVisibility(p,geo,k,geometric);
                        energy*=lerp(1,.075+.925*shade,smoothstep(.002,.019,energy*geometric));
                    }
                    float3 incident=energy*_Tints[k].rgb;
                    diffuse+=incident*(ndl+.065*_Diffuse);
                    float h=saturate(dot(reflected,l));
                    float glint=h*h; glint*=glint; glint*=glint;
                    shine+=incident*gloss*(glint*.127+glint*glint*(.24+gloss*.31))*(1+.66*fresnel)*ndl;
                }
                #ifdef SHELTER_DECOR
                if(!ground && p.x<48) diffuse+=decorBeam(p,n,reflected,gloss);
                #endif
                if(p.z>_Span.y*.5)
                {
                    float3 delta=float3(0,5.68,_Span.y*.5+3.31)-p;
                    diffuse+=float3(1,.71,.44)*saturate(dot(n,normalize(delta)))*3.27/(1+dot(delta,delta));
                    float3 spill=float3(.07,5.486,_Span.y*.5+2.27)-p;
                    diffuse+=float3(.94,.696,.49)*(.22+.78*saturate(dot(n,normalize(spill))))*6.5/(1.8+dot(spill,spill));
                }
                float low=lerp(.214,.041,_Darkness);
                float3 ambient=float3(.66,.81,.98)*low*(.82+.18*geo.y);
                if(p.x>48)
                {
                    if(tag==18)
                    {
                        float2 q=abs(p.xz-float2(100.06,0))-float2(.53,.33);
                        float gap=length(max(0,q));
                        float shade=.64*exp(-17*gap)+.28*exp(-2.1*gap);
                        float grad=exp(-.074*dot(p.xz-float2(99,2),p.xz-float2(99,2)));
                        return float4(lerp(float3(.025,.036,.052),float3(.106,.139,.156),grad)*(1-shade),1);
                    }
                    float3 key=normalize(float3(-.42,.84,-.54));
                    float3 fill=normalize(float3(.65,.2,-.53));
                    float rim=pow(1-saturate(dot(n,v)),3);
                    float3 studio=base*(.26+1.16*saturate(dot(n,key))+.47*saturate(dot(n,fill)));
                    float3 side=normalize(float3(-.4,.5,.7));
                    studio+=float3(.92,.82,.63)*(.055+gloss*.122)*pow(saturate(dot(n,side)),3);
                    studio+=float3(.74,.88,1)*(.09*rim+gloss*(.49*pow(saturate(dot(reflected,key)),18)+.18*pow(saturate(dot(reflected,fill)),10)));
                    return float4(studio,1);
                }
                if(!ground)
                {
                    float3 bounce=indirect.rgb/(.87+indirect.rgb);
                    ambient+=bounce*float3(.23,.21,.17)*(.32+.68*saturate(.6-.6*geo.y))*exp2(-.59*max(0,p.y));
                    shine+=bounce*gloss*.024*(1-saturate(dot(n,v)));
                }
                float3 direct=(base*diffuse*(.37+.85*_Diffuse)+shine);
                float3 c=base*ambient+direct*lerp(1.26,.47,_Darkness);
                if(metal) c+=float3(.027,.036,.046)*gloss*pow(1-saturate(dot(n,v)),2)*saturate(1.25-_Darkness);
                if(ground)
                {
                    float halo=saturate(.63*soft.a+.66*broad.a)*(1-.62*contact);
                    float3 fill=float3(.029,.033,.036)+spillLight*float3(.146,.139,.122);
                    float nearShade=smoothstep(.055,.64,indirect.a);
                    c*=1-.19*contact-.115*nearShade;
                    c+=reflectedFloor*halo*.21*(1-.59*_Darkness);
                    c+=base*(float3(.012,.014,.017)+fill*halo)*(1-.53*_Darkness);
                    float2 q=abs(frac(p.xz/.83+.5)-.5);
                    c+=_Grid*(1-smoothstep(.014,.043,min(q.x,q.y)))*float3(.064,.195,.176);
                    float2 room=abs(p.xz-_Area.xy)-_Area.zw;
                    float dist=max(room.x,room.y);
                    if(_Area.z>0 && dist<.045) c+=(_Validity<0?float3(.78,.05,.01):float3(.058,.49,.39))*(dist>-.038?.72:.035);
                }
                else if(p.y>=0)
                {
                    float bounce=exp2(-5.1*p.y);
                    float edge=exp2(-19*p.y);
                    float3 tint=float3(.033,.037,.039)+spillLight*float3(.151,.136,.117);
                    float3 fill=(base+.042)*tint*(1-.58*_Darkness);
                    float dustEdge=exp2(-22*max(0,p.y-.011*castNoise(p.xz*53)));
                    float wrap=(.29*bounce+.81*dustEdge)*(.89-.36*geo.y);
                    c=c*(1-.076*edge)+fill*(bounce*.74+edge*.26);
                    c+=reflectedFloor*wrap*(1-.49*_Darkness);
                }
                if(tag==19) c*=lerp(.74,1,smoothstep(.04,1.16,p.y));
                c+=_Focus*(.031+.108*(1-saturate(dot(n,v))))*float3(1,.68,.32);
                if(abs(_Preview)>.5) c=lerp(c,_Preview>0 ? float3(.064,.62,.4):float3(.87,.059,.024),.62);
                return float4(max(0,c),1);
            }
            ENDHLSL
        }
    }
}
