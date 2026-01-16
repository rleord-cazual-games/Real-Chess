using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using UnityEngine;

public class BonusReviveController : MonoSingleton<BonusReviveController>
{
	[Serializable]
	public class BonusReviveCharacterSetup
	{
		public bool m_enabled = true;

		public CharacterDefines.Type m_character;

		public int m_bonusRevives;

		public string m_abilityNameStringID = string.Empty;

		public string m_abilityName = string.Empty;

		private int m_currentRevives;

		public bool UseRevive()
		{
			if (m_enabled && m_currentRevives > 0)
			{
				m_currentRevives--;
				return true;
			}
			return false;
		}

		public bool CanUseRevive()
		{
			if (m_enabled && m_currentRevives > 0)
			{
				return true;
			}
			return false;
		}

		public void Reset()
		{
			m_currentRevives = m_bonusRevives;
		}
	}

	[SerializeField]
	private BonusReviveCharacterSetup[] m_characterSetups;

	public void Reset(CharacterDefines.Type character)
	{
		BonusReviveCharacterSetup characterRevive = GetCharacterRevive(character);
		if (characterRevive != null)
		{
			characterRevive.Reset();
		}
	}

	public bool UseCharacterBonusRevive(CharacterDefines.Type character)
	{
		BonusReviveCharacterSetup characterRevive = GetCharacterRevive(character);
		if (characterRevive != null)
		{
			return characterRevive.UseRevive();
		}
		return false;
	}

	public bool CanUseCharacterBonusRevive(CharacterDefines.Type character)
	{
		BonusReviveCharacterSetup characterRevive = GetCharacterRevive(character);
		if (characterRevive != null)
		{
			return characterRevive.CanUseRevive();
		}
		return false;
	}

	public bool GetName(CharacterDefines.Type character, ref string name)
	{
		BonusReviveCharacterSetup characterRevive = GetCharacterRevive(character);
		if (characterRevive != null)
		{
			name = HLLanguage.Strings.GetString(characterRevive.m_abilityNameStringID);
			return true;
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

	private BonusReviveCharacterSetup GetCharacterRevive(CharacterDefines.Type character)
	{
		for (int i = 0; i < m_characterSetups.Length; i++)
		{
			if (m_characterSetups[i].m_character == character)
			{
				return m_characterSetups[i];
			}
		}
		return null;
	}
}
