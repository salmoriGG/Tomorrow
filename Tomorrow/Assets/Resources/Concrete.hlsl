float castHash(float2 p)
{
    float3 s=frac(p.xyx*float3(.1131,.1237,.1073));
    s+=dot(s,s.yxz+33.13);
    return frac((s.x+s.y)*s.z);
}
float castNoise(float2 p)
{
    float2 t=floor(p),f=frac(p);
    f=f*f*(3-2*f);
    return lerp(lerp(castHash(t),castHash(t+float2(1,0)),f.x),lerp(castHash(t+float2(0,1)),castHash(t+1),f.x),f.y);
}
void CastSurface(float2 uv,float height,bool floorTile,float3 tangent,inout float3 base,inout float3 n,inout float gloss)
{
    float2 coord=uv+float2(15.23,27.37);
    float2 size=floorTile?float2(3.76,3.41):float2(1.98,1.72);
    float2 at=(uv+float2(.098,floorTile?.391:-.288))/size;
    float2 part=floor(at),f=frac(at);
    float grain=castNoise(coord*37),stone=castNoise(coord*7.5);
    float deposit=.55*castNoise(coord*.59)+.29*castNoise(coord*2.14)+.16*stone;
    float2 gap=min(f,1-f)*size;
    float border=min(gap.x,gap.y);
    float pixel=max(.001,max(length(ddx(uv)),length(ddy(uv))));
    float joint=1-smoothstep(.001,.009+pixel*.6,border+.005*(grain-.5));
    float lip=1-smoothstep(.003,.034+pixel*.5,border+.014*(stone-.5));
    float relief=saturate(.026/pixel);
    float hue=castHash(part);
    base*=.69+.37*deposit+.13*grain+.132*hue;
    base*=lerp(float3(.9,.934,.984),float3(1.084,1.01,.943),hue);
    base*=1-relief*(.63*joint+.19*lip);
    float2 direction=gap.x<gap.y?float2(sign(f.x-.5),0):float2(0,sign(f.y-.5));
    n=normalize(n+.36*relief*lip*(direction.x*tangent+direction.y*cross(n,tangent)));
    float pores=smoothstep(.72,.94,castNoise(coord*139));
    base*=1-.47*pores*saturate(.012/pixel);
    float damp=smoothstep(.51,.73,deposit+.086*grain);
    if(floorTile)
    {
        float edge=min(_Span.x*.5-abs(uv.x),_Span.y*.5-abs(uv.y));
        damp=max(damp*.74,(1-smoothstep(.12,1.43,edge))*(.54+.44*stone));
        float2 axis=uv*float2(1,.23)+float2(0,castHash(part));
        float scuff=smoothstep(.55,.83,castNoise(axis*12))*(1-smoothstep(.32,.45,deposit));
        base*=1-.15*scuff;
        float fissure=abs(frac(uv.x*.351+uv.y*.216+.061*castNoise(uv*1.75)+.024*stone+.009*grain)-.5);
        base*=1-.61*relief*(1-smoothstep(.0006,.003+pixel*.08,fissure))*smoothstep(.46,.65,deposit);
        gloss=lerp(gloss,.81,damp*damp);
    }
    else
    {
        float drip=castNoise(uv*float2(6,.49))*.62+castNoise(uv*float2(37,1.17))*.38;
        float stain=smoothstep(.48,.79,drip+.12*stone)*smoothstep(.14,2.9,height);
        base*=lerp(1,float3(.72,.604,.481),stain);
        damp=max(damp*.57,(1-smoothstep(.38,1.65,height+.47*deposit-.32*stone))*.86);
        float bloom=smoothstep(.61,.86,grain)*(.5+.5*stone);
        base+=.029*bloom*(1-damp)*relief;
    }
    base*=lerp(1,float3(.53,.609,.617),damp);
}
