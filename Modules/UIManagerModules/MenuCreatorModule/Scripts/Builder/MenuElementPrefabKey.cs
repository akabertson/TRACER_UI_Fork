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

//! @file "MenuElementPrefabKey.cs"
//! @brief Key of the MenuPrefabCatalog (item type, parameter type, variant).
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using UnityEngine;

namespace tracer
{
    //! Key of the MenuPrefabCatalog: item type, parameter type (only for
    //! PARAMETER items, otherwise NONE) and variant.
    [Serializable]
    public struct MenuElementPrefabKey : IEquatable<MenuElementPrefabKey>
    {
        [SerializeField] private MenuItem.IType m_type;
        [SerializeField] private AbstractParameter.ParameterType m_parameterType;
        [SerializeField] private MenuElementVariant m_variant;

        public MenuItem.IType Type => m_type;
        public AbstractParameter.ParameterType ParameterType => m_parameterType;
        public MenuElementVariant Variant => m_variant;

        public MenuElementPrefabKey(MenuItem.IType type, AbstractParameter.ParameterType parameterType, MenuElementVariant variant)
        {
            m_type = type;
            m_parameterType = parameterType;
            m_variant = variant;
        }

        //! Creates the key of a menu item.
        public static MenuElementPrefabKey FromItem(MenuItem item)
        {
            AbstractParameter.ParameterType parameterType = AbstractParameter.ParameterType.NONE;
            if (item.Type == MenuItem.IType.PARAMETER && item.Parameter != null)
                parameterType = item.Parameter.tracerType;

            // exactly the same check as the old code (the subclass RPCParameter is NOT detected)
            MenuElementVariant variant = MenuElementVariant.Default;
            if (item.Parameter != null && item.Parameter.GetType() == typeof(RPCParameter<int>))
                variant = MenuElementVariant.RpcButton;

            return new MenuElementPrefabKey(item.Type, parameterType, variant);
        }

        public bool Equals(MenuElementPrefabKey other)
        {
            return m_type == other.m_type && m_parameterType == other.m_parameterType && m_variant == other.m_variant;
        }

        public override bool Equals(object obj)
        {
            return obj is MenuElementPrefabKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            return ((int)m_type * 397 ^ (int)m_parameterType) * 397 ^ (int)m_variant;
        }

        public override string ToString()
        {
            return m_type + "/" + m_parameterType + "/" + m_variant;
        }
    }
}
