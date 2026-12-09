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

//! @file "ThemedInputField.cs"
//! @brief Applies the theme selection color to a TMP input field.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using TMPro;
using UnityEngine;

namespace tracer
{
    //! Sets the selection color of the TMP_InputField on this GameObject from the theme.
    public class ThemedInputField : ThemedComponent
    {
        [SerializeField] private ThemeColorToken m_selectionColor = ThemeColorToken.ElementSelection_Highlight;

        private TMP_InputField m_inputField;

        private TMP_InputField Target
        {
            get
            {
                if (m_inputField == null)
                    m_inputField = GetComponent<TMP_InputField>();
                return m_inputField;
            }
        }

        protected override Object GetUndoTarget()
        {
            return Target;
        }

        protected override void ApplyTheme(VPETUISettings settings)
        {
            TMP_InputField inputField = Target;
            if (inputField == null)
            {
                Helpers.Log("ThemedInputField on '" + name + "' has no TMP_InputField component.", Helpers.logMsgType.WARNING);
                return;
            }
            inputField.selectionColor = GetColor(settings, m_selectionColor);
        }
    }
}
