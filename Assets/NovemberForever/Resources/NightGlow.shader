// Soft light added on top of the scene: the haze round a street lamp in the fog, and the pool
// it throws on the pavement. Unlit and additive, so it never darkens anything. A billboard
// turns to face the camera; a flat one lies where it is put. Brightness comes from _Color.
Shader "NovemberForever/NightGlow"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (1, 0.6, 0.26, 1)
        _Falloff ("Falloff", Float) = 2.2
        _Billboard ("Face the camera", Float) = 0
        _FogKeep ("Shows through fog", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+20" "IgnoreProjector" = "True" "RenderType" = "Transparent" }
        Lighting Off Cull Off ZWrite Off
        Blend One One
        Offset -2, -2
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Falloff, _Billboard, _FogKeep;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert (appdata v)
            {
                v2f o;
                if (_Billboard > 0.5)
                {
                    float3 centre = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                    float size = length(float3(unity_ObjectToWorld[0].x, unity_ObjectToWorld[1].x, unity_ObjectToWorld[2].x));
                    float4 view = mul(UNITY_MATRIX_V, float4(centre, 1));
                    view.xy += v.vertex.xy * size;
                    o.pos = mul(UNITY_MATRIX_P, view);
                }
                else o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float r = saturate(length(i.uv - 0.5) * 2.0);
                float a = pow(1.0 - r, _Falloff);
                fixed4 lit = fixed4(_Color.rgb * a, 0);
                fixed4 fogged = lit;
                UNITY_APPLY_FOG_COLOR(i.fogCoord, fogged, fixed4(0, 0, 0, 0));
                return lerp(fogged, lit, _FogKeep);
            }
            ENDCG
        }
    }
}
