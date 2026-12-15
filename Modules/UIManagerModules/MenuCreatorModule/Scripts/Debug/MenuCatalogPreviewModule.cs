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

//! @file "MenuCatalogPreviewModule.cs"
//! @brief Debug module showing a test menu with one example of every MenuPrefabCatalog entry.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Debug module (editor and development builds only). Adds the toolbar button
    //! "UI-Test". A click shows a control menu in the region Bottom (see MenuRegionTestController).
    //! One of its buttons opens a generated menu in Main that contains one example of every
    //! entry of the MenuPrefabCatalog and of every known key that is missing in the catalog
    //! (those use the old way).
    //!
    public class MenuCatalogPreviewModule : UIManagerModule
    {
        //!
        //! Text shown for an entry without prefab or without example data.
        //!
        private const string c_noExample = "kein Prefab / kein Beispiel";

        //!
        //! All keys the preview knows example data for.
        //!
        private static readonly MenuElementPrefabKey[] s_knownKeys = CreateKnownKeys();

        //!
        //! The toolbar button opening the preview.
        //!
        private MenuButton m_previewButton;

        //!
        //! The prefab catalog (null if not found).
        //!
        private MenuPrefabCatalog m_catalog;

        //!
        //! The currently shown control menu (null if none was shown yet).
        //!
        private MenuTree m_controlMenu;

        //!
        //! Opens and closes the placeholder menus of the control menu.
        //!
        private MenuRegionTestController m_testController;

        //!
        //! True while the control menu is shown.
        //!
        private bool m_isOpen = false;

        //!
        //! Constructor
        //! @param name Name of this module
        //! @param manager Reference to the manager of this module
        //!
        public MenuCatalogPreviewModule(string name, Manager manager) : base(name, manager)
        {
            // only for the editor and development builds
            load = Application.isEditor || Debug.isDebugBuild;
        }

        //!
        //! Start Function
        //!
        protected override void Start(object sender, EventArgs e)
        {
            base.Start(sender, e);

            // same catalog as the MenuCreatorModule uses
            m_catalog = Resources.Load<MenuPrefabCatalog>("MenuCreator/DefaultMenuPrefabCatalog");

            m_testController = new MenuRegionTestController(manager, BuildPreviewMenu);

            m_previewButton = new MenuButton("UI-Test", TogglePreview);
            manager.addButton(m_previewButton);

            // the button must not stay highlighted if the preview is closed by something else
            manager.menuClosed += OnMenuClosed;
        }

        //!
        //! Function called before Unity destroys the TRACER core.
        //! Is also called for modules that are not loaded, so the button may not exist.
        //!
        public override void Dispose()
        {
            base.Dispose();
            if (m_previewButton != null)
            {
                manager.menuClosed -= OnMenuClosed;
                m_testController.Dispose();
                m_testController = null;

                // the button is not removed from the manager: Dispose runs while the core is
                // destroyed, the toolbar is already gone and would be rebuilt on a destroyed canvas
                m_previewButton = null;
            }
        }

        //!
        //! Closes the control menu if it is shown, otherwise shows it (region Bottom).
        //!
        private void TogglePreview()
        {
            if (m_isOpen)
            {
                // closing resets the state and the button highlight (see OnMenuClosed)
                manager.hideMenu(m_controlMenu);
                return;
            }

            // the control menu is NOT added to the menu selector (no manager.addMenu)
            m_controlMenu = m_testController.BuildControlMenu();
            manager.showMenu(m_controlMenu);

            m_isOpen = m_controlMenu.visible;
            SetButtonHighlighted(m_isOpen);
        }

        //!
        //! Called after any menu was closed. Only the closing of the control menu resets the state.
        //!
        private void OnMenuClosed(object sender, MenuTree menu)
        {
            if (m_isOpen && menu == m_controlMenu)
                OnPreviewClosed();
        }

        //!
        //! Resets the state and the highlight of the toolbar button.
        //!
        private void OnPreviewClosed()
        {
            m_isOpen = false;
            SetButtonHighlighted(false);
        }

        //!
        //! Sets the highlight flag and the color of the toolbar button.
        //!
        private void SetButtonHighlighted(bool highlighted)
        {
            if (m_previewButton == null)
                return;
            m_previewButton.isHighlighted = highlighted;
            m_previewButton.showHighlighted(highlighted);
        }

        //!
        //! Builds a new preview menu. Parameters are created anew on every call.
        //!
        private MenuTree BuildPreviewMenu()
        {
            MenuTree tree = new MenuTree();
            tree.caption = "Catalog Preview";
            tree.key = "uitest.catalog";
            tree.scrollable = true;

            tree.Begin(MenuItem.IType.VSPLIT);

            if (m_catalog == null)
            {
                tree.Add("Kein Katalog gefunden");
                tree.End();
                return tree;
            }

            HashSet<MenuElementPrefabKey> catalogKeys = new HashSet<MenuElementPrefabKey>();

            tree.Add("Im Katalog", true);
            foreach (MenuPrefabCatalog.Entry entry in m_catalog.Entries)
            {
                catalogKeys.Add(entry.key);
                AddKeyBlock(tree, entry.key, entry.prefab != null);
            }

            tree.Add("Nicht im Katalog (Legacy)", true);
            foreach (MenuElementPrefabKey key in s_knownKeys)
            {
                if (!catalogKeys.Contains(key))
                    AddKeyBlock(tree, key, true);
            }

            tree.End();
            return tree;
        }

        //!
        //! Adds a section title with the key and the example element for it.
        //!
        private void AddKeyBlock(MenuTree tree, MenuElementPrefabKey key, bool hasPrefab)
        {
            tree.Add(key.ToString(), true);

            if (!hasPrefab || !AddExample(tree, key))
                tree.Add(c_noExample);
        }

        //!
        //! Adds example data for a key. Test helper, so a switch is fine here.
        //! @return False if there is no example for the key.
        //!
        private bool AddExample(MenuTree tree, MenuElementPrefabKey key)
        {
            switch (key.Type)
            {
                case MenuItem.IType.TEXT:
                    tree.Add("Beispieltext");
                    return true;
                case MenuItem.IType.TEXTSECTION:
                    tree.Add("Beispiel-Abschnitt", true);
                    return true;
                case MenuItem.IType.TEXTBOX:
                    tree.Add(MenuItem.IType.TEXTBOX, new ClassParameter<string>("Zeile 1\nZeile 2\nZeile 3\nZeile 4\nZeile 5\nZeile 6\nZeile 7\nZeile 8", "TextBox"));
                    return true;
                case MenuItem.IType.IMAGE:
                    tree.Add(MenuItem.IType.IMAGE, null, DynamicImageGenerator.GenerateAbstractLandscape32x32());
                    return true;
                case MenuItem.IType.SPACE:
                    tree.Add(MenuItem.IType.SPACE);
                    return true;
                case MenuItem.IType.HSPLIT:
                    {
                        ClassParameter<string> counter = new ClassParameter<string>("HSPLIT: 0 clicks", "HSplitCounter");
                        int clicks = 0;
                        tree.Begin(MenuItem.IType.HSPLIT, MenuItem.GenericActionEnum.ONCLICK, () => counter.setValue("HSPLIT (Links): " + (++clicks) + " clicks"));
                        tree.Add(MenuItem.IType.TEXT, counter);
                        tree.Add("Rechts");
                        tree.End();
                    }
                    return true;
                case MenuItem.IType.VSPLIT:
                    tree.Begin(MenuItem.IType.VSPLIT);
                    tree.Add("Oben");
                    tree.Add("Unten");
                    tree.End();
                    return true;
                case MenuItem.IType.PARAMETER:
                    ClassParameter<string> counterText;
                    AbstractParameter parameter = CreateExampleParameter(key, out counterText);
                    if (parameter == null)
                        return false;
                    // parameters are shown as [label, element], clickable ones as [click counter, element]
                    tree.Begin(MenuItem.IType.HSPLIT);
                    if (counterText != null)
                        tree.Add(MenuItem.IType.TEXT, counterText);
                    else
                        tree.Add(parameter.name);
                    tree.Add(parameter);
                    tree.End();
                    return true;
            }
            return false;
        }

        //!
        //! Creates a new example parameter (without parent) for a PARAMETER key.
        //! The name of a parameter is read only, so the click counter of clickable
        //! parameters is a separate text parameter.
        //! @param counterText The text parameter showing the click counter, null if the parameter is not clickable.
        //! @return The parameter or null if the key is unknown.
        //!
        private AbstractParameter CreateExampleParameter(MenuElementPrefabKey key, out ClassParameter<string> counterText)
        {
            counterText = null;

            if (key.Variant == MenuElementVariant.RpcButton)
            {
                if (key.ParameterType != AbstractParameter.ParameterType.INT)
                    return null;

                ClassParameter<string> rpcCounter = new ClassParameter<string>("RPC: 0 clicks", "RpcCounter");
                int rpcClicks = 0;
                RPCParameter<int> rpcParameter = new RPCParameter<int>(7, "RPC", null);
                rpcParameter.setCall(v => rpcCounter.setValue("RPC: " + (++rpcClicks) + " clicks (value " + v + ")"));
                counterText = rpcCounter;
                return rpcParameter;
            }

            switch (key.ParameterType)
            {
                case AbstractParameter.ParameterType.ACTION:
                    {
                        ClassParameter<string> actionCounter = new ClassParameter<string>("Button: 0 clicks", "ButtonCounter");
                        int actionClicks = 0;
                        counterText = actionCounter;
                        return new ClassParameter<Action>(() => actionCounter.setValue("Button: " + (++actionClicks) + " clicks"), "Button");
                    }
                case AbstractParameter.ParameterType.BOOL:
                    return new Parameter<bool>(true, "Bool");
                case AbstractParameter.ParameterType.INT:
                    return new Parameter<int>(42, "Int");
                case AbstractParameter.ParameterType.FLOAT:
                    return new Parameter<float>(1.5f, "Float");
                case AbstractParameter.ParameterType.VECTOR2:
                    return new Parameter<Vector2>(new Vector2(1f, 2f), "Vector2");
                case AbstractParameter.ParameterType.VECTOR3:
                    return new Parameter<Vector3>(new Vector3(1f, 2f, 3f), "Vector3");
                case AbstractParameter.ParameterType.VECTOR4:
                    return new Parameter<Vector4>(new Vector4(1f, 2f, 3f, 4f), "Vector4");
                case AbstractParameter.ParameterType.QUATERNION:
                    return new Parameter<Quaternion>(Quaternion.identity, "Quaternion");
                case AbstractParameter.ParameterType.COLOR:
                    return new Parameter<Color>(Color.red, "Color");
                case AbstractParameter.ParameterType.STRING:
                    return new ClassParameter<string>("Text", "String");
                case AbstractParameter.ParameterType.LIST:
                    return new ListParameter(new List<AbstractParameter>
                    {
                        new Parameter<int>(0, "Option 0"),
                        new Parameter<int>(1, "Option 1"),
                        new Parameter<int>(2, "Option 2")
                    }, "List");
            }
            return null;
        }

        //!
        //! Creates the list of all keys the preview knows example data for.
        //!
        private static MenuElementPrefabKey[] CreateKnownKeys()
        {
            MenuElementVariant def = MenuElementVariant.Default;
            AbstractParameter.ParameterType none = AbstractParameter.ParameterType.NONE;

            List<MenuElementPrefabKey> keys = new List<MenuElementPrefabKey>
            {
                new MenuElementPrefabKey(MenuItem.IType.TEXT, none, def),
                new MenuElementPrefabKey(MenuItem.IType.TEXTSECTION, none, def),
                new MenuElementPrefabKey(MenuItem.IType.TEXTBOX, none, def),
                new MenuElementPrefabKey(MenuItem.IType.IMAGE, none, def),
                new MenuElementPrefabKey(MenuItem.IType.SPACE, none, def),
                new MenuElementPrefabKey(MenuItem.IType.HSPLIT, none, def),
                new MenuElementPrefabKey(MenuItem.IType.VSPLIT, none, def)
            };

            AbstractParameter.ParameterType[] parameterTypes =
            {
                AbstractParameter.ParameterType.ACTION,
                AbstractParameter.ParameterType.BOOL,
                AbstractParameter.ParameterType.INT,
                AbstractParameter.ParameterType.FLOAT,
                AbstractParameter.ParameterType.VECTOR2,
                AbstractParameter.ParameterType.VECTOR3,
                AbstractParameter.ParameterType.VECTOR4,
                AbstractParameter.ParameterType.QUATERNION,
                AbstractParameter.ParameterType.COLOR,
                AbstractParameter.ParameterType.STRING,
                AbstractParameter.ParameterType.LIST
            };
            foreach (AbstractParameter.ParameterType parameterType in parameterTypes)
                keys.Add(new MenuElementPrefabKey(MenuItem.IType.PARAMETER, parameterType, def));

            keys.Add(new MenuElementPrefabKey(MenuItem.IType.PARAMETER, AbstractParameter.ParameterType.INT, MenuElementVariant.RpcButton));

            return keys.ToArray();
        }
    }
}
