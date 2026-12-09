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

//! @file "ThemedSelectable.cs"
//! @brief Applies theme colors to the color block of a Selectable component.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //! Sets selected states of the ColorBlock of the Selectable (Button, Toggle,
    //! Dropdown, InputField, ...) on this GameObject from the theme.
    //! Only states that are ticked are touched.
    public class ThemedSelectable : ThemedComponent
    {
        [Serializable]
        public struct StateColor
        {
            public bool apply;
            public ThemeColorToken token;
        }

        [SerializeField] private StateColor m_normal;
        [SerializeField] private StateColor m_highlighted;
        [SerializeField] private StateColor m_pressed;
        [SerializeField] private StateColor m_selected;
        [SerializeField] private StateColor m_disabled;

        private Selectable m_selectable;

        private Selectable Target
        {
            get
            {
                if (m_selectable == null)
                    m_selectable = GetComponent<Selectable>();
                return m_selectable;
            }
        }

        protected override UnityEngine.Object GetUndoTarget()
        {
            return Target;
        }

        protected override void ApplyTheme(VPETUISettings settings)
        {
            Selectable selectable = Target;
            if (selectable == null)
            {
                Helpers.Log("ThemedSelectable on '" + name + "' has no Selectable component.", Helpers.logMsgType.WARNING);
                return;
            }

            ColorBlock block = selectable.colors;
            if (m_normal.apply) block.normalColor = GetColor(settings, m_normal.token);
            if (m_highlighted.apply) block.highlightedColor = GetColor(settings, m_highlighted.token);
            if (m_pressed.apply) block.pressedColor = GetColor(settings, m_pressed.token);
            if (m_selected.apply) block.selectedColor = GetColor(settings, m_selected.token);
            if (m_disabled.apply) block.disabledColor = GetColor(settings, m_disabled.token);
            selectable.colors = block;
        }
    }
}
