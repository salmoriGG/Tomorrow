UNITY_DECLARE_TEX2DARRAY(_SpotDepth);
float _ShadowPixels;
float2 diskPoint(float2 d) { return float2(-.73736888*d.x-.67549029*d.y,.67549029*d.x-.73736888*d.y); }
float2 seedPoint(float3 p)
{
    float a=6.2831853*frac(52.982*frac(dot(floor(p*421),float3(.06711,.07129,.005837))));
    return float2(cos(a),sin(a));
}
float depthAt(float2 uv,int k) { return UNITY_SAMPLE_TEX2DARRAY_LOD(_SpotDepth,float3(uv,k),0).r*16; }
float softVisibility(float3 p,float3 n,int k,float nl)
{
    float3 aim=_Directions[k].xyz;
    float3 right=normalize(cross(float3(0,1,0),aim)),up=cross(aim,right);
    float3 d=p-_Lights[k].xyz;
    float z=dot(d,aim);
    if(z<=.05) return 1;
    float texel=z*4.8/_ShadowPixels;
    float3 origin=p+n*min(.07,.004+texel*(1.42-nl));
    float3 relative=origin-_Lights[k].xyz;
    z=max(.05,dot(relative,aim));
    float2 uv=.5+float2(dot(relative,right),dot(relative,up))/(4.8*z);
    float receiver=z-.006-texel*.38;
    float2 ring=seedPoint(p);
    float search=min(.062,_Directions[k].w/(4.8*z));
    float occluder=0,found=0;
    float3 plane=float3(dot(aim,n),4.8*dot(right,n),4.8*dot(up,n));
    float denom=plane.x+dot(uv-.5,plane.yz);
    float numerator=dot(relative,n);
    int probes=_ShadowQuality<1?3:_ShadowQuality<2?6:_ShadowQuality<3?10:16;
    [loop] for(int j=0;j<probes;j++)
    {
        float2 offset=ring*search*sqrt(j/(float)probes);
        float dist=depthAt(uv+offset,k);
        float reference=numerator/min(-.025,denom+dot(offset,plane.yz));
        if(dist<min(z+search*z*6,reference)-.006-texel*.53) { occluder+=dist; found++; }
        ring=diskPoint(ring);
    }
    #if defined(SHELTER_RAYS)
    float hit=blockerDistance(p+n*.012,_Lights[k].xyz);
    if(hit>0)
    {
        float block=max(.02,z-hit*dot(normalize(d),aim));
        occluder+=block*4; found+=4;
    }
    #endif
    if(found==0) return 1;
    float blocker=occluder/found;
    float spread=_Directions[k].w*max(0,z-blocker)/max(.12,blocker);
    float radius=clamp(spread/(4.8*z),.92/_ShadowPixels,.07);
    int taps=_ShadowQuality<1?5:_ShadowQuality<2?10:_ShadowQuality<3?19:36;
    float open=0;
    [loop] for(int t=0;t<taps;t++)
    {
        float2 delta=ring*(radius*sqrt((t+.5)/taps));
        float2 q=uv+delta;
        float slope=numerator/min(-.025,denom+dot(delta,plane.yz))-z;
        float test=receiver+clamp(slope,-radius*z*10,radius*z*10);
        open+=smoothstep(-.004-texel*.5,.004+texel*.5,depthAt(q,k)-test);
        ring=diskPoint(ring);
    }
    return open/taps;
}
float groundContact(float2 xz)
{
    float2 wall=_Span*.5-abs(xz);
    float edge=exp2(-4.6*min(wall.x,wall.y));
    float occlusion=0,weight=0;
    float2 disk=float2(.811,.585);
    int taps=_ShadowQuality<1?8:_ShadowQuality<2?14:_ShadowQuality<3?24:40;
    [loop] for(int j=0;j<taps;j++)
    {
        float t=(j+.3)/taps;
        float radius=.012+.69*t*(.09+.91*t);
        float clearance=tex2Dlod(_Contact,float4((xz+disk*radius)/_Span+.5,0,0)).r;
        float w=1-.69*t*t;
        occlusion+=w*(1-smoothstep(.009,.124+radius*.96,clearance));
        weight+=w;
        disk=diskPoint(disk);
    }
    return saturate(occlusion/weight+.36*edge);
}
