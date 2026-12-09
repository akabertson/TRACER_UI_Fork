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

//! @file "ThemeColorToken.cs"
//! @brief Enum of the named theme colors of the UI.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

namespace tracer
{
    //! Named color of the UI theme. One value per field of the Colors class
    //! in VPETUISettings (asset DATA_VPET_Colors).
    public enum ThemeColorToken
    {
        FontColor,
        FontRegular,
        FontHighlighted,
        MenuBG,
        MenuTitleBG,
        DropDown_TextfieldBG,
        ButtonBG,
        ElementSelection_Highlight,
        ElementSelection_Default,
        DefaultBG,
        FloatingButtonBG,
        FloatingButtonIcon
    }
}
