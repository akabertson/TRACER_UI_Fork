/*
-----------------------------------------------------------------------------------
TRACER FOUNDATION -
Toolset for Realtime Animation, Collaboration & Extended Reality

Copyright (c) 2024 Filmakademie Baden-Wuerttemberg, Animationsinstitut R&D Labs
https://research.animationsinstitut.de/tracer 
https://github.com/FilmakademieRnd/TRACER

TRACER FOUNDATION is a development by Filmakademie Baden-Wuerttemberg,
Animationsinstitut R&D Labs in the scope of the EU funded project
MAX-R (101070072) and funding on the own behalf of Filmakademie Baden-Wuerttemberg.
Former EU projects Dreamspace (610005) and SAUCE (780470) have inspired the
TRACER FOUNDATION development.

This program is distributed in the hope that it will be useful, but WITHOUT
ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS
FOR A PARTICULAR PURPOSE. See the MIT License for more details.
You should have received a copy of the MIT License along with this program;
if not go to https://opensource.org/licenses/MIT
-----------------------------------------------------------------------------------
*/

//! @file "ThemedComponent.cs"
//! @brief Base class of the components that apply the UI theme to a Unity component.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace tracer
{
    //! Base class for all Themed* components. A Themed* component copies values
    //! from the theme asset (DATA_VPET_Colors) onto a Unity component on the same
    //! GameObject. The theme is applied in OnEnable (play mode and runtime
    //! instances) and on demand via the context menu "Apply Theme".
    //! Nothing is changed automatically while a prefab is merely opened.
    public abstract class ThemedComponent : MonoBehaviour
    {
        private const string c_themeAssetName = "DATA_VPET_Colors";

        private static VPETUISettings s_settings;
        private static bool s_missingWarningLogged = false;

        //! Loads the theme asset once. Returns null (and warns once) if it is missing.
        protected static VPETUISettings Settings
        {
            get
            {
                // Unity null check on purpose: the cached asset may have been destroyed.
                if (s_settings == null)
                    s_settings = Resources.Load<VPETUISettings>(c_themeAssetName);

                if (s_settings == null && !s_missingWarningLogged)
                {
                    s_missingWarningLogged = true;
                    Helpers.Log("Theme asset '" + c_themeAssetName + "' not found in Resources. Themed components keep their prefab values.", Helpers.logMsgType.WARNING);
                }
                return s_settings;
            }
        }

        //! Returns the color for a token.
        protected static Color GetColor(VPETUISettings settings, ThemeColorToken token)
        {
            Colors c = settings.colors;
            switch (token)
            {
                case ThemeColorToken.FontColor: return c.FontColor;
                case ThemeColorToken.FontRegular: return c.FontRegular;
                case ThemeColorToken.FontHighlighted: return c.FontHighlighted;
                case ThemeColorToken.MenuBG: return c.MenuBG;
                case ThemeColorToken.MenuTitleBG: return c.MenuTitleBG;
                case ThemeColorToken.DropDown_TextfieldBG: return c.DropDown_TextfieldBG;
                case ThemeColorToken.ButtonBG: return c.ButtonBG;
                case ThemeColorToken.ElementSelection_Highlight: return c.ElementSelection_Highlight;
                case ThemeColorToken.ElementSelection_Default: return c.ElementSelection_Default;
                case ThemeColorToken.DefaultBG: return c.DefaultBG;
                case ThemeColorToken.FloatingButtonBG: return c.FloatingButtonBG;
                case ThemeColorToken.FloatingButtonIcon: return c.FloatingButtonIcon;
                default: return Color.white;
            }
        }

        //! Returns the font size for a token.
        protected static int GetFontSize(VPETUISettings settings, ThemeFontSizeToken token)
        {
            switch (token)
            {
                case ThemeFontSizeToken.Small: return settings.smallFontSize;
                case ThemeFontSizeToken.Title: return settings.defaultFontSize + 1;
                default: return settings.defaultFontSize;
            }
        }

        //! Writes the theme values onto the target component(s).
        protected abstract void ApplyTheme(VPETUISettings settings);

        //! Records the target component(s) for Undo / dirty state (editor only).
        protected abstract Object GetUndoTarget();

        protected virtual void OnEnable()
        {
            ApplyThemeNow();
        }

        //! Applies the theme to the target components.
        public void ApplyThemeNow()
        {
            VPETUISettings settings = Settings;
            if (settings == null)
                return;

            ApplyTheme(settings);
        }

        //! Preview in the editor, e.g. in prefab mode.
        [ContextMenu("Apply Theme")]
        protected void ApplyThemeFromMenu()
        {
#if UNITY_EDITOR
            Object target = GetUndoTarget();
            if (target != null)
                Undo.RecordObject(target, "Apply Theme");
#endif
            ApplyThemeNow();
#if UNITY_EDITOR
            Object dirtyTarget = GetUndoTarget();
            if (dirtyTarget != null)
                EditorUtility.SetDirty(dirtyTarget);
#endif
        }
    }
}
