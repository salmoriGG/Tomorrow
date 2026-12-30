#if defined(SHELTER_RAYS)
RaytracingAccelerationStructure _ShelterScene;
float blockerDistance(float3 origin,float3 target)
{
    float3 delta=target-origin;
    float d=length(delta);
    if(d<.24) return -1;
    RayDesc ray;
    ray.Origin=origin;
    ray.Direction=delta/d;
    ray.TMin=.008;
    ray.TMax=d-.19;
    RayQuery<RAY_FLAG_FORCE_OPAQUE> query;
    query.TraceRayInline(_ShelterScene,RAY_FLAG_NONE,1,ray);
    while(query.Proceed()) {}
    return query.CommittedStatus()==COMMITTED_TRIANGLE_HIT ? query.CommittedRayT() : -1;
}
#endif
