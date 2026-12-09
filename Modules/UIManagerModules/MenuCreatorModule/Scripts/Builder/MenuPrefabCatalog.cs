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

//! @file "MenuPrefabCatalog.cs"
//! @brief ScriptableObject assigning prefabs to menu element keys.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //! Assigns a prefab (with a MenuElementView) to a menu element key.
    //! Elements without an entry are built by the old way (LegacyElementBuilder).
    [CreateAssetMenu(fileName = "DefaultMenuPrefabCatalog", menuName = "TRACER/Create menu prefab catalog", order = 2)]
    public class MenuPrefabCatalog : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public MenuElementPrefabKey key;
            public GameObject prefab;
        }

        [SerializeField] private List<Entry> m_entries = new List<Entry>();
        //! If set, every element is built by the old way. For comparing and as emergency brake.
        [SerializeField] private bool m_forceLegacy = false;

        public bool forceLegacy => m_forceLegacy;
        public IReadOnlyList<Entry> Entries => m_entries;

        //! Looks up the prefab of a key. False if there is no entry or its prefab is missing.
        public bool TryGetPrefab(MenuElementPrefabKey key, out GameObject prefab)
        {
            for (int i = 0; i < m_entries.Count; i++)
            {
                if (m_entries[i].key.Equals(key))
                {
                    prefab = m_entries[i].prefab;
                    return prefab != null;
                }
            }
            prefab = null;
            return false;
        }
    }
}
