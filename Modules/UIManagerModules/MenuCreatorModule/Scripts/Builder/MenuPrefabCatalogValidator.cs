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

//! @file "MenuPrefabCatalogValidator.cs"
//! @brief Editor check of the MenuPrefabCatalog assets.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace tracer
{
    //! Editor check of all MenuPrefabCatalog assets: prefab without MenuElementView,
    //! missing prefabs, duplicate keys and empty references in the views.
    public static class MenuPrefabCatalogValidator
    {
        // fully qualified: tracer.MenuItem would hide UnityEditor.MenuItem
        [UnityEditor.MenuItem("TRACER/Validate Menu Prefab Catalog")]
        public static void Validate()
        {
            string[] guids = AssetDatabase.FindAssets("t:MenuPrefabCatalog");
            if (guids.Length == 0)
            {
                Helpers.Log("Validate Menu Prefab Catalog: no catalog asset found.", Helpers.logMsgType.WARNING);
                return;
            }

            int problems = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                MenuPrefabCatalog catalog = AssetDatabase.LoadAssetAtPath<MenuPrefabCatalog>(path);
                if (catalog != null)
                    problems += ValidateCatalog(catalog, path);
            }

            if (problems == 0)
                Helpers.Log("Validate Menu Prefab Catalog: no problems found.");
            else
                Helpers.Log("Validate Menu Prefab Catalog: " + problems + " problem(s) found.", Helpers.logMsgType.WARNING);
        }

        private static int ValidateCatalog(MenuPrefabCatalog catalog, string path)
        {
            int problems = 0;
            HashSet<MenuElementPrefabKey> keys = new HashSet<MenuElementPrefabKey>();

            foreach (MenuPrefabCatalog.Entry entry in catalog.Entries)
            {
                if (!keys.Add(entry.key))
                {
                    Report(path, "duplicate key " + entry.key);
                    problems++;
                }

                if (entry.prefab == null)
                {
                    Report(path, "no prefab for key " + entry.key);
                    problems++;
                    continue;
                }

                MenuElementView view = entry.prefab.GetComponent<MenuElementView>();
                if (view == null)
                {
                    Report(path, "prefab '" + entry.prefab.name + "' (key " + entry.key + ") has no MenuElementView on its root");
                    problems++;
                    continue;
                }

                problems += ValidateReferences(view, path, entry.key);
            }
            return problems;
        }

        private static int ValidateReferences(MenuElementView view, string path, MenuElementPrefabKey key)
        {
            int problems = 0;
            SerializedObject serializedView = new SerializedObject(view);
            SerializedProperty property = serializedView.GetIterator();
            bool enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (property.propertyPath == "m_Script")
                    continue;
                if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null)
                {
                    Report(path, "view " + view.GetType().Name + " on '" + view.gameObject.name + "' (key " + key + "): reference '" + property.displayName + "' is empty");
                    problems++;
                }
            }

            // the field template of a VectorInputView must not be part of the same prefab
            SerializedProperty fieldPrefab = serializedView.FindProperty("m_fieldPrefab");
            if (fieldPrefab != null && fieldPrefab.objectReferenceValue is Component fieldComponent
                && fieldComponent.GetComponentInParent<VectorInputView>() != null)
            {
                Report(path, "view " + view.GetType().Name + " on '" + view.gameObject.name + "' (key " + key + "): the field prefab is part of the same prefab");
                problems++;
            }
            return problems;
        }

        private static void Report(string catalogPath, string message)
        {
            Helpers.Log("Menu Prefab Catalog (" + catalogPath + "): " + message, Helpers.logMsgType.WARNING);
        }
    }
}
#endif
