using SonicDash;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.Events;

public class CharacterSelectionButton : MonoBehaviour
{
	private enum TeamState
	{
		Uninitialised = 0,
		InTeam = 1,
		OutOfTeam = 2
	}

	[SerializeField]
	private CharacterDefines.Type m_character;

	[SerializeField]
	private UnityEvent m_onTeamAdded;

	[SerializeField]
	private UnityEvent m_onTeamRemoved;

	private TeamState m_teamState;

	public void OnClick()
	{
		if (MonoSingleton<CharacterUnLocks>.Instance.GetIsUnlocked(m_character))
		{
			CharacterSelectPage.Instance.AddToCurrentSlot(m_character);
			Carousel componentInParent = GetComponentInParent<Carousel>();
			componentInParent.SetCarouselElementSelected(base.gameObject);
		}
		else if (PlayerState.Instance.GetXPLevel >= MonoSingleton<CharacterInformationController>.Instance.GetTeamSwapCharacterInformation(m_character).m_unlocksAtLevel)
		{
			MonoSingleton<CharacterSelectedInfo>.Instance.SelectedCharacter(m_character);
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.character_select_info);
		}
		else
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.character_locked_info);
		}
	}

	public CharacterDefines.Type GetCharacter()
	{
		return m_character;
	}

	public void OnTeamAdded()
	{
		if (m_teamState != TeamState.InTeam)
		{
			m_teamState = TeamState.InTeam;
			m_onTeamAdded.Invoke();
		}
	}

	public void OnTeamRemoved()
	{
		if (m_teamState != TeamState.OutOfTeam)
		{
			m_teamState = TeamState.OutOfTeam;
			m_onTeamRemoved.Invoke();
		}
	}
}
