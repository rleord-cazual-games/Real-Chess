using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class UnbreakableComboController : MonoSingleton<UnbreakableComboController>
	{
		[Serializable]
		public class UnbreakableComboCharacterSetup
		{
			public bool m_enabled = true;

			public CharacterDefines.Type m_character;

			public string m_abilityNameStringID = string.Empty;

			public string m_abilityName = string.Empty;
		}

		[SerializeField]
		private UnbreakableComboCharacterSetup[] m_characterSetups;

		public bool CharacterHasUnbreakableCombo(CharacterDefines.Type character)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				if (m_characterSetups[i].m_character == character && m_characterSetups[i].m_enabled)
				{
					return true;
				}
			}
			return false;
		}

		public bool GetName(CharacterDefines.Type character, ref string name)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				if (m_characterSetups[i].m_character == character && m_characterSetups[i].m_enabled)
				{
					name = HLLanguage.Strings.GetString(m_characterSetups[i].m_abilityNameStringID);
					return true;
				}
			}
			return false;
		}

		public void UpdateStrings(HLLanguageStrings languageStrings)
		{
			for (int i = 0; i < m_characterSetups.Length; i++)
			{
				LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_characterSetups[i].m_abilityNameStringID);
				m_characterSetups[i].m_abilityName = languageStrings.GetString(stringID);
			}
		}
	}
}
