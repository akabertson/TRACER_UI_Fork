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
