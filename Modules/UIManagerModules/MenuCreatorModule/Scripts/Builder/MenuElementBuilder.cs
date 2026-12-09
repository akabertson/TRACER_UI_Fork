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

//! @file "MenuElementBuilder.cs"
//! @brief Decides per menu element between catalog prefab and the old way.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //! Decides per menu element: prefab with view from the catalog, or the old
    //! switch (LegacyElementBuilder). Also applies the two old parent layout
    //! rules after EVERY built element, whichever way it was built.
    public class MenuElementBuilder
    {
        private readonly MenuPrefabCatalog m_catalog;
        private readonly MenuViewDependencies m_dependencies;
        private readonly LegacyElementBuilder m_legacy;
        private readonly List<GameObject> m_uiElements;
        private readonly HashSet<MenuElementPrefabKey> m_warnedKeys = new HashSet<MenuElementPrefabKey>();

        private DynamicParameterObject m_dynPo = null;

        //! @param manager The UI manager.
        //! @param catalog The prefab catalog. May be null: then everything uses the old way.
        //! @param uiElements The list of all UI elements of the current menu.
        public MenuElementBuilder(UIManager manager, MenuPrefabCatalog catalog, List<GameObject> uiElements)
        {
            m_catalog = catalog;
            m_uiElements = uiElements;
            m_dependencies = new MenuViewDependencies(manager);
            m_legacy = new LegacyElementBuilder(manager, this, uiElements);
        }

        //! Sets the dynamic parameter object of the menu that is built next.
        public void SetDynamicParameterObject(DynamicParameterObject dynPo)
        {
            m_dynPo = dynPo;
            m_legacy.SetDynamicParameterObject(dynPo);
        }

        //! Clears the parameter mapping of the old way.
        public void Clear()
        {
            m_legacy.Clear();
        }

        //! Builds the UI element of an item (and recursively its children).
        //! @return The created GameObjects, the first one is the element itself.
        public List<GameObject> Build(MenuItem item, GameObject parentObject)
        {
            List<GameObject> newObjects = null;

            if (m_catalog != null && !m_catalog.forceLegacy)
            {
                MenuElementPrefabKey key = MenuElementPrefabKey.FromItem(item);
                if (m_catalog.TryGetPrefab(key, out GameObject prefab))
                    newObjects = BuildFromPrefab(item, parentObject, key, prefab);
            }

            if (newObjects == null)
                newObjects = m_legacy.Build(item, parentObject);

            ApplyLegacyParentLayoutRules(parentObject.transform, item);
            return newObjects;
        }

        //! Returns null if the prefab cannot be used (the caller then falls back to the old way).
        private List<GameObject> BuildFromPrefab(MenuItem item, GameObject parentObject, MenuElementPrefabKey key, GameObject prefab)
        {
            // checked on the prefab asset, so nothing has to be instantiated and destroyed again
            if (prefab.GetComponent<MenuElementView>() == null)
            {
                if (m_warnedKeys.Add(key))
                    Helpers.Log("Prefab '" + prefab.name + "' for " + key + " has no MenuElementView. Using the old way.", Helpers.logMsgType.WARNING);
                return null;
            }

            GameObject go = GameObject.Instantiate(prefab, parentObject.transform);
            MenuElementView view = go.GetComponent<MenuElementView>();
            view.Bind(item, m_dependencies);

            // register the parameter like the old way; updates are done by the views themselves
            if (item.Parameter != null && item.Parameter._parent == null && m_dynPo != null)
                m_dynPo.AddParameter(item.Parameter);

            foreach (MenuItem child in item.Children)
                m_uiElements.AddRange(Build(child, view.ChildRoot.gameObject));

            return new List<GameObject>(4) { go };
        }

        //! The two parent layout rules of the old code, applied after a child was built.
        private static void ApplyLegacyParentLayoutRules(Transform parent, MenuItem child)
        {
            HorizontalLayoutGroup hlGroup = parent.GetComponent<HorizontalLayoutGroup>();
            if (hlGroup == null)
                return;

            // TEXT: prevent wrong scaling if two or more textfields are present
            if (child.Type == MenuItem.IType.TEXT)
            {
                if (parent.childCount > 1 && parent.GetChild(0).GetComponent<TextMeshProUGUI>() != null)
                    hlGroup.childControlWidth = true;
            }

            // RPC-INT
            if (MenuElementPrefabKey.FromItem(child).Variant == MenuElementVariant.RpcButton)
            {
                hlGroup.childForceExpandWidth = true;
                hlGroup.childControlWidth = true;
            }
        }
    }
}
