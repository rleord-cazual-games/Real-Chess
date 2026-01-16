using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.Player.Components;
using SonicDash.Progress;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class CharacterSelectedInfo : MonoSingleton<CharacterSelectedInfo>
	{
		public struct AbilityLevelInfo
		{
			public Color m_backgroundGradientStart;

			public Color m_backgroundGradientEnd;

			public Color m_lvlColor;

			public Color m_textColor;

			public Color m_valueGradientStart;

			public Color m_valueGradientEnd;
		}

		private static CharacterDefines.Type s_character = CharacterDefines.Type.Sonic;

		private static LanguageStringIdentifier s_name = LanguageStringIdentifier.NAME_SONIC;

		private static string s_nameString = "Name";

		private static string s_abilityShortDescription = "Ability Description";

		private static string s_scoreBonusShortDescription = string.Empty;

		private static string[] s_scoreBonusValues;

		private static AbilityLevelInfo[] s_abilitiesLevelsValues;

		private static int s_nextLevel;

		private static bool s_nextLevelSpecial;

		private static string s_purchaseCharacterCost = "0";

		private static string s_upgradeAbilityCost = "0";

		[SerializeField]
		private int[] m_specialLevels;

		[SerializeField]
		private Color m_abilityGradientNormalStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientNormalEnd = Color.black;

		[SerializeField]
		private Color m_abilityColorLevelNormal = Color.black;

		[SerializeField]
		private Color m_abilityColorTextNormal = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueNormalStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueNormalEnd = Color.black;

		[SerializeField]
		private Color m_abilityGradientSpecialStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientSpecialEnd = Color.black;

		[SerializeField]
		private Color m_abilityColorLevelSpecial = Color.black;

		[SerializeField]
		private Color m_abilityColorTextSpecial = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueSpecialStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueSpecialEnd = Color.black;

		[SerializeField]
		private Color m_abilityGradientOwnedStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientOwnedEnd = Color.black;

		[SerializeField]
		private Color m_abilityColorLevelOwned = Color.black;

		[SerializeField]
		private Color m_abilityColorTextOwned = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueOwnedStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueOwnedEnd = Color.black;

		[SerializeField]
		private Color m_abilityGradientCurrentStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientCurrentEnd = Color.black;

		[SerializeField]
		private Color m_abilityColorLevelCurrent = Color.black;

		[SerializeField]
		private Color m_abilityColorTextCurrent = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueCurrentStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueCurrentEnd = Color.black;

		[SerializeField]
		private Color m_abilityGradientNextStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientNextEnd = Color.black;

		[SerializeField]
		private Color m_abilityColorLevelNext = Color.black;

		[SerializeField]
		private Color m_abilityColorTextNext = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueNextStart = Color.black;

		[SerializeField]
		private Color m_abilityGradientValueNextEnd = Color.black;

		public CharacterDefines.Type Type
		{
			get
			{
				return s_character;
			}
		}

		public LanguageStringIdentifier Name
		{
			get
			{
				return s_name;
			}
		}

		public string NameString
		{
			get
			{
				return s_nameString;
			}
			set
			{
			}
		}

		public string AbilityShortDescription
		{
			get
			{
				return s_abilityShortDescription;
			}
			set
			{
			}
		}

		public string ScoreBonusShortDescription
		{
			get
			{
				return s_scoreBonusShortDescription;
			}
			set
			{
			}
		}

		public string[] ScoreBonusValueLevels
		{
			get
			{
				return s_scoreBonusValues;
			}
			set
			{
			}
		}

		public AbilityLevelInfo[] AbilitiesLevelsInfo
		{
			get
			{
				return s_abilitiesLevelsValues;
			}
		}

		public int NextLevel
		{
			get
			{
				return s_nextLevel;
			}
		}

		public bool NextLevelSpecial
		{
			get
			{
				return s_nextLevelSpecial;
			}
		}

		public string NextLevelScoreBonusValue
		{
			get
			{
				if (s_nextLevel >= 0 && s_scoreBonusValues != null && s_nextLevel < s_scoreBonusValues.Length)
				{
					return s_scoreBonusValues[s_nextLevel];
				}
				return string.Empty;
			}
			set
			{
			}
		}

		public string PurchaseCharacterCost
		{
			get
			{
				return s_purchaseCharacterCost;
			}
			set
			{
			}
		}

		public string UpgradeAbilityCost
		{
			get
			{
				return s_upgradeAbilityCost;
			}
			set
			{
			}
		}

		public int SelectedCharacterLevel
		{
			get
			{
				return MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(s_character);
			}
			private set
			{
			}
		}

		public string XPvalue(int level)
		{
			if (level == MonoSingleton<CharacterAbilityLevels>.Instance.firstAbilityLockedLevel)
			{
				return MonoSingleton<ProgressLadderManager>.Instance.CharacterFirstEvolveXP.ToString();
			}
			if (level == MonoSingleton<CharacterAbilityLevels>.Instance.secondAbilityLockedLevel)
			{
				return MonoSingleton<ProgressLadderManager>.Instance.CharacterSecondEvolveXP.ToString();
			}
			return MonoSingleton<ProgressLadderManager>.Instance.CharacterFinalEvolveXP.ToString();
		}

		public void DialogShutdown()
		{
			CharacterSelectPage.Instance.UpdateCharacterSelected();
		}

		public void SelectedCharacter(CharacterDefines.Type selected)
		{
			if (DialogSystem.Instance.CurrentPageID == -313250105 || DialogSystem.Instance.NextPageID == -313250105)
			{
				return;
			}
			s_character = selected;
			s_nextLevelSpecial = false;
			if (selected != CharacterDefines.Type.None)
			{
				int characterID = CharacterDefines.GetCharacterID(s_character);
				s_name = CharacterDefines.GetLocalisedName(s_character);
				s_nameString = HLLanguage.Strings.GetString(s_name);
				s_abilityShortDescription = HLLanguage.Strings.GetString(CharacterDefines.GetLocalisedSignatureAbility(s_character, true, false));
				s_scoreBonusShortDescription = HLLanguage.Strings.GetString(MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierNameShortStringId(s_character));
				int upgradableLevel = MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableLevel(s_character);
				s_nextLevel = upgradableLevel + 1;
				int num = MonoSingleton<CharacterAbilityLevels>.Instance.GetNumUpgradeLevels(s_character) - 1;
				s_scoreBonusValues = new string[num + 1];
				s_abilitiesLevelsValues = new AbilityLevelInfo[num + 1];
				for (int i = 0; i <= num; i++)
				{
					s_scoreBonusValues[i] = string.Format("+{0}%", ((MonoSingleton<CharacterAbilityLevels>.Instance.m_CharacterAbilityLevelsAmounts[characterID].GetScoreMultiplierAtLevel(i) - 1f) * 100f).ToString());
					bool flag = false;
					for (int j = 0; j < m_specialLevels.Length; j++)
					{
						if (i == m_specialLevels[j])
						{
							if (i == s_nextLevel)
							{
								s_nextLevelSpecial = true;
							}
							flag = true;
						}
					}
					if (i < upgradableLevel)
					{
						s_abilitiesLevelsValues[i].m_backgroundGradientStart = m_abilityGradientOwnedStart;
						s_abilitiesLevelsValues[i].m_backgroundGradientEnd = m_abilityGradientOwnedEnd;
						s_abilitiesLevelsValues[i].m_lvlColor = m_abilityColorLevelOwned;
						s_abilitiesLevelsValues[i].m_textColor = m_abilityColorTextOwned;
						s_abilitiesLevelsValues[i].m_valueGradientStart = m_abilityGradientValueOwnedStart;
						s_abilitiesLevelsValues[i].m_valueGradientEnd = m_abilityGradientValueOwnedEnd;
					}
					else if (i == upgradableLevel)
					{
						s_abilitiesLevelsValues[i].m_backgroundGradientStart = m_abilityGradientCurrentStart;
						s_abilitiesLevelsValues[i].m_backgroundGradientEnd = m_abilityGradientCurrentEnd;
						s_abilitiesLevelsValues[i].m_lvlColor = m_abilityColorLevelCurrent;
						s_abilitiesLevelsValues[i].m_textColor = m_abilityColorTextCurrent;
						s_abilitiesLevelsValues[i].m_valueGradientStart = m_abilityGradientValueCurrentStart;
						s_abilitiesLevelsValues[i].m_valueGradientEnd = m_abilityGradientValueCurrentEnd;
					}
					else if (i == upgradableLevel + 1)
					{
						s_abilitiesLevelsValues[i].m_backgroundGradientStart = m_abilityGradientNextStart;
						s_abilitiesLevelsValues[i].m_backgroundGradientEnd = m_abilityGradientNextEnd;
						s_abilitiesLevelsValues[i].m_lvlColor = m_abilityColorLevelNext;
						s_abilitiesLevelsValues[i].m_textColor = m_abilityColorTextNext;
						s_abilitiesLevelsValues[i].m_valueGradientStart = m_abilityGradientValueNextStart;
						s_abilitiesLevelsValues[i].m_valueGradientEnd = m_abilityGradientValueNextEnd;
					}
					else if (flag)
					{
						s_abilitiesLevelsValues[i].m_backgroundGradientStart = m_abilityGradientSpecialStart;
						s_abilitiesLevelsValues[i].m_backgroundGradientEnd = m_abilityGradientSpecialEnd;
						s_abilitiesLevelsValues[i].m_lvlColor = m_abilityColorLevelSpecial;
						s_abilitiesLevelsValues[i].m_textColor = m_abilityColorTextSpecial;
						s_abilitiesLevelsValues[i].m_valueGradientStart = m_abilityGradientValueSpecialStart;
						s_abilitiesLevelsValues[i].m_valueGradientEnd = m_abilityGradientValueSpecialEnd;
					}
					else
					{
						s_abilitiesLevelsValues[i].m_backgroundGradientStart = m_abilityGradientNormalStart;
						s_abilitiesLevelsValues[i].m_backgroundGradientEnd = m_abilityGradientNormalEnd;
						s_abilitiesLevelsValues[i].m_lvlColor = m_abilityColorLevelNormal;
						s_abilitiesLevelsValues[i].m_textColor = m_abilityColorTextNormal;
						s_abilitiesLevelsValues[i].m_valueGradientStart = m_abilityGradientValueNormalStart;
						s_abilitiesLevelsValues[i].m_valueGradientEnd = m_abilityGradientValueNormalEnd;
					}
					if (flag)
					{
						s_abilitiesLevelsValues[i].m_valueGradientStart = m_abilityGradientValueSpecialStart;
						s_abilitiesLevelsValues[i].m_valueGradientEnd = m_abilityGradientValueSpecialEnd;
					}
				}
				TeamSwapCharacterInformation component = GetComponent<TeamSwapCharacterInformation>();
				if (component != null)
				{
					component.UpdateValues(MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(selected));
					BroadcastMessage("OnCharacterChange", selected, SendMessageOptions.DontRequireReceiver);
				}
			}
			RefreshUpgradeAbilityButton();
		}

		public void PurchaseCharacter()
		{
			MonoSingleton<CharacterUnLocks>.Instance.PurchaseCharacter(s_character, false);
		}

		public void UpgradeAbilityLevel()
		{
			CharacterSelectPage.Instance.UpgradeAbilityLevel();
		}

		private void RefreshUpgradeAbilityButton()
		{
			if (!MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(s_character))
			{
				s_purchaseCharacterCost = MonoSingleton<CharacterUnLocks>.Instance.GetCharacterCost(s_character).ToString();
			}
			else if (MonoSingleton<CharacterAbilityLevels>.Instance.CanUpgrade(s_character))
			{
				s_upgradeAbilityCost = MonoSingleton<CharacterAbilityLevels>.Instance.CalcNextAbilityLevelCost(s_character).ToString();
			}
		}
	}
}
