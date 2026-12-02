using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //! Sits on the MenuCanvas prefab and replaces the lookups by name
    //! (Find("Panel"), FindDeepChild("Text"), FindDeepChild("Button")).
    public class MenuCanvasView : MonoBehaviour
    {
        [SerializeField] private GameObject m_contentRoot;   // formerly "Panel"
        [SerializeField] private ScrollRect m_scrollRect;    // on "Panel"
        [SerializeField] private TMP_Text   m_title;         // formerly FindDeepChild("Text")
        [SerializeField] private Button     m_closeButton;   // formerly FindDeepChild("Button")

        public GameObject ContentRoot => m_contentRoot;
        public ScrollRect ScrollRect  => m_scrollRect;
        public TMP_Text   Title       => m_title;
        public Button     CloseButton => m_closeButton;
    }
}
