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

//! @file "ImageView.cs"
//! @brief View showing the icon data of an IMAGE item.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //! View for IMAGE items. If the item has icon data, it is turned into a sprite
    //! and shown in the image of the prefab (square, sized by the current height).
    public class ImageView : MenuElementView
    {
        [SerializeField] private Image m_image;

        private Texture2D m_texture;
        private Sprite m_sprite;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_image == null)
            {
                Helpers.Log("ImageView on '" + name + "' has no image reference.", Helpers.logMsgType.WARNING);
                return;
            }

            if (item.iconData != null)
            {
                m_texture = new Texture2D(2, 2);
                ImageConversion.LoadImage(m_texture, item.iconData);
                m_sprite = Sprite.Create(m_texture, new Rect(0.0f, 0.0f, m_texture.width, m_texture.height), new Vector2(0.5f, 0.5f));
                m_image.sprite = m_sprite;
                RectTransform rectTransform = m_image.rectTransform;
                rectTransform.sizeDelta = new Vector2(rectTransform.rect.height, rectTransform.rect.height);
            }
        }

        protected override void OnDestroy()
        {
            // the runtime created assets are not owned by any prefab
            if (m_sprite != null)
                Destroy(m_sprite);
            if (m_texture != null)
                Destroy(m_texture);
            base.OnDestroy();
        }
    }
}
