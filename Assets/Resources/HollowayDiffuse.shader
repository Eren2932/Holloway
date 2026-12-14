Shader "Holloway/Mobile/Diffuse"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Glint ("Surface reflectance", Range(0,1)) = .024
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
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            half4 _Color, _Glow;
            float4 _TorchOrigin, _TorchAxis;
            half4 _TorchCone, _MistTint;
            half _Ballast, _Glint;
            sampler2D _LampMap;
            float4 _ShadowInfo, _LampRight, _LampUp;
            float compareDepth(float2 uv,float receiver)
            {
                return step(receiver,DecodeFloatRG(tex2Dlod(_LampMap,float4(uv,0,0)).rg));
            }
            float visibility(float3 v, float facing)
            {
                float z=max(.02,dot(v,_TorchAxis.xyz));
                float2 uv=.5+float2(dot(v,_LampRight.xyz),dot(v,_LampUp.xyz))/z;
                float2 pixel=uv*_ShadowInfo.y-.5;
                float2 baseUV=(floor(pixel)+.5)*_ShadowInfo.x;
                float2 f=frac(pixel);
                float2 dx=float2(_ShadowInfo.x,0);
                float bias=.004+z*_ShadowInfo.x*(1.4+min(5.,(1.-facing)/max(.08,facing)*2.));
                float refZ=(z-bias)*_ShadowInfo.z;
                return lerp(lerp(compareDepth(baseUV,refZ),compareDepth(baseUV+dx,refZ),f.x),
                            lerp(compareDepth(baseUV+dx.yx,refZ),compareDepth(baseUV+dx.xx,refZ),f.x),f.y);
            }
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
                float3 eye : TEXCOORD4;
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
                float3 viewRay = _WorldSpaceCameraPos.xyz - world;
                o.eye=viewRay;
                o.baseFog.a = exp2(-dot(viewRay,viewRay)*_MistTint.a);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float d2 = max(.0001, dot(i.toLight,i.toLight));
                float3 dir = i.toLight * rsqrt(d2);
                float3 n = normalize(i.normal);
                float incidence = saturate(dot(n,dir));
                float x = saturate((-dot(dir,_TorchAxis.xyz) - _TorchCone.x) * _TorchCone.y);
                float fade = saturate(1 - d2 * _TorchAxis.w);
                float power = _TorchOrigin.w * fade * fade * smoothstep(0.,.74,x) * (.39+.61*x*x*x) / (1.48+.082*d2);
                float occ=1.;
                UNITY_BRANCH if (_ShadowInfo.w>.5 && power*incidence>.0001) occ=visibility(-i.toLight,incidence);
                float3 v=normalize(i.eye);
                float3 h=normalize(v+dir+float3(0,0,.00001));
                float s=saturate(dot(n,h));
                float rim=1.-saturate(dot(n,v));
                half3 albedo = tex2D(_MainTex,i.uv).rgb * _Color.rgb;
                float gloss=_Glint*(.65+.6*albedo.g);
                float spec=gloss*(.25*pow(s,9.)+.75*pow(s,56.));
                half3 natural=albedo*i.baseFog.rgb*(.98+.08*n.y)+gloss*rim*rim*i.baseFog.rgb*.24;
                half3 lit = natural + half3(1,.945,.848)*power*occ*incidence*(albedo+spec)+_Glow.rgb;
                half3 excess=max(0.,lit-.72);
                lit=min(lit,.72)+excess/(1.+excess*3.45);
                return half4(lerp(_MistTint.rgb,lit,i.baseFog.a),1);
            }
            ENDCG
        }
    }
    Fallback Off
}
