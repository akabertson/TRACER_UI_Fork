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

//! @file "TextView.cs"
//! @brief View binding a string parameter to a text element (TEXT and TEXTSECTION).
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using TMPro;
using UnityEngine;

namespace tracer
{
    //! View for TEXT and TEXTSECTION items. Binds the string of a
    //! ClassParameter<string> to the text component of its prefab.
    //! Look (color, font, style, alignment, word wrap) comes from the prefab.
    public class TextView : MenuElementView
    {
        [SerializeField] private TMP_Text m_text;

        private ClassParameter<string> m_parameter;
        private EventHandler<string> m_changedHandler;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_text == null)
            {
                Helpers.Log("TextView on '" + name + "' has no text reference.", Helpers.logMsgType.WARNING);
                return;
            }

            m_parameter = item.Parameter as ClassParameter<string>;
            if (m_parameter == null)
            {
                Helpers.Log("TextView on '" + name + "' needs a ClassParameter<string>.", Helpers.logMsgType.WARNING);
                return;
            }

            m_text.text = m_parameter.value;

            m_changedHandler = OnParameterChanged;
            m_parameter.hasChanged += m_changedHandler;
        }

        private void OnParameterChanged(object sender, string value)
        {
            m_text.text = value;
        }

        protected override void OnDestroy()
        {
            if (m_parameter != null && m_changedHandler != null)
                m_parameter.hasChanged -= m_changedHandler;
            base.OnDestroy();
        }
    }
}
