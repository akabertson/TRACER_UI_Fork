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
//! @version 1
//! @date 03.12.2026
//! @note changing UI behaviour for new architecture approach - implementing registry and dropping switch-case

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace tracer {
    public class MenuCreatorModule : UIManagerModule {
        //!
        //! Constructor
        //! @param name Name of this module
        //! @param _core Reference to the TRACER _core
        //!
        public MenuCreatorModule(string name, Manager manager) : base(name, manager) {
        }
        private DynamicParameterObject m_dynPo = null;
        //!
        //! A reference to the previous created menu, null at the beginning.
        //!
        private MenuTree m_oldMenu;
        //!
        //! Prefab for the Unity canvas object.
        //!
        private GameObject m_canvas;
        //!
        //! The list containing all UI elemets of the current menu.
        //!
        private List<GameObject> m_uiElements;

        //!
        //! The prefab catalog (null if it was not found, then always the old way is used).
        //!
        private MenuPrefabCatalog m_catalog;
        //!
        //! The builder deciding per element between catalog prefab and old way.
        //!
        private MenuElementBuilder m_builder;
        //!
        //! Flag to warn only once about a canvas prefab without usable MenuCanvasView.
        //!
        private bool m_canvasViewWarned = false;

        //!
        //! Init Function
        //!
        protected override void Init(object sender, EventArgs e) {
            m_uiElements = new List<GameObject>();

            m_canvas = Resources.Load("Prefabs/MenuCanvas") as GameObject;

            m_catalog = Resources.Load<MenuPrefabCatalog>("MenuCreator/DefaultMenuPrefabCatalog");
            if (m_catalog == null)
                Helpers.Log("MenuPrefabCatalog 'MenuCreator/DefaultMenuPrefabCatalog' not found. All menu elements use the old way.", Helpers.logMsgType.WARNING);
            m_builder = new MenuElementBuilder(manager, m_catalog, m_uiElements);

            manager.menuSelected += createMenu;
            manager.menuDeselected += hideMenu;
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
        }

        //!
        //! Function creating a menu UI element based on a MenuTree object.
        //!
        //! @param sender A reference to the UI manager.
        //! @param menu A reference to the MenuTree used to create the UI elements of a menu.
        //!
        void createMenu(object sender, MenuTree menu) {
            destroyMenu();

            if (menu == null) {
                m_oldMenu.visible = false;
                return;
            }

            if (menu.visible && m_oldMenu == menu)
                menu.visible = false;
            else {
                GameObject menuCanvas = GameObject.Instantiate(m_canvas);
                menuCanvas.GetComponent<Canvas>().sortingOrder = 15;
                m_uiElements.Add(menuCanvas);
                GameObject rootPanel;
                TMP_Text menuTitle;
                Button closeButton;
                ScrollRect rect;
                MenuCanvasView canvasView = menuCanvas.GetComponent<MenuCanvasView>();
                if (canvasView != null && canvasView.ContentRoot != null && canvasView.ScrollRect != null
                    && canvasView.Title != null && canvasView.CloseButton != null) {
                    rootPanel = canvasView.ContentRoot;
                    menuTitle = canvasView.Title;
                    closeButton = canvasView.CloseButton;
                    rect = canvasView.ScrollRect;
                } else {
                    if (canvasView != null && !m_canvasViewWarned) {
                        m_canvasViewWarned = true;
                        Helpers.Log("MenuCanvasView on the MenuCanvas prefab has empty references. Using the lookups by name.", Helpers.logMsgType.WARNING);
                    }
                    rootPanel = menuCanvas.transform.Find("Panel").gameObject;
                    menuTitle = menuCanvas.transform.FindDeepChild("Text").GetComponent<TextMeshProUGUI>();
                    closeButton = menuCanvas.transform.FindDeepChild("Button").GetComponent<Button>();
                    rect = rootPanel.GetComponent<ScrollRect>();
                }
                m_dynPo = DynamicParameterObject.Attach(rootPanel);
                m_builder.SetDynamicParameterObject(m_dynPo);
                //Image imageComponent = menuCanvas.GetComponentInChildren<Image>();
                // the title background has no reference in MenuCanvasView, it is looked up by name as before
                Transform titleBackground = menuCanvas.transform.Find("Panel_Menu");
                if (titleBackground != null)
                    titleBackground.GetComponent<Image>().color = manager.uiAppearanceSettings.colors.MenuTitleBG;
                m_uiElements.Add(rootPanel);
                menuTitle.font = manager.uiAppearanceSettings.defaultFont;
                menuTitle.fontSize = manager.uiAppearanceSettings.defaultFontSize + 1;
                menuTitle.color = manager.uiAppearanceSettings.colors.FontColor;
                menuTitle.text = menu.caption;
                closeButton.onClick.AddListener(() => manager.hideMenu());

                foreach (MenuItem p in menu.Items) {
                    GameObject gameObject = m_builder.Build(p, rootPanel)[0];
                    m_uiElements.Add(gameObject);
                    if (menu.scrollable)
                        rect.content = gameObject.GetComponent<RectTransform>();
                    else
                        GameObject.Destroy(rect.verticalScrollbar.transform.gameObject);
                }
                rect.verticalScrollbar.transform.SetAsLastSibling();

                menu.visible = true;

            }
            m_oldMenu = menu;
        }

        //!
        //! Function to destroy all created UI elements of a menu.
        //!
        private void hideMenu(object sender, EventArgs e) {
            m_oldMenu.visible = false;
            destroyMenu();
        }

        //!
        //! Function to destroy all created UI elements of a menu.
        //!
        private void destroyMenu() {
            if (m_builder != null)
                m_builder.Clear();

            if (m_dynPo != null)
                core.removeParameterObject(m_dynPo);

            foreach (GameObject uiElement in m_uiElements)
                UnityEngine.Object.Destroy(uiElement);

            m_uiElements.Clear();

        }
    }
}
