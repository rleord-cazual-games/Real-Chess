using System;
using Hardlight.Localisation;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.UI;
using UnityEngine;
using UnityEngine.UI;

public class AndroidBackButtonTrigger : MonoBehaviour
{
	private void Awake()
	{
		MonoSingleton<AndroidBackButtonManager>.Instance.Register(this);
	}

	private void OnDestroy()
	{
		MonoSingleton<AndroidBackButtonManager>.Instance.Unregister(this);
	}

	public void DialogGeneralInformationConfirmQuit()
	{
		Application.Quit();
	}

	public bool Process()
	{
		if (MenuSystem.Instance == null)
		{
			return false;
		}
		CanvasGroup component = GetComponent<CanvasGroup>();
		if (component != null && !component.interactable)
		{
			return false;
		}
		OverlayPage component2 = GetComponent<OverlayPage>();
		if (component2 != null && (component2.Target == OverlayPage.OverlayTarget.Background || component2.name == "Debug Display"))
		{
			return false;
		}
		DialogPage component3 = GetComponent<DialogPage>();
		if (!DialogSystem.Instance.Empty)
		{
			if (component3 != null)
			{
				PressCloseOrCancel(component3.gameObject);
				return true;
			}
			return false;
		}
		if ((bool)MenuSystem.Instance.CurrentPage && MenuSystem.Instance.CurrentPage.Identifier == "pause" && MonoSingleton<PauseSystem>.Instance != null && MonoSingleton<PauseSystem>.Instance.IsPaused)
		{
			MonoSingleton<PauseSystem>.Instance.RequestUnpause();
			return true;
		}
		if (MenuSystem.Instance.CanMoveBack && MenuSystem.Instance.CanLeaveCurrentPage())
		{
			if (!PressCloseOrCancel(MenuSystem.Instance.CurrentPage.gameObject))
			{
				MenuSystem.Instance.MoveToPreviousPage();
				return true;
			}
			return false;
		}
		if (component2 != null)
		{
			OpenPreviousMenuPage componentInChildren = GetComponentInChildren<OpenPreviousMenuPage>();
			if (componentInChildren != null && (MenuSystem.Instance.CanMoveBack || componentInChildren.GetDefaultPage() != MenuPageIdentifier.None) && !PressCloseOrCancel(component2.gameObject))
			{
				componentInChildren.OpenPage();
				return true;
			}
		}
		else if ((bool)MenuSystem.Instance.CurrentPage && PressCloseOrCancel(MenuSystem.Instance.CurrentPage.gameObject))
		{
			return true;
		}
		if ((bool)MenuSystem.Instance.CurrentPage && MenuSystem.Instance.CurrentPage.Identifier == "splash")
		{
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			displayProperties.m_confirmationCallback = DialogGeneralInformationConfirmQuit;
			displayProperties.m_titleID = LanguageStringIdentifier.LEAVE_APPLICATION_TITLE;
			displayProperties.m_informationLabelID = LanguageStringIdentifier.LEAVE_APPLICATION_CONFIRMATION;
			displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
			displayProperties.m_negativeButtonLabelID = LanguageStringIdentifier.LEAVE_APPLICATION_REFUSE;
			displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.LEAVE_APPLICATION_ACCEPT;
			DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
			return true;
		}
		if (MonoSingleton<GameFlow>.Instance != null && MonoSingleton<PauseSystem>.Instance != null && MonoSingleton<Team>.Instance != null && MonoSingleton<GameFlow>.Instance.RunInProgress && !MonoSingleton<PauseSystem>.Instance.IsPaused)
		{
			bool flag = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegment.SegmentType == TrackSegment.Type.Tunnel;
			MonoSingleton<PauseSystem>.Instance.RequestPause(!flag);
			return true;
		}
		return false;
	}

	private bool PressCloseOrCancel(GameObject obj)
	{
		Button[] componentsInChildren = obj.GetComponentsInChildren<Button>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].IsInteractable() && (componentsInChildren[i].name.IndexOf("close", StringComparison.OrdinalIgnoreCase) >= 0 || componentsInChildren[i].name.IndexOf("cancel", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				componentsInChildren[i].onClick.Invoke();
				return true;
			}
		}
		return false;
	}
}
