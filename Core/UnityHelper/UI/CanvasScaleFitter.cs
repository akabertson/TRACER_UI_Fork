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

//! @file "CanvasScaleFitter.cs"
//! @brief Lets a canvas follow the uiScale setting, replacing the name check in the UIManager.
//! @author Thomas Krüger
//! @version 0
//! @date 14.12.2026

using System;
using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //!
    //! Sits on a canvas that follows the uiScale setting (and the screen orientation).
    //! Only works with CanvasScaler.ScaleMode.ConstantPixelSize.
    //! Canvases without this component are not scaled by the UIManager.
    //!
    [RequireComponent(typeof(CanvasScaler))]
    public class CanvasScaleFitter : MonoBehaviour
    {
        [SerializeField] private bool m_applyUiScale = true;

        private static Core s_core;

        private CanvasScaler m_scaler;
        private UIManager m_manager;
        private bool m_modeWarned = false;
        private bool m_managerWarned = false;

        //!
        //! Finds the TRACER core (cached). Also used by the SafeAreaFitter.
        //! @return The core or null if there is none (yet).
        //!
        internal static Core FindCore()
        {
            if (s_core == null)
                s_core = FindAnyObjectByType<Core>();
            return s_core;
        }

        private void OnEnable()
        {
            m_scaler = GetComponent<CanvasScaler>();
            if (m_applyUiScale)
                TrySubscribe();
        }

        private void Start()
        {
            // the UIManager was not available in OnEnable
            if (m_applyUiScale && m_manager == null && !TrySubscribe() && !m_managerWarned)
            {
                m_managerWarned = true;
                Helpers.Log("CanvasScaleFitter on '" + name + "': UIManager not found. The canvas is not scaled.", Helpers.logMsgType.WARNING);
            }
        }

        private void OnDisable()
        {
            if (m_manager != null)
                m_manager.uiScaleFactorChanged -= OnUiScaleFactorChanged;
            m_manager = null;
        }

        private bool TrySubscribe()
        {
            Core core = FindCore();
            if (core == null)
                return false;

            m_manager = core.getManager<UIManager>();
            if (m_manager == null)
                return false;

            m_manager.uiScaleFactorChanged += OnUiScaleFactorChanged;
            Apply(m_manager.uiScaleFactor);
            return true;
        }

        private void OnUiScaleFactorChanged(object sender, float factor)
        {
            Apply(factor);
        }

        private void Apply(float factor)
        {
            if (m_scaler.uiScaleMode != CanvasScaler.ScaleMode.ConstantPixelSize)
            {
                if (!m_modeWarned)
                {
                    m_modeWarned = true;
                    Helpers.Log("CanvasScaleFitter on '" + name + "' needs CanvasScaler.ScaleMode.ConstantPixelSize. The canvas is not scaled.", Helpers.logMsgType.WARNING);
                }
                return;
            }
            m_scaler.scaleFactor = factor;
        }
    }
}
