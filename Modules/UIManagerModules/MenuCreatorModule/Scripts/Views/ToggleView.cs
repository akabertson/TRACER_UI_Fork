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

//! @file "ToggleView.cs"
//! @brief View binding a bool parameter to a toggle.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace tracer
{
    //! View for PARAMETER items of type BOOL (Parameter<bool>).
    public class ToggleView : MenuElementView
    {
        [SerializeField] private Toggle m_toggle;

        private Parameter<bool> m_parameter;
        private EventHandler<bool> m_changedHandler;
        private UnityAction<bool> m_toggleHandler;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_toggle == null)
            {
                Helpers.Log("ToggleView on '" + name + "' has no toggle reference.", Helpers.logMsgType.WARNING);
                return;
            }

            m_parameter = item.Parameter as Parameter<bool>;
            if (m_parameter == null)
            {
                Helpers.Log("ToggleView on '" + name + "' needs a Parameter<bool>.", Helpers.logMsgType.WARNING);
                return;
            }

            m_toggle.SetIsOnWithoutNotify(m_parameter.value);

            m_toggleHandler = OnToggleChanged;
            m_toggle.onValueChanged.AddListener(m_toggleHandler);

            m_changedHandler = OnParameterChanged;
            m_parameter.hasChanged += m_changedHandler;
        }

        private void OnToggleChanged(bool isOn)
        {
            m_parameter.setValue(isOn);
        }

        private void OnParameterChanged(object sender, bool value)
        {
            m_toggle.SetIsOnWithoutNotify(value);
        }

        protected override void OnDestroy()
        {
            if (m_toggle != null && m_toggleHandler != null)
                m_toggle.onValueChanged.RemoveListener(m_toggleHandler);
            if (m_parameter != null && m_changedHandler != null)
                m_parameter.hasChanged -= m_changedHandler;
            base.OnDestroy();
        }
    }
}
