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
