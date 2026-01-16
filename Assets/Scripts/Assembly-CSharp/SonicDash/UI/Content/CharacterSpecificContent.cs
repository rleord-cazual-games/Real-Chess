using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class CharacterSpecificContent : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] m_characterContent;

		[SerializeField]
		private GameObject m_characterContentLocked;

		[SerializeField]
		private CharacterDefines.Type[] m_extraContentTypes;

		[SerializeField]
		private GameObject[] m_extraContentObjects;

		private CharacterDefines.Type m_character;

		public CharacterDefines.Type GetCharacter()
		{
			return m_character;
		}

		public void SetCharacter(CharacterDefines.Type character)
		{
			m_character = character;
			RefreshContent();
		}

		public GameObject GetCharacterContent()
		{
			if (m_character == CharacterDefines.Type.None)
			{
				return null;
			}
			return m_characterContent[(int)m_character];
		}

		public virtual void RefreshContent()
		{
			for (int i = 0; i < m_characterContent.Length; i++)
			{
				if (m_characterContent[i] != null)
				{
					m_characterContent[i].SetActive(m_character == (CharacterDefines.Type)i);
				}
			}
			if (m_extraContentTypes == null || m_extraContentObjects == null || m_extraContentTypes.Length != m_extraContentObjects.Length)
			{
				return;
			}
			for (int j = 0; j < m_extraContentObjects.Length; j++)
			{
				if (m_extraContentObjects[j] != null)
				{
					m_extraContentObjects[j].SetActive(m_character == m_extraContentTypes[j]);
				}
			}
		}

		public void Lock(bool bLock)
		{
			if (m_characterContentLocked != null)
			{
				m_characterContentLocked.SetActive(bLock);
			}
		}
	}
}
