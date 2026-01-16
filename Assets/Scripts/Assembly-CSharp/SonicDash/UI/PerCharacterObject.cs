using System;
using SonicDash.Constants;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.UI
{
	public class PerCharacterObject : BoundPropertyModifier
	{
		[Serializable]
		protected class CharacterChildObjects
		{
			public CharacterDefines.Type m_character;

			public GameObject[] m_children;
		}

		[SerializeField]
		private CharacterChildObjects[] m_characterChildObjects = new CharacterChildObjects[EnumUtilities.GetCount<CharacterDefines.Type>()];

		private new void OnEnable()
		{
			base.OnEnable();
		}

		public override void OnCharacterChange()
		{
			base.OnCharacterChange();
		}

		public override void OnCharacterChange(CharacterDefines.Type character)
		{
			for (int i = 0; i < m_characterChildObjects.Length; i++)
			{
				for (int j = 0; j < m_characterChildObjects[i].m_children.Length; j++)
				{
					if (m_characterChildObjects[i].m_children[j] != null)
					{
						m_characterChildObjects[i].m_children[j].SetActive(false);
					}
				}
			}
			if (m_characterChildObjects[(int)character].m_children.Length == 0)
			{
				return;
			}
			for (int k = 0; k < m_characterChildObjects[(int)character].m_children.Length; k++)
			{
				if (m_characterChildObjects[(int)character].m_children[k] != null)
				{
					m_characterChildObjects[(int)character].m_children[k].SetActive(true);
				}
			}
		}
	}
}
