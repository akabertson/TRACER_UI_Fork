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

//! @file "MenuElementView.cs"
//! @brief Base class of all menu element views, binding the content of a MenuItem to a prefab.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using UnityEngine;

namespace tracer
{
    //! Base class for all menu element views. A view only binds CONTENT
    //! (text, value, action, icon) of a MenuItem to its prefab. It never sets
    //! colors, fonts or layout values - that is the job of the Themed* components
    //! and the prefab itself.
    public abstract class MenuElementView : MonoBehaviour
    {
        //! Where child elements of this item are placed (containers only).
        public virtual Transform ChildRoot => transform;

        //! Called once right after instantiation.
        public abstract void Bind(MenuItem item, MenuViewDependencies dependencies);

        //! Views that subscribe to parameter events MUST unsubscribe here.
        //! Menus are destroyed and rebuilt every time they are opened.
        protected virtual void OnDestroy() { }
    }
}
