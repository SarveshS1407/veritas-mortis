using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Palette and motion evaluation values for the Veritas Mortis Blood-Soaked Detective Horror
    /// main menu and archive UI accessibility settings (strict High-Contrast luminance separation preserved).
    /// </summary>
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
                    backdropColor: new Color(0.012f, 0.008f, 0.008f, 1f),
                    atmosphereGlowColor: new Color(0.58f, 0.10f, 0.10f, 0.22f),
                    panelColor: new Color(0.016f, 0.012f, 0.012f, 0.98f),
                    borderColor: new Color(0.86f, 0.20f, 0.18f, 1f),
                    titleColor: new Color(0.985f, 0.958f, 0.920f, 1f),
                    subtitleColor: new Color(0.92f, 0.28f, 0.24f, 1f),
                    bodyColor: new Color(0.960f, 0.928f, 0.884f, 1f),
                    smallColor: new Color(0.835f, 0.775f, 0.720f, 1f),
                    buttonNormalColor: new Color(0.064f, 0.044f, 0.044f, 1f),
                    buttonHoverColor: new Color(0.48f, 0.10f, 0.095f, 1f),
                    buttonTextColor: new Color(0.985f, 0.958f, 0.920f, 1f),
                    buttonActiveColor: new Color(0.68f, 0.14f, 0.12f, 1f),
                    lampPoolColor: new Color(0.66f, 0.22f, 0.18f, 0.09f),
                    badgeBackgroundColor: new Color(0.020f, 0.014f, 0.014f, 0.98f),
                    mutedRuleColor: new Color(0.76f, 0.22f, 0.20f, 0.78f));
            }

            return new MainMenuVisualProfile(
                backdropColor: new Color(0.026f, 0.018f, 0.018f, 1f),        // Oppressive dried-blood obsidian
                atmosphereGlowColor: new Color(0.54f, 0.085f, 0.085f, 0.18f),// Dark venous crimson haze
                panelColor: new Color(0.048f, 0.034f, 0.034f, 0.94f),        // Stained forensic archive charcoal
                borderColor: new Color(0.64f, 0.115f, 0.105f, 0.98f),        // Deep arterial oxblood
                titleColor: new Color(0.935f, 0.895f, 0.840f, 1f),           // Weathered bone-ash parchment
                subtitleColor: new Color(0.78f, 0.19f, 0.16f, 0.98f),        // Forensic homicide blood-red stamp
                bodyColor: new Color(0.855f, 0.805f, 0.742f, 1f),            // Cold archival bone ivory
                smallColor: new Color(0.635f, 0.562f, 0.515f, 0.94f),        // Damp ash metadata
                buttonNormalColor: new Color(0.078f, 0.052f, 0.052f, 1f),
                buttonHoverColor: new Color(0.38f, 0.075f, 0.072f, 1f),      // Restrained blood-red focus wash
                buttonTextColor: new Color(0.895f, 0.848f, 0.785f, 1f),
                buttonActiveColor: new Color(0.58f, 0.11f, 0.10f, 1f),
                lampPoolColor: new Color(0.58f, 0.18f, 0.14f, 0.08f),
                badgeBackgroundColor: new Color(0.028f, 0.018f, 0.018f, 0.96f),
                mutedRuleColor: new Color(0.48f, 0.14f, 0.13f, 0.62f));      // Oxidized blood-red divider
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
