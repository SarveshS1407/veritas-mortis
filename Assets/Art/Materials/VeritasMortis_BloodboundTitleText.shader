Shader "VeritasMortis/BloodboundTitleText"
{
    Properties
    {
        [PerRendererData] _MainTex ("Font Texture", 2D) = "white" {}
        _Color ("Base Parchment Tint", Color) = (0.87, 0.80, 0.69, 1.0)
        _StainColor ("Lower Capillary Blood Stain", Color) = (0.42, 0.04, 0.06, 1.0)
        _StainAmount ("Blood Stain Progress", Range(0.0, 1.0)) = 0.42
        _HighlightColor ("Warm Editorial Edge Highlight", Color) = (0.98, 0.91, 0.78, 1.0)
        _PaperWear ("Archival Print Irregularity", Range(0.0, 0.35)) = 0.11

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
                float2 uv1      : TEXCOORD1; // uv1.x = normalized X across title, uv1.y = normalized Y within glyph line (0=bottom, 1=top)
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 uv       : TEXCOORD0;
                float2 localPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _StainColor;
            float _StainAmount;
            fixed4 _HighlightColor;
            float _PaperWear;

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.localPos = v.vertex.xy;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed fontAlpha = tex2D(_MainTex, i.uv).a;
                if (fontAlpha <= 0.01) discard;

                // Subtle printed archival grain across glyph faces
                float grain = hash21(floor(i.localPos * 0.85)) * 2.0 - 1.0;
                float waveX = sin(i.localPos.x * 0.042) * 0.5 + 0.5;
                float waveY = sin(i.localPos.y * 0.09 + 1.1) * 0.5 + 0.5;

                // Restrained lower-edge capillary crimson stain on selected horizontal waves
                float stainHeight = (0.35 + 0.45 * waveX) * _StainAmount;
                float lowerMask = saturate(1.0 - (i.localPos.y + 82.0) / 145.0);
                float irregularSeep = smoothstep(0.52 - stainHeight * 0.48, 0.92, lowerMask + grain * 0.08 + waveX * 0.14);

                // Warm subtle archival upper highlight so bone-parchment serifs gleam against dark glass
                float upperHighlight = smoothstep(0.15, 0.95, 1.0 - lowerMask) * 0.16;

                fixed3 col = i.color.rgb;
                col = lerp(col, _HighlightColor.rgb, upperHighlight);
                col *= (1.0 - _PaperWear * 0.5 + grain * _PaperWear);
                col = lerp(col, _StainColor.rgb, irregularSeep * 0.68 * _StainAmount);

                // Subtle wet crimson sheen right at the capillary stain margin
                float wetGlint = smoothstep(0.45, 0.85, irregularSeep) * (0.14 + 0.08 * sin(_Time.y * 1.4 + i.localPos.x * 0.05));
                col += fixed3(0.45, 0.08, 0.08) * wetGlint * _StainAmount;

                return fixed4(col, fontAlpha * i.color.a);
            }
            ENDCG
        }
    }
}
