Shader "Holloway/Sounding Glass"
{
    Properties { _FilmData("Wave, phase, breath, stroke", Vector) = (0.1,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Back ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _FilmData;
            CBUFFER_END
            struct A { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            V Vert(A v) { V o; o.position=TransformObjectToHClip(v.vertex.xyz); o.uv=v.uv; return o; }
            half4 Frag(V i) : SV_Target
            {
                float2 p=i.uv;
                float wave=_FilmData.x, t=_FilmData.y;
                float wiggle=sin(22*p.x+2*t)+.46*sin(47*p.x-3*t);
                float d=p.y-wave-.009*wiggle;
                half foam=1-smoothstep(.003,.018,abs(d));
                half wet=1-smoothstep(-.012,.014,d);
                half glint=pow(saturate(.5+.5*sin(64*d+wiggle+t)),8)*saturate(1-2*abs(d));
                half3 col=half3(.036,.119,.147)+half3(.29,.45,.44)*(foam+.39*glint);
                half alpha=.088+.39*wet+.37*foam+.17*glint;
                // Condensation stays on the pane when the reflection moves underneath it.
                float2 q=(p-float2(.49,.681))*float2(2.68,4.27);
                float noise=sin(p.x*87+p.y*31)*sin(p.y*67-p.x*18);
                half fog=(1-smoothstep(.31,1.14,length(q)+noise*.064+(1-_FilmData.z)*.61))*_FilmData.z;
                float u=saturate((p.x-.248)/.486);
                float2 finger=float2(.248+.486*min(u,_FilmData.w),.666+.033*u+.005*sin(5*u));
                half wipe=(1-smoothstep(.012,.027,length((p-finger)*float2(1.37,1))))*saturate(_FilmData.w*16);
                col=lerp(col,half3(.62,.776,.745)+noise*.046,fog);
                col=lerp(col,half3(.014,.036,.041),wipe);
                return half4(col,saturate(alpha+.76*fog+.34*wipe));
            }
            ENDHLSL
        }
    }
}
