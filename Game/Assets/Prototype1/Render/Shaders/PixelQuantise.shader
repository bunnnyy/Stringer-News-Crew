// Full-screen colour steps after post-processing (PC_Renderer "PixelQuantise" pass).
// Quantises in sRGB space so dark night colours band no harder than bright ones.
// _StringerQuantiseLevels is a global set by PixelRenderController (0 = off, picture unchanged).
Shader "Stringer/PixelQuantise"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off ZTest Always
        Pass
        {
            Name "PixelQuantise"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _StringerQuantiseLevels;

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, input.texcoord);
                if (_StringerQuantiseLevels >= 2)
                {
                    float steps = _StringerQuantiseLevels - 1;
                    float3 g = LinearToSRGB(saturate(c.rgb));
                    g = floor(g * steps + 0.5) / steps;
                    c.rgb = SRGBToLinear(g);
                }
                return c;
            }
            ENDHLSL
        }
    }
}
