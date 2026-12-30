sampler2D _Foundry,_FoundryFinish,_Patina,_PatinaFinish;
float _InstanceSeed;
struct SkinSample { float3 albedo; float4 properties; };
float2 sheetUV(float tile,float2 uv)
{
    return (float2(fmod(tile,4),3-floor(tile*.25))+.015625+uv*.96875)*.25;
}
SkinSample skin(float tile,float2 uv)
{
    float2 q=sheetUV(tile,frac(uv));
    float2 dx=ddx(uv)*.2421875,dy=ddy(uv)*.2421875;
    SkinSample s;
    s.albedo=tex2Dgrad(_Patina,q,dx,dy).rgb;
    s.properties=tex2Dgrad(_PatinaFinish,q,dx,dy);
    return s;
}
void patina(float tag,float2 uv,float3 p,float3 geo,float3 tangent,inout float3 color,inout float3 n,inout float gloss,out float wet)
{
    wet=0;
    float2 seed=frac(float2(.38197,.68731)*_InstanceSeed)*17.51;
    float2 q=uv+seed;
    float2 axis=mul(float2x2(.839,-.544,.544,.839),q);
    float blob=castNoise(axis*.48);
    float dirt=castNoise(q*2.19+blob*.39),grain=castNoise(axis*22.1);
    float flecks=castNoise(q*86.2);
    float field=blob*.45+dirt*.28+grain*.16+flecks*.11;
    float2 warp=float2(blob,dirt)*.038;
    float3 bitangent=cross(geo,tangent);
    if(tag==18 || tag==19)
    {
        bool floorTile=tag==18;
        float foot=floorTile?min(_Span.x*.5-abs(p.x),_Span.y*.5-abs(p.z)):p.y;
        float margin=1-smoothstep(.05,floorTile?2.35:1.76,foot+1.24*(blob-.56));
        float path=castNoise(axis*float2(.113,.324));
        float moisture=field+.21*(path-.5)+margin*.127;
        float patch=smoothstep(.41,.647,field);
        SkinSample rock=skin(floorTile?4:5,q*.284+warp);
        SkinSample dust=skin(floorTile?10:4,axis*.539+.34-warp);
        SkinSample debris=skin(floorTile?9:12,axis*.88+warp);
        SkinSample moss=skin(3,q*.677+warp*.4);
        float grit=smoothstep(.623,.779,field+.089*margin+.11*(grain-.5));
        float green=smoothstep(.772,.891,moisture+.084*margin+.086*(moss.albedo.y-.15));
        float4 orm=lerp(rock.properties,dust.properties,patch);
        orm=lerp(lerp(orm,debris.properties,grit),moss.properties,green);
        float3 mineral=lerp(rock.albedo,dust.albedo,patch);
        color*=lerp(.46,1.65,saturate(mineral*2.35));
        color=lerp(color,debris.albedo*.59,grit*.66);
        color=lerp(color,moss.albedo*float3(.84,1.14,.77),green*.62);
        float2 patchPos=q*float2(.63,.88)+.108*(dirt-.5);
        float2 repairID=floor(patchPos);
        float2 mark=abs(frac(patchPos)-.5);
        float bond=castHash(repairID+18);
        float scab=max(mark.x*.91,mark.y*1.32)+.16*(grain-.5)+.072*(flecks-.5);
        float fill=(1-smoothstep(.228,.257,scab))*step(.858,bond);
        float gouge=smoothstep(.563,.679,field+.27*(grain-.5))*smoothstep(.14,.24,scab)*(1-smoothstep(.258,.331,scab))*step(.77,bond);
        float strokes=castNoise(float2(q.x*12,q.y*125));
        color=lerp(color,float3(.277,.251,.209)*(.86+.24*strokes),fill*(1-gouge)*.71);
        if(!floorTile)
        {
            float seam=1.42-p.y+.097*(dirt-.5)+.04*(grain-.5);
            float flakes=smoothstep(.59,.74,field+.134*(flecks-.5)+.08*grain);
            float coat=smoothstep(-.024,.021,seam)*(1-flakes)*smoothstep(.23,.49,blob+.24*strokes);
            color=lerp(color,float3(.069,.13,.123)*(.8+.5*grain),coat*.64);
            color=lerp(color,float3(.275,.144,.05),(1-smoothstep(.025,.049,abs(seam-.114)))*coat*.81);
            gouge=max(gouge,flakes*coat*.52);
        }
        color*=1-.54*gouge;
        n=normalize(n+(grain-.5)*gouge*tangent+.32*gouge*(flecks-.5)*bitangent);
        float damp=smoothstep(.52,.69,moisture);
        float waterline=.63*blob+.27*castNoise(axis*1.29+warp)+.10*grain+.13*margin;
        float ripple=castNoise(q*float2(31,9));
        wet=floorTile?smoothstep(.711,.741,waterline+.019*ripple)*(1-green):0;
        float tide=(1-smoothstep(.003,.024,abs(waterline-.68)))*damp;
        color*=1-damp*.19-wet*.21;
        color+=tide*float3(.029,.024,.016);
        float2 bump=(orm.xy-.5)*(.43+.38*grit);
        n=normalize(n+tangent*bump.x+bitangent*bump.y);
        n=normalize(lerp(n,geo+tangent*(ripple-.5)*.037,wet*.93));
        gloss=lerp(gloss,.09+.22*(1-orm.b)+.33*damp,.68);
        gloss=lerp(gloss,.95,wet);
        return;
    }
    bool cloth=tag==21,wood=tag==20,coated=tag==16 || tag==17 || tag==22;
    float tile=cloth?(_InstanceSeed==5?2:8):wood?(fmod(_InstanceSeed,3)==0?14:6):tag==23?1:coated?0:4;
    SkinSample face=skin(tile,q*(wood?.74:cloth?1.18:.58));
    SkinSample stain=skin(coated?7:13,axis*.91+warp);
    float streak=castNoise(q*float2(17.9,1.42))*.22+castNoise(q*float2(4.6,.47))*.54+grain*.24;
    float low=1-smoothstep(.012,.38,p.y+.23*(dirt-.5));
    float mottling=smoothstep(.45,.767,field+.091*low+.14*(streak-.49));
    float wear=saturate(_Wear)*smoothstep(.624,.827,field+.23*(streak-.42)+.07*low);
    float3 multiplier=clamp(face.albedo*(cloth?6.4:wood?4.4:3.27),.49,1.78);
    color*=lerp(1,multiplier,cloth || wood?.51:.14+.18*mottling);
    color=lerp(color,stain.albedo*(coated?.73:.49),wear*(coated?.73:.36));
    color*=1-.19*mottling-.09*low;
    float4 orm=lerp(face.properties,stain.properties,wear);
    gloss=lerp(gloss,(1-orm.b)*(.5+.45*orm.a),cloth?.16:.36);
    gloss*=1-.42*mottling;
    n=normalize(n+((orm.x-.5)*tangent+(orm.y-.5)*bitangent)*(.34+.43*wear));
}
void fitting(float id,float2 uv,float3 p,float3 geo,inout float3 color,inout float3 n,inout float gloss)
{
    float2 coord=sheetUV(id,saturate(uv));
    float2 dx=ddx(uv),dy=ddy(uv);
    color=tex2Dgrad(_Foundry,coord,dx*.2421875,dy*.2421875).rgb;
    float4 finish=tex2Dgrad(_FoundryFinish,coord,dx*.2421875,dy*.2421875);
    float3 a=cross(ddy(p),geo),b=cross(geo,ddx(p));
    float3 u=a*dx.x+b*dy.x,v=a*dx.y+b*dy.y;
    float inv=rsqrt(max(1e-14,max(dot(u,u),dot(v,v))));
    n=normalize(geo+inv*((finish.x-.5)*u+(finish.y-.5)*v)*1.38);
    gloss=saturate(.052+(1-finish.b)*(.77+.41*finish.a));
    color+=finish.a*.026;
}
