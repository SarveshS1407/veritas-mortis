using UnityEngine;

namespace VeritasMortis.UI
{
    /// <summary>Lightweight, asset-free entry menu for the Unity foundation.</summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        private enum MenuPage { Menu, CaseFile, Settings, Credits }
        private MenuPage currentScreen;
        private bool reducedMotion;
        private int contrastMode;
        private GUIStyle titleStyle, subtitleStyle, bodyStyle, buttonStyle, smallStyle;
        private Texture2D buttonNormal, buttonHover;

        private void OnGUI()
        {
            EnsureStyles();
            DrawAtmosphere();
            var width = Mathf.Min(760f, Screen.width - 40f);
            var height = Mathf.Min(650f, Screen.height - 40f);
            var panel = new Rect((Screen.width - width) * .5f, (Screen.height - height) * .5f, width, height);
            DrawPanel(panel);
            GUILayout.BeginArea(new Rect(panel.x + 42f, panel.y + 34f, panel.width - 84f, panel.height - 68f));
            GUILayout.Label("VERITAS MORTIS", titleStyle);
            GUILayout.Label("THE TRUTH IS BURIED. THE EVIDENCE IS BLEEDING.", subtitleStyle);
            GUILayout.Space(42f);
            switch (currentScreen)
            {
                case MenuPage.Menu: DrawMainMenu(); break;
                case MenuPage.CaseFile: DrawCaseFile(); break;
                case MenuPage.Settings: DrawSettings(); break;
                case MenuPage.Credits: DrawCredits(); break;
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label("CASE ARCHIVE  /  01     •     ASHDOWN COUNTY, 1998", smallStyle);
            GUILayout.EndArea();
        }

        private void DrawMainMenu()
        {
            GUILayout.Label("THE ARCHIVE IS OPEN. THE RECORD IS NOT COMPLETE.", bodyStyle);
            GUILayout.Space(22f);
            if (GUILayout.Button("OPEN THE CASE FILE", buttonStyle, GUILayout.Height(58f))) currentScreen = MenuPage.CaseFile;
            GUILayout.Space(12f);
            if (GUILayout.Button("INVESTIGATION SETTINGS", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Settings;
            GUILayout.Space(12f);
            if (GUILayout.Button("CREDITS", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Credits;
            GUILayout.Space(12f);
            if (GUILayout.Button("LEAVE THE ARCHIVE", buttonStyle, GUILayout.Height(48f)))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        private void DrawCaseFile()
        {
            GUILayout.Label("ASHDOWN COUNTY SHERIFF'S ARCHIVE", subtitleStyle);
            GUILayout.Space(18f);
            GUILayout.Label("FILE 01 — THE ROOM THAT WAS LOCKED", titleStyle);
            GUILayout.Space(16f);
            GUILayout.Label("At 2:17 a.m., a night clerk was found dead in the records annex. The door was locked from within. The incident log names a witness who insists the annex has been empty for eleven years.", bodyStyle);
            GUILayout.Space(16f);
            GUILayout.Label("This file introduces the first investigation. The case scene and evidence loop will arrive in the next development phase.", smallStyle);
            GUILayout.Space(28f);
            if (GUILayout.Button("RETURN TO TITLE", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Menu;
        }

        private void DrawSettings()
        {
            GUILayout.Label("FIELD PREFERENCES", subtitleStyle);
            GUILayout.Space(18f);
            reducedMotion = GUILayout.Toggle(reducedMotion, "  Reduce atmospheric motion", bodyStyle);
            GUILayout.Space(12f);
            if (GUILayout.Button("FORENSIC CONTRAST: " + (contrastMode == 0 ? "STANDARD" : "HIGH"), buttonStyle, GUILayout.Height(48f)))
                contrastMode = 1 - contrastMode;
            GUILayout.Space(24f);
            if (GUILayout.Button("RETURN TO TITLE", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Menu;
        }

        private void DrawCredits()
        {
            GUILayout.Label("AN INVESTIGATION BY", subtitleStyle);
            GUILayout.Space(18f);
            GUILayout.Label("VERITAS MORTIS\nA psychological horror detective simulator", bodyStyle);
            GUILayout.Space(24f);
            GUILayout.Label("Built with Unity. The visual treatment is drawn at runtime to keep the project small.", smallStyle);
            GUILayout.Space(24f);
            if (GUILayout.Button("RETURN TO TITLE", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Menu;
        }

        private void DrawAtmosphere()
        {
            var old = GUI.color;
            GUI.color = new Color(.025f, .022f, .023f, 1f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(.32f, .035f, .035f, .14f);
            GUI.DrawTexture(new Rect(0, Screen.height * .73f, Screen.width, Screen.height * .27f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawPanel(Rect panel)
        {
            var old = GUI.color;
            GUI.color = new Color(.075f, .068f, .063f, .97f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = new Color(.49f, .16f, .12f, 1f);
            GUI.DrawTexture(new Rect(panel.x, panel.y, panel.width, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(panel.x, panel.yMax - 2f, panel.width, 2f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, wordWrap = true };
            titleStyle.normal.textColor = new Color(.82f, .77f, .69f);
            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            subtitleStyle.normal.textColor = new Color(.61f, .25f, .21f);
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            bodyStyle.normal.textColor = new Color(.74f, .70f, .63f);
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 14, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(18, 18, 10, 10) };
            buttonStyle.normal.textColor = new Color(.82f, .77f, .69f);
            buttonNormal = MakeSolidTexture(new Color(.12f, .105f, .097f));
            buttonHover = MakeSolidTexture(new Color(.24f, .075f, .065f));
            buttonStyle.normal.background = buttonNormal;
            buttonStyle.hover.background = buttonHover;
            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            smallStyle.normal.textColor = new Color(.47f, .43f, .39f);
        }

        private static Texture2D MakeSolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private void OnDestroy()
        {
            if (buttonNormal != null) Destroy(buttonNormal);
            if (buttonHover != null) Destroy(buttonHover);
        }
    }
}
