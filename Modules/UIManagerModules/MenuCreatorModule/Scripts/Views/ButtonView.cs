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
