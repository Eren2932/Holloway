// This path is part of the repository's archive contract. Only the stain overlay uses it.
Shader "Holloway/Runoff Multiply"
{
    Properties { _BaseMap("Damp / oxide / contact", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend DstColor Zero
            ColorMask RGB
            ZWrite Off ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; half4 tint : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 tint : COLOR; };
            Varyings Vert(Input v)
            {
                Varyings o; o.position = TransformObjectToHClip(v.vertex.xyz);
                o.uv = v.uv; o.tint = v.tint; return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half3 masks = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
                half stain = lerp(masks.r, masks.g, step(0.25h, i.tint.a));
                half amount = lerp(stain, masks.b, step(0.75h, i.tint.a));
                return half4(lerp(half3(1,1,1),i.tint.rgb,amount),1);
            }
            ENDHLSL
        }
    }
}
