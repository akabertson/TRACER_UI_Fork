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

//! @file "MenuFrameEventArgs.cs"
//! @brief Payload of the frame events of a MenuRegionView.
//! @author Thomas Krüger
//! @version 0
//! @date 10.12.2026

using System;
using UnityEngine;

namespace tracer
{
    //!
    //! Payload of the frame events of a MenuRegionView.
    //!
    public sealed class MenuFrameEventArgs : EventArgs
    {
        public RectTransform Frame { get; }
        //! Effective menu key (MenuTree.key, or the caption if the key is empty).
        public string Key { get; }

        public MenuFrameEventArgs(RectTransform frame, string key)
        {
            Frame = frame;
            Key = key;
        }
    }
}
