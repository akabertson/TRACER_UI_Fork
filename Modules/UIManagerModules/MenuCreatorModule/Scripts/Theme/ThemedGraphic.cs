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

//! @file "ThemedGraphic.cs"
//! @brief Applies a theme color to a Graphic component.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //! Sets the color of the Graphic (Image, RawImage, ...) on this GameObject from the theme.
    public class ThemedGraphic : ThemedComponent
    {
        [SerializeField] private ThemeColorToken m_color = ThemeColorToken.DropDown_TextfieldBG;

        private Graphic m_graphic;

        private Graphic Target
        {
            get
            {
                if (m_graphic == null)
                    m_graphic = GetComponent<Graphic>();
                return m_graphic;
            }
        }

        protected override Object GetUndoTarget()
        {
            return Target;
        }

        protected override void ApplyTheme(VPETUISettings settings)
        {
            Graphic graphic = Target;
            if (graphic == null)
            {
                Helpers.Log("ThemedGraphic on '" + name + "' has no Graphic component.", Helpers.logMsgType.WARNING);
                return;
            }
            graphic.color = GetColor(settings, m_color);
        }
    }
}
