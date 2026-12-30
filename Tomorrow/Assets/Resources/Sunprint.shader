Shader "Tomorrow/Sunprint"
{
    SubShader
    {
        Pass
        {
            Cull Off ZWrite Off ZTest Always Blend One One BlendOp Max
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 _Atlas;
            struct Varying { float4 clip:SV_POSITION; float h:TEXCOORD0; };
            Varying vert(float4 v:POSITION)
            {
                Varying o;
                o.clip=float4((v.xz+float2(.82,-.51)*v.y-_Atlas.xy)*_Atlas.z*2,0,1);
                o.h=v.y; return o;
            }
            float4 frag(Varying i):SV_Target { return i.h; }
            ENDHLSL
        }
    }
}
