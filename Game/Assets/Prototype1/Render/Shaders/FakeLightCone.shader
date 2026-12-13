// Fake light cone: unlit, additive, no real light. Bright at the cone tip, fading towards the open end,
// soft at the silhouette edges, faded when the camera is very close, and swallowed by fog.
// Used for streetlights, flares, clamp lights and cop lights (Game/CLAUDE.md "Few real lights").
// Mesh: tip at the origin, opening along -Y, uv.y = 0 at the tip and 1 at the open end.
Shader "Stringer/FakeLightCone"
{
    Properties
    {
        _Color ("Colour", Color) = (0.94, 0.59, 0.18, 1)
        _Intensity ("Brightness", Range(0, 4)) = 0.5
        _TipFalloff ("Fade along the cone (higher = shorter beam)", Range(0.1, 8)) = 1.5
        _EdgeSoftness ("Edge softness", Range(0.1, 8)) = 1.5
        _NearFade ("Fade when the camera is closer than (m)", Range(0, 5)) = 1.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "FakeLightCone"
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Intensity;
                half _TipFalloff;
                half _EdgeSoftness;
                half _NearFade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float fogFactor : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv;
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 toCamera = GetCameraPositionWS() - i.positionWS;
                float distance = length(toCamera);
                float3 viewDir = toCamera / max(distance, 1e-4);

                half along = pow(saturate(1.0 - i.uv.y), _TipFalloff);
                half edge = pow(saturate(abs(dot(normalize(i.normalWS), viewDir))), _EdgeSoftness);
                half nearFade = saturate(distance / max(_NearFade, 1e-3));

                half3 colour = _Color.rgb * (_Intensity * along * edge * nearFade);
                // Additive: fog fades the cone to nothing rather than to the fog colour.
                colour = MixFogColor(colour, half3(0, 0, 0), i.fogFactor);
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
