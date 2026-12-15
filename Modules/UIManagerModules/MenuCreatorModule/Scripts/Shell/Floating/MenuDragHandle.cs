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

//! @file "MenuDragHandle.cs"
//! @brief Handle (e.g. title bar) to drag a floating window; the movement itself is done by the FloatingMenuArranger.
//! @author Thomas Krüger
//! @version 0
//! @date 15.12.2026

using UnityEngine;
using UnityEngine.EventSystems;

namespace tracer
{
    //!
    //! Sits on the handle (e.g. the title bar) of a floating frame. Does not move by itself: it asks
    //! the FloatingMenuArranger in its parents (TryMove while dragging, EndMove when released).
    //! Without an arranger the frame is moved freely. The handle needs a Graphic with Raycast Target.
    //!
    public class MenuDragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform m_frame;

        private FloatingMenuArranger m_arranger;
        private RectTransform m_parent;
        private Vector2 m_grabOffset;
        private bool m_dragging = false;
        private bool m_warned = false;

        public void OnBeginDrag(PointerEventData eventData)
        {
            m_dragging = false;

            m_parent = m_frame != null ? m_frame.parent as RectTransform : null;
            if (m_parent == null)
            {
                Warn("MenuDragHandle on '" + name + "' has no frame or the frame has no parent. It cannot be moved.");
                return;
            }

            m_arranger = GetComponentInParent<FloatingMenuArranger>();
            if (m_arranger == null)
                Warn("No FloatingMenuArranger found for '" + name + "'. The frame is moved freely.");
            else if (m_arranger.IsBusy)
                return;

            if (!TryGetLocalPoint(eventData, out Vector2 point))
                return;

            // keeps the grab point under the pointer, also after sliding along an obstacle
            m_grabOffset = point - (Vector2)m_frame.localPosition;
            m_dragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!m_dragging || m_frame == null || !TryGetLocalPoint(eventData, out Vector2 point))
                return;

            Vector2 desired = point - m_grabOffset;
            Vector2 delta = desired - (Vector2)m_frame.localPosition;

            if (m_arranger != null && m_arranger.TryMove(m_frame, delta, transform as RectTransform))
                return;

            m_frame.localPosition = new Vector3(desired.x, desired.y, m_frame.localPosition.z);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!m_dragging)
                return;
            m_dragging = false;

            if (m_arranger != null && m_frame != null)
                m_arranger.EndMove(m_frame);
        }

        private bool TryGetLocalPoint(PointerEventData eventData, out Vector2 point)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parent, eventData.position, eventData.pressEventCamera, out point);
        }

        private void Warn(string message)
        {
            if (m_warned)
                return;
            m_warned = true;
            Helpers.Log(message, Helpers.logMsgType.WARNING);
        }
    }
}
