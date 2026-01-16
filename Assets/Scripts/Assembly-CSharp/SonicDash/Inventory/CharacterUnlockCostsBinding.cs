using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Player;
using SonicDash.Player.Components;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.Inventory
{
	public class CharacterUnlockCostsBinding : MonoBehaviour
	{
		[SerializeField]
		private CharacterDefines.Type m_character;

		[SerializeField]
		private Text m_unlocksText;

		[SerializeField]
		private Image m_charImage;

		[SerializeField]
		private Material m_defaultMaterial;

		[SerializeField]
		private Material m_greyscaleMaterial;

		public string PurchaseCost = "0";

		public string LevelUnlockedAt = "0";

		public bool PurchaseGroupEnable = true;

		public bool IsLocked = true;

		private void OnEnable()
		{
			CharacterUnlockedAtLevel();
		}

		public string GetPurchaseCostText()
		{
			return PurchaseCost;
		}

		public void SetPurchaseCostText(string text)
		{
			PurchaseCost = text;
		}

		public string GetLevelUnlockedAtText()
		{
			return LevelUnlockedAt;
		}

		public void SetLevelUnlockedAtText(string text)
		{
			LevelUnlockedAt = text;
		}

		public bool GetPurchaseGroupEnable()
		{
			return PurchaseGroupEnable;
		}

		public void SetPurchaseGroupEnable(bool b)
		{
			PurchaseGroupEnable = b;
		}

		public bool GetIsLocked()
		{
			return IsLocked;
		}

		public void SetIsLocked(bool b)
		{
			IsLocked = b;
			if (IsLocked)
			{
				m_charImage.material = m_greyscaleMaterial;
			}
			else
			{
				m_charImage.material = m_defaultMaterial;
			}
		}

		public void CharacterUnlockedAtLevel()
		{
			string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.CHARACTER_UNLOCK_REQUIREMENTS);
			TeamSwapCharacterInformation teamSwapCharacterInformation = MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(m_character);
			format = string.Format(format, teamSwapCharacterInformation.m_unlocksAtLevel + 1);
			m_unlocksText.text = format;
		}
	}
}
