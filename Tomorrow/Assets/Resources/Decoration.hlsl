#ifdef SHELTER_DECOR
StructuredBuffer<float4> _DecorLights;
StructuredBuffer<int> _DecorTiles;
sampler2D _DecorDepth;
float4 _DecorLayout;
float3 decorBeam(float3 p,float3 normal,float3 refl,float gloss)
{
    int2 cell=clamp(int2((p.xz/_Span+.5)*float2(32,22)),0,int2(31,21));
    int key=cell.x+cell.y*32;
    float3 rgb=0;
    int to=_DecorTiles[key+1];
    [loop] for(int j=_DecorTiles[key];j<to;j++)
    {
        int i=_DecorTiles[j];
        float4 lamp=_DecorLights[i*3],aim=_DecorLights[i*3+1],tint=_DecorLights[i*3+2];
        float3 d=p-lamp.xyz;
        float d2=dot(d,d)+.002;
        float fall=1-d2/(lamp.w*lamp.w);
        float3 l=-d*rsqrt(d2);
        float z=dot(d,aim.xyz);
        float cone=smoothstep(.40,.79,-dot(l,aim.xyz));
        if(fall<=0 || cone<=0 || z<=.02 || tint.w<=0) continue;
        float3 right=normalize(cross(float3(0,1,0),aim.xyz));
        float3 v=d+.018*normal;
        float2 uv=.5+float2(dot(v,right),dot(v,cross(aim.xyz,right)))/(4.8*z);
        float2 tile=float2(fmod(i,_DecorLayout.x),floor(i*_DecorLayout.y));
        float spread=max(1.16*_DecorLayout.z,min(.027,aim.w/(10*z)));
        float vis=0;
        float2 ring=seedPoint(p);
        [unroll] for(int k=0;k<8;k++)
        {
            float2 q=clamp(uv+ring*spread*sqrt((k+.5)*.125),_DecorLayout.z,1-_DecorLayout.z);
            float blocker=tex2Dlod(_DecorDepth,float4((tile+q)*_DecorLayout.y,0,0)).r*16;
            vis+=step(z-.026-2.2*z*_DecorLayout.z,blocker)*.125;
            ring=diskPoint(ring);
        }
        float spec=saturate(dot(refl,l)); spec*=spec; spec*=spec; spec*=spec;
        rgb+=tint.rgb*tint.w*fall*fall*cone*(.08+.92*vis)*(.04+saturate(dot(normal,l))*(1+gloss*spec*.32))/(1.06+d2);
    }
    return rgb;
}
#endif
