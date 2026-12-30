Shader "Tomorrow/Survey"
{
    Properties
    {
        _SunMap("Relief",2D)="black" {}
        _Globe("Earth",2D)="black" {}
        _LayerMap("Samples",2D)="black" {}
    }
    SubShader
    {
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _SunMap,_Globe,_LayerMap;
            float4 _Extent,_LayerArea,_SelectedTint;
            float _LayerMode;
            float4 _FocusTile,_NearTile,_Atlas;
            float _GridAlpha,_Zoom;
            struct Input { float4 pos:POSITION; float3 normal:NORMAL; float4 color:COLOR; float4 uv:TEXCOORD0; };
            struct Output { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 world:TEXCOORD1; float4 uv:TEXCOORD2; float3 ink:TEXCOORD3; };
            Output vert(Input v)
            {
                Output o;
                o.pos=UnityObjectToClipPos(v.pos); o.n=v.normal; o.world=v.pos.xyz; o.uv=v.uv;
                o.ink=GammaToLinearSpace(v.color.rgb);
                return o;
            }
            float hash(float2 p)
            {
                float3 v=frac(p.xyx*float3(.1243,.1031,.1137));
                v+=dot(v,v.yzx+33.33);
                return frac((v.x+v.y)*v.z);
            }
            float noise(float2 p)
            {
                float2 a=floor(p),f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            float hex(float2 d)
            {
                d=abs(d); return max(d.x,d.x*.5+d.y*.8660254);
            }
            float sun(float3 w)
            {
                float2 uv=(w.xz+float2(.82,-.51)*w.y-_Atlas.xy)*_Atlas.z+.5;
                uv.y=1-uv.y;
                float s=0;
                [unroll] for(int x=-1;x<=1;x++) [unroll] for(int y=-1;y<=1;y++)
                {
                    float height=tex2D(_SunMap,uv+float2(x,y)*.00049).r;
                    s+=smoothstep(.014,.087,height-w.y);
                }
                return s*(1./9.)*(1-smoothstep(.41,.49,max(abs(uv.x-.5),abs(uv.y-.5))));
            }
            float2 locate(float2 p,out float2 local)
            {
                float2 cellSize=float2(1.73205081,1.5);
                float2 at=p/cellSize+.5*_Extent.xy-float2(.25,.5);
                float2 a=round(at*float2(1,.5))*float2(1,2);
                float2 b=round((at-float2(.5,1))*float2(1,.5))*float2(1,2)+float2(.5,1);
                float2 da=(at-a)*cellSize,db=(at-b)*cellSize;
                bool even=dot(da,da)<dot(db,db);
                local=even?da:db;
                return even?a:b-float2(.5,0);
            }
            float3 overlay(float3 col,float2 p,float2 cell,float2 q)
            {
                float selected=hex(p-_FocusTile.xy),hover=hex(p-_NearTile.xy);
                if(_LayerMode>.5)
                {
                    float2 uv=(floor((cell-_LayerArea.xy)*_LayerArea.z)+.5)*_LayerArea.w;
                    float4 tint=tex2Dlod(_LayerMap,float4(uv,0,0));
                    if(selected<.8661) tint=_SelectedTint;
                    float alpha=saturate(tint.a);
                    float3 ink=GammaToLinearSpace(tint.rgb);
                    float light=dot(col,float3(.23,.65,.12));
                    col=lerp(col,ink*(.65+light),alpha*.62);
                    float mark=_LayerMode>1.5?abs(q.x)+abs(q.y):length(q)*1.18;
                    float nearFade=1-smoothstep(16,42,_Zoom);
                    float w=clamp(.002*_Zoom,.007,.09);
                    float visible=nearFade*saturate(alpha*4);
                    col=lerp(col,float3(.008,.025,.036),visible*(1-smoothstep(.21,.21+w,mark)));
                    col=lerp(col,ink*1.36+.035,visible*(1-smoothstep(.145,.145+w,mark)));
                }
                float w=clamp(_Zoom*.0016,.009,.11);
                col+=float3(.94,.48,.074)*(1-smoothstep(.018,.028+w,abs(selected-.823)))*(.87+.13*sin(_Time.y*4));
                col+=float3(.18,.77,.66)*(1-smoothstep(.003,.01+w,abs(hover-.837)))*.82;
                if(selected<.825) col+=float3(.044,.023,.003);
                if(hover<.837) col+=float3(.009,.036,.035);
                return col;
            }
            float3 overview(float2 p,float2 cell,float2 q)
            {
                clip(min(min(cell.x,cell.y),min(_Extent.x-1-cell.x,_Extent.y-1-cell.y))+.01);
                float2 uv=(cell+.5)*_Extent.zw;
                float4 biome=tex2Dlod(_Globe,float4(uv,0,0));
                float2 pixelSpan=fwidth(p)/float2(1.73205081,1.5);
                float footprint=max(pixelSpan.x,pixelSpan.y);
                float detail=1-smoothstep(.18,.93,footprint);
                float3 smoothColor=tex2Dlod(_Globe,float4(p*float2(.57735027,.66666667)*_Extent.zw+.5,0,max(0,log2(max(.01,footprint))))).rgb;
                float3 color=GammaToLinearSpace(lerp(smoothColor,biome.rgb,detail));
                float edge=.8660254-hex(q);
                float px=clamp(footprint*1.55,.002,.4);
                if(footprint<.42)
                {
                    float grain=noise(p*2.4)*.15+noise(p*.58)*.29;
                    color*=1+(grain-.22)*detail;
                    int streams=(int)round(biome.a*255);
                    if(streams>=128)
                    {
                        float swell=noise(p*float2(1.3,8)+_Time.y*.11);
                        color+=float3(.023,.06,.062)*smoothstep(.71,.97,swell)*detail;
                    }
                    else if(streams>0)
                    {
                        float channel=1;
                        [unroll] for(int k=0;k<6;k++)
                        {
                            float2 v=float2(cos(k*1.04719755),sin(k*1.04719755));
                            if((streams&(1<<k))!=0) channel=min(channel,length(q-v*clamp(dot(q,v),0,.86603)));
                        }
                        color=lerp(color,float3(.057,.41,.53),(1-smoothstep(.03,.055+px,channel))*detail);
                    }
                    float grid=(1-smoothstep(0,.008+px,edge))*_GridAlpha*(1-smoothstep(.07,.32,footprint));
                    color=lerp(color,float3(.74,.81,.68),grid*.28);
                    color*=1-grid*.3;
                }
                return color*.87;
            }
            float4 frag(Output i):SV_Target
            {
                float2 p=i.world.xz,local;
                float2 cell=locate(p,local);
                if(i.uv.w< -4) return float4(overlay(overview(p,cell,local),p,cell,local),1);
                float3 n=normalize(i.n),base=i.ink;
                float diffuse=saturate(dot(n,normalize(float3(-.82,1,.51))));
                float shade=sun(i.world);
                float2 q=p-i.uv.xy;
                float grain=noise(8*p)*.56+noise(21*p)*.26+noise(46*p)*.18;
                float broad=noise(1.43*p)+noise(4*p)*.5;
                float edge=.8660254-hex(q);
                float px=clamp(fwidth(edge),.001,.16);
                if(i.uv.w<-.5)
                {
                    float coast=3;
                    int mask=(int)round(i.uv.z);
                    [unroll] for(int k=0;k<6;k++)
                    {
                        if((mask&(1<<k))!=0) coast=min(coast,.8660254-dot(q,float2(cos(k*1.04719755),sin(k*1.04719755))));
                    }
                    if(i.uv.w< -1.5)
                    {
                        float swell=noise(p*float2(3,14)+grain*.45+_Time.y*.12);
                        float ripple=noise(p*float2(15,103)+swell*1.31+_Time.y*.48);
                        base*=.68+.28*broad+.25*grain+.12*swell;
                        base+=float3(.011,.213,.16)*exp2(-3.7*coast)*(.64+.36*grain);
                        float surf=1-smoothstep(.008,.027+px,abs(coast-.058-.064*swell));
                        base+=float3(.43,.67,.61)*surf*(.25+.76*grain);
                        base+=float3(.21,.41,.43)*smoothstep(.73,.96,ripple)*smoothstep(.46,.8,swell)*(1-smoothstep(13,45,_Zoom));
                    }
                    else
                    {
                        float sand=1-smoothstep(.014,.125+px,coast+.094*(grain-.5));
                        base=lerp(base,float3(.76,.56,.295),sand*.83);
                        base*=.29+.43*broad+.77*grain;
                        base+=float3(.038,.035,.006)*smoothstep(.54,.76,grain);
                        base*=.88+.12*smoothstep(0,.062,edge);
                    }
                    float mark=(1-smoothstep(.003,.008+px*1.12,edge))*_GridAlpha;
                    base=lerp(base,float3(.74,.81,.68),mark*(_Zoom>24?.045:.36));
                    base*=1-mark*.25;
                }
                else base*=.72+.51*grain;
                float3 key=float3(1,.87,.67)*diffuse*(1-.88*shade);
                float3 fill=float3(.31,.415,.53)*(.63+.37*saturate(n.y))*(1-.31*shade);
                float3 col=base*(key+fill)*.63;
                return float4(overlay(col,p,cell,local),1);
            }
            ENDHLSL
        }
    }
}
