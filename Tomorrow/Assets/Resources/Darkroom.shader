Shader "Tomorrow/Darkroom"
{
    Properties
    {
        _MainTex("Scene",2D)="black" {}
        _Glow("Glow",2D)="black" {}
        _Previous("Previous",2D)="black" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex,_Glow,_Previous;
        float _EdgeAA,_Blend;
        float4 _MainTex_TexelSize;
        float3 tap(float2 uv) { return tex2D(_MainTex,uv).rgb; }
        float4 extract(v2f_img i):SV_Target
        {
            float2 a=_MainTex_TexelSize.xy*1.24;
            float2 b=float2(a.x,-a.y);
            float3 c=(tap(i.uv-a)+tap(i.uv+a)+tap(i.uv-b)+tap(i.uv+b))*.25;
            return float4(clamp(c-.52,0,3),1);
        }
        float4 grade(v2f_img i):SV_Target
        {
            float2 uv=i.uv,axis=abs(_MainTex_TexelSize.xy);
            float3 c=tap(uv);
            float3 a=tap(uv+float2(0,axis.y)),b=tap(uv-float2(0,axis.y));
            float3 d=tap(uv+float2(axis.x,0)),e=tap(uv-float2(axis.x,0));
            float3 lo=min(min(a,b),min(d,e)),hi=max(max(a,b),max(d,e));
            float3 contrast=hi-lo;
            float range=max(contrast.r,max(contrast.g,contrast.b));
            float3 along=dot(abs(a-b),float3(.21,.72,.07))<dot(abs(d-e),float3(.21,.72,.07))?(a+b)*.5:(d+e)*.5;
            c=lerp(c,along,_EdgeAA*smoothstep(.024,.25,range));
            float sharp=.25/(1+7*range);
            c+=clamp((c-(a+b+d+e)*.25)*sharp,-c*.22,c*.26);
            c+=tex2D(_Glow,uv).rgb*.34;
            float lum=dot(c,float3(.2126,.7152,.0722));
            c=lerp(lum.xxx,c,.962)*lerp(float3(.975,1,1.04),float3(1.032,1.008,.97),saturate(lum*1.7));
            float2 q=uv-.5;
            c*=1.12*(1-.68*dot(q,q));
            c=saturate(c*(2.51*c+.03)/(c*(2.43*c+.59)+.14));
            return float4(c+float3(.0011,.0017,.0023),1);
        }
        float4 dissolve(v2f_img i):SV_Target
        {
            return lerp(tex2D(_Previous,i.uv),tex2D(_MainTex,i.uv),_Blend);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment extract
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment grade
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment dissolve
            ENDCG
        }
    }
}
