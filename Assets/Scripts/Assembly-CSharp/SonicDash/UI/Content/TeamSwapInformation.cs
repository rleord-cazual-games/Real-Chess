using System.Collections;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.Player.Components;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class TeamSwapInformation : MonoBehaviour
	{
		private static TeamSwapCharacterInformation[] s_chars = new TeamSwapCharacterInformation[3];

		private static int s_selectedSlot = 0;

		public LanguageStringIdentifier StageScoreMultiplierName
		{
			get
			{
				return MonoSingleton<StageScoreMultiplier>.Instance.GetNextCriteriaStringIdentifier;
			}
			set
			{
			}
		}

		public float StageScoreMultiplierValue
		{
			get
			{
				return MonoSingleton<StageScoreMultiplier>.Instance.GetNextMultiplierValue;
			}
			set
			{
			}
		}

		public bool Slot0_Active
		{
			get
			{
				if (s_chars[0] != null && s_chars[0].m_character == CharacterDefines.Type.None)
				{
					return false;
				}
				return true;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot0_Name
		{
			get
			{
				if (s_chars[0] == null)
				{
					return LanguageStringIdentifier.NAME_SONIC;
				}
				return s_chars[0].Name;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot0_AbilityShortDescription
		{
			get
			{
				if (s_chars[0] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_SHORT;
				}
				return s_chars[0].AbilityShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot0_AbilityLongDescription
		{
			get
			{
				if (s_chars[0] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_LONG;
				}
				return s_chars[0].AbilityLongDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot0_ScoreBonusShortDescription
		{
			get
			{
				if (s_chars[0] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_SHORT;
				}
				return s_chars[0].ScoreBonusShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot0_ScoreBonusLongDescription
		{
			get
			{
				if (s_chars[0] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_LONG;
				}
				return s_chars[0].ScoreBonusLongDescription;
			}
			set
			{
			}
		}

		public Color Slot0_GradientStart
		{
			get
			{
				if (s_chars[0] == null)
				{
					return Color.black;
				}
				return s_chars[0].GradientStart;
			}
			set
			{
			}
		}

		public Color Slot0_GradientEndColor
		{
			get
			{
				if (s_chars[0] == null)
				{
					return Color.black;
				}
				return s_chars[0].GradientEnd;
			}
			set
			{
			}
		}

		public Color Slot0_CharacterAccentColor
		{
			get
			{
				if (s_chars[0] == null)
				{
					return Color.black;
				}
				return s_chars[0].AccentColour;
			}
			set
			{
			}
		}

		public Sprite Slot0_Image
		{
			get
			{
				if (s_chars[0] == null)
				{
					return null;
				}
				return s_chars[0].JunctionImage;
			}
			set
			{
			}
		}

		public Sprite Slot0_CharacterImage
		{
			get
			{
				if (s_chars[0] == null)
				{
					return null;
				}
				return s_chars[0].m_characterImage;
			}
			set
			{
			}
		}

		public CharacterDefines.Type Slot0_Character
		{
			get
			{
				if (s_chars[0] == null)
				{
					return CharacterDefines.Type.None;
				}
				return s_chars[0].m_character;
			}
			set
			{
			}
		}

		public int Slot0_Level
		{
			get
			{
				if (s_chars[0] == null)
				{
					return 0;
				}
				return s_chars[0].GetLevel();
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot0_MultiplierType
		{
			get
			{
				if (s_chars[0] == null)
				{
					return LanguageStringIdentifier.LABEL_MULTIPLIER;
				}
				return s_chars[0].scoreMultiplierType;
			}
			set
			{
			}
		}

		public string Slot0_MultiplierValue
		{
			get
			{
				if (s_chars[0] == null)
				{
					return "+0%";
				}
				float number = 0f;
				MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierValue(s_chars[0].m_character, ref number);
				return string.Format("+{0}%", 100f * (number - 1f));
			}
			set
			{
			}
		}

		public long Slot0_ScoreContribution
		{
			get
			{
				return (!(s_chars[0] == null) && !(MonoSingleton<Scoring>.Instance == null)) ? MonoSingleton<Scoring>.Instance.GetCharacterScore(s_chars[0].m_character) : 0;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot1_Name
		{
			get
			{
				if (s_chars[1] == null)
				{
					return LanguageStringIdentifier.NAME_SONIC;
				}
				return s_chars[1].Name;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot1_AbilityShortDescription
		{
			get
			{
				if (s_chars[1] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_SHORT;
				}
				return s_chars[1].AbilityShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot1_AbilityLongDescription
		{
			get
			{
				if (s_chars[1] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_LONG;
				}
				return s_chars[1].AbilityLongDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot1_ScoreBonusShortDescription
		{
			get
			{
				if (s_chars[1] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_SHORT;
				}
				return s_chars[1].ScoreBonusShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot1_ScoreBonusLongDescription
		{
			get
			{
				if (s_chars[1] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_LONG;
				}
				return s_chars[1].ScoreBonusLongDescription;
			}
			set
			{
			}
		}

		public Color Slot1_GradientStart
		{
			get
			{
				if (s_chars[1] == null)
				{
					return Color.black;
				}
				return s_chars[1].GradientStart;
			}
			set
			{
			}
		}

		public Color Slot1_GradientEndColor
		{
			get
			{
				if (s_chars[1] == null)
				{
					return Color.black;
				}
				return s_chars[1].GradientEnd;
			}
			set
			{
			}
		}

		public Color Slot1_CharacterAccentColor
		{
			get
			{
				if (s_chars[1] == null)
				{
					return Color.black;
				}
				return s_chars[1].AccentColour;
			}
			set
			{
			}
		}

		public Sprite Slot1_Image
		{
			get
			{
				if (s_chars[1] == null)
				{
					return null;
				}
				return s_chars[1].JunctionImage;
			}
			set
			{
			}
		}

		public Sprite Slot1_CharacterImage
		{
			get
			{
				if (s_chars[1] == null)
				{
					return null;
				}
				return s_chars[1].m_characterImage;
			}
			set
			{
			}
		}

		public CharacterDefines.Type Slot1_Character
		{
			get
			{
				if (s_chars[1] == null)
				{
					return CharacterDefines.Type.None;
				}
				return s_chars[1].m_character;
			}
			set
			{
			}
		}

		public int Slot1_Level
		{
			get
			{
				if (s_chars[1] == null)
				{
					return 0;
				}
				return s_chars[1].GetLevel();
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot1_MultiplierType
		{
			get
			{
				if (s_chars[1] == null)
				{
					return LanguageStringIdentifier.LABEL_MULTIPLIER;
				}
				return s_chars[1].scoreMultiplierType;
			}
			set
			{
			}
		}

		public string Slot1_MultiplierValue
		{
			get
			{
				if (s_chars[1] == null)
				{
					return "+0%";
				}
				float number = 0f;
				MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierValue(s_chars[1].m_character, ref number);
				return string.Format("+{0}%", 100f * (number - 1f));
			}
			set
			{
			}
		}

		public long Slot1_ScoreContribution
		{
			get
			{
				return (!(s_chars[1] == null) && !(MonoSingleton<Scoring>.Instance == null)) ? MonoSingleton<Scoring>.Instance.GetCharacterScore(s_chars[1].m_character) : 0;
			}
			set
			{
			}
		}

		public bool Slot2_Active
		{
			get
			{
				if (s_chars[2] != null && s_chars[2].m_character == CharacterDefines.Type.None)
				{
					return false;
				}
				return true;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot2_Name
		{
			get
			{
				if (s_chars[2] == null)
				{
					return LanguageStringIdentifier.NAME_SONIC;
				}
				return s_chars[2].Name;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot2_AbilityShortDescription
		{
			get
			{
				if (s_chars[2] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_SHORT;
				}
				return s_chars[2].AbilityShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot2_AbilityLongDescription
		{
			get
			{
				if (s_chars[2] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_LONG;
				}
				return s_chars[2].AbilityLongDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot2_ScoreBonusShortDescription
		{
			get
			{
				if (s_chars[2] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_SHORT;
				}
				return s_chars[2].ScoreBonusShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot2_ScoreBonusLongDescription
		{
			get
			{
				if (s_chars[2] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_LONG;
				}
				return s_chars[2].ScoreBonusLongDescription;
			}
			set
			{
			}
		}

		public Color Slot2_GradientStart
		{
			get
			{
				if (s_chars[2] == null)
				{
					return Color.black;
				}
				return s_chars[2].GradientStart;
			}
			set
			{
			}
		}

		public Color Slot2_GradientEndColor
		{
			get
			{
				if (s_chars[2] == null)
				{
					return Color.black;
				}
				return s_chars[2].GradientEnd;
			}
			set
			{
			}
		}

		public Color Slot2_CharacterAccentColor
		{
			get
			{
				if (s_chars[2] == null)
				{
					return Color.black;
				}
				return s_chars[2].AccentColour;
			}
			set
			{
			}
		}

		public Sprite Slot2_Image
		{
			get
			{
				if (s_chars[2] == null)
				{
					return null;
				}
				return s_chars[2].JunctionImage;
			}
			set
			{
			}
		}

		public Sprite Slot2_CharacterImage
		{
			get
			{
				if (s_chars[2] == null)
				{
					return null;
				}
				return s_chars[2].m_characterImage;
			}
			set
			{
			}
		}

		public CharacterDefines.Type Slot2_Character
		{
			get
			{
				if (s_chars[2] == null)
				{
					return CharacterDefines.Type.None;
				}
				return s_chars[2].m_character;
			}
			set
			{
			}
		}

		public int Slot2_Level
		{
			get
			{
				if (s_chars[2] == null)
				{
					return 0;
				}
				return s_chars[2].GetLevel();
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Slot2_MultiplierType
		{
			get
			{
				if (s_chars[2] == null)
				{
					return LanguageStringIdentifier.LABEL_MULTIPLIER;
				}
				return s_chars[2].scoreMultiplierType;
			}
			set
			{
			}
		}

		public string Slot2_MultiplierValue
		{
			get
			{
				if (s_chars[2] == null)
				{
					return "+0%";
				}
				float number = 0f;
				MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplierValue(s_chars[2].m_character, ref number);
				return string.Format("+{0}%", 100f * (number - 1f));
			}
			set
			{
			}
		}

		public long Slot2_ScoreContribution
		{
			get
			{
				return (!(s_chars[2] == null) && !(MonoSingleton<Scoring>.Instance == null)) ? MonoSingleton<Scoring>.Instance.GetCharacterScore(s_chars[2].m_character) : 0;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Selected_Name
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return LanguageStringIdentifier.NAME_SONIC;
				}
				return s_chars[s_selectedSlot].Name;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Selected_AbilityShortDescription
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_SHORT;
				}
				return s_chars[s_selectedSlot].AbilityShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Selected_AbilityLongDescription
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return LanguageStringIdentifier.SIGNATURE_ABILITY_SONIC_LONG;
				}
				return s_chars[s_selectedSlot].AbilityLongDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Selected_ScoreBonusShortDescription
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_SHORT;
				}
				return s_chars[s_selectedSlot].ScoreBonusShortDescription;
			}
			set
			{
			}
		}

		public LanguageStringIdentifier Selected_ScoreBonusLongDescription
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return LanguageStringIdentifier.SCORE_MULTIPLIER_SONIC_LONG;
				}
				return s_chars[s_selectedSlot].ScoreBonusLongDescription;
			}
			set
			{
			}
		}

		public Color Selected_GradientStart
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return Color.black;
				}
				return s_chars[s_selectedSlot].GradientStart;
			}
			set
			{
			}
		}

		public Color Selected_GradientEndColor
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return Color.black;
				}
				return s_chars[s_selectedSlot].GradientEnd;
			}
			set
			{
			}
		}

		public Color Selected_CharacterAccentColor
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return Color.black;
				}
				return s_chars[s_selectedSlot].AccentColour;
			}
			set
			{
			}
		}

		public Sprite Selected_Image
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return null;
				}
				return s_chars[s_selectedSlot].JunctionImage;
			}
			set
			{
			}
		}

		public Sprite Selected_Background
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return null;
				}
				return s_chars[s_selectedSlot].BackgroundImage;
			}
			set
			{
			}
		}

		public CharacterDefines.Type Selected_Character
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return CharacterDefines.Type.None;
				}
				return s_chars[s_selectedSlot].m_character;
			}
			set
			{
			}
		}

		public int Selected_Level
		{
			get
			{
				if (s_chars[s_selectedSlot] == null)
				{
					return 0;
				}
				return s_chars[s_selectedSlot].GetLevel();
			}
			set
			{
			}
		}

		public static void SelectedSlot(int slot)
		{
			s_selectedSlot = slot;
		}

		public static void UpdateTeam(int slot, CharacterDefines.Type character)
		{
			s_chars[slot] = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(character);
		}

		public static void UpdateTeam(int slot, TeamSwapCharacterInformation characterInfo)
		{
			s_chars[slot] = characterInfo;
		}

		public static bool IsInitialised()
		{
			for (int i = 0; i < s_chars.Length; i++)
			{
				if (s_chars[i] == null)
				{
					return false;
				}
			}
			return true;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("EnterTunnel", this);
			if (s_chars[0] == null)
			{
				StartCoroutine(WaitOnTeam());
			}
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterInterest("EnterTunnel", this);
		}

		private IEnumerator WaitOnTeam()
		{
			while (PlayerState.Instance == null)
			{
				yield return null;
			}
			UpdateTeam(0, PlayerState.Instance.GetCharacterSlot(0));
			UpdateTeam(1, PlayerState.Instance.GetCharacterSlot(1));
			UpdateTeam(2, PlayerState.Instance.GetCharacterSlot(2));
			BroadcastMessage("OnCharacterChange", SendMessageOptions.DontRequireReceiver);
		}

		private void Event_EnterTunnel()
		{
			bool flag = false;
			for (int i = 0; i < s_chars.Length; i++)
			{
				CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.GetCharacterType(i);
				if (characterType != CharacterDefines.Type.None)
				{
					if (flag && i == 2)
					{
						s_chars[0] = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(characterType);
					}
					else
					{
						s_chars[i] = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(characterType);
					}
				}
				else if (i == 0)
				{
					flag = true;
				}
			}
		}
	}
}
