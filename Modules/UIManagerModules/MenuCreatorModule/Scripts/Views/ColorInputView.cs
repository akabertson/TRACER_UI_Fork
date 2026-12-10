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

//! @file "ColorInputView.cs"
//! @brief View binding a color parameter to a runtime hue ring and saturation/value square picker.
//! @author Thomas Krüger
//! @version 0
//! @date 10.12.2026
//! Color picker approach, shader and picker math are based on "UnityColorPicker"
//! (https://github.com/mmaletin/UnityColorPicker), MIT License, Copyright (c) 2019 Max Maletin.
//! Permission notice of the MIT License: Permission is hereby granted, free of charge, to any person
//! obtaining a copy of this software and associated documentation files, to deal in the Software
//! without restriction, subject to the inclusion of the copyright notice and this permission notice
//! in all copies or substantial portions of the Software. THE SOFTWARE IS PROVIDED "AS IS", WITHOUT
//! WARRANTY OF ANY KIND.

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace tracer
{
    //! View for PARAMETER items of type COLOR (Parameter<Color>).
    //! Sits on the root of the prefab, together with an Image that is drawn with the
    //! color picker shader (hue ring around a saturation/value square). The picker
    //! changes the RGB part of the parameter, the alpha of the parameter is kept.
    //! Appearance of the picker (ring and square sizes) comes from the prefab.
    [RequireComponent(typeof(Image))]
    public class ColorInputView : MenuElementView, IPointerDownHandler, IDragHandler, IPointerUpHandler, IMaterialModifier
    {
        private const float c_recip2Pi = 0.5f / Mathf.PI;
        private const string c_shaderName = "TRACER/UI/ColorPicker";

        private static readonly int s_hsvId = Shader.PropertyToID("_HSV");
        private static readonly int s_aspectRatioId = Shader.PropertyToID("_AspectRatio");
        private static readonly int s_hueCircleInnerId = Shader.PropertyToID("_HueCircleInner");
        private static readonly int s_hueSelectorInnerId = Shader.PropertyToID("_HueSelectorInner");
        private static readonly int s_svSquareSizeId = Shader.PropertyToID("_SVSquareSize");

        //! The picker shader (TRACER/UI/ColorPicker). Referenced in the prefab so it is part of builds.
        [SerializeField] private Shader m_shader;
        //! Optional graphic showing the current color.
        [SerializeField] private Graphic m_preview;
        [SerializeField, Range(0f, 0.5f)] private float m_hueCircleInnerRadius = 0.4f;
        [SerializeField, Range(0f, 1f)] private float m_hueSelectorInnerRadius = 0.8f;
        [SerializeField, Range(0f, 0.5f)] private float m_saturationValueSquareSize = 0.25f;

        private enum PointerDownLocation { HueCircle, SVSquare, Outside }

        private Image m_image;
        private Material m_material;
        private float m_lastAspectRatio = -1f;
        private PointerDownLocation m_pointerDownLocation = PointerDownLocation.Outside;
        private bool m_shaderWarned = false;

        // current color in HSV, plus the alpha of the parameter
        private float m_h, m_s, m_v;
        private float m_alpha = 1f;

        private Parameter<Color> m_parameter;
        private EventHandler<Color> m_changedHandler;
        // true while this view writes the parameter, so the change is not applied back
        private bool m_writing = false;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            m_image = GetComponent<Image>();

            m_parameter = item.Parameter as Parameter<Color>;
            if (m_parameter == null)
            {
                Helpers.Log("ColorInputView on '" + name + "' needs a Parameter<Color>.", Helpers.logMsgType.WARNING);
                return;
            }

            SetColorWithoutNotify(m_parameter.value);

            m_changedHandler = OnParameterChanged;
            m_parameter.hasChanged += m_changedHandler;

            m_image.SetMaterialDirty();
        }

        //! Sets the picker to a color without writing the parameter.
        private void SetColorWithoutNotify(Color color)
        {
            Color.RGBToHSV(color, out m_h, out m_s, out m_v);
            m_alpha = color.a;
            ApplyHsv();
        }

        private void OnParameterChanged(object sender, Color value)
        {
            if (m_writing)
                return;
            SetColorWithoutNotify(value);
        }

        //! Current color of the picker with the alpha of the parameter.
        private Color CurrentColor()
        {
            Color color = Color.HSVToRGB(m_h, m_s, m_v);
            color.a = m_alpha;
            return color;
        }

        //! Hands the HSV values to the shader and to the preview.
        private void ApplyHsv()
        {
            if (m_material != null)
                m_material.SetVector(s_hsvId, new Vector3(m_h, m_s, m_v));
            if (m_preview != null)
                m_preview.color = CurrentColor();
        }

        //! Called when the user changed the color: shader, preview and parameter.
        private void OnPickerChanged()
        {
            ApplyHsv();
            if (m_parameter == null)
                return;

            m_writing = true;
            m_parameter.setValue(CurrentColor());
            m_writing = false;
        }

        //! Creates the material of the picker. Called by the graphic when it builds its material.
        public Material GetModifiedMaterial(Material baseMaterial)
        {
            if (m_material == null)
            {
                if (m_shader == null)
                    m_shader = Shader.Find(c_shaderName);

                if (m_shader == null)
                {
                    if (!m_shaderWarned)
                    {
                        m_shaderWarned = true;
                        Helpers.Log("ColorInputView on '" + name + "' has no shader reference.", Helpers.logMsgType.WARNING);
                    }
                    return baseMaterial;
                }

                m_material = new Material(m_shader);
                m_material.hideFlags = HideFlags.HideAndDontSave;
            }

            m_lastAspectRatio = -1f;
            ApplyAspectRatio();
            m_material.SetFloat(s_hueCircleInnerId, m_hueCircleInnerRadius);
            m_material.SetFloat(s_hueSelectorInnerId, m_hueSelectorInnerRadius);
            m_material.SetFloat(s_svSquareSizeId, m_saturationValueSquareSize);
            m_material.SetVector(s_hsvId, new Vector3(m_h, m_s, m_v));

            return m_material;
        }

        //! Keeps the picker round if the rect is not square.
        private void ApplyAspectRatio()
        {
            if (m_material == null || m_image == null)
                return;

            Rect rect = m_image.rectTransform.rect;
            if (rect.height <= 0f)
                return;

            float aspectRatio = rect.width / rect.height;
            if (!Mathf.Approximately(aspectRatio, m_lastAspectRatio))
            {
                m_lastAspectRatio = aspectRatio;
                m_material.SetFloat(s_aspectRatioId, aspectRatio);
            }
        }

        private void Update()
        {
            ApplyAspectRatio();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Vector2 relativePosition = GetRelativePosition(eventData);
            float r = relativePosition.magnitude;

            if (r < 0.5f && r > m_hueCircleInnerRadius)
            {
                m_pointerDownLocation = PointerDownLocation.HueCircle;
                SetHue(relativePosition);
            }
            else if (IsInsideSVSquare(relativePosition))
            {
                m_pointerDownLocation = PointerDownLocation.SVSquare;
                SetSaturationValue(relativePosition);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 relativePosition = GetRelativePosition(eventData);

            if (m_pointerDownLocation == PointerDownLocation.HueCircle)
                SetHue(relativePosition);
            else if (m_pointerDownLocation == PointerDownLocation.SVSquare)
                SetSaturationValue(relativePosition);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            m_pointerDownLocation = PointerDownLocation.Outside;
        }

        private void SetHue(Vector2 relativePosition)
        {
            m_h = (Mathf.Atan2(relativePosition.y, relativePosition.x) * c_recip2Pi + 1f) % 1f;
            OnPickerChanged();
        }

        private void SetSaturationValue(Vector2 relativePosition)
        {
            float size = m_saturationValueSquareSize;
            // s -> x, v -> y
            m_s = Mathf.InverseLerp(-size, size, relativePosition.x);
            m_v = Mathf.InverseLerp(-size, size, relativePosition.y);
            OnPickerChanged();
        }

        private bool IsInsideSVSquare(Vector2 relativePosition)
        {
            float size = m_saturationValueSquareSize;
            return relativePosition.x >= -size && relativePosition.x <= size
                && relativePosition.y >= -size && relativePosition.y <= size;
        }

        //! Returns the pointer position in range -0.5..0.5 inside the squared picker area.
        private Vector2 GetRelativePosition(PointerEventData eventData)
        {
            RectTransform rectTransform = m_image.rectTransform;
            Rect rect = rectTransform.rect;
            float smallestDimension = Mathf.Min(rect.width, rect.height);
            Rect squaredRect = new Rect(rect.center - Vector2.one * smallestDimension * 0.5f, Vector2.one * smallestDimension);

            Vector2 localPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPosition);

            return new Vector2(
                (localPosition.x - squaredRect.xMin) / (squaredRect.xMax - squaredRect.xMin),
                (localPosition.y - squaredRect.yMin) / (squaredRect.yMax - squaredRect.yMin)) - Vector2.one * 0.5f;
        }

        protected override void OnDestroy()
        {
            if (m_parameter != null && m_changedHandler != null)
                m_parameter.hasChanged -= m_changedHandler;

            if (m_material != null)
                Destroy(m_material);

            base.OnDestroy();
        }
    }
}
