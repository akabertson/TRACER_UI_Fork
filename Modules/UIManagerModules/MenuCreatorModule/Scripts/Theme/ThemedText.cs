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
