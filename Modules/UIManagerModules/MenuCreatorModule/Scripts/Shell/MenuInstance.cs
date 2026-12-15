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

//! @file "MenuInstance.cs"
//! @brief One open menu: frame, own parameter object and own element builder.
//! @author Thomas Krüger
//! @version 0
//! @date 11.12.2026

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace tracer
{
    //!
    //! One open menu. Owns the frame, the DynamicParameterObject and its own MenuElementBuilder
    //! (the builder keeps state per menu and must not be shared between menus).
    //!
    public class MenuInstance
    {
        private readonly UIManager m_manager;
        private readonly Core m_core;
        private readonly MenuCanvasView m_view;
        private readonly List<GameObject> m_uiElements = new List<GameObject>();
        private readonly MenuElementBuilder m_builder;

        private readonly MenuFrameAnimator m_animator;

        private DynamicParameterObject m_dynPo = null;
        private UnityAction m_closeAction = null;
        private bool m_closed = false;

        //! The menu this instance shows.
        public MenuTree Tree { get; }
        //! Effective key of the menu (MenuTree.key, or the caption if the key is empty).
        public string Key { get; }
        //! The frame (MenuFrame in the shell, MenuCanvas root in the legacy mode).
        public RectTransform Frame { get; }
        //! True while the closing animation of the frame is playing.
        public bool IsClosing { get; private set; }

        //!
        //! Checks a frame object for a MenuCanvasView with all references set.
        //! @return True if the frame can be used.
        //!
        public static bool TryGetView(GameObject frameObject, out MenuCanvasView view)
        {
            view = frameObject != null ? frameObject.GetComponent<MenuCanvasView>() : null;
            return view != null
                && view.ContentRoot != null
                && view.ScrollRect != null
                && view.Title != null
                && view.CloseButton != null
                && frameObject.GetComponent<RectTransform>() != null;
        }

        //!
        //! @param manager The UI manager.
        //! @param core The TRACER core.
        //! @param catalog The prefab catalog, may be null (then the old way is used).
        //! @param tree The menu to show.
        //! @param view The complete view of the frame (see TryGetView).
        //!
        public MenuInstance(UIManager manager, Core core, MenuPrefabCatalog catalog, MenuTree tree, MenuCanvasView view)
        {
            m_manager = manager;
            m_core = core;
            m_view = view;
            Tree = tree;
            Key = string.IsNullOrEmpty(tree.key) ? tree.caption : tree.key;
            Frame = view.GetComponent<RectTransform>();
            m_animator = view.GetComponent<MenuFrameAnimator>();
            m_builder = new MenuElementBuilder(manager, catalog, m_uiElements);
        }

        //!
        //! Fills the frame: title, close button, content and scrolling.
        //! @param closable False hides the close button.
        //! @param legacyScroll True for the MenuCanvas (legacy mode): the old scroll handling is kept.
        //!
        public void Build(bool closable, bool legacyScroll)
        {
            GameObject contentRoot = m_view.ContentRoot;
            ScrollRect scrollRect = m_view.ScrollRect;

            m_dynPo = DynamicParameterObject.Attach(contentRoot);
            m_builder.SetDynamicParameterObject(m_dynPo);

            m_view.Title.text = Tree.caption;
            m_view.CloseButton.gameObject.SetActive(closable);
            m_closeAction = () => m_manager.hideMenu(Tree);
            m_view.CloseButton.onClick.AddListener(m_closeAction);

            if (Tree.buildCustomContent != null)
            {
                Tree.buildCustomContent(contentRoot.transform);
            }
            else
            {
                foreach (MenuItem item in Tree.Items)
                {
                    GameObject built = m_builder.Build(item, contentRoot)[0];
                    m_uiElements.Add(built);
                    // old behaviour of the MenuCanvas: the last item is the scroll content
                    if (legacyScroll && Tree.scrollable)
                        scrollRect.content = built.GetComponent<RectTransform>();
                }
            }

            Scrollbar scrollbar = scrollRect.verticalScrollbar;
            if (legacyScroll)
            {
                if (!Tree.scrollable)
                {
                    if (scrollbar != null)
                        GameObject.Destroy(scrollbar.gameObject);
                }
                else if (scrollbar != null)
                {
                    scrollbar.transform.SetAsLastSibling();
                }
            }
            else if (!Tree.scrollable)
            {
                scrollRect.vertical = false;
                if (scrollbar != null)
                    scrollbar.gameObject.SetActive(false);
            }
        }

        //!
        //! Starts the closing animation of the frame.
        //! @param onDone Called when the animation has finished.
        //! @return False if the frame has no (enabled) closing animation. Nothing was started then.
        //!
        public bool BeginAnimatedClose(Action onDone)
        {
            if (m_closed || IsClosing || m_animator == null || !m_animator.TryPlayClosing(onDone))
                return false;
            IsClosing = true;
            return true;
        }

        //!
        //! Stops the closing animation without calling its onDone callback.
        //!
        public void CancelAnimatedClose()
        {
            if (IsClosing && m_animator != null)
                m_animator.StopClosing();
            IsClosing = false;
        }

        //!
        //! Cleans up everything: builder, parameter object and the frame.
        //!
        public void Close()
        {
            if (m_closed)
                return;
            m_closed = true;
            IsClosing = false;

            if (m_closeAction != null && m_view != null && m_view.CloseButton != null)
                m_view.CloseButton.onClick.RemoveListener(m_closeAction);
            m_closeAction = null;

            m_builder.Clear();

            if (m_dynPo != null)
                m_core.removeParameterObject(m_dynPo);
            m_dynPo = null;

            m_uiElements.Clear();

            if (Frame != null)
                GameObject.Destroy(Frame.gameObject);
        }
    }
}
