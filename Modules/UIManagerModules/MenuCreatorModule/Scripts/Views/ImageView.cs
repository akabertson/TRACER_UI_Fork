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
