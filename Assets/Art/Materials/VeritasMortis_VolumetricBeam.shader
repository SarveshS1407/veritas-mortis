Shader "VeritasMortis/VolumetricBeam"
{
    Properties
    {
        _Color ("Beam Color", Color) = (0.55, 0.72, 0.92, 0.14)
        _EdgeSoftness ("Edge Softness", Range(0.5, 6.0)) = 2.6
        _FadePower ("Length Fade Power", Range(0.5, 4.0)) = 1.65
        _FresnelPower ("Fresnel Fade", Range(0.5, 5.0)) = 2.2
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };

            fixed4 _Color;
            float _EdgeSoftness;
            float _FadePower;
            float _FresnelPower;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = normalize(UnityObjectToWorldNormal(v.normal));
                o.viewDir = normalize(_WorldSpaceCameraPos.xyz - worldPos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Soft vertical attenuation from beam source (v=1) to floor/desk (v=0)
                float vFade = pow(saturate(i.uv.y), _FadePower) * smoothstep(1.0, 0.88, i.uv.y);
                // Soft horizontal edges so quad/cone boundaries never look hard
                float hEdge = sin(saturate(i.uv.x) * 3.14159265);
                hEdge = pow(saturate(hEdge), _EdgeSoftness);
                // View-angle grazing falloff
                float ndotv = abs(dot(normalize(i.worldNormal), normalize(i.viewDir)));
                float fresnel = pow(saturate(ndotv), _FresnelPower);

                fixed4 col = _Color;
                col.a *= vFade * hEdge * fresnel;
                return col;
            }
            ENDCG
        }
    }
}
