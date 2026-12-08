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
                    backdropColor: new Color(0.008f, 0.008f, 0.010f, 1f),
                    atmosphereGlowColor: new Color(0.45f, 0.055f, 0.050f, 0.16f),
                    panelColor: new Color(0.028f, 0.028f, 0.032f, 0.99f),
                    borderColor: new Color(0.86f, 0.28f, 0.22f, 1f),
                    titleColor: new Color(0.97f, 0.95f, 0.91f, 1f),
                    subtitleColor: new Color(0.92f, 0.44f, 0.38f, 1f),
                    bodyColor: new Color(0.93f, 0.91f, 0.87f, 1f),
                    smallColor: new Color(0.78f, 0.75f, 0.70f, 1f),
                    buttonNormalColor: new Color(0.09f, 0.09f, 0.105f, 1f),
                    buttonHoverColor: new Color(0.38f, 0.10f, 0.09f, 1f),
                    buttonTextColor: new Color(0.98f, 0.97f, 0.94f, 1f),
                    buttonActiveColor: new Color(0.54f, 0.14f, 0.12f, 1f),
                    lampPoolColor: new Color(0.82f, 0.74f, 0.56f, 0.06f),
                    badgeBackgroundColor: new Color(0.055f, 0.055f, 0.062f, 1f),
                    mutedRuleColor: new Color(0.34f, 0.31f, 0.28f, 1f));
            }

            return new MainMenuVisualProfile(
                backdropColor: new Color(0.025f, 0.022f, 0.023f, 1f),
                atmosphereGlowColor: new Color(0.32f, 0.035f, 0.035f, 0.14f),
                panelColor: new Color(0.075f, 0.068f, 0.063f, 0.96f),
                borderColor: new Color(0.49f, 0.16f, 0.12f, 1f),
                titleColor: new Color(0.82f, 0.77f, 0.69f, 1f),
                subtitleColor: new Color(0.61f, 0.25f, 0.21f, 1f),
                bodyColor: new Color(0.74f, 0.70f, 0.63f, 1f),
                smallColor: new Color(0.47f, 0.43f, 0.39f, 1f),
                buttonNormalColor: new Color(0.12f, 0.105f, 0.097f, 1f),
                buttonHoverColor: new Color(0.24f, 0.075f, 0.065f, 1f),
                buttonTextColor: new Color(0.82f, 0.77f, 0.69f, 1f),
                buttonActiveColor: new Color(0.36f, 0.11f, 0.095f, 1f),
                lampPoolColor: new Color(0.76f, 0.64f, 0.45f, 0.055f),
                badgeBackgroundColor: new Color(0.052f, 0.046f, 0.044f, 0.96f),
                mutedRuleColor: new Color(0.23f, 0.20f, 0.18f, 1f));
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
