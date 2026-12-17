Shader "VeritasMortis/CharacterSkin"
{
    Properties
    {
        _Color ("Tint", Color) = (0.91, 0.89, 0.87, 1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _BumpMap ("Normal Map (OpenGL)", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Range(0.0, 2.0)) = 0.54
        _MetallicGlossMap ("Metallic (R) Smoothness (A)", 2D) = "black" {}
        _GlossMapScale ("Smoothness Scale", Range(0.0, 1.0)) = 0.52
        _OcclusionMap ("Ambient Occlusion (G)", 2D) = "white" {}
        _OcclusionStrength ("Occlusion Strength", Range(0.0, 1.0)) = 0.62

        [Header(Subsurface Scattering Approximation)]
        _SSSColor ("Subsurface Hemoglobin Tint", Color) = (0.74, 0.22, 0.15, 1)
        _SSSWrap ("Diffuse Wrap", Range(0.0, 0.65)) = 0.20
        _SSSStrength ("Terminator Scatter Strength", Range(0.0, 0.75)) = 0.21
        _RimColor ("Peach-Fuzz Rim Tint", Color) = (0.82, 0.66, 0.54, 1)
        _RimStrength ("Peach-Fuzz Rim Strength", Range(0.0, 0.35)) = 0.08
        _RimPower ("Peach-Fuzz Rim Power", Range(1.5, 6.0)) = 3.8
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 300

        CGPROGRAM
        #pragma surface surf SkinSSS fullforwardshadows addshadow
        #pragma target 3.0
        #include "UnityPBSLighting.cginc"

        sampler2D _MainTex;
        sampler2D _BumpMap;
        sampler2D _MetallicGlossMap;
        sampler2D _OcclusionMap;

        fixed4 _Color;
        half _BumpScale;
        half _GlossMapScale;
        half _OcclusionStrength;

        fixed4 _SSSColor;
        half _SSSWrap;
        half _SSSStrength;
        fixed4 _RimColor;
        half _RimStrength;
        half _RimPower;

        struct Input
        {
            float2 uv_MainTex;
            float3 viewDir;
        };

        struct SurfaceOutputSkin
        {
            fixed3 Albedo;
            fixed3 Normal;
            half3 Emission;
            half Smoothness;
            half Occlusion;
            fixed Alpha;
        };

        // NaN-safe pre-integrated wrap-diffuse + warm hemoglobin terminator scatter + dual-lobe skin specular.
        // Safely handles ForwardBase passes with zero directional light (interior Spot/Point-only scenes in HDR!).
        inline half4 LightingSkinSSS(SurfaceOutputSkin s, half3 viewDir, UnityGI gi)
        {
            half3 N = normalize(s.Normal + half3(0.0, 0.0, 1e-5));
            half3 V = normalize(viewDir + half3(0.0, 0.0, 1e-5));

            half lLenSq = dot(gi.light.dir, gi.light.dir);
            half lColSq = dot(gi.light.color, gi.light.color);
            half hasLight = (lLenSq > 1e-6 && lColSq > 1e-6) ? 1.0 : 0.0;
            half3 L = (lLenSq > 1e-6) ? (gi.light.dir * rsqrt(lLenSq)) : N;

            half3 hv = L + V;
            half hvLenSq = dot(hv, hv);
            half3 H = (hvLenSq > 1e-6) ? (hv * rsqrt(hvLenSq)) : N;

            half NdotL = dot(N, L);
            half NdotV = saturate(dot(N, V));
            half NdotH = saturate(dot(N, H));
            half LdotH = saturate(dot(L, H));

            // Wrapped diffuse softens harsh clay shadow edges on human skin
            half wrapDiff = saturate((NdotL + _SSSWrap) / (1.0 + _SSSWrap));

            // Warm hemoglobin terminator band peaks right across NdotL in [-0.25 .. +0.35] (NaN-safe squaring!)
            half tDiff = (NdotL - 0.04) * 3.1;
            half termBand = exp(-(tDiff * tDiff)) * _SSSStrength;

            half oneMinusNdotV = max(0.0001, 1.0 - NdotV);
            half grazingBack = pow(oneMinusNdotV, 3.0) * saturate(0.35 - NdotL) * (_SSSStrength * 0.45);

            half3 diffuseTerm = s.Albedo * (wrapDiff + _SSSColor.rgb * (termBand + grazingBack));

            // Dual-lobe dielectric skin specular (primary pore-lobe + soft broad sebum oil lobe, F0 = 0.028)
            half rough = max(0.24, 1.0 - s.Smoothness);
            half a1 = rough * rough;
            half a2 = min(0.95, rough * 1.45);
            a2 *= a2;

            half den1 = NdotH * NdotH * (a1 * a1 - 1.0) + 1.0;
            half den2 = NdotH * NdotH * (a2 * a2 - 1.0) + 1.0;
            half d1 = (a1 * a1) / (3.14159 * den1 * den1 + 1e-4);
            half d2 = (a2 * a2) / (3.14159 * den2 * den2 + 1e-4);

            half oneMinusLdotH = max(0.0001, 1.0 - LdotH);
            half fresnel = 0.028 + (1.0 - 0.028) * pow(oneMinusLdotH, 5.0);
            half specEnergy = saturate(NdotL) * fresnel * (d1 * 0.22 + d2 * 0.14);

            // Restrained warm peach-fuzz velvet sheen along grazing angles
            half rim = pow(oneMinusNdotV, _RimPower) * _RimStrength * saturate(NdotL * 0.5 + 0.5);

            half3 direct = hasLight * gi.light.color * (diffuseTerm + specEnergy + _RimColor.rgb * rim);

            // Indirect ambient GI + subtle reflection probe specular modulated by occlusion
            half3 indirectDiff = max(0.0, gi.indirect.diffuse) * s.Albedo * s.Occlusion;
            half3 indirectSpec = max(0.0, gi.indirect.specular) * (0.028 + (1.0 - rough) * 0.04) * s.Occlusion;

            return half4(max(0.0, direct + indirectDiff + indirectSpec), s.Alpha);
        }

        inline void LightingSkinSSS_GI(SurfaceOutputSkin s, UnityGIInput data, inout UnityGI gi)
        {
            Unity_GlossyEnvironmentData g = UnityGlossyEnvironmentSetup(s.Smoothness, data.worldViewDir, s.Normal, half3(0.028, 0.028, 0.028));
            gi = UnityGlobalIllumination(data, s.Occlusion, s.Normal, g);
        }

        void surf(Input IN, inout SurfaceOutputSkin o)
        {
            fixed4 alb = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            fixed4 ms = tex2D(_MetallicGlossMap, IN.uv_MainTex);
            half aoTex = tex2D(_OcclusionMap, IN.uv_MainTex).g;

            o.Albedo = alb.rgb;
            o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
            o.Smoothness = saturate(ms.a * _GlossMapScale);
            o.Occlusion = lerp(1.0, aoTex, _OcclusionStrength);
            o.Emission = 0;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Standard"
}
