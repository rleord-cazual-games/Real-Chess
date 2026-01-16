using System;
using SonicDash.Constants;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.UI
{
	[RequireComponent(typeof(PropertyBinding))]
	[RequireComponent(typeof(RectTransform))]
	public class BoundImageOffsets : BoundPropertyModifier
	{
		[Serializable]
		protected class PropertyOffset
		{
			public CharacterDefines.Type m_character;

			public float m_xPosition;

			public float m_yPosition;

			public float m_rotation;

			public float m_xScale;

			public float m_yScale;

			public float m_xAnchorMin;

			public float m_xAnchorMax;

			public float m_yAnchorMin;

			public float m_yAnchorMax;

			public float m_xPivot;

			public float m_yPivot;

			public float m_width;

			public float m_height;
		}

		[SerializeField]
		private PropertyOffset m_defaultValues = new PropertyOffset();

		[SerializeField]
		private PropertyOffset[] m_offsets = new PropertyOffset[EnumUtilities.GetCount<CharacterDefines.Type>()];

		public override void OnCharacterChange()
		{
			base.OnCharacterChange();
		}

		public override void OnCharacterChange(CharacterDefines.Type character)
		{
			RectTransform component = GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(m_defaultValues.m_xPosition + m_offsets[(int)character].m_xPosition, m_defaultValues.m_yPosition + m_offsets[(int)character].m_yPosition);
			component.localEulerAngles = new Vector3(component.localEulerAngles.x, component.localEulerAngles.y, m_defaultValues.m_rotation + m_offsets[(int)character].m_rotation);
			component.localScale = new Vector3(m_defaultValues.m_xScale + m_offsets[(int)character].m_xScale, m_defaultValues.m_yScale + m_offsets[(int)character].m_yScale, 1f);
			component.pivot = new Vector2(m_defaultValues.m_xPivot + m_offsets[(int)character].m_xPivot, m_defaultValues.m_yPivot + m_offsets[(int)character].m_yPivot);
			component.anchorMin = new Vector2(m_defaultValues.m_xAnchorMin + m_offsets[(int)character].m_xAnchorMin, m_defaultValues.m_yAnchorMin + m_offsets[(int)character].m_yAnchorMin);
			component.anchorMax = new Vector2(m_defaultValues.m_xAnchorMax + m_offsets[(int)character].m_xAnchorMax, m_defaultValues.m_yAnchorMax + m_offsets[(int)character].m_yAnchorMax);
			component.sizeDelta = new Vector2(m_defaultValues.m_width + m_offsets[(int)character].m_width, m_defaultValues.m_height + m_offsets[(int)character].m_height);
		}
	}
}
