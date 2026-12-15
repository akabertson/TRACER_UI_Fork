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

//! @file "MenuRegionController.cs"
//! @brief Manages the lifecycle (open/close) of the menus of one region.
//! @author Thomas Krüger
//! @version 0
//! @date 11.12.2026

using System;
using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Manages the menus of one region. Exclusive, unless the region allows multiple menus.
    //! Without region view (null) the controller works in the legacy mode: every menu gets its
    //! own MenuCanvas root object, exclusively, like before the shell existed.
    //!
    public class MenuRegionController
    {
        private readonly UIManager m_manager;
        private readonly Core m_core;
        private readonly MenuPrefabCatalog m_catalog;
        private readonly MenuRegionView m_regionView;
        private readonly GameObject m_defaultFramePrefab;
        private readonly List<MenuInstance> m_instances = new List<MenuInstance>();

        private bool m_frameWarned = false;

        //! The region of this controller (Main in the legacy mode).
        public MenuRegion Region => m_regionView != null ? m_regionView.Region : MenuRegion.Main;
        //! True if there is no shell and every menu uses its own MenuCanvas.
        public bool IsLegacy => m_regionView == null;

        //!
        //! @param manager The UI manager.
        //! @param core The TRACER core.
        //! @param catalog The prefab catalog, may be null.
        //! @param regionView The region of the shell, null = legacy mode.
        //! @param defaultFramePrefab MenuFrame (shell) or MenuCanvas (legacy mode), may be null.
        //!
        public MenuRegionController(UIManager manager, Core core, MenuPrefabCatalog catalog, MenuRegionView regionView, GameObject defaultFramePrefab)
        {
            m_manager = manager;
            m_core = core;
            m_catalog = catalog;
            m_regionView = regionView;
            m_defaultFramePrefab = defaultFramePrefab;

            if (m_regionView != null)
                m_regionView.frameCloseRequested += OnFrameCloseRequested;
        }

        //!
        //! Unsubscribes from the region. Does not close the menus.
        //!
        public void Dispose()
        {
            if (m_regionView != null)
                m_regionView.frameCloseRequested -= OnFrameCloseRequested;
        }

        //! @return True if the menu is open in this controller.
        public bool IsOpen(MenuTree tree)
        {
            return Find(tree) != null;
        }

        //!
        //! Opens a menu. In an exclusive region the open menu is closed first.
        //! @return False if the menu could not be opened.
        //!
        public bool Open(MenuTree tree)
        {
            if (tree == null || IsOpen(tree))
                return false;

            bool legacy = IsLegacy;
            // a menu that is replaced is closed at once, without animation
            if (legacy || !m_regionView.AllowMultiple)
                CloseAll(false);

            GameObject framePrefab = (!legacy && m_regionView.FramePrefab != null) ? m_regionView.FramePrefab : m_defaultFramePrefab;
            if (framePrefab == null)
            {
                WarnFrame("No frame prefab for region " + Region + ". The menu '" + tree.caption + "' is not opened.");
                return false;
            }

            GameObject frameObject = GameObject.Instantiate(framePrefab);
            if (!MenuInstance.TryGetView(frameObject, out MenuCanvasView view))
            {
                WarnFrame("MenuCanvasView on the frame prefab '" + framePrefab.name + "' is missing or has empty references. The menu '" + tree.caption + "' is not opened.");
                GameObject.Destroy(frameObject);
                return false;
            }

            if (legacy)
            {
                Canvas canvas = frameObject.GetComponent<Canvas>();
                if (canvas != null)
                    canvas.sortingOrder = 15;
            }

            MenuInstance instance = new MenuInstance(m_manager, m_core, m_catalog, tree, view);
            instance.Build(legacy || m_regionView.Closable, legacy);

            if (!legacy)
                m_regionView.AddFrame(instance.Frame, instance.Key);

            m_instances.Add(instance);
            tree.visible = true;
            return true;
        }

        //!
        //! Closes a menu of this controller (nothing happens if it is not open here).
        //! The closing animation of the frame is played, if the frame has one.
        //!
        public void Close(MenuTree tree)
        {
            MenuInstance instance = Find(tree);
            if (instance != null)
                Close(instance, true);
        }

        //!
        //! Closes all menus of this controller.
        //! @param animated False closes at once, also frames that are just playing the closing animation.
        //!
        public void CloseAll(bool animated = true)
        {
            foreach (MenuInstance instance in new List<MenuInstance>(m_instances))
                Close(instance, animated);
        }

        private void Close(MenuInstance instance, bool animated)
        {
            if (!m_instances.Contains(instance))
                return;

            if (instance.IsClosing)
            {
                // already closing: nothing to do, unless it has to be finished at once
                if (animated)
                    return;
                instance.CancelAnimatedClose();
            }
            else if (animated && instance.BeginAnimatedClose(() => Finish(instance)))
            {
                return;
            }

            Finish(instance);
        }

        //!
        //! Completes the closing: the menu is removed, cleaned up and reported as closed.
        //!
        private void Finish(MenuInstance instance)
        {
            if (!m_instances.Remove(instance))
                return;

            if (m_regionView != null)
                m_regionView.RemoveFrame(instance.Frame, instance.Key);

            instance.Close();
            instance.Tree.visible = false;
            m_manager.reportMenuClosed(instance.Tree);
        }

        private void OnFrameCloseRequested(object sender, MenuFrameEventArgs e)
        {
            foreach (MenuInstance instance in m_instances)
            {
                if (instance.Frame == e.Frame)
                {
                    Close(instance, true);
                    return;
                }
            }
        }

        private MenuInstance Find(MenuTree tree)
        {
            foreach (MenuInstance instance in m_instances)
            {
                if (instance.Tree == tree)
                    return instance;
            }
            return null;
        }

        private void WarnFrame(string message)
        {
            if (m_frameWarned)
                return;
            m_frameWarned = true;
            Helpers.Log(message, Helpers.logMsgType.WARNING);
        }
    }
}
