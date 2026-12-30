Shader "Tomorrow/Irradiance"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.5
            #pragma multi_compile_local _ SHELTER_DECOR
            #pragma vertex vert_img
            #pragma fragment integrate
            #include "UnityCG.cginc"
            sampler2D _Contact;
            float _ShadowQuality;
            float2 _Span;
            float4 _Lights[16],_Directions[16],_Tints[16];
            #include "Penumbra.hlsl"
            #include "Decoration.hlsl"
            float4 integrate(v2f_img i):SV_Target
            {
                float2 xz=(i.uv-.5)*_Span;
                float3 p=float3(xz.x,0,xz.y);
                float3 sum=0;
                [loop] for(int k=0;k<16;k++)
                {
                    float3 d=_Lights[k].xyz-p;
                    float d2=dot(d,d)+.001;
                    float fall=1-d2*_Lights[k].w;
                    if(fall<=0 || _Tints[k].w<=0) continue;
                    float3 l=d*rsqrt(d2);
                    float cone=smoothstep(.395,.77,dot(-l,_Directions[k].xyz));
                    float energy=fall*fall*_Tints[k].w/(1.06+d2);
                    float vis=1;
                    if(energy*cone*l.y>.002) vis=softVisibility(p,float3(0,1,0),k,l.y);
                    sum+=_Tints[k].rgb*energy*(cone*(l.y+.04)*(.124+.876*vis)+.014);
                }
                #ifdef SHELTER_DECOR
                sum+=decorBeam(p,float3(0,1,0),0,0);
                #endif
                return float4(sum,groundContact(xz));
            }
            ENDHLSL
        }
    }
}
