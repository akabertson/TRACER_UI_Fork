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

//! @file "MenuRegionTestController.cs"
//! @brief Debug controller opening and closing placeholder menus in the regions of the MenuShellCanvas.
//! @author Thomas Krüger
//! @version 0
//! @date 15.12.2026

using System;
using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Debug only. Builds a control menu for the region Bottom and manages the lifecycle of the
    //! placeholder menus it opens (Main, Left, Right, Top, Floating). The menus have no function,
    //! they only exist to test the layout of the shell visually.
    //!
    public class MenuRegionTestController
    {
        private static readonly string[] s_leftSections = { "Transform", "Material", "Physics" };
        private static readonly string[] s_rightSections = { "Light", "Animation", "Tags" };

        private readonly UIManager m_manager;
        private readonly Func<MenuTree> m_createCatalogMenu;
        private readonly HashSet<string> m_activeSections = new HashSet<string>();
        private readonly List<MenuTree> m_floatingMenus = new List<MenuTree>();

        private MenuShellView m_shellView;
        private MenuTree m_catalogMenu;
        private MenuTree m_main2Menu;
        private MenuTree m_leftMenu;
        private MenuTree m_rightMenu;
        private MenuTree m_topMenu;
        private MenuTree m_fixedFloatingMenu;
        private int m_fixedFloatingOpened = 0;
        private ClassParameter<string> m_filterStatus;
        private int m_floatingCounter = 0;

        //!
        //! @param manager The UI manager.
        //! @param createCatalogMenu Creates a new catalog preview menu (shown in Main).
        //!
        public MenuRegionTestController(UIManager manager, Func<MenuTree> createCatalogMenu)
        {
            m_manager = manager;
            m_createCatalogMenu = createCatalogMenu;

            foreach (string section in s_leftSections)
                m_activeSections.Add(section);
            foreach (string section in s_rightSections)
                m_activeSections.Add(section);

            m_manager.menuClosed += OnMenuClosed;
        }

        //!
        //! Unsubscribes from the UI manager. Does not close the menus.
        //!
        public void Dispose()
        {
            m_manager.menuClosed -= OnMenuClosed;
        }

        //!
        //! Builds a new control menu for the region Bottom (a row of buttons).
        //!
        public MenuTree BuildControlMenu()
        {
            MenuTree tree = new MenuTree();
            tree.caption = "Region Test";
            tree.key = "uitest.controls";
            tree.region = MenuRegion.Bottom;

            tree.Begin(MenuItem.IType.HSPLIT);
            tree.Add(new ClassParameter<Action>(ToggleCatalog, "Catalog (Main)"));
            tree.Add(new ClassParameter<Action>(ToggleMain2, "Test 2 (Main)"));
            tree.Add(new ClassParameter<Action>(ToggleSelection, "Selection (L/R)"));
            tree.Add(new ClassParameter<Action>(ToggleFilter, "Filter (Top)"));
            tree.Add(new ClassParameter<Action>(ToggleFixedFloating, "Floating (fixed)"));
            tree.Add(new ClassParameter<Action>(AddFloating, "New Floating"));
            tree.Add(new ClassParameter<Action>(CloseFloating, "Close Floating"));
            tree.Add(new ClassParameter<Action>(m_manager.resetWindowPositions, "Reset Positions"));
            tree.End();
            return tree;
        }

        //!
        //! Forgets floating menus that were closed (e.g. by their close button).
        //!
        private void OnMenuClosed(object sender, MenuTree menu)
        {
            m_floatingMenus.Remove(menu);
        }

        private void ToggleCatalog()
        {
            Toggle(ref m_catalogMenu, m_createCatalogMenu, MenuRegion.Main);
        }

        private void ToggleMain2()
        {
            Toggle(ref m_main2Menu, BuildMain2Menu, MenuRegion.Main);
        }

        private void ToggleSelection()
        {
            Toggle(ref m_leftMenu, BuildLeftMenu, MenuRegion.Left);
            Toggle(ref m_rightMenu, BuildRightMenu, MenuRegion.Right);
        }

        private void ToggleFilter()
        {
            Toggle(ref m_topMenu, BuildFilterMenu, MenuRegion.Top);
        }

        private void ToggleFixedFloating()
        {
            Toggle(ref m_fixedFloatingMenu, BuildFixedFloatingMenu, MenuRegion.Floating);
        }

        //!
        //! Builds the one floating menu that is opened and closed again by its button.
        //! It always has the same key, so its stored position is always the same.
        //!
        private MenuTree BuildFixedFloatingMenu()
        {
            MenuTree tree = new MenuTree();
            tree.caption = "Floating (fixed)";
            tree.key = "uitest.floating.fixed";
            tree.region = MenuRegion.Floating;

            tree.Begin(MenuItem.IType.VSPLIT);
            tree.Add("Always the same window.", true);
            tree.Add("Opened: " + (++m_fixedFloatingOpened) + " times");
            tree.End();
            return tree;
        }

        //!
        //! Opens a new floating menu with a counter button.
        //!
        private void AddFloating()
        {
            int number = ++m_floatingCounter;
            ClassParameter<string> counterText = new ClassParameter<string>("Count: 0", "FloatingCounter");
            int count = 0;

            MenuTree tree = new MenuTree();
            tree.caption = "Floating " + number;
            tree.key = "uitest.floating." + number;
            tree.region = MenuRegion.Floating;
            tree.Begin(MenuItem.IType.VSPLIT);
            tree.Add(MenuItem.IType.TEXT, counterText);
            tree.Add(new ClassParameter<Action>(() => counterText.setValue("Count: " + (++count)), "Count up"));
            tree.End();

            m_floatingMenus.Add(tree);
            m_manager.showMenu(tree);
        }

        //!
        //! Closes all floating menus (also the fixed one).
        //!
        private void CloseFloating()
        {
            foreach (MenuTree tree in new List<MenuTree>(m_floatingMenus))
                m_manager.hideMenu(tree);

            m_floatingMenus.Clear();
            m_floatingCounter = 0;

            if (m_fixedFloatingMenu != null && m_fixedFloatingMenu.visible)
                m_manager.hideMenu(m_fixedFloatingMenu);
        }

        //!
        //! Opens the menu, or closes it again. In a collapsible region an open menu is collapsed
        //! and expanded instead of closed.
        //!
        private void Toggle(ref MenuTree slot, Func<MenuTree> create, MenuRegion region)
        {
            MenuRegionView view = FindRegion(region);

            if (slot != null && slot.visible)
            {
                if (view != null && view.Collapsible)
                    view.ToggleCollapsed();
                else
                    m_manager.hideMenu(slot);
                return;
            }

            if (view != null && view.IsCollapsed)
                view.Expand();

            // menus are built anew on every call, parameters cannot be shared between menus
            slot = create();
            m_manager.showMenu(slot);
        }

        //!
        //! Test code only: the shell is found by type, the debug module has no access to the MenuCreatorModule.
        //!
        private MenuRegionView FindRegion(MenuRegion region)
        {
            if (m_shellView == null)
                m_shellView = UnityEngine.Object.FindAnyObjectByType<MenuShellView>();

            if (m_shellView != null && m_shellView.TryGetRegion(region, out MenuRegionView view))
                return view;
            return null;
        }

        //!
        //! Rebuilds the open left and right menus (after the filter changed).
        //!
        private void RefreshSelection()
        {
            RefreshMenu(ref m_leftMenu, BuildLeftMenu);
            RefreshMenu(ref m_rightMenu, BuildRightMenu);
        }

        private void RefreshMenu(ref MenuTree slot, Func<MenuTree> create)
        {
            if (slot == null || !slot.visible)
                return;

            m_manager.hideMenu(slot);
            slot = create();
            m_manager.showMenu(slot);
        }

        private MenuTree BuildMain2Menu()
        {
            MenuTree tree = new MenuTree();
            tree.caption = "Test Menu 2";
            tree.key = "uitest.main2";
            tree.region = MenuRegion.Main;

            ClassParameter<string> counterText = new ClassParameter<string>("Button: 0 clicks", "Main2Counter");
            int clicks = 0;

            tree.Begin(MenuItem.IType.VSPLIT);
            tree.Add("Second menu for the region Main.", true);
            tree.Add("Opening it replaces the menu that is open in Main.");
            tree.Begin(MenuItem.IType.HSPLIT);
            tree.Add(MenuItem.IType.TEXT, counterText);
            tree.Add(new ClassParameter<Action>(() => counterText.setValue("Button: " + (++clicks) + " clicks"), "Button"));
            tree.End();
            AddParameterRow(tree, new Parameter<float>(0.5f, "Float"));
            AddParameterRow(tree, new Parameter<bool>(true, "Bool"));
            tree.End();
            return tree;
        }

        private MenuTree BuildLeftMenu()
        {
            return BuildSelectionMenu("Selection (Left)", "uitest.left", MenuRegion.Left, s_leftSections);
        }

        private MenuTree BuildRightMenu()
        {
            return BuildSelectionMenu("Selection (Right)", "uitest.right", MenuRegion.Right, s_rightSections);
        }

        //!
        //! Builds a placeholder menu simulating the properties of a selected object.
        //! Only the sections that pass the filter are shown.
        //!
        private MenuTree BuildSelectionMenu(string caption, string key, MenuRegion region, string[] sections)
        {
            MenuTree tree = new MenuTree();
            tree.caption = caption;
            tree.key = key;
            tree.region = region;
            tree.scrollable = true;

            tree.Begin(MenuItem.IType.VSPLIT);
            tree.Add("Selected: Object_01 (placeholder)");

            bool any = false;
            foreach (string section in sections)
            {
                if (!m_activeSections.Contains(section))
                    continue;
                any = true;
                tree.Add(section, true);
                AddSectionContent(tree, section);
            }
            if (!any)
                tree.Add("All sections are filtered out.");

            tree.End();
            return tree;
        }

        private void AddSectionContent(MenuTree tree, string section)
        {
            switch (section)
            {
                case "Transform":
                    AddParameterRow(tree, new Parameter<Vector3>(new Vector3(1f, 2f, 3f), "Position"));
                    AddParameterRow(tree, new Parameter<Vector3>(Vector3.zero, "Rotation"));
                    AddParameterRow(tree, new Parameter<Vector3>(Vector3.one, "Scale"));
                    break;
                case "Material":
                    AddParameterRow(tree, new Parameter<Color>(Color.red, "Color"));
                    AddParameterRow(tree, new Parameter<float>(0.5f, "Roughness"));
                    break;
                case "Physics":
                    AddParameterRow(tree, new Parameter<bool>(true, "Gravity"));
                    AddParameterRow(tree, new Parameter<float>(1f, "Mass"));
                    break;
                case "Light":
                    AddParameterRow(tree, new Parameter<float>(1.5f, "Intensity"));
                    AddParameterRow(tree, new Parameter<Color>(Color.white, "Light color"));
                    break;
                case "Animation":
                    AddParameterRow(tree, new Parameter<bool>(false, "Loop"));
                    AddParameterRow(tree, new Parameter<int>(24, "Frames"));
                    break;
                case "Tags":
                    AddParameterRow(tree, new ClassParameter<string>("placeholder", "Tag"));
                    break;
            }
        }

        //!
        //! Adds a parameter as row [label, element].
        //!
        private static void AddParameterRow(MenuTree tree, AbstractParameter parameter)
        {
            tree.Begin(MenuItem.IType.HSPLIT);
            tree.Add(parameter.name);
            tree.Add(parameter);
            tree.End();
        }

        //!
        //! Builds the filter menu (Top): one button per section toggles it in the left and right menus.
        //!
        private MenuTree BuildFilterMenu()
        {
            MenuTree tree = new MenuTree();
            tree.caption = "Filter";
            tree.key = "uitest.filter";
            tree.region = MenuRegion.Top;

            m_filterStatus = new ClassParameter<string>(FilterStatusText(), "FilterStatus");

            tree.Begin(MenuItem.IType.HSPLIT);
            tree.Add(MenuItem.IType.TEXT, m_filterStatus);
            AddFilterButtons(tree, s_leftSections);
            AddFilterButtons(tree, s_rightSections);
            tree.End();
            return tree;
        }

        private void AddFilterButtons(MenuTree tree, string[] sections)
        {
            foreach (string section in sections)
            {
                string name = section;
                tree.Add(new ClassParameter<Action>(() => ToggleSection(name), name));
            }
        }

        private void ToggleSection(string section)
        {
            if (!m_activeSections.Remove(section))
                m_activeSections.Add(section);

            m_filterStatus.setValue(FilterStatusText());
            RefreshSelection();
        }

        private string FilterStatusText()
        {
            List<string> shown = new List<string>();
            foreach (string section in s_leftSections)
                if (m_activeSections.Contains(section))
                    shown.Add(section);
            foreach (string section in s_rightSections)
                if (m_activeSections.Contains(section))
                    shown.Add(section);
            return "Shown: " + (shown.Count == 0 ? "-" : string.Join(", ", shown));
        }
    }
}
