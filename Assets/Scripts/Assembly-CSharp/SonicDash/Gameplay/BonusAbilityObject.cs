using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class BonusAbilityObject : MonoBehaviour
	{
		[SerializeField]
		private CharacterDefines.Type m_affectsCharacterType;

		[SerializeField]
		protected bool m_unlocked;

		[SerializeField]
		private string m_abilityNameStringID = string.Empty;

		[SerializeField]
		private string m_abilityName = string.Empty;

		[SerializeField]
		private string m_abilityNameShortStringID = string.Empty;

		[SerializeField]
		private string m_abilityNameShort = string.Empty;

		[SerializeField]
		private string m_abilityValuePrefix = string.Empty;

		public bool Unlocked
		{
			get
			{
				return m_unlocked;
			}
			set
			{
				m_unlocked = value;
			}
		}

		public CharacterDefines.Type AffectsCharacterType
		{
			get
			{
				return m_affectsCharacterType;
			}
			set
			{
				m_affectsCharacterType = value;
			}
		}

		public string AbilityValuePrefix
		{
			get
			{
				return m_abilityValuePrefix;
			}
			set
			{
				m_abilityValuePrefix = value;
			}
		}

		public string AbilityName
		{
			get
			{
				return m_abilityName;
			}
			set
			{
				m_abilityName = value;
			}
		}

		public string AbilityNameStringID
		{
			get
			{
				return m_abilityNameStringID;
			}
			set
			{
				m_abilityNameStringID = value;
			}
		}

		public string AbilityNameShort
		{
			get
			{
				return m_abilityNameShort;
			}
			set
			{
				m_abilityNameShort = value;
			}
		}

		public string AbilityNameShortStringID
		{
			get
			{
				return m_abilityNameShortStringID;
			}
			set
			{
				m_abilityNameShortStringID = value;
			}
		}

		public void UpdateStrings(HLLanguageStrings languageStrings)
		{
			LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_abilityNameStringID);
			m_abilityName = languageStrings.GetString(stringID);
			LanguageStringIdentifier stringID2 = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_abilityNameShortStringID);
			m_abilityNameShort = languageStrings.GetString(stringID2);
		}
	}
}
