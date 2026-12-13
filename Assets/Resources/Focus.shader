Shader "Holloway/Focus"
{
    Properties {
        _MainTex ("Desk", 2D) = "black" {}
        _Soft ("Periphery", 2D) = "black" {}
        _Mix ("Focus", Range(0,1)) = 0
        _Centre ("Centre, aspect, paper", Vector) = (.315,.5,2,1)
    }
    SubShader {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Pass {
            ZWrite Off Cull Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Soft;
            half _Mix;
            float4 _Centre;
            struct V { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(appdata_base v) {
                V o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            half4 frag(V i) : SV_Target {
                float2 d = i.uv - _Centre.xy;
                float2 uv = _Centre.xy + d * (.918 + .082 * _Mix);
                half3 raw = tex2D(_MainTex,uv).rgb;
                half3 blurred = tex2D(_Soft,uv).rgb;
                d.x *= _Centre.z;
                half edge = smoothstep(.14,.48,dot(d,d));
                half blur = lerp(.16h,.67h,edge) * _Centre.w + .28h*(1-_Mix);
                half3 colour = lerp(raw,blurred,blur);
                half shade = lerp(.86h,.61h + .39h*edge,_Centre.w);
                colour *= shade * half3(.91h,.975h,1.02h);
                colour *= 1-.31h*smoothstep(.5,.95,i.uv.x);
                return half4(colour,_Mix);
            }
            ENDCG
        }
    }
    Fallback Off
}
