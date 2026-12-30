Shader "Tomorrow/Liquid"
{
    Properties
    {
        _MainTex("Source",2D)="white" {}
        _SceneTex("Scene",2D)="black" {}
        _FrostTex("Frost",2D)="black" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _SceneTex,_FrostTex;
            float4 _Box,_Tint,_Form,_State,_Hand;
            struct Output { float4 pos:SV_POSITION; float2 xy:TEXCOORD0; float2 uv:TEXCOORD1; };
            Output vert(appdata_img input)
            {
                Output o;
                float2 delta=(input.texcoord.xy-.5)*(_Box.zw+2*_Form.w);
                float2 screen=(_Box.xy+delta)*_State.zw;
                o.xy=delta;
                o.uv=float2(screen.x,1-screen.y);
                o.pos=float4(o.uv*2-1,0,1);
                o.pos.y*=_ProjectionParams.x;
                return o;
            }
            float4 frag(Output i):SV_Target
            {
                float2 size=.5*_Box.zw;
                float r=min(_Form.x,min(size.x,size.y));
                float2 q=abs(i.xy)-size+r;
                float2 corner=max(0,q);
                float d=length(corner)+min(max(q.x,q.y),0)-r;
                float aa=max(.44,.66*fwidth(d));
                float mask=1-smoothstep(-aa,aa,d);
                float kind=_Form.y,glass=_State.x,opacity=_State.y,fade=_Form.z;
                if(kind<.5) return float4(LinearToGammaSpace(_Tint.rgb),_Tint.a*mask*fade);
                if(d>aa)
                {
                    if(_Form.w<2) discard;
                    float shadow=exp2(-.32*d)*(i.xy.y>0?.37:.14);
                    return float4(.001,.004,.008,fade*shadow*(.25+.75*opacity));
                }
                float2 normal=sign(i.xy)*(dot(corner,corner)>.0001?corner*rsqrt(max(.0001,dot(corner,corner))):float2(q.x>q.y?1:0,q.x>q.y?0:1));
                float2 p=i.xy/max(size,1);
                float2 cursor=(i.xy-_Hand.xy)/float2(135,92);
                float near=exp2(-dot(cursor,cursor)*1.9);
                float bevel=saturate(1+d/min(17,max(3,r*.79)));
                float rim=1-smoothstep(.08,aa*2.6+.55,abs(d+.94));
                float edge=bevel*bevel;
                float shine=abs(dot(normal,float2(-.42,-.907)));
                float spec=shine*shine;
                float specular=spec*spec*spec*(.64+.36*cos((p.x-p.y)*4.2));
                float lens=glass*(.9+.26*_Hand.z);
                float3 color=_Tint.rgb;
                float alpha=_Tint.a;
                float3 ice=float3(.77,.91,1);
                if(kind<1.5)
                {
                    float2 dir=normal*float2(1,-1);
                    float2 bend=(dir*(edge*(1.08-.5*bevel)*min(42,2*r))+i.xy*float2(.018,-.018))*lens*_State.zw;
                    float2 uv=i.uv-bend;
                    float3 scene=tex2D(_SceneTex,uv).rgb;
                    float3 frost=tex2D(_FrostTex,uv).rgb;
                    float3 back=lerp(scene,frost,saturate(glass*1.27)*(1-.81*edge));
                    back.r=lerp(back.r,tex2D(_SceneTex,uv-.082*bend).r,edge*lens);
                    back.b=lerp(back.b,tex2D(_SceneTex,uv+.075*bend).b,edge*lens);
                    back=back/(1+back*1.42*opacity);
                    float3 surface=color*(1-.24*p.y)+float3(.003,.005,.008)*glass*(.6-.34*p.x);
                    color=lerp(back,surface,opacity*(1-.26*edge*glass));
                    color+=glass*(.0065*near+.004*pow(saturate(.52-.51*p.y),4))*ice;
                    alpha=1;
                }
                else if(kind<2.5)
                {
                    color+=ice*glass*(.008*(1-p.y)+.011*near+.013*_Hand.z);
                    if(_Hand.z>.01)
                    {
                        float2 delta=normal*float2(1,-1)*edge*12;
                        float3 lensColor=tex2D(_SceneTex,i.uv-(delta+i.xy*float2(.14,-.14))*_State.zw*lens).rgb;
                        color=lerp(color,lensColor,glass*_Hand.z*.24);
                    }
                    alpha*=lerp(.36,1,opacity);
                }
                else if(kind<3.5)
                {
                    color=lerp(color,float3(.82,1,1),saturate(.13-.19*p.y+.12*_Hand.z+.12*near));
                    alpha*=.84+.16*opacity;
                }
                else if(kind<4.5)
                {
                    float2 dir=normal*float2(1,-1);
                    float2 uv=i.uv-(i.xy*float2(.23,-.23)+dir*edge*7)*_State.zw*lens;
                    float3 back=tex2D(_SceneTex,uv).rgb;
                    color=lerp(color,back,.42*lens);
                    color+=ice*(.04+.23*saturate(-p.y))*lens;
                    alpha=.96;
                }
                else
                {
                    float focus=exp2(-dot(p,p)*1.76);
                    float pool=exp2(-12*p.x*p.x-125*(p.y-.71)*(p.y-.71));
                    color=color*(.3+1.3*focus)+float3(.04,.085,.1)*focus+ice*.045*pool;
                    color*=1-.3*p.y;
                    alpha*=.42+.55*opacity;
                }
                float light=(.004+.024*specular+.018*near)*edge+rim*(.024+.19*specular+.12*near+.017*_Hand.z);
                if(kind>1.5 && kind<2.5) light*=.58;
                color+=ice*light*lens;
                return float4(LinearToGammaSpace(saturate(color)),mask*fade*saturate(alpha+rim*glass*.34));
            }
            ENDHLSL
        }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment soften
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Spread;
            float4 soften(v2f_img i):SV_Target
            {
                float2 a=_MainTex_TexelSize.xy*_Spread;
                float2 b=float2(a.x,-a.y);
                return .25*(tex2D(_MainTex,i.uv+a)+tex2D(_MainTex,i.uv-a)+tex2D(_MainTex,i.uv+b)+tex2D(_MainTex,i.uv-b));
            }
            ENDHLSL
        }
    }
}
