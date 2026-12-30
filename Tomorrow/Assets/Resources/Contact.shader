Shader "Tomorrow/Contact"
{
    SubShader
    {
        Cull Off ZTest Always ZWrite Off Blend One One BlendOp Min
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"
            float2 _Span;
            float4 _Emitter, _Aim;
            struct Vary { float4 clip:SV_POSITION; float depth:TEXCOORD0; };
            Vary vert(float4 vertex:POSITION)
            {
                Vary o;
                float3 p=mul(unity_ObjectToWorld,vertex).xyz;
                if(_Emitter.w<0)
                {
                    o.clip=float4(2*p.xz/_Span,.5,1);
                    o.depth=saturate(p.y*1.35);
                }
                else
                {
                    float3 d=p-_Emitter.xyz;
                    float3 right=normalize(cross(float3(0,1,0),_Aim.xyz));
                    float3 up=cross(_Aim.xyz,right);
                    float forward=dot(d,_Aim.xyz);
                    o.clip=float4(float2(dot(d,right),dot(d,up))/2.4,.035,forward);
                    o.depth=forward*.0625;
                }
                #if UNITY_UV_STARTS_AT_TOP
                o.clip.y=-o.clip.y;
                #endif
                return o;
            }
            float frag(Vary i):SV_Target { return saturate(i.depth); }
            ENDHLSL
        }
    }
}
