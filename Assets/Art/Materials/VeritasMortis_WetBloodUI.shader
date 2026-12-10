Shader "VeritasMortis/WetBloodUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _CoreColor ("Coagulated Core Color", Color) = (0.09, 0.006, 0.012, 0.98)
        _MidColor ("Venous Crimson Color", Color) = (0.31, 0.022, 0.036, 0.96)
        _EdgeColor ("Thin Meniscus Color", Color) = (0.50, 0.045, 0.062, 0.88)
        _WarmSpecColor ("Lamp Specular Highlight", Color) = (1.0, 0.80, 0.56, 1.0)
        _CoolSpecColor ("Window Rim Specular", Color) = (0.56, 0.74, 0.95, 1.0)
        _Wetness ("Wet Glossiness", Range(0.2, 2.0)) = 1.25
        _FlowSpeed ("Internal Shimmer Speed", Range(0.0, 2.0)) = 0.45

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 uv1      : TEXCOORD1; // uv1.x = thickness/bulb factor (0=trail, 1=bulb), uv1.y = seed/wetness
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 uv       : TEXCOORD0; // uv.x: 0..1 across width, uv.y: 0=tip, 1=top root
                float2 meta     : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _CoreColor;
            fixed4 _MidColor;
            fixed4 _EdgeColor;
            fixed4 _WarmSpecColor;
            fixed4 _CoolSpecColor;
            float _Wetness;
            float _FlowSpeed;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.meta = v.uv1;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Cross-section coordinate across drip width [-1..1]
                float nx = (i.uv.x - 0.5) * 2.0;
                // Tip rounding at bottom (uv.y near 0) and pooling cap at top (uv.y near 1)
                float bulbMask = saturate(i.meta.x);
                float tipProfile = smoothstep(0.0, 0.24, i.uv.y);
                float ny = lerp(-0.85, 0.55, saturate(i.uv.y * 1.15)) * (0.45 + 0.55 * bulbMask);

                // Radial liquid cylinder/sphere height for dimensional thickness & soft meniscus edge
                float r2 = nx * nx + (1.0 - tipProfile) * 0.65;
                float radialMask = 1.0 - smoothstep(0.74, 1.0, r2);
                if (radialMask <= 0.001) discard;

                float nz = sqrt(saturate(1.0 - r2 * 0.92));

                // Subtle organic viscous surface ripple traveling slowly downward
                float seed = i.meta.y;
                float ripple = sin(i.uv.y * 18.0 + _Time.y * _FlowSpeed * 3.2 + seed * 12.0) * 0.08
                             + sin(i.uv.y * 34.0 - _Time.y * _FlowSpeed * 1.8 + seed * 27.0) * 0.04;
                float3 N = normalize(float3(nx * 0.92 + ripple * 0.35, ny * 0.65 + ripple, max(0.18, nz)));

                // Depth/thickness coloring: thick core = dark coagulated oxblood, thin rim = deep translucent ruby
                float thickness = saturate(nz * (0.55 + 0.45 * bulbMask) + 0.12 * sin(i.uv.y * 9.0 + seed * 6.0));
                fixed3 baseCol = lerp(_EdgeColor.rgb, _MidColor.rgb, smoothstep(0.15, 0.58, thickness));
                baseCol = lerp(baseCol, _CoreColor.rgb, smoothstep(0.55, 0.95, thickness));

                // Subtle dark ambient-occlusion rim darkening under the meniscus
                float rimAO = lerp(0.55, 1.0, smoothstep(0.0, 0.38, nz));
                baseCol *= rimAO;

                // Dual office lighting specular reflections:
                // 1. Warm tungsten Banker's Lamp key from right-below (+X, -Y, +Z)
                float3 L_warm = normalize(float3(0.58, -0.22, 0.78));
                float3 V = float3(0.0, 0.0, 1.0);
                float3 H_warm = normalize(L_warm + V);
                float specWarm = pow(saturate(dot(N, H_warm)), 42.0) * 0.85
                               + pow(saturate(dot(N, H_warm)), 10.0) * 0.16;

                // 2. Cool rainy-window rim catchlight from upper-left (-X, +Y, +Z)
                float3 L_cool = normalize(float3(-0.62, 0.48, 0.62));
                float3 H_cool = normalize(L_cool + V);
                float specCool = pow(saturate(dot(N, H_cool)), 34.0) * 0.42;

                // Wetness fades slightly as a drip dries (i.color.a carries opacity/wetness lifecycle)
                float wetFactor = _Wetness * saturate(i.color.a * 1.15) * (0.45 + 0.55 * bulbMask);
                fixed3 finalRgb = baseCol
                    + _WarmSpecColor.rgb * specWarm * wetFactor
                    + _CoolSpecColor.rgb * specCool * wetFactor;

                // Glossy alpha: opaque thick bulb, slightly translucent thin trail
                float alpha = radialMask * lerp(0.76, 0.98, thickness) * i.color.a;
                return fixed4(finalRgb, saturate(alpha));
            }
            ENDCG
        }
    }
}
