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

//! @file "MenuCreatorModule.cs"
//! @brief Implementation of the MenuCreatorModule, creating UI menus based on a menuTree object.
//! @author Simon Spielmann
//! @author Jonas Trottnow
//! @author Thomas Krüger
//! @version 13
//! @date 11.12.2026
//! @note step 2B: menus are hosted in the regions of the MenuShellCanvas (fallback: MenuCanvas)

using System;
using System.Collections.Generic;
using UnityEngine;

namespace tracer {
    public class MenuCreatorModule : UIManagerModule {
        //!
        //! Constructor
        //! @param name Name of this module
        //! @param _core Reference to the TRACER _core
        //!
        public MenuCreatorModule(string name, Manager manager) : base(name, manager) {
        }

        //!
        //! The prefab catalog (null if it was not found, then always the old way is used).
        //!
        private MenuPrefabCatalog m_catalog;
        //!
        //! The instantiated shell (null in the legacy mode).
        //!
        private GameObject m_shell;
        //!
        //! One controller per region of the shell.
        //!
        private readonly Dictionary<MenuRegion, MenuRegionController> m_controllers = new Dictionary<MenuRegion, MenuRegionController>();
        //!
        //! The controller of the legacy mode (one MenuCanvas per menu, exclusive). Null while the shell is used.
        //!
        private MenuRegionController m_legacyController;
        //!
        //! Regions that were already warned about as missing in the shell.
        //!
        private readonly HashSet<MenuRegion> m_warnedRegions = new HashSet<MenuRegion>();

        //!
        //! Init Function
        //!
        protected override void Init(object sender, EventArgs e) {
            m_catalog = Resources.Load<MenuPrefabCatalog>("MenuCreator/DefaultMenuPrefabCatalog");
            if (m_catalog == null)
                Helpers.Log("MenuPrefabCatalog 'MenuCreator/DefaultMenuPrefabCatalog' not found. All menu elements use the old way.", Helpers.logMsgType.WARNING);

            if (!CreateShell())
                CreateLegacyController();

            manager.menuSelected += createMenu;
            manager.menuDeselected += hideMenu;
            manager.menuHideRequested += hideRequestedMenu;
        }

        //!
        //! function called before Unity destroys the TRACER _core.
        //! 
        //! @param sender A reference to the TRACER _core.
        //! @param e Arguments for these event. 
        //! 
        //!
        public override void Dispose() {
            base.Dispose();
            manager.menuSelected -= createMenu;
            manager.menuDeselected -= hideMenu;
            manager.menuHideRequested -= hideRequestedMenu;

            foreach (MenuRegionController controller in m_controllers.Values)
                controller.Dispose();
            m_controllers.Clear();

            if (m_legacyController != null) {
                m_legacyController.Dispose();
                m_legacyController = null;
            }

            if (m_shell != null)
                UnityEngine.Object.Destroy(m_shell);
            m_shell = null;
        }

        //!
        //! Instantiates the shell once and creates a controller per region.
        //! @return False if there is no usable shell (then the legacy mode is used).
        //!
        private bool CreateShell() {
            GameObject shellPrefab = Resources.Load<GameObject>("Prefabs/MenuShellCanvas");
            if (shellPrefab == null) {
                Helpers.Log("Prefab 'Prefabs/MenuShellCanvas' not found. Menus use the old MenuCanvas.", Helpers.logMsgType.WARNING);
                return false;
            }

            GameObject framePrefab = Resources.Load<GameObject>("Prefabs/MenuFrame");
            if (framePrefab == null) {
                Helpers.Log("Prefab 'Prefabs/MenuFrame' not found. Menus use the old MenuCanvas.", Helpers.logMsgType.WARNING);
                return false;
            }

            GameObject shell = GameObject.Instantiate(shellPrefab);
            MenuShellView shellView = shell.GetComponent<MenuShellView>();
            if (shellView == null || !shellView.TryGetRegion(MenuRegion.Main, out MenuRegionView mainView)) {
                Helpers.Log("MenuShellCanvas has no MenuShellView or no region 'Main'. Menus use the old MenuCanvas.", Helpers.logMsgType.WARNING);
                UnityEngine.Object.Destroy(shell);
                return false;
            }

            m_shell = shell;
            foreach (MenuRegionView regionView in shellView.Regions) {
                if (regionView == null)
                    continue;
                if (m_controllers.ContainsKey(regionView.Region)) {
                    Helpers.Log("MenuShellCanvas has region '" + regionView.Region + "' more than once. Only the first one is used.", Helpers.logMsgType.WARNING);
                    continue;
                }
                m_controllers.Add(regionView.Region, new MenuRegionController(manager, core, m_catalog, regionView, framePrefab));
            }
            return true;
        }

