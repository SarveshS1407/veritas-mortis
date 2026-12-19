namespace VeritasMortis.Core
{
    /// <summary>High-level application states across the core scene loop.</summary>
    public enum GameFlowState
    {
        MainMenu = 0,
        CaseSelection = 1,
        Investigation = 2
    }

    /// <summary>Canonical build scene names and state mapping helpers.</summary>
    public static class GameScenes
    {
        public const string MainMenu = "MainMenu";
        public const string CaseSelection = "CaseSelection";
        public const string Investigation01LockedAnnex = "Investigation_01_LockedAnnex";
        public const string Investigation02StJudeWardC = "Investigation_02_StJudeWardC";
        public const string Investigation03NorthParishBelfry = "Investigation_03_NorthParishBelfry";

        /// <summary>Maps a scene name to its corresponding high-level flow state.</summary>
        public static GameFlowState ResolveFlowState(string sceneName)
        {
            if (sceneName == CaseSelection)
            {
                return GameFlowState.CaseSelection;
            }

            if (sceneName == Investigation01LockedAnnex
                || sceneName == Investigation02StJudeWardC
                || sceneName == Investigation03NorthParishBelfry)
            {
                return GameFlowState.Investigation;
            }

            return GameFlowState.MainMenu;
        }
    }
}
