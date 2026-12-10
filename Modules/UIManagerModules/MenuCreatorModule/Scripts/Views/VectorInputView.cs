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

//! @file "VectorInputView.cs"
//! @brief View binding vector, quaternion and color parameters to a set of number fields.
//! @author Thomas Krüger
//! @version 0
//! @date 09.12.2026

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace tracer
{
    //! View for PARAMETER items of type VECTOR2, VECTOR3, VECTOR4, QUATERNION and COLOR.
    //! Creates one number field per component from the referenced field prefab
    //! (MenuNumberInputField) inside its own container.
    //! Known quirks kept on purpose: float.Parse without culture, and COLOR
    //! components are clamped to 0..255 although Unity colors range from 0..1.
    public class VectorInputView : MenuElementView
    {
        //! Reference to the MenuNumberInputField prefab (the field template).
        [SerializeField] private TMP_InputField m_fieldPrefab;
        //! Parent of the created fields. Without it the fields are created below this object.
        [SerializeField] private Transform m_fieldContainer;

        private AbstractParameter m_parameter;
        private AbstractParameter.ParameterType m_type;
        private TMP_InputField[] m_fields;
        private UnityAction<string>[] m_endEditHandlers;
        // Working copy of the components, like the captured value of the old code.
        private float[] m_values;
        private Action m_unsubscribe;

        public override void Bind(MenuItem item, MenuViewDependencies dependencies)
        {
            if (m_fieldPrefab == null)
            {
                Helpers.Log("VectorInputView on '" + name + "' has no field prefab reference.", Helpers.logMsgType.WARNING);
                return;
            }

            // the field template must be its own prefab, otherwise every field would contain this view again
            if (m_fieldPrefab.GetComponentInParent<VectorInputView>() != null)
            {
                Helpers.Log("VectorInputView on '" + name + "': the field prefab must be a separate prefab (e.g. MenuNumberInputField), not a part of this prefab.", Helpers.logMsgType.WARNING);
                return;
            }

            m_parameter = item.Parameter;
            m_type = m_parameter.tracerType;

            int count;
            switch (m_type)
            {
                case AbstractParameter.ParameterType.VECTOR2: count = 2; break;
                case AbstractParameter.ParameterType.VECTOR3: count = 3; break;
                case AbstractParameter.ParameterType.VECTOR4:
                case AbstractParameter.ParameterType.QUATERNION:
                case AbstractParameter.ParameterType.COLOR: count = 4; break;
                default:
                    Helpers.Log("VectorInputView on '" + name + "' got an unsupported parameter type " + m_type + ".", Helpers.logMsgType.WARNING);
                    return;
            }

            m_values = new float[count];
            if (!ReadValues())
            {
                Helpers.Log("VectorInputView on '" + name + "': parameter '" + m_parameter.name + "' does not match its type " + m_type + ".", Helpers.logMsgType.WARNING);
                return;
            }

            Transform container = m_fieldContainer != null ? m_fieldContainer : transform;
            m_fields = new TMP_InputField[count];
            m_endEditHandlers = new UnityAction<string>[count];

            for (int i = 0; i < count; i++)
            {
                TMP_InputField field = Instantiate(m_fieldPrefab, container);
                m_fields[i] = field;
                field.SetTextWithoutNotify(m_values[i].ToString());

                int index = i; // capture current index for the handler
                m_endEditHandlers[i] = delegate { OnEndEdit(index); };
                field.onEndEdit.AddListener(m_endEditHandlers[i]);

                field.caretPosition = field.text.Length;
            }

            Subscribe();
        }

        //! Copies the parameter value into the working copy. False if the parameter has the wrong class.
        private bool ReadValues()
        {
            switch (m_type)
            {
                case AbstractParameter.ParameterType.VECTOR2: {
                        Parameter<Vector2> p = m_parameter as Parameter<Vector2>;
                        if (p == null) return false;
                        Vector2 v = p.value;
                        for (int i = 0; i < 2; i++) m_values[i] = v[i];
                    }
                    return true;
                case AbstractParameter.ParameterType.VECTOR3: {
                        Parameter<Vector3> p = m_parameter as Parameter<Vector3>;
                        if (p == null) return false;
                        Vector3 v = p.value;
                        for (int i = 0; i < 3; i++) m_values[i] = v[i];
                    }
                    return true;
                case AbstractParameter.ParameterType.VECTOR4: {
                        Parameter<Vector4> p = m_parameter as Parameter<Vector4>;
                        if (p == null) return false;
                        Vector4 v = p.value;
                        for (int i = 0; i < 4; i++) m_values[i] = v[i];
                    }
                    return true;
                case AbstractParameter.ParameterType.QUATERNION: {
                        Parameter<Quaternion> p = m_parameter as Parameter<Quaternion>;
                        if (p == null) return false;
                        Quaternion v = p.value;
                        for (int i = 0; i < 4; i++) m_values[i] = v[i];
                    }
                    return true;
                case AbstractParameter.ParameterType.COLOR: {
                        Parameter<Color> p = m_parameter as Parameter<Color>;
                        if (p == null) return false;
                        Color v = p.value;
                        for (int i = 0; i < 4; i++) m_values[i] = v[i];
                    }
                    return true;
            }
            return false;
        }

        //! Writes the working copy into the parameter (raises hasChanged).
        private void WriteValues()
        {
            switch (m_type)
            {
                case AbstractParameter.ParameterType.VECTOR2:
                    ((Parameter<Vector2>)m_parameter).setValue(new Vector2(m_values[0], m_values[1]));
                    break;
                case AbstractParameter.ParameterType.VECTOR3:
                    ((Parameter<Vector3>)m_parameter).setValue(new Vector3(m_values[0], m_values[1], m_values[2]));
                    break;
                case AbstractParameter.ParameterType.VECTOR4:
                    ((Parameter<Vector4>)m_parameter).setValue(new Vector4(m_values[0], m_values[1], m_values[2], m_values[3]));
                    break;
                case AbstractParameter.ParameterType.QUATERNION:
                    ((Parameter<Quaternion>)m_parameter).setValue(new Quaternion(m_values[0], m_values[1], m_values[2], m_values[3]));
                    break;
                case AbstractParameter.ParameterType.COLOR:
                    ((Parameter<Color>)m_parameter).setValue(new Color(m_values[0], m_values[1], m_values[2], m_values[3]));
                    break;
            }
        }

        private void OnEndEdit(int index)
        {
            float parsedValue = float.Parse(m_fields[index].text);

            if (m_type == AbstractParameter.ParameterType.COLOR)
            {
                m_values[index] = Mathf.Clamp(parsedValue, 0, 255);
                WriteValues();
                m_fields[index].SetTextWithoutNotify(m_values[index].ToString());
            }
            else
            {
                m_values[index] = parsedValue;
                WriteValues();
            }
        }

        //! Called when the parameter changed: refreshes the working copy and all fields.
        private void OnParameterChanged()
        {
            if (!ReadValues())
                return;
            for (int i = 0; i < m_fields.Length; i++)
                m_fields[i].SetTextWithoutNotify(m_values[i].ToString());
        }

        private void Subscribe()
        {
            switch (m_type)
            {
                case AbstractParameter.ParameterType.VECTOR2: Subscribe((Parameter<Vector2>)m_parameter); break;
                case AbstractParameter.ParameterType.VECTOR3: Subscribe((Parameter<Vector3>)m_parameter); break;
                case AbstractParameter.ParameterType.VECTOR4: Subscribe((Parameter<Vector4>)m_parameter); break;
                case AbstractParameter.ParameterType.QUATERNION: Subscribe((Parameter<Quaternion>)m_parameter); break;
                case AbstractParameter.ParameterType.COLOR: Subscribe((Parameter<Color>)m_parameter); break;
            }
        }

        private void Subscribe<T>(Parameter<T> parameter) where T : struct
        {
            EventHandler<T> handler = delegate { OnParameterChanged(); };
            parameter.hasChanged += handler;
            m_unsubscribe = delegate { parameter.hasChanged -= handler; };
        }

        protected override void OnDestroy()
        {
            if (m_unsubscribe != null)
                m_unsubscribe();

            if (m_fields != null)
            {
                for (int i = 0; i < m_fields.Length; i++)
                {
                    if (m_fields[i] != null && m_endEditHandlers[i] != null)
                        m_fields[i].onEndEdit.RemoveListener(m_endEditHandlers[i]);
                }
            }
            base.OnDestroy();
        }
    }
}
