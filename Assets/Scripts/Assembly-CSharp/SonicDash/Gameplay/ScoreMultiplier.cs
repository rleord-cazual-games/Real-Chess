using System;
using Hardlight.Localisation;
using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class ScoreMultiplier : MonoBehaviour
	{
		[SerializeField]
		private CharacterDefines.Type m_affectsCharacterType;

		[SerializeField]
		private Scoring.ScoreCriteria m_affectsScoreModifier;

		[SerializeField]
		private float[] m_multiplierValues = new float[1] { 1f };

		[SerializeField]
		private bool m_onlyActiveDuringDash;

		public string m_abilityNameStringID = string.Empty;

		public string m_abilityNameShortStringID = string.Empty;

		[SerializeField]
		private string m_abilityMultiplierStringID = string.Empty;

		public string m_abilityName = string.Empty;

		public string m_abilityNameShort = string.Empty;

		public string m_abilityValuePrefix = string.Empty;

		public int CurrentLevel
		{
			get
			{
				return PlayerState.Instance.GetCharacterState(m_affectsCharacterType).UpgradableLevel;
			}
		}

		public Scoring.ScoreCriteria AffectsScoreModifier
		{
			get
			{
				return m_affectsScoreModifier;
			}
			set
			{
				m_affectsScoreModifier = value;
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

		public string AbilityMultiplierStringID
		{
			get
			{
				return m_abilityMultiplierStringID;
			}
			private set
			{
				m_abilityMultiplierStringID = value;
			}
		}

		public bool OnlyActiveDuringDash
		{
			get
			{
				return m_onlyActiveDuringDash;
			}
			set
			{
				m_onlyActiveDuringDash = value;
			}
		}

		public int GetNumMultipliers()
		{
			return m_multiplierValues.Length;
		}

		public float GetMultiplier()
		{
			return m_multiplierValues[Math.Min(CurrentLevel, m_multiplierValues.Length - 1)];
		}

		public float GetMultiplierAtLevel(int level)
		{
			return m_multiplierValues[Math.Min(level, m_multiplierValues.Length - 1)];
		}

		public float GetNextMultiplier()
		{
			return m_multiplierValues[Math.Min(CurrentLevel + 1, m_multiplierValues.Length - 1)];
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
