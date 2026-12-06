Shader "Town/Sky"
{
    Properties
    {
        _Horizon ("Horizon", Color) = (0.70, 0.72, 0.71, 1)
        _Zenith ("Zenith", Color) = (0.80, 0.81, 0.80, 1)
        _Exponent ("Exponent", Float) = 0.6
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Horizon, _Zenith;
            float _Exponent;

            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = pow(saturate(normalize(i.dir).y), _Exponent);
                return lerp(_Horizon, _Zenith, t);
            }
            ENDCG
        }
    }
}
