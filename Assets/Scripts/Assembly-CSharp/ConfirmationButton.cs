using System;
using Hardlight.Localisation;
using SonicDash.UI;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ConfirmationButton : MonoBehaviour
{
	public bool m_confirmRequired = true;

	[SerializeField]
	[Tooltip("Use a specific dialog instead of the general info dialog params below. The dialog must handle the confirmation callback that is passed into 'Show(Action action)'")]
	private DialogPageIdentifier m_specificDialogOverride;

	public LanguageStringIdentifier m_confirmationTitle = LanguageStringIdentifier.LABEL_ARE_YOU_SURE;

	public LanguageStringIdentifier m_confirmationInfo;

	public LanguageStringIdentifier m_confirmationNegative = LanguageStringIdentifier.ACTION_NO;

	public LanguageStringIdentifier m_confirmationPositive = LanguageStringIdentifier.ACTION_YES;

	private Button.ButtonClickedEvent m_btnOnClick;

	private void Start()
	{
		Button componentInChildren = GetComponentInChildren<Button>();
		m_btnOnClick = componentInChildren.onClick;
		componentInChildren.onClick = new Button.ButtonClickedEvent();
		componentInChildren.onClick.AddListener(ConfirmClick);
	}

	private void ConfirmClick()
	{
		if (!m_confirmRequired)
		{
			DoButtonClick();
			return;
		}
		if (m_specificDialogOverride != DialogPageIdentifier.None)
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.quit_event_confirmation, new Action(DoButtonClick));
			return;
		}
		DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
		displayProperties.m_confirmationCallback = DoButtonClick;
		displayProperties.m_titleID = m_confirmationTitle;
		displayProperties.m_informationLabelID = m_confirmationInfo;
		displayProperties.m_negativeButtonLabelID = m_confirmationNegative;
		displayProperties.m_positiveButtonLabelID = m_confirmationPositive;
		displayProperties.m_negativeButtonEnabled = true;
		displayProperties.m_closeButtonEnabled = false;
		DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
	}

	private void DoButtonClick()
	{
		m_btnOnClick.Invoke();
	}
}
