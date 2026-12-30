Shader "Tomorrow/DecorDepth"
{
    SubShader
    {
        Cull Off ZTest Always ZWrite Off Blend One One BlendOp Min
        Pass
        {
            HLSLPROGRAM
            #pragma vertex project
            #pragma fragment depth
            #pragma target 4.5
            #include "UnityCG.cginc"
            float4 _Emitter,_Aim,_DecorTile;
            struct RayTile { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            RayTile project(float4 vertex:POSITION)
            {
                RayTile o;
                float3 d=mul(unity_ObjectToWorld,vertex).xyz-_Emitter.xyz;
                float3 right=normalize(cross(float3(0,1,0),_Aim.xyz));
                o.ray=float3(dot(d,right),dot(d,cross(_Aim.xyz,right)),dot(d,_Aim.xyz));
                o.pos=float4(o.ray.xy*_DecorTile.z/2.4+((2*_DecorTile.xy+1)*_DecorTile.z-1)*o.ray.z,.032,o.ray.z);
                #if UNITY_UV_STARTS_AT_TOP
                o.pos.y=-o.pos.y;
                #endif
                return o;
            }
            float depth(RayTile i):SV_Target
            {
                clip(i.ray.z*2.4-max(abs(i.ray.x),abs(i.ray.y)));
                return saturate(i.ray.z/16);
            }
            ENDHLSL
        }
    }
}
