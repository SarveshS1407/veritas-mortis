using System;
using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.Core.Input
{
    /// <summary>Logical player input actions for Veritas Mortis exploration, inspection, and UI.</summary>
    public enum VeritasInputAction
    {
        MoveForward,
        MoveBackward,
        MoveLeft,
        MoveRight,
        Interact,
        Inspect,
        Journal,
        Pause,
        PrimaryAction,
        SecondaryAction,
        UiConfirm,
        UiBack
    }

    /// <summary>Active input routing context enforcing clean separation between gameplay and UI.</summary>
    public enum InputContext
    {
        Gameplay,
        Inspection,
        UI,
        Rebinding
    }

    /// <summary>
    /// Centralized, configurable input service built cleanly on Unity's Legacy Input Manager
    /// (zero competing input packages). Handles rebinding with automatic conflict resolution,
    /// sensitivity/invert-Y persistence via UserSettingsService, and UI/gameplay context gating.
    /// Zero per-frame allocations.
    /// </summary>
    public sealed class VeritasInputService
    {
        private static VeritasInputService activeInstance;

        private UserSettingsData settings;
        private string settingsPathOverride;

        public InputContext CurrentContext { get; private set; } = InputContext.Gameplay;
        public float MouseSensitivity => settings.mouseSensitivity;
        public bool InvertY => settings.invertY;

        public event Action OnBindingsChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            activeInstance = null;
        }

        /// <summary>Global singleton accessor for runtime controllers; tests may instantiate isolated instances directly.</summary>
        public static VeritasInputService Instance
        {
            get
            {
                if (activeInstance == null)
                {
                    activeInstance = new VeritasInputService(null);
                }
                return activeInstance;
            }
        }

        public VeritasInputService(string settingsPathOverride = null)
        {
            this.settingsPathOverride = settingsPathOverride;
            ReloadFromSettings();
        }

        /// <summary>Reloads bindings, sensitivity, and invert-Y from persisted user settings.</summary>
        public void ReloadFromSettings(string pathOverride = null)
        {
            if (pathOverride != null)
            {
                settingsPathOverride = pathOverride;
            }

            settings = UserSettingsService.Load(settingsPathOverride);
            OnBindingsChanged?.Invoke();
        }

        /// <summary>Switches active input context to cleanly gate gameplay actions while in menus or inspection.</summary>
        public void SetContext(InputContext context)
        {
            CurrentContext = context;
        }

        /// <summary>Returns the current primary KeyCode mapped to a logical action.</summary>
        public KeyCode GetBinding(VeritasInputAction action)
        {
            switch (action)
            {
                case VeritasInputAction.MoveForward: return (KeyCode)settings.keyMoveForward;
                case VeritasInputAction.MoveBackward: return (KeyCode)settings.keyMoveBackward;
                case VeritasInputAction.MoveLeft: return (KeyCode)settings.keyMoveLeft;
                case VeritasInputAction.MoveRight: return (KeyCode)settings.keyMoveRight;
                case VeritasInputAction.Interact: return (KeyCode)settings.keyInteract;
                case VeritasInputAction.Inspect: return (KeyCode)settings.keyInspect;
                case VeritasInputAction.Journal: return (KeyCode)settings.keyJournal;
                case VeritasInputAction.Pause: return (KeyCode)settings.keyPause;
                case VeritasInputAction.PrimaryAction: return KeyCode.Mouse0;
                case VeritasInputAction.SecondaryAction: return KeyCode.Mouse1;
                case VeritasInputAction.UiConfirm: return KeyCode.Return;
                case VeritasInputAction.UiBack: return KeyCode.Escape;
                default: return KeyCode.None;
            }
        }

        /// <summary>Returns a concise player-facing display label for the action's bound key.</summary>
        public string GetBindingDisplayName(VeritasInputAction action)
        {
            KeyCode code = GetBinding(action);
            switch (code)
            {
                case KeyCode.Mouse0: return "LMB";
                case KeyCode.Mouse1: return "RMB";
                case KeyCode.Escape: return "ESC";
                case KeyCode.Return: return "ENTER";
                case KeyCode.Tab: return "TAB";
                case KeyCode.Space: return "SPACE";
                default: return code.ToString().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Attempts to rebind a rebindable action to newKey. Automatically resolves conflicts by swapping
        /// with any other rebindable action already holding newKey, then persists via UserSettingsService.
        /// </summary>
        public bool TryRebind(VeritasInputAction action, KeyCode newKey, bool persist = true)
        {
            if (!IsRebindable(action) || newKey == KeyCode.None || newKey == KeyCode.Mouse0 || newKey == KeyCode.Mouse1)
            {
                return false;
            }

            // Reserve Escape strictly for Pause/Back to prevent soft-locking menus
            if (newKey == KeyCode.Escape && action != VeritasInputAction.Pause)
            {
                return false;
            }

            KeyCode previousKey = GetBinding(action);
            if (previousKey == newKey)
            {
                return true;
            }

            // Detect and swap any conflicting rebindable action so zero key conflicts can exist
            VeritasInputAction[] rebindables =
            {
                VeritasInputAction.MoveForward,
                VeritasInputAction.MoveBackward,
                VeritasInputAction.MoveLeft,
                VeritasInputAction.MoveRight,
                VeritasInputAction.Interact,
                VeritasInputAction.Inspect,
                VeritasInputAction.Journal,
                VeritasInputAction.Pause
            };

            for (int i = 0; i < rebindables.Length; i++)
            {
                if (rebindables[i] != action && GetBinding(rebindables[i]) == newKey)
                {
                    SetBindingInternal(rebindables[i], previousKey);
                }
            }

            SetBindingInternal(action, newKey);
            settings.Sanitize();
            if (persist)
            {
                SaveCurrentSettings();
            }

            OnBindingsChanged?.Invoke();
            return true;
        }

        /// <summary>Updates look sensitivity within validated bounds and optionally persists immediately.</summary>
        public void SetMouseSensitivity(float value, bool persist = true)
        {
            settings.mouseSensitivity = Mathf.Clamp(value, UserSettingsData.MinMouseSensitivity, UserSettingsData.MaxMouseSensitivity);
            if (persist)
            {
                SaveCurrentSettings();
            }
            OnBindingsChanged?.Invoke();
        }

        /// <summary>Updates Invert-Y camera preference and optionally persists immediately.</summary>
        public void SetInvertY(bool invert, bool persist = true)
        {
            settings.invertY = invert;
            if (persist)
            {
                SaveCurrentSettings();
            }
            OnBindingsChanged?.Invoke();
        }

        /// <summary>Resets all rebindable keys, sensitivity, and Invert-Y to defaults while preserving audio/display settings.</summary>
        public void ResetControlsToDefaults(bool persist = true)
        {
            settings.ResetControlsToDefault();
            if (persist)
            {
                SaveCurrentSettings();
            }
            OnBindingsChanged?.Invoke();
        }

        /// <summary>Returns true if all 8 rebindable actions map to unique, non-None keys.</summary>
        public bool HasNoBindingConflicts()
        {
            VeritasInputAction[] actions =
            {
                VeritasInputAction.MoveForward,
                VeritasInputAction.MoveBackward,
                VeritasInputAction.MoveLeft,
                VeritasInputAction.MoveRight,
                VeritasInputAction.Interact,
                VeritasInputAction.Inspect,
                VeritasInputAction.Journal,
                VeritasInputAction.Pause
            };

            for (int i = 0; i < actions.Length; i++)
            {
                KeyCode a = GetBinding(actions[i]);
                if (a == KeyCode.None) return false;
                for (int j = i + 1; j < actions.Length; j++)
                {
                    if (a == GetBinding(actions[j])) return false;
                }
            }
            return true;
        }

        /// <summary>Normalized 2D horizontal movement vector (keyboard + arrow fallback, gated to Gameplay context).</summary>
        public Vector2 GetMovementInput()
        {
            if (CurrentContext != InputContext.Gameplay)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;
            if (UnityEngine.Input.GetKey(GetBinding(VeritasInputAction.MoveForward)) || UnityEngine.Input.GetKey(KeyCode.UpArrow)) y += 1f;
            if (UnityEngine.Input.GetKey(GetBinding(VeritasInputAction.MoveBackward)) || UnityEngine.Input.GetKey(KeyCode.DownArrow)) y -= 1f;
            if (UnityEngine.Input.GetKey(GetBinding(VeritasInputAction.MoveRight)) || UnityEngine.Input.GetKey(KeyCode.RightArrow)) x += 1f;
            if (UnityEngine.Input.GetKey(GetBinding(VeritasInputAction.MoveLeft)) || UnityEngine.Input.GetKey(KeyCode.LeftArrow)) x -= 1f;

            var v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        /// <summary>Scaled mouse look delta respecting MouseSensitivity and InvertY (gated to Gameplay context).</summary>
        public Vector2 GetLookDelta()
        {
            if (CurrentContext != InputContext.Gameplay)
            {
                return Vector2.zero;
            }

            float mx = UnityEngine.Input.GetAxisRaw("Mouse X") * settings.mouseSensitivity;
            float my = UnityEngine.Input.GetAxisRaw("Mouse Y") * settings.mouseSensitivity * (settings.invertY ? -1f : 1f);
            return new Vector2(mx, my);
        }

        /// <summary>Returns true on the frame an action is pressed within an appropriate input context.</summary>
        public bool GetActionDown(VeritasInputAction action)
        {
            if (CurrentContext == InputContext.Rebinding)
            {
                return false;
            }

            if (CurrentContext == InputContext.UI && action != VeritasInputAction.UiConfirm && action != VeritasInputAction.UiBack && action != VeritasInputAction.Pause)
            {
                return false;
            }

            return UnityEngine.Input.GetKeyDown(GetBinding(action));
        }

        /// <summary>Captures the first valid non-mouse keyboard key pressed during interactive rebinding.</summary>
        public static bool TryCaptureAnyRebindKey(out KeyCode captured)
        {
            captured = KeyCode.None;
            if (!UnityEngine.Input.anyKeyDown)
            {
                return false;
            }

            // Scan common keyboard keys cleanly without per-frame enum allocation
            for (int k = (int)KeyCode.A; k <= (int)KeyCode.Z; k++)
            {
                if (UnityEngine.Input.GetKeyDown((KeyCode)k)) { captured = (KeyCode)k; return true; }
            }
            for (int k = (int)KeyCode.Alpha0; k <= (int)KeyCode.Alpha9; k++)
            {
                if (UnityEngine.Input.GetKeyDown((KeyCode)k)) { captured = (KeyCode)k; return true; }
            }
            KeyCode[] extras = { KeyCode.Space, KeyCode.Tab, KeyCode.LeftShift, KeyCode.LeftControl, KeyCode.Escape };
            for (int i = 0; i < extras.Length; i++)
            {
                if (UnityEngine.Input.GetKeyDown(extras[i])) { captured = extras[i]; return true; }
            }
            return false;
        }

        public static bool IsRebindable(VeritasInputAction action)
        {
            return action == VeritasInputAction.MoveForward
                || action == VeritasInputAction.MoveBackward
                || action == VeritasInputAction.MoveLeft
                || action == VeritasInputAction.MoveRight
                || action == VeritasInputAction.Interact
                || action == VeritasInputAction.Inspect
                || action == VeritasInputAction.Journal
                || action == VeritasInputAction.Pause;
        }

        private void SetBindingInternal(VeritasInputAction action, KeyCode key)
        {
            switch (action)
            {
                case VeritasInputAction.MoveForward: settings.keyMoveForward = (int)key; break;
                case VeritasInputAction.MoveBackward: settings.keyMoveBackward = (int)key; break;
                case VeritasInputAction.MoveLeft: settings.keyMoveLeft = (int)key; break;
                case VeritasInputAction.MoveRight: settings.keyMoveRight = (int)key; break;
                case VeritasInputAction.Interact: settings.keyInteract = (int)key; break;
                case VeritasInputAction.Inspect: settings.keyInspect = (int)key; break;
                case VeritasInputAction.Journal: settings.keyJournal = (int)key; break;
                case VeritasInputAction.Pause: settings.keyPause = (int)key; break;
            }
        }

        private void SaveCurrentSettings()
        {
            // Merge with latest disk settings so we never clobber audio/display fields modified by UI
            var latest = UserSettingsService.Load(settingsPathOverride);
            latest.mouseSensitivity = settings.mouseSensitivity;
            latest.invertY = settings.invertY;
            latest.keyMoveForward = settings.keyMoveForward;
            latest.keyMoveBackward = settings.keyMoveBackward;
            latest.keyMoveLeft = settings.keyMoveLeft;
            latest.keyMoveRight = settings.keyMoveRight;
            latest.keyInteract = settings.keyInteract;
            latest.keyInspect = settings.keyInspect;
            latest.keyJournal = settings.keyJournal;
            latest.keyPause = settings.keyPause;
            UserSettingsService.Save(latest, settingsPathOverride);
            settings = latest;
        }
    }
}
