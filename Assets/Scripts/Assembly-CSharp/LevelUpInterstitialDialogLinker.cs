using System.Collections;
using SonicDash.Constants;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;

public class LevelUpInterstitialDialogLinker : MonoBehaviour
{
	public void OnCharacterShowMe(CharacterDefines.Type characterToSelect)
	{
		MenuSystem.Instance.MoveToPage(MenuPageIdentifier.characterselect, true);
		StartCoroutine(SwitchAndShowSelectedCharacter(characterToSelect));
	}

	public void OnFeatureShowMe(MenuPageIdentifier targetPage)
	{
		MenuSystem.Instance.MoveToPage(targetPage, true);
	}

	private IEnumerator SwitchAndShowSelectedCharacter(CharacterDefines.Type characterToSelect)
	{
		yield return null;
		MonoSingleton<CharacterSelectedInfo>.Instance.SelectedCharacter(characterToSelect);
		DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.character_select_info, null, delegate(DialogPage page)
		{
			Carousel componentInChildren = page.GetComponentInChildren<Carousel>();
			if (componentInChildren != null)
			{
				componentInChildren.CenterOnCharacter(characterToSelect);
			}
		});
	}
}
