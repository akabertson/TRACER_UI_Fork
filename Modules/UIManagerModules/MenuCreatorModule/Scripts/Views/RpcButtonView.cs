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

//! @file "RpcButtonView.cs"
//! @brief View binding an RPC int parameter to a button with optional icon.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace tracer
{
    //! View for PARAMETER items of type INT that are exactly an RPCParameter<int>.
    //! Label = parameter name. A click calls the RPC with the current value and then
    //! raises hasChanged. An optional icon is shown in the icon image and makes the
    //! button square. This view does not touch the layout of the parent.
    public class RpcButtonView : MenuElementView
    {
        [SerializeField] private Button m_button;
        [SerializeField] private TMP_Text m_label;
        [SerializeField] private Image m_icon;

        private UnityAction m_clickHandler;
        private Texture2D m_texture;
        private Sprite m_sprite;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_button == null || m_label == null)
            {
                Helpers.Log("RpcButtonView on '" + name + "' is missing a reference (button or label).", Helpers.logMsgType.WARNING);
                return;
            }

            RPCParameter<int> buttonParameter = item.Parameter as RPCParameter<int>;
            if (buttonParameter == null)
            {
                Helpers.Log("RpcButtonView on '" + name + "' needs an RPCParameter<int>.", Helpers.logMsgType.WARNING);
                return;
            }

            m_clickHandler = delegate
            {
                buttonParameter.getCall()(buttonParameter.value);
                buttonParameter.InvokeHasChanged();
            };
            m_button.onClick.AddListener(m_clickHandler);

            m_label.text = buttonParameter.name;

            if (item.iconData != null)
            {
                if (m_icon == null)
                {
                    Helpers.Log("RpcButtonView on '" + name + "' has no icon reference, icon is skipped.", Helpers.logMsgType.WARNING);
                    return;
                }

                m_texture = new Texture2D(2, 2);
                ImageConversion.LoadImage(m_texture, item.iconData);
                m_sprite = Sprite.Create(m_texture, new Rect(0.0f, 0.0f, m_texture.width, m_texture.height), new Vector2(0.5f, 0.5f));
                m_icon.sprite = m_sprite;

                RectTransform buttonTransform = m_button.transform as RectTransform;
                if (buttonTransform != null)
                    buttonTransform.sizeDelta = new Vector2(buttonTransform.rect.height, buttonTransform.rect.height);
            }
        }

        protected override void OnDestroy()
        {
            if (m_button != null && m_clickHandler != null)
                m_button.onClick.RemoveListener(m_clickHandler);
            // the runtime created assets are not owned by any prefab
            if (m_sprite != null)
                Destroy(m_sprite);
            if (m_texture != null)
                Destroy(m_texture);
            base.OnDestroy();
        }
    }
}
