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

//! @file "MenuShellView.cs"
//! @brief References of the MenuShellCanvas prefab: safe frame and regions.
//! @author Thomas Krüger
//! @version 0
//! @date 10.12.2026

using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Sits on the root of the MenuShellCanvas prefab. Knows the safe frame and all regions.
    //!
    public class MenuShellView : MonoBehaviour
    {
        [SerializeField] private RectTransform m_safeFrame;
        [SerializeField] private List<MenuRegionView> m_regions = new List<MenuRegionView>();

        public RectTransform SafeFrame => m_safeFrame;
        public IReadOnlyList<MenuRegionView> Regions => m_regions;

        public bool TryGetRegion(MenuRegion region, out MenuRegionView view)
        {
            foreach (MenuRegionView r in m_regions)
            {
                if (r != null && r.Region == region)
                {
                    view = r;
                    return true;
                }
            }
            view = null;
            return false;
        }
    }
}
