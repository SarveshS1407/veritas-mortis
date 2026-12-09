using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>Palette and motion evaluation values for the main menu and archive UI accessibility settings.</summary>
    public readonly struct MainMenuVisualProfile
    {
        public readonly Color BackdropColor;
        public readonly Color AtmosphereGlowColor;
        public readonly Color PanelColor;
        public readonly Color BorderColor;
        public readonly Color TitleColor;
        public readonly Color SubtitleColor;
        public readonly Color BodyColor;
        public readonly Color SmallColor;
        public readonly Color ButtonNormalColor;
        public readonly Color ButtonHoverColor;
        public readonly Color ButtonTextColor;
        public readonly Color ButtonActiveColor;
        public readonly Color LampPoolColor;
        public readonly Color BadgeBackgroundColor;
        public readonly Color MutedRuleColor;

        private MainMenuVisualProfile(
            Color backdropColor,
            Color atmosphereGlowColor,
            Color panelColor,
            Color borderColor,
            Color titleColor,
            Color subtitleColor,
            Color bodyColor,
            Color smallColor,
            Color buttonNormalColor,
            Color buttonHoverColor,
            Color buttonTextColor,
            Color buttonActiveColor,
            Color lampPoolColor,
            Color badgeBackgroundColor,
            Color mutedRuleColor)
        {
            BackdropColor = backdropColor;
            AtmosphereGlowColor = atmosphereGlowColor;
            PanelColor = panelColor;
            BorderColor = borderColor;
            TitleColor = titleColor;
            SubtitleColor = subtitleColor;
            BodyColor = bodyColor;
            SmallColor = smallColor;
            ButtonNormalColor = buttonNormalColor;
            ButtonHoverColor = buttonHoverColor;
            ButtonTextColor = buttonTextColor;
            ButtonActiveColor = buttonActiveColor;
            LampPoolColor = lampPoolColor;
            BadgeBackgroundColor = badgeBackgroundColor;
            MutedRuleColor = mutedRuleColor;
        }

        /// <summary>Returns the color palette for the requested contrast mode (0 = Standard, 1 = High).</summary>
        public static MainMenuVisualProfile ForContrastMode(int contrastMode)
        {
            if (contrastMode == UserSettingsData.ContrastHigh)
            {
                return new MainMenuVisualProfile(
                    backdropColor: new Color(0.016f, 0.012f, 0.013f, 1f),
                    atmosphereGlowColor: new Color(0.50f, 0.06f, 0.09f, 0.18f),
                    panelColor: new Color(0.025f, 0.020f, 0.022f, 0.98f),
                    borderColor: new Color(0.84f, 0.21f, 0.27f, 1f),
                    titleColor: new Color(0.97f, 0.94f, 0.89f, 1f),
                    subtitleColor: new Color(0.88f, 0.30f, 0.36f, 1f),
                    bodyColor: new Color(0.92f, 0.88f, 0.84f, 1f),
                    smallColor: new Color(0.80f, 0.75f, 0.71f, 1f),
                    buttonNormalColor: new Color(0.075f, 0.055f, 0.060f, 1f),
                    buttonHoverColor: new Color(0.443f, 0.059f, 0.110f, 1f),
                    buttonTextColor: new Color(0.98f, 0.95f, 0.90f, 1f),
                    buttonActiveColor: new Color(0.647f, 0.157f, 0.208f, 1f),
                    lampPoolColor: new Color(0.75f, 0.62f, 0.44f, 0.06f),
                    badgeBackgroundColor: new Color(0.030f, 0.024f, 0.026f, 0.98f),
                    mutedRuleColor: new Color(0.502f, 0.388f, 0.247f, 0.55f));
            }

            return new MainMenuVisualProfile(
                backdropColor: new Color(0.035f, 0.027f, 0.027f, 1f),       // Obsidian black #090707
                atmosphereGlowColor: new Color(0.443f, 0.059f, 0.110f, 0.18f), // Dried blood #710F1C
                panelColor: new Color(0.082f, 0.067f, 0.071f, 0.94f),       // Charcoal #151112
                borderColor: new Color(0.443f, 0.059f, 0.110f, 1f),         // Dried blood #710F1C
                titleColor: new Color(0.847f, 0.784f, 0.678f, 1f),          // Aged parchment #D8C8AD
                subtitleColor: new Color(0.647f, 0.157f, 0.208f, 1f),       // Fresh dark crimson #A52835
                bodyColor: new Color(0.776f, 0.733f, 0.663f, 1f),           // Dirty ivory #C6BBA9
                smallColor: new Color(0.502f, 0.388f, 0.247f, 1f),          // Tarnished brass #80633F
                buttonNormalColor: new Color(0.129f, 0.035f, 0.051f, 1f),   // Deep oxblood #21090D
                buttonHoverColor: new Color(0.443f, 0.059f, 0.110f, 1f),    // Dried blood #710F1C
                buttonTextColor: new Color(0.847f, 0.784f, 0.678f, 1f),     // Aged parchment #D8C8AD
                buttonActiveColor: new Color(0.647f, 0.157f, 0.208f, 1f),   // Fresh dark crimson #A52835
                lampPoolColor: new Color(0.502f, 0.388f, 0.247f, 0.06f),    // Tarnished brass #80633F
                badgeBackgroundColor: new Color(0.035f, 0.027f, 0.027f, 0.95f),
                mutedRuleColor: new Color(0.384f, 0.361f, 0.349f, 0.55f));  // Muted concrete grey #625C59
        }

        /// <summary>Computes the lower atmosphere glow alpha, held constant when reduced motion is enabled.</summary>
        public static float EvaluateGlowAlpha(bool reducedMotion, float unscaledTime, float baseAlpha)
        {
            if (reducedMotion)
            {
                return baseAlpha;
            }

            return Mathf.Clamp01(baseAlpha + 0.045f * Mathf.Sin(unscaledTime * 1.15f));
        }

        /// <summary>Computes the panel rule border alpha, held at full opacity when reduced motion is enabled.</summary>
        public static float EvaluateBorderAlpha(bool reducedMotion, float unscaledTime)
        {
            if (reducedMotion)
            {
                return 1f;
            }

            return 0.88f + 0.12f * Mathf.Sin(unscaledTime * 0.9f);
        }

        /// <summary>Computes a slow normalized drift value [0, 1) for subtle archival dust/light movement.</summary>
        public static float EvaluateAmbientDrift(bool reducedMotion, float unscaledTime, float speed, float phaseOffset)
        {
            if (reducedMotion)
            {
                return Mathf.Repeat(phaseOffset, 1f);
            }

            return Mathf.Repeat(phaseOffset + unscaledTime * speed, 1f);
        }

        /// <summary>Computes a smooth fade-in alpha for menu page transitions, snapping to 1 when reduced motion is active.</summary>
        public static float EvaluatePageFadeAlpha(bool reducedMotion, float elapsedSinceChange, float duration = 0.18f)
        {
            if (reducedMotion || duration <= 0f)
            {
                return 1f;
            }

            return Mathf.Clamp01(elapsedSinceChange / duration);
        }
    }
}
