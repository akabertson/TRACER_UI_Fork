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

//! @file "DropdownView.cs"
//! @brief View binding a list parameter to a dropdown.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace tracer
{
    //! View for PARAMETER items of type LIST (ListParameter).
    //! Options = names of the parameters in the list. Value <-> select().
    public class DropdownView : MenuElementView
    {
        [SerializeField] private TMP_Dropdown m_dropdown;

        private ListParameter m_parameter;
        private EventHandler<int> m_changedHandler;
        private UnityAction<int> m_dropdownHandler;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_dropdown == null)
            {
                Helpers.Log("DropdownView on '" + name + "' has no dropdown reference.", Helpers.logMsgType.WARNING);
                return;
            }

            m_parameter = item.Parameter as ListParameter;
            if (m_parameter == null)
            {
                Helpers.Log("DropdownView on '" + name + "' needs a ListParameter.", Helpers.logMsgType.WARNING);
                return;
            }

            List<string> names = new List<string>();
            foreach (AbstractParameter parameter in m_parameter.parameterList)
                names.Add(parameter.name);

            m_dropdown.AddOptions(names);
            m_dropdown.SetValueWithoutNotify(m_parameter.value);

            m_dropdownHandler = OnDropdownChanged;
            m_dropdown.onValueChanged.AddListener(m_dropdownHandler);

            m_changedHandler = OnParameterChanged;
            m_parameter.hasChanged += m_changedHandler;
        }

        private void OnDropdownChanged(int index)
        {
            m_parameter.select(index);
        }

        private void OnParameterChanged(object sender, int value)
        {
            m_dropdown.SetValueWithoutNotify(value);
        }

        protected override void OnDestroy()
        {
            if (m_dropdown != null && m_dropdownHandler != null)
                m_dropdown.onValueChanged.RemoveListener(m_dropdownHandler);
            if (m_parameter != null && m_changedHandler != null)
                m_parameter.hasChanged -= m_changedHandler;
            base.OnDestroy();
        }
    }
}
