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

//! @file "MenuRegionView.cs"
//! @brief Designer settings and frame events of one region of the MenuShellCanvas prefab.
//! @author Thomas Krüger
//! @version 0
//! @date 10.12.2026

using System;
using UnityEngine;

namespace tracer
{
    //!
    //! Sits on every region of the MenuShellCanvas prefab. Holds the designer settings of the
    //! region, parents menu frames and reports what happened. Opening and closing menus is done
    //! by the MenuCreatorModule, not by this view.
    //!
    public class MenuRegionView : MonoBehaviour
    {
        [SerializeField] private MenuRegion m_region = MenuRegion.Main;
        [SerializeField] private RectTransform m_contentRoot;     // menu frames are placed here
        [SerializeField] private GameObject m_framePrefab;        // optional, null = default frame of the module
        [SerializeField] private bool m_allowMultiple = false;    // true only for Floating
        [SerializeField] private bool m_closable = true;          // false = close button of the frame is hidden
        [SerializeField] private bool m_collapsible = false;
        [SerializeField] private bool m_startCollapsed = false;
        [SerializeField] private GameObject m_collapsedContent;   // optional, shown while collapsed (e.g. a tab)

        public event EventHandler<MenuFrameEventArgs> frameAdded;
        public event EventHandler<MenuFrameEventArgs> frameRemoved;
        //! Somebody (e.g. the floating arranger) wants this frame closed. The MenuCreatorModule closes it.
        public event EventHandler<MenuFrameEventArgs> frameCloseRequested;
        public event EventHandler<bool> collapsedChanged;

        public MenuRegion Region => m_region;
        public RectTransform ContentRoot => m_contentRoot != null ? m_contentRoot : (RectTransform)transform;
        public GameObject FramePrefab => m_framePrefab;
        public bool AllowMultiple => m_allowMultiple;
        public bool Closable => m_closable;
        public bool Collapsible => m_collapsible;
        public bool IsCollapsed { get; private set; }

        private void Awake()
        {
            if (m_collapsible && m_startCollapsed)
                SetCollapsed(true);
            else if (m_collapsedContent != null)
                m_collapsedContent.SetActive(false);
        }

        public void AddFrame(RectTransform frame, string key)
        {
            frame.SetParent(ContentRoot, false);
            frameAdded?.Invoke(this, new MenuFrameEventArgs(frame, key));
        }

        public void RemoveFrame(RectTransform frame, string key)
        {
            frameRemoved?.Invoke(this, new MenuFrameEventArgs(frame, key));
        }

        public void RequestClose(RectTransform frame, string key)
        {
            frameCloseRequested?.Invoke(this, new MenuFrameEventArgs(frame, key));
        }

        public void SetCollapsed(bool collapsed)
        {
            if (collapsed && !m_collapsible)
                return;
            if (IsCollapsed == collapsed)
                return;

            IsCollapsed = collapsed;
            ContentRoot.gameObject.SetActive(!collapsed);
            if (m_collapsedContent != null)
                m_collapsedContent.SetActive(collapsed);
            collapsedChanged?.Invoke(this, collapsed);
        }

        //! For UnityEvents (e.g. Button.onClick) in the prefab.
        public void ToggleCollapsed() { SetCollapsed(!IsCollapsed); }
        public void Collapse() { SetCollapsed(true); }
        public void Expand() { SetCollapsed(false); }
    }
}
