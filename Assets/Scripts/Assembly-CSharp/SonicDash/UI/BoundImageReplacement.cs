using System;
using SonicDash.Constants;
using SonicDash.Player.Components;
using SonicDash.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	[RequireComponent(typeof(PropertyBinding))]
	[RequireComponent(typeof(Image))]
	public class BoundImageReplacement : BoundPropertyModifier
	{
		[Serializable]
		protected class ImageReplacement
		{
			public CharacterDefines.Type m_character;

			public Sprite m_sprite;
		}

		[SerializeField]
		private ImageReplacement[] m_replacementImages = new ImageReplacement[EnumUtilities.GetCount<CharacterDefines.Type>()];

		[SerializeField]
		private PropertyBinding m_propertyBinding;

		private Image m_image;

		private new void Awake()
		{
			base.Awake();
			if (m_propertyBinding == null)
			{
				m_propertyBinding = GetComponent<PropertyBinding>();
			}
			if (m_image == null)
			{
				m_image = GetComponent<Image>();
			}
			if (!m_propertyBinding.enabled)
			{
				m_propertyBinding.enabled = true;
			}
		}

		private new void OnEnable()
		{
			if (!m_propertyBinding.enabled)
			{
				m_propertyBinding.enabled = true;
			}
			base.OnEnable();
		}

		private void OnDisable()
		{
			if (!m_propertyBinding.enabled)
			{
				m_propertyBinding.enabled = true;
			}
		}

		public override void OnCharacterChange()
		{
			base.OnCharacterChange();
		}

		public override void OnCharacterChange(CharacterDefines.Type character)
		{
			if (m_propertyBinding == null)
			{
				m_propertyBinding = GetComponent<PropertyBinding>();
			}
			if (m_replacementImages[(int)character].m_sprite == null)
			{
				if (!m_propertyBinding.enabled)
				{
					m_propertyBinding.enabled = true;
				}
				m_propertyBinding.UpdateTarget();
				return;
			}
			if (m_characterInfo == null)
			{
				m_characterInfo = GetComponentInParent<TeamSwapCharacterInformation>();
			}
			m_propertyBinding.enabled = false;
			if (m_image == null)
			{
				m_image = GetComponent<Image>();
			}
			m_image.sprite = m_replacementImages[(int)character].m_sprite;
		}
	}
}
