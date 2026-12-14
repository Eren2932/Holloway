Shader "Hidden/Holloway/LampDepth"
{
    SubShader
    {
        Pass
        {
            ZWrite On ZTest LEqual Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            struct Output { float4 pos : SV_POSITION; float depth : TEXCOORD0; };
            Output vert(float4 v : POSITION)
            {
                Output o;
                o.pos=UnityObjectToClipPos(v);
                o.depth=-UnityObjectToViewPos(v).z*_ProjectionParams.w;
                return o;
            }
            float4 frag(Output i) : SV_Target
            {
                return float4(EncodeFloatRG(min(i.depth,.99998)),0,1);
            }
            ENDCG
        }
    }
    Fallback Off
}
