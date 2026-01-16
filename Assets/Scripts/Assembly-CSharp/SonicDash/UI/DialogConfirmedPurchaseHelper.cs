using SonicDash.Constants;
using UnityEngine;

namespace SonicDash.UI
{
	public class DialogConfirmedPurchaseHelper : MonoBehaviour
	{
		public static void OpenDialogConfirmedPurchase(DialogConfirmedPurchase.DisplayProperties displayProperties)
		{
			DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.upgrade_confirm, displayProperties);
		}

		public static void GetCharacterAbilityStrings(CharacterDefines.Type character, ref DialogConfirmedPurchase.DisplayProperties props)
		{
			props.m_Ability1NameID = CharacterDefines.GetLocalisedSignatureAbility(character, false, false);
			props.m_Ability1DescID = CharacterDefines.GetLocalisedSignatureAbility(character, true, false);
			props.m_Ability2NameID = CharacterDefines.GetLocalisedScoreBonusDescription(character, false, false);
			props.m_Ability2DescID = CharacterDefines.GetLocalisedScoreBonusDescription(character, true, false);
		}
	}
}
