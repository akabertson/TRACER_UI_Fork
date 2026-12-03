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
            return problems;
        }

        private static void Report(string catalogPath, string message)
        {
            Helpers.Log("Menu Prefab Catalog (" + catalogPath + "): " + message, Helpers.logMsgType.WARNING);
        }
    }
}
#endif
