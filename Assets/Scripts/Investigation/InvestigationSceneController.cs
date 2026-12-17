using UnityEngine;
using VeritasMortis.Core;
using VeritasMortis.Persistence;
using VeritasMortis.UI;

namespace VeritasMortis.Investigation
{
    /// <summary>
    /// Scene foundation controller for Investigation_01_LockedAnnex: configures spawn alignment, palette/motion
    /// accessibility settings, and minimal archive navigation back to Case Selection or Main Menu.
    /// </summary>
    public sealed class InvestigationSceneController : MonoBehaviour
    {
        [SerializeField] private Transform playerSpawn;
        [SerializeField] private string locationTitle = "ASHDOWN COUNTY SHERIFF'S RECORDS ANNEX";
        [SerializeField] private string subLocation = "SUB-BASEMENT CORRIDOR  •  ANNEX B-04 (SEALED)";

        private MainMenuVisualProfile activeProfile;
        private bool reducedMotion;
        private int contrastMode;
        private int appliedContrastMode = -1;

        private GUIStyle headerStyle, subStyle, hintStyle, buttonStyle;
        private Texture2D panelBg, buttonNormal, buttonHover;
        private bool externalPresentationActive;

        public Transform PlayerSpawn => playerSpawn;
        public string LocationTitle => locationTitle;
        public string SubLocation => subLocation;
        public bool IsExternalPresentationActive => externalPresentationActive;

        /// <summary>Suppresses the legacy Milestone 2.1 OnGUI HUD when the 3D LockedAnnexExperienceController is active.</summary>
        public void SetExternalPresentationActive(bool active)
        {
            externalPresentationActive = active;
        }

        private void Awake()
        {
            LoadSettings();
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
            }

            if (playerSpawn == null)
            {
                var spawnGo = GameObject.Find("PlayerSpawn");
                if (spawnGo != null)
                {
                    playerSpawn = spawnGo.transform;
                }
            }
        }

        /// <summary>Reloads contrast and reduced-motion preferences so the investigation scene matches user settings.</summary>
        public void LoadSettings(string settingsPathOverride = null)
        {
            var settings = UserSettingsService.Load(settingsPathOverride);
            reducedMotion = settings.reducedMotion;
            contrastMode = settings.contrastMode;
            activeProfile = MainMenuVisualProfile.ForContrastMode(contrastMode);
            appliedContrastMode = -1;

            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.backgroundColor = activeProfile.BackdropColor;
            }

            var flickers = FindObjectsOfType<AmbientLightFlicker>();
            for (int i = 0; i < flickers.Length; i++)
            {
                flickers[i].SetReducedMotion(reducedMotion);
            }
        }

        /// <summary>Returns to the Case Selection screen.</summary>
        public bool ReturnToCaseSelection()
        {
            var gm = GameBootstrap.EnsureRuntime();
            return gm != null && gm.OpenCaseSelection();
        }

        /// <summary>Returns to the Main Menu screen.</summary>
        public bool ReturnToMainMenu()
        {
            var gm = GameBootstrap.EnsureRuntime();
            return gm != null && gm.ReturnToMainMenu();
        }

        private void Update()
        {
            if (!Application.isPlaying || externalPresentationActive)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnToCaseSelection();
            }
        }

        private void OnGUI()
        {
            if (externalPresentationActive)
            {
                return;
            }
            EnsureStyles();

            float margin = 16f;
            float badgeWidth = Mathf.Min(430f, Screen.width * 0.56f);
            var badgeRect = new Rect(margin, margin, badgeWidth, 54f);
            DrawHudBox(badgeRect);

            GUI.Label(new Rect(badgeRect.x + 12f, badgeRect.y + 8f, badgeRect.width - 24f, 18f), locationTitle, headerStyle);
            GUI.Label(new Rect(badgeRect.x + 12f, badgeRect.y + 27f, badgeRect.width - 24f, 18f), subLocation, subStyle);

            float navWidth = 276f;
            var navRect = new Rect(Screen.width - navWidth - margin, margin, navWidth, 34f);
            if (Screen.width >= 680f)
            {
                float half = (navWidth - 8f) * 0.5f;
                if (GUI.Button(new Rect(navRect.x, navRect.y, half, navRect.height), "CASE FILES [ESC]", buttonStyle))
                {
                    ReturnToCaseSelection();
                }

                if (GUI.Button(new Rect(navRect.x + half + 8f, navRect.y, half, navRect.height), "MAIN MENU", buttonStyle))
                {
                    ReturnToMainMenu();
                }
            }

            var footerRect = new Rect(margin, Screen.height - 34f, Screen.width - margin * 2f, 22f);
            GUI.Label(
                footerRect,
                "CASE 01 — THE ROOM THAT WAS LOCKED   •   INVESTIGATOR: ARTHUR VANCE   •   NOV 14, 1998 (02:17 A.M.)",
                hintStyle);
        }

        private void DrawHudBox(Rect rect)
        {
            var old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(rect, panelBg);
            GUI.color = activeProfile.BorderColor;
            GUI.DrawTexture(new Rect(rect.x, rect.y, 3f, rect.height), Texture2D.whiteTexture);
            GUI.color = activeProfile.MutedRuleColor;
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void EnsureStyles()
        {
            if (headerStyle != null && appliedContrastMode == contrastMode)
            {
                return;
            }

            if (appliedContrastMode == -1)
            {
                activeProfile = MainMenuVisualProfile.ForContrastMode(contrastMode);
            }

            DisposeTextures();

            headerStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold };
            headerStyle.normal.textColor = activeProfile.SubtitleColor;

            subStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold };
            subStyle.normal.textColor = activeProfile.TitleColor;

            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            hintStyle.normal.textColor = activeProfile.SmallColor;

            panelBg = MakeSolidTexture(new Color(activeProfile.PanelColor.r, activeProfile.PanelColor.g, activeProfile.PanelColor.b, 0.86f));
            buttonNormal = MakeSolidTexture(activeProfile.ButtonNormalColor);
            buttonHover = MakeSolidTexture(activeProfile.ButtonHoverColor);

            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            buttonStyle.normal.textColor = activeProfile.ButtonTextColor;
            buttonStyle.hover.textColor = activeProfile.TitleColor;
            buttonStyle.normal.background = buttonNormal;
            buttonStyle.hover.background = buttonHover;

            appliedContrastMode = contrastMode;
        }

        private static Texture2D MakeSolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private void DisposeTextures()
        {
            DestroyTextureSafe(ref panelBg);
            DestroyTextureSafe(ref buttonNormal);
            DestroyTextureSafe(ref buttonHover);
        }

        private static void DestroyTextureSafe(ref Texture2D texture)
        {
            if (texture == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(texture);
            }
            else
            {
                DestroyImmediate(texture);
            }

            texture = null;
        }

        private void OnDestroy()
        {
            DisposeTextures();
        }
    }
}