        //!
        //! Creates the controller of the legacy mode (own MenuCanvas per menu, exclusive).
        //!
        private void CreateLegacyController() {
            GameObject canvasPrefab = Resources.Load<GameObject>("Prefabs/MenuCanvas");
            if (canvasPrefab == null)
                Helpers.Log("Prefab 'Prefabs/MenuCanvas' not found. Menus cannot be shown.", Helpers.logMsgType.WARNING);
            m_legacyController = new MenuRegionController(manager, core, m_catalog, null, canvasPrefab);
        }

        //!
        //! Returns the controller that shows menus of the given region.
        //! Falls back to Main (with a warning, once per region) if the region does not exist.
        //!
        private MenuRegionController getController(MenuRegion region) {
            // the shell can be gone, e.g. after a scene change
            if (m_shell == null && m_legacyController == null) {
                Helpers.Log("MenuShellCanvas is gone. Menus use the old MenuCanvas.", Helpers.logMsgType.WARNING);
                foreach (MenuRegionController controller in m_controllers.Values)
                    controller.Dispose();
                m_controllers.Clear();
                CreateLegacyController();
            }

            if (m_legacyController != null)
                return m_legacyController;

            if (m_controllers.TryGetValue(region, out MenuRegionController found))
                return found;

            if (m_warnedRegions.Add(region))
                Helpers.Log("Region '" + region + "' not found in the MenuShellCanvas. Menus for it are shown in 'Main'.", Helpers.logMsgType.WARNING);
            return m_controllers[MenuRegion.Main];
        }

        //!
        //! Returns all controllers (the legacy controller or the ones of the shell).
        //!
        private IEnumerable<MenuRegionController> allControllers() {
            if (m_legacyController != null)
                return new[] { m_legacyController };
            return new List<MenuRegionController>(m_controllers.Values);
        }

        //!
        //! Function creating a menu UI element based on a MenuTree object.
        //!
        //! @param sender A reference to the UI manager.
        //! @param menu A reference to the MenuTree used to create the UI elements of a menu.
        //!
        void createMenu(object sender, MenuTree menu) {
            if (menu == null) {
                closeMain();
                return;
            }

            // toggle: an open menu is closed again
            foreach (MenuRegionController controller in allControllers()) {
                if (controller.IsOpen(menu)) {
                    controller.Close(menu);
                    return;
                }
            }

            getController(menu.region).Open(menu);
        }

        //!
        //! Closes the menu in Main (the former single menu).
        //!
        private void hideMenu(object sender, EventArgs e) {
            closeMain();
        }

        //!
        //! Closes the given menu, in whatever region it is shown.
        //!
        private void hideRequestedMenu(object sender, MenuTree menu) {
            foreach (MenuRegionController controller in allControllers())
                controller.Close(menu);
        }

        //!
        //! Closes the menu in Main. In the legacy mode there is only one menu at all.
        //!
        private void closeMain() {
            if (m_legacyController != null) {
                m_legacyController.CloseAll();
                return;
            }
            if (m_controllers.TryGetValue(MenuRegion.Main, out MenuRegionController main))
                main.CloseAll();
        }
    }
}
