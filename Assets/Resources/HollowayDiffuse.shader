Shader "Holloway/Mobile/Diffuse"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Reading ("Reading", Range(0,1)) = 0
        _Glow ("Emission", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="Always" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            half4 _Color, _Glow;
            float4 _TorchOrigin, _TorchAxis;
            half4 _TorchCone, _MistTint;
            half _Ballast, _Reading;
            struct InputVertex {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 normal : TEXCOORD1;
                float3 toLight : TEXCOORD2;
                half4 baseFog : TEXCOORD3;
            };
            Varyings vert(InputVertex v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.toLight = _TorchOrigin.xyz - world;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.uv = v.uv;
                // RGB: baked warm pools and fill. A: independent cold lamp visibility.
                o.baseFog.rgb = v.color.rgb + half3(.60,.85,1.0) * (v.color.a * _Ballast);
                o.baseFog.rgb = lerp(o.baseFog.rgb,half3(.78,.773,.75)*(.92h+.08h*abs(o.normal.y)),_Reading);
                float3 viewRay = _WorldSpaceCameraPos.xyz - world;
                o.baseFog.a = exp2(-dot(viewRay,viewRay)*_MistTint.a);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float d2 = max(.0001, dot(i.toLight,i.toLight));
                half3 dir = i.toLight * rsqrt(d2);
                half cone = saturate((-dot(dir,_TorchAxis.xyz) - _TorchCone.x) * _TorchCone.y);
                cone = cone * cone * (3.0h - 2.0h * cone);
                half rangeFade = saturate(1.0h - d2 * _TorchAxis.w);
                half beam = cone * rangeFade * saturate(dot(i.normal,dir)) * _TorchOrigin.w * (1-_Reading) / (1.45h + .115h*d2);
                half3 diffuse = tex2D(_MainTex,i.uv).rgb * _Color.rgb;
                half3 lit = diffuse * (i.baseFog.rgb + half3(1,.935,.81)*beam) + _Glow.rgb;
                return half4(lerp(_MistTint.rgb,lit,i.baseFog.a),1);
            }
            ENDCG
        }
    }
    Fallback Off
}
