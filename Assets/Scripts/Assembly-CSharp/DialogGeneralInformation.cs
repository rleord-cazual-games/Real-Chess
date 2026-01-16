using Hardlight.Localisation;
using UnityEngine;

public class DialogGeneralInformation : MonoBehaviour
{
	public delegate void DialogOperation();

	public class DisplayProperties
	{
		public DialogOperation m_confirmationCallback;

		public DialogOperation m_declineCallback;

		public LanguageStringIdentifier m_titleID;

		public LanguageStringIdentifier m_negativeButtonLabelID;

		public LanguageStringIdentifier m_positiveButtonLabelID;

		public LanguageStringIdentifier m_informationLabelID;

		public LanguageStringIdentifier m_confirmationLabelID;

		public bool m_buttonsEnabled = true;

		public bool m_negativeButtonEnabled = true;

		public bool m_closeButtonEnabled = true;
	}

	[DefaultPropertyValue("Dialog Title")]
	[HideInInspector]
	public string m_title = string.Empty;

	[DefaultPropertyValue("NEGATIVE")]
	[HideInInspector]
	public string m_negativeButtonLabel = string.Empty;

	[DefaultPropertyValue("POSITIVE")]
	[HideInInspector]
	public string m_posItiveButtonLabel = string.Empty;

	[DefaultPropertyValue("Send the text that you want to display to this game object.")]
	[HideInInspector]
	public string m_informationLabel = string.Empty;

	[DefaultPropertyValue("Do you want the thing we're offering?")]
	[HideInInspector]
	public string m_confirmationLabel = string.Empty;

	[DefaultPropertyValue(true)]
	[HideInInspector]
	public bool m_buttonsEnabled = true;

	[DefaultPropertyValue(true)]
	[HideInInspector]
	public bool m_negativeButtonEnabled = true;

	[DefaultPropertyValue(true)]
	[HideInInspector]
	public bool m_closeButtonEnabled = true;

	private DialogOperation m_confirmCallback;

	private DialogOperation m_declineCallback;

	[SerializeField]
	private GameObject m_confirmationContent;

	protected DisplayProperties Properties
	{
		set
		{
			m_confirmCallback = value.m_confirmationCallback;
			m_declineCallback = value.m_declineCallback;
			m_title = HLLanguage.Strings.GetString(value.m_titleID);
			m_informationLabel = HLLanguage.Strings.GetString(value.m_informationLabelID);
			m_confirmationLabel = HLLanguage.Strings.GetString(value.m_confirmationLabelID);
			m_negativeButtonLabel = HLLanguage.Strings.GetString(value.m_negativeButtonLabelID);
			m_posItiveButtonLabel = HLLanguage.Strings.GetString(value.m_positiveButtonLabelID);
			m_negativeButtonEnabled = value.m_negativeButtonEnabled;
			m_closeButtonEnabled = value.m_closeButtonEnabled;
			m_buttonsEnabled = value.m_buttonsEnabled;
		}
	}

	public DialogOperation ConfirmCallback
	{
		set
		{
			m_confirmCallback = value;
		}
	}

	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	public string NegativeButtonLabel
	{
		get
		{
			return m_negativeButtonLabel;
		}
		set
		{
			m_negativeButtonLabel = value;
		}
	}

	public string PositiveButtonLabel
	{
		get
		{
			return m_posItiveButtonLabel;
		}
		set
		{
			m_posItiveButtonLabel = value;
		}
	}

	public bool ButtonsEnabled
	{
		get
		{
			return m_buttonsEnabled;
		}
		set
		{
			m_buttonsEnabled = value;
		}
	}

	public bool NegativeButtonEnabled
	{
		get
		{
			return m_negativeButtonEnabled;
		}
		set
		{
			m_negativeButtonEnabled = value;
		}
	}

	public bool CloseButtonEnabled
	{
		get
		{
			return m_closeButtonEnabled;
		}
		set
		{
			m_closeButtonEnabled = value;
		}
	}

	private void OnShow(object settings)
	{
		DisplayProperties properties = (DisplayProperties)settings;
		Properties = properties;
		PrepareToShow();
	}

	public void PrepareToShow()
	{
		m_confirmationContent.SetActive(m_confirmationLabel != string.Empty && m_confirmationContent != null);
	}

	public void Confirm()
	{
		if (m_confirmCallback != null)
		{
			m_confirmCallback();
		}
	}

	public void Decline()
	{
		if (m_declineCallback != null)
		{
			m_declineCallback();
		}
	}
}
