using Hardlight.Localisation;
using SonicDash.Inventory;
using UnityEngine;

public class CharacterPurchase : MonoBehaviour
{
	[HideInInspector]
	[DefaultPropertyValue("Buy [character_name] for")]
	public string m_characterTitle = string.Empty;

	[HideInInspector]
	[DefaultPropertyValue("1234")]
	public string m_characterCostQuestionMark = string.Empty;

	[HideInInspector]
	[DefaultPropertyValue("1234")]
	public string m_characterCost = string.Empty;

	[HideInInspector]
	[DefaultPropertyValue("[character_name] has joined your team")]
	public string m_characterJoinedTeam = string.Empty;

	public void RefreshTextFields()
	{
		m_characterTitle = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PURCHASE_CHARACTER_1), MonoSingleton<CharacterUnLocks>.Instance.CurrentPurchaseCharacter);
		m_characterCostQuestionMark = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PURCHASE_CHARACTER_2), MonoSingleton<CharacterUnLocks>.Instance.CurrentCharacterCost);
		m_characterCost = MonoSingleton<CharacterUnLocks>.Instance.CurrentCharacterCost.ToString();
		m_characterJoinedTeam = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PURCHASE_JOINED_TEAM), MonoSingleton<CharacterUnLocks>.Instance.CurrentPurchaseCharacter);
	}

	public void CancelPurchaseCharacter()
	{
		MonoSingleton<CharacterUnLocks>.Instance.CancelPurchaseCharacter();
	}

	public void PurchaseCharacter()
	{
		MonoSingleton<CharacterUnLocks>.Instance.PurchaseCharacter(MonoSingleton<CharacterUnLocks>.Instance.CurrentPurchaseCharacter, true);
	}
}
