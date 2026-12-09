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

//! @file "ThemedText.cs"
//! @brief Applies theme font, size, color and style to a TMP text component.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using TMPro;
using UnityEngine;

namespace tracer
{
    //! Sets font, font size (token) and optionally color and style of the
    //! TMP_Text on this GameObject from the theme.
    public class ThemedText : ThemedComponent
    {
        [SerializeField] private ThemeFontSizeToken m_fontSize = ThemeFontSizeToken.Default;
        [SerializeField] private bool m_applyColor = true;
        [SerializeField] private ThemeColorToken m_color = ThemeColorToken.FontColor;
        [SerializeField] private bool m_applyStyle = false;
        [SerializeField] private FontStyles m_fontStyle = FontStyles.Normal;

        private TMP_Text m_text;

        private TMP_Text Target
        {
            get
            {
                if (m_text == null)
                    m_text = GetComponent<TMP_Text>();
                return m_text;
            }
        }

        protected override Object GetUndoTarget()
        {
            return Target;
        }

        protected override void ApplyTheme(VPETUISettings settings)
        {
            TMP_Text text = Target;
            if (text == null)
            {
                Helpers.Log("ThemedText on '" + name + "' has no TMP_Text component.", Helpers.logMsgType.WARNING);
                return;
            }

            if (settings.defaultFont != null)
                text.font = settings.defaultFont;

            text.fontSize = GetFontSize(settings, m_fontSize);

            if (m_applyColor)
                text.color = GetColor(settings, m_color);

            if (m_applyStyle)
                text.fontStyle = m_fontStyle;
        }
    }
}
