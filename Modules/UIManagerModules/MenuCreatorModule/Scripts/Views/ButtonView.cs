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

//! @file "ButtonView.cs"
//! @brief View binding an action parameter to a button.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace tracer
{
    //! View for PARAMETER items of type ACTION (ClassParameter<Action>).
    //! Label = parameter name. A click runs the action and then raises hasChanged.
    public class ButtonView : MenuElementView
    {
        [SerializeField] private Button m_button;
        [SerializeField] private TMP_Text m_label;

        private UnityAction m_clickHandler;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_button == null || m_label == null)
            {
                Helpers.Log("ButtonView on '" + name + "' is missing a reference (button or label).", Helpers.logMsgType.WARNING);
                return;
            }

            ClassParameter<Action> parameter = item.Parameter as ClassParameter<Action>;
            if (parameter == null)
            {
                Helpers.Log("ButtonView on '" + name + "' needs a ClassParameter<Action>.", Helpers.logMsgType.WARNING);
                return;
            }

            // same as before: the action is read once at build time
            Action parameterAction = parameter.value;
            m_clickHandler = delegate
            {
                parameterAction();
                parameter.InvokeHasChanged();
            };
            m_button.onClick.AddListener(m_clickHandler);

            m_label.text = parameter.name;
        }

        protected override void OnDestroy()
        {
            if (m_button != null && m_clickHandler != null)
                m_button.onClick.RemoveListener(m_clickHandler);
            base.OnDestroy();
        }
    }
}
