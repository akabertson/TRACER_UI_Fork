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

//! @file "TextInputView.cs"
//! @brief View binding a string parameter to an input field.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace tracer
{
    //! View for PARAMETER items of type STRING (ClassParameter<string>).
    //! The value is written back when the editing ends.
    public class TextInputView : MenuElementView
    {
        [SerializeField] private TMP_InputField m_inputField;

        private ClassParameter<string> m_parameter;
        private EventHandler<string> m_changedHandler;
        private UnityAction<string> m_endEditHandler;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_inputField == null)
            {
                Helpers.Log("TextInputView on '" + name + "' has no input field reference.", Helpers.logMsgType.WARNING);
                return;
            }

            m_parameter = item.Parameter as ClassParameter<string>;
            if (m_parameter == null)
            {
                Helpers.Log("TextInputView on '" + name + "' needs a ClassParameter<string>.", Helpers.logMsgType.WARNING);
                return;
            }

            m_inputField.SetTextWithoutNotify(m_parameter.value ?? string.Empty);

            m_endEditHandler = OnEndEdit;
            m_inputField.onEndEdit.AddListener(m_endEditHandler);

            m_changedHandler = OnParameterChanged;
            m_parameter.hasChanged += m_changedHandler;
        }

        private void OnEndEdit(string text)
        {
            m_parameter.setValue(m_inputField.text);
        }

        private void OnParameterChanged(object sender, string value)
        {
            m_inputField.SetTextWithoutNotify(value ?? string.Empty);
        }

        protected override void OnDestroy()
        {
            if (m_inputField != null && m_endEditHandler != null)
                m_inputField.onEndEdit.RemoveListener(m_endEditHandler);
            if (m_parameter != null && m_changedHandler != null)
                m_parameter.hasChanged -= m_changedHandler;
            base.OnDestroy();
        }
    }
}
