using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>Palette and motion evaluation values for the main menu accessibility settings.</summary>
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
            Color buttonTextColor)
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
                    buttonTextColor: new Color(0.98f, 0.97f, 0.94f, 1f));
            }

            return new MainMenuVisualProfile(
                backdropColor: new Color(0.025f, 0.022f, 0.023f, 1f),
                atmosphereGlowColor: new Color(0.32f, 0.035f, 0.035f, 0.14f),
                panelColor: new Color(0.075f, 0.068f, 0.063f, 0.97f),
                borderColor: new Color(0.49f, 0.16f, 0.12f, 1f),
                titleColor: new Color(0.82f, 0.77f, 0.69f, 1f),
                subtitleColor: new Color(0.61f, 0.25f, 0.21f, 1f),
                bodyColor: new Color(0.74f, 0.70f, 0.63f, 1f),
                smallColor: new Color(0.47f, 0.43f, 0.39f, 1f),
                buttonNormalColor: new Color(0.12f, 0.105f, 0.097f, 1f),
                buttonHoverColor: new Color(0.24f, 0.075f, 0.065f, 1f),
                buttonTextColor: new Color(0.82f, 0.77f, 0.69f, 1f));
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
    }
}
