// Town/Surface forward pass: URP's Simple Lit forward pass with the UV pushed through the height map first.
// Everything after the UV (lighting, shadows, fog, street lamps, SSAO) is URP's own code, untouched.
#ifndef TOWN_SURFACE_FORWARD_INCLUDED
#define TOWN_SURFACE_FORWARD_INCLUDED

#include "TownSurfaceInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/SimpleLitForwardPass.hlsl"

// A global switch so the whole town can be compared with and without depth at run time:
// 0 = no parallax, 1 = one-step offset, 2 or more = parallax occlusion with that many steps at most.
// TownDepth.Mode sets it. Materials carry their own step count; the smaller of the two wins.
float _TownDepthSteps;

half TownHeight(float2 uv, float2 dx, float2 dy)
{
    return SAMPLE_TEXTURE2D_GRAD(_ParallaxMap, sampler_ParallaxMap, uv, dx, dy).g;
}

// viewTS points from the surface to the eye, in tangent space. Height 1 is the face of the brick or board,
// 0 the bottom of the joint, so the face stays where the geometry is and the joints sink behind it.
float2 TownParallax(float2 uv, half3 viewTS, float distance)
{
    float steps = min(_ParallaxSteps, _TownDepthSteps);
    // Fade out with distance: past the fade nothing is visible anyway, and the march is the expensive part.
    float fade = saturate(1.0 - distance / max(_ParallaxFade, 0.01));
    float depth = _Parallax * fade;
    if (steps < 0.5 || depth <= 0.0) return uv;

    viewTS = normalize(viewTS);
    // Clamp grazing angles: past about 80 degrees the offset smears into streaks.
    float2 slope = viewTS.xy / max(viewTS.z, 0.18);
    float2 dx = ddx(uv), dy = ddy(uv);

    if (steps < 1.5)
    {
        // One-step offset, as URP Lit does it: cheap, a little swim at low angles.
        half h = TownHeight(uv, dx, dy);
        return uv - slope * depth * (1.0 - h);
    }

    // Parallax occlusion: march down from the face in even layers until the ray drops below the height field,
    // then take the crossing point between the last two samples. Fewer layers looking straight on.
    float n = clamp(round(lerp(steps, steps * 0.35, viewTS.z * viewTS.z) * fade + 1.0), 2.0, 32.0);
    float layer = 1.0 / n;
    float2 step = slope * depth * layer;
    float rayDepth = 0.0;
    float2 cur = uv;
    float surfaceDepth = 1.0 - TownHeight(cur, dx, dy);
    [loop] for (int i = 0; i < 32 && rayDepth < surfaceDepth && i < (int)n; i++)
    {
        cur -= step;
        rayDepth += layer;
        surfaceDepth = 1.0 - TownHeight(cur, dx, dy);
    }
    float2 prev = cur + step;
    float after = surfaceDepth - rayDepth;
    float before = (1.0 - TownHeight(prev, dx, dy)) - (rayDepth - layer);
    float w = after / min(after - before, -1e-4);
    return lerp(cur, prev, saturate(w));
}

void TownSurfaceFragment(
    Varyings input
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
#if defined(_NORMALMAP) && defined(_PARALLAXMAP)
    half3 viewDirWS = half3(input.normalWS.w, input.tangentWS.w, input.bitangentWS.w);
    half3x3 tangentToWorld = half3x3(input.tangentWS.xyz, input.bitangentWS.xyz, input.normalWS.xyz);
    half3 viewTS = mul(tangentToWorld, viewDirWS);
    float distance = length(GetCameraPositionWS() - input.positionWS);
    input.uv = TownParallax(input.uv, viewTS, distance);
#endif
    LitPassFragmentSimple(input, outColor
#ifdef _WRITE_RENDERING_LAYERS
        , outRenderingLayers
#endif
    );
}

#endif
