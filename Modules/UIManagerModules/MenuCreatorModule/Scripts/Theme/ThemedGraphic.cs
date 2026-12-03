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
