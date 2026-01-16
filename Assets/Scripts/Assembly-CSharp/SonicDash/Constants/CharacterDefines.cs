using System;
using Hardlight.Localisation;
using SonicDash.Player;
using SonicDash.Player.Components;
using UnityEngine;

namespace SonicDash.Constants
{
	public class CharacterDefines
	{
		public enum Type
		{
			None = 0,
			Sonic = 1,
			Tails = 2,
			Knuckles = 3,
			Amy = 4,
			Sticks = 5,
			Shadow = 6
		}

		public const int MaxLoadedCharacters = 3;

		public const string CharacterRootTag = "CharacterRoot";

		public static string GetBundleName(Type character)
		{
			if (character == Type.None)
			{
				return string.Empty;
			}
			return string.Format("Character{0}", character);
		}

		public static string GetSceneName(Type character)
		{
			if (character == Type.None)
			{
				return string.Empty;
			}
			return string.Format("s_character_{0}", character.ToString().ToLowerInvariant());
		}

		public static string GetProductName(Type character)
		{
			if (character == Type.None)
			{
				return string.Empty;
			}
			return string.Format("Character{0}", character);
		}

		public static LanguageStringIdentifier GetLocalisedName(Type character)
		{
			TeamSwapCharacterInformation characterInfo = GetCharacterInfo(character);
			if (characterInfo == null)
			{
				return LanguageStringIdentifier.None;
			}
			return characterInfo.Name;
		}

		public static LanguageStringIdentifier GetLocalisedSignatureAbility(Type character, bool shortDesc, bool longDesc)
		{
			TeamSwapCharacterInformation characterInfo = GetCharacterInfo(character);
			if (characterInfo == null)
			{
				return LanguageStringIdentifier.None;
			}
			if (shortDesc)
			{
				return characterInfo.AbilityShortDescription;
			}
			if (longDesc)
			{
				return characterInfo.AbilityLongDescription;
			}
			return characterInfo.AbilityDescription;
		}

		public static LanguageStringIdentifier GetLocalisedUpgradeAbility(Type character)
		{
			TeamSwapCharacterInformation characterInfo = GetCharacterInfo(character);
			if (characterInfo == null)
			{
				return LanguageStringIdentifier.None;
			}
			return characterInfo.UpgradeAbilityDescription;
		}

		public static LanguageStringIdentifier GetLocalisedScoreMultiplierType(Type character)
		{
			TeamSwapCharacterInformation characterInfo = GetCharacterInfo(character);
			if (characterInfo == null)
			{
				return LanguageStringIdentifier.None;
			}
			return characterInfo.scoreMultiplierType;
		}

		public static LanguageStringIdentifier GetLocalisedScoreBonusDescription(Type character, bool shortDesc, bool longDesc)
		{
			TeamSwapCharacterInformation characterInfo = GetCharacterInfo(character);
			if (characterInfo == null)
			{
				return LanguageStringIdentifier.None;
			}
			if (shortDesc)
			{
				return characterInfo.ScoreBonusShortDescription;
			}
			if (longDesc)
			{
				return characterInfo.ScoreBonusLongDescription;
			}
			return characterInfo.ScoreBonusDescription;
		}

		public static Sprite GetIcon(Type character)
		{
			TeamSwapCharacterInformation teamSwapCharacterInformation = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(character);
			if (teamSwapCharacterInformation == null)
			{
				return null;
			}
			return teamSwapCharacterInformation.m_characterButtonImage;
		}

		public static Type GetCharacterTypeFromString(string characterName)
		{
			Type[] array = (Type[])Enum.GetValues(typeof(Type));
			return Array.Find(array, (Type characterValue) => characterValue.ToString().Equals(characterName));
		}

		public static int GetCharacterID(Type character)
		{
			return (int)(character - 1);
		}

		public static Type GetCharacterTypeFromID(int characterId)
		{
			return (Type)(characterId + 1);
		}

		private static TeamSwapCharacterInformation GetCharacterInfo(Type character)
		{
			if (!MonoSingleton<CharacterInformationController>.Instance)
			{
				return null;
			}
			return MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(character);
		}
	}
}
