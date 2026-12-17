Shader "VeritasMortis/CharacterHair"
{
    Properties
    {
        _Color ("Hair Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Hair Albedo (RGB) Strand Alpha (A)", 2D) = "white" {}
        _BumpMap ("Hair Strand Normal (OpenGL)", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Range(0.0, 2.0)) = 0.75
        _MetallicGlossMap ("Metallic (R) Smoothness (A)", 2D) = "black" {}
        _GlossMapScale ("Smoothness Scale", Range(0.0, 1.0)) = 0.42
        _Cutoff ("Core Depth Alpha Cutoff", Range(0.15, 0.85)) = 0.52
        _SoftEdgeAlpha ("Feathered Fringe Opacity", Range(0.0, 1.0)) = 0.86
        _SheenTint ("Anisotropic Sheen Tint", Color) = (0.72, 0.64, 0.56, 1)
    }

    SubShader
    {
        Tags { "Queue"="AlphaTest+20" "RenderType"="TransparentCutout" "IgnoreProjector"="True" }
        LOD 250

        // PASS 1: Solid opaque hair core (writes Z-depth cleanly & casts realistic shadows!)
        Cull Off
        ZWrite On

        CGPROGRAM
        #pragma surface surf Standard alphatest:_Cutoff fullforwardshadows addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _BumpMap;
        sampler2D _MetallicGlossMap;
        fixed4 _Color;
        half _BumpScale;
        half _GlossMapScale;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            fixed4 ms = tex2D(_MetallicGlossMap, IN.uv_MainTex);
            o.Albedo = c.rgb;
            o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
            o.Metallic = 0.0;
            o.Smoothness = saturate(ms.a * _GlossMapScale);
            o.Alpha = c.a;
        }
        ENDCG

        // PASS 2: Soft alpha-blended anti-aliased hairline & strand tips (eliminates jagged cutout stepping!)
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        CGPROGRAM
        #pragma surface surf Standard alpha:fade nolightmap
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _BumpMap;
        sampler2D _MetallicGlossMap;
        fixed4 _Color;
        fixed4 _SheenTint;
        half _BumpScale;
        half _GlossMapScale;
        half _SoftEdgeAlpha;

        struct Input
        {
            float2 uv_MainTex;
            float3 viewDir;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            fixed4 ms = tex2D(_MetallicGlossMap, IN.uv_MainTex);
            half rim = pow(1.0 - saturate(dot(normalize(IN.viewDir), half3(0, 0, 1))), 2.5);
            o.Albedo = c.rgb + _SheenTint.rgb * (rim * 0.05);
            o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale * 0.8);
            o.Metallic = 0.0;
            o.Smoothness = saturate(ms.a * _GlossMapScale);
            o.Alpha = saturate(c.a * _SoftEdgeAlpha);
        }
        ENDCG
    }
    FallBack "Transparent/Cutout/Diffuse"
}
