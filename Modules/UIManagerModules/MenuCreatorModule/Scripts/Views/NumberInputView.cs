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

//! @file "NumberInputView.cs"
//! @brief View binding an int or float parameter to a number input field.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace tracer
{
    //! View for PARAMETER items of type INT (Parameter<int>) and FLOAT (Parameter<float>).
    //! Known quirk kept on purpose: float.Parse without culture, so the decimal
    //! separator of the system language is expected.
    public class NumberInputView : MenuElementView
    {
        [SerializeField] private TMP_InputField m_inputField;
        [SerializeField] private NumberInputFieldUpdate m_dragUpdate;

        private Parameter<int> m_intParameter;
        private Parameter<float> m_floatParameter;
        private EventHandler<int> m_intChangedHandler;
        private EventHandler<float> m_floatChangedHandler;
        private UnityAction<string> m_endEditHandler;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_inputField == null)
            {
                Helpers.Log("NumberInputView on '" + name + "' has no input field reference.", Helpers.logMsgType.WARNING);
                return;
            }

            switch (item.Parameter.tracerType)
            {
                case AbstractParameter.ParameterType.INT:
                    m_intParameter = item.Parameter as Parameter<int>;
                    break;
                case AbstractParameter.ParameterType.FLOAT:
                    m_floatParameter = item.Parameter as Parameter<float>;
                    break;
            }

            if (m_intParameter == null && m_floatParameter == null)
            {
                Helpers.Log("NumberInputView on '" + name + "' needs a Parameter<int> or Parameter<float>.", Helpers.logMsgType.WARNING);
                return;
            }

            if (m_intParameter != null)
            {
                m_inputField.SetTextWithoutNotify(m_intParameter.value.ToString());

                if (m_dragUpdate != null)
                    m_dragUpdate.m_int = true;
                else
                    Helpers.Log("NumberInputView on '" + name + "' has no NumberInputFieldUpdate reference. Dragging will produce float values.", Helpers.logMsgType.WARNING);

                m_endEditHandler = OnEndEditInt;
                m_intChangedHandler = OnIntChanged;
                m_intParameter.hasChanged += m_intChangedHandler;
            }
            else
            {
                m_inputField.SetTextWithoutNotify(m_floatParameter.value.ToString());

                m_endEditHandler = OnEndEditFloat;
                m_floatChangedHandler = OnFloatChanged;
                m_floatParameter.hasChanged += m_floatChangedHandler;
            }

            m_inputField.onEndEdit.AddListener(m_endEditHandler);
            m_inputField.caretPosition = m_inputField.text.Length;
        }

        private void OnEndEditInt(string text)
        {
            m_intParameter.setValue(Mathf.RoundToInt(float.Parse(m_inputField.text)));
            m_inputField.SetTextWithoutNotify(m_intParameter.value.ToString());
        }

        private void OnEndEditFloat(string text)
        {
            m_floatParameter.setValue(float.Parse(m_inputField.text));
        }

        private void OnIntChanged(object sender, int value)
        {
            m_inputField.SetTextWithoutNotify(value.ToString());
        }

        private void OnFloatChanged(object sender, float value)
        {
            m_inputField.SetTextWithoutNotify(value.ToString());
        }

        protected override void OnDestroy()
        {
            if (m_inputField != null && m_endEditHandler != null)
                m_inputField.onEndEdit.RemoveListener(m_endEditHandler);
            if (m_intParameter != null && m_intChangedHandler != null)
                m_intParameter.hasChanged -= m_intChangedHandler;
            if (m_floatParameter != null && m_floatChangedHandler != null)
                m_floatParameter.hasChanged -= m_floatChangedHandler;
            base.OnDestroy();
        }
    }
}
