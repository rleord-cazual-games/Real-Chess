using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Progress;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.Player.Components
{
	public class TeamSwapCharacterInformation : MonoBehaviour
	{
		[SerializeField]
		public Color m_gradientStart;

		[SerializeField]
		public Color m_gradientEnd;

		[SerializeField]
		public Color m_characterAccentColor;

		[SerializeField]
		public Color m_panelBaseColour;

		[SerializeField]
		public Sprite m_junctionImage;

		[SerializeField]
		public Sprite m_backgroundImage;

		[SerializeField]
		public Sprite m_characterImage;

		[SerializeField]
		public Sprite m_characterButtonImage;

		[SerializeField]
		public int m_unlocksAtLevel;

		public CharacterDefines.Type m_character;

		[SerializeField]
		private LanguageStringIdentifier m_name;

		[SerializeField]
		private LanguageStringIdentifier m_abilityDescription;

		[SerializeField]
		private LanguageStringIdentifier m_abilityShortDescription;

		[SerializeField]
		private LanguageStringIdentifier m_abilityLongDescription;

		[SerializeField]
		private LanguageStringIdentifier m_abilityUpgradeDescription;

		[SerializeField]
		private LanguageStringIdentifier m_scoreBonusDescription;

		[SerializeField]
		private LanguageStringIdentifier m_scoreBonusShortDescription;

		[SerializeField]
		private LanguageStringIdentifier m_scoreBonusLongDescription;

		[SerializeField]
		private LanguageStringIdentifier m_scoreMultiplierType;

		[SerializeField]
		private bool m_usedInGame = true;

		[SerializeField]
		public List<ProgressLadderMasterColours.ProgressLadderPanelColoursListElement> m_progressLaddderPanelColours;

		[SerializeField]
		public List<ProgressLadderMasterColours.ProgressLadderRewardColoursListElement> m_progressLaddderRewardColours;

		public CharacterDefines.Type Character
		{
			get
			{
				return m_character;
			}
		}

		public LanguageStringIdentifier Name
		{
			get
			{
				return m_name;
			}
		}

		public LanguageStringIdentifier AbilityDescription
		{
			get
			{
				return m_abilityDescription;
			}
		}

		public LanguageStringIdentifier AbilityShortDescription
		{
			get
			{
				return m_abilityShortDescription;
			}
		}

		public LanguageStringIdentifier AbilityLongDescription
		{
			get
			{
				return m_abilityLongDescription;
			}
		}

		public LanguageStringIdentifier UpgradeAbilityDescription
		{
			get
			{
				return m_abilityUpgradeDescription;
			}
		}

		public LanguageStringIdentifier ScoreBonusDescription
		{
			get
			{
				return m_scoreBonusDescription;
			}
		}

		public LanguageStringIdentifier ScoreBonusShortDescription
		{
			get
			{
				return m_scoreBonusShortDescription;
			}
		}

		public LanguageStringIdentifier ScoreBonusLongDescription
		{
			get
			{
				return m_scoreBonusLongDescription;
			}
		}

		public LanguageStringIdentifier scoreMultiplierType
		{
			get
			{
				return m_scoreMultiplierType;
			}
		}

		public Sprite JunctionImage
		{
			get
			{
				return m_junctionImage;
			}
		}

		public Sprite BackgroundImage
		{
			get
			{
				return m_backgroundImage;
			}
		}

		public Color GradientStart
		{
			get
			{
				return m_gradientStart;
			}
		}

		public Color GradientEnd
		{
			get
			{
				return m_gradientEnd;
			}
		}

		public Color AccentColour
		{
			get
			{
				return m_characterAccentColor;
			}
		}

		public int GetLevel()
		{
			if (PlayerState.Instance != null)
			{
				return PlayerState.Instance.GetCharacterState(m_character).UpgradableLevel + 1;
			}
			return 1;
		}

		public void UpdateValues(TeamSwapCharacterInformation other)
		{
			Utilities.DeepCopy_Slow(other, this);
		}

		private void OnEnable()
		{
			CharacterDefines.Type type = CharacterDefines.Type.None;
			if (m_usedInGame)
			{
				if (MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
				{
					type = MonoSingleton<Team>.Instance.CurrentCharacter.GetCharacterType();
				}
			}
			else
			{
				type = MonoSingleton<CharacterSelectedInfo>.Instance.Type;
			}
			if (type != CharacterDefines.Type.None && MonoSingleton<CharacterInformationController>.Instance != null)
			{
				UpdateValues(MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(type));
			}
			BroadcastMessage("OnCharacterChange", m_character, SendMessageOptions.DontRequireReceiver);
		}

		public void UpdateLocalisedStrings(CharacterDefines.Type character)
		{
			if (character != CharacterDefines.Type.None)
			{
				m_name = CharacterDefines.GetLocalisedName(character);
				m_abilityDescription = CharacterDefines.GetLocalisedSignatureAbility(character, false, false);
				m_abilityShortDescription = CharacterDefines.GetLocalisedSignatureAbility(character, true, false);
				m_abilityLongDescription = CharacterDefines.GetLocalisedSignatureAbility(character, false, true);
				m_scoreBonusShortDescription = CharacterDefines.GetLocalisedScoreBonusDescription(character, true, false);
				m_scoreBonusLongDescription = CharacterDefines.GetLocalisedScoreBonusDescription(character, false, true);
				m_scoreMultiplierType = CharacterDefines.GetLocalisedScoreMultiplierType(character);
			}
		}

		public void UpdateCharacter(CharacterDefines.Type character)
		{
			if (MonoSingleton<CharacterInformationController>.Instance != null)
			{
				UpdateValues(MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(character));
			}
		}
	}
}
