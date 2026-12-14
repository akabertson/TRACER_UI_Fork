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

//! @file "SafeAreaFitter.cs"
//! @brief Fits a RectTransform to the safe area of the screen, replacing the name check in the UIManager.
//! @author Thomas Krüger
//! @version 0
//! @date 14.12.2026

using UnityEngine;

namespace tracer
{
    //!
    //! Sits on a RectTransform that shall follow the safe area of the screen. Sets the anchors
    //! (normalized to the screen size) and zeroes the offsets, so it does not depend on the
    //! canvas scale factor. The parent has to span the whole canvas.
    //!
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        [SerializeField] private bool m_left = true;
        [SerializeField] private bool m_right = true;
        [SerializeField] private bool m_top = false;
        [SerializeField] private bool m_bottom = false;

        private RectTransform m_rect;
        private Core m_core;
        private UIManager m_manager;
        private bool m_warned = false;

        private void OnEnable()
        {
            m_rect = GetComponent<RectTransform>();
            TrySubscribe();
            Apply();
        }

        private void Start()
        {
            // core or UIManager were not available in OnEnable
            if (m_core == null || m_manager == null)
            {
                if (!TrySubscribe() && !m_warned)
                {
                    m_warned = true;
                    Helpers.Log("SafeAreaFitter on '" + name + "': UIManager not found. The safe area is applied once only.", Helpers.logMsgType.WARNING);
                }
                Apply();
            }
        }

        private void OnDisable()
        {
            if (m_core != null)
                m_core.orientationChangedEvent -= OnChanged;
            if (m_manager != null)
                m_manager.uiScaleFactorChanged -= OnScaleChanged;
            m_core = null;
            m_manager = null;
        }

        //!
        //! @return True if core and UIManager are subscribed.
        //!
        private bool TrySubscribe()
        {
            if (m_core == null)
            {
                m_core = CanvasScaleFitter.FindCore();
                if (m_core != null)
                    m_core.orientationChangedEvent += OnChanged;
            }

            if (m_core != null && m_manager == null)
            {
                m_manager = m_core.getManager<UIManager>();
                if (m_manager != null)
                    m_manager.uiScaleFactorChanged += OnScaleChanged;
            }

            return m_core != null && m_manager != null;
        }

        private void OnChanged(object sender, float e)
        {
            Apply();
        }

        private void OnScaleChanged(object sender, float e)
        {
            Apply();
        }

        private void Apply()
        {
            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            Rect safe = Screen.safeArea;
            float width = Screen.width;
            float height = Screen.height;

            m_rect.anchorMin = new Vector2(m_left ? safe.xMin / width : 0f, m_bottom ? safe.yMin / height : 0f);
            m_rect.anchorMax = new Vector2(m_right ? safe.xMax / width : 1f, m_top ? safe.yMax / height : 1f);
            m_rect.offsetMin = Vector2.zero;
            m_rect.offsetMax = Vector2.zero;
        }
    }
}
