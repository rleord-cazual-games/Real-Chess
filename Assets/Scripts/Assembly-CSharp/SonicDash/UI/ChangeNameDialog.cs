using CTNetTypes;
using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class ChangeNameDialog : DialogPage
	{
		private string m_changeName = string.Empty;

		private int m_status;

		private int m_result;

		private float m_waitingTime;

		[SerializeField]
		private Text m_userName;

		[SerializeField]
		private InputField m_nameInput;

		protected override void Awake()
		{
			base.Awake();
			HLEventDispatch.RegisterInterest("ChangeNameResponse", this);
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_userName != null)
			{
				string text = ServerDispatch.CustomName;
				if (string.IsNullOrEmpty(text) || text.Equals("-"))
				{
					text = ((SLPluginSocial.Me == null) ? HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_YOUR_SCORE) : SLPluginSocial.Me.name);
				}
				if (!string.IsNullOrEmpty(text))
				{
					m_userName.text = text;
					m_changeName = text;
					m_nameInput.text = text;
				}
			}
			m_status = 0;
			m_result = -1;
		}

		private void Update()
		{
			if (m_status <= 0)
			{
				return;
			}
			m_waitingTime += Time.deltaTime;
			if (m_result < 0 && !(m_waitingTime > 8f))
			{
				return;
			}
			DialogSystem.Instance.CloseCurrentPage();
			DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
			if (m_result > 0)
			{
				displayProperties.m_titleID = LanguageStringIdentifier.LABEL_NAME_REJECTED;
				if (m_result == 1)
				{
					displayProperties.m_informationLabelID = LanguageStringIdentifier.LABEL_NAME_EXISTS;
				}
				else
				{
					displayProperties.m_informationLabelID = LanguageStringIdentifier.LABEL_NAME_PROFANITY;
				}
				displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
			}
			else if (m_waitingTime > 8f)
			{
				displayProperties.m_titleID = LanguageStringIdentifier.LABEL_CHANGE_NAME;
				displayProperties.m_informationLabelID = LanguageStringIdentifier.IAP_ERROR_NO_INTERNET_INFO;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
			}
			else
			{
				displayProperties.m_titleID = LanguageStringIdentifier.LABEL_CHANGE_NAME;
				displayProperties.m_informationLabelID = LanguageStringIdentifier.ACTION_DONE;
				displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
				displayProperties.m_negativeButtonEnabled = false;
				displayProperties.m_closeButtonEnabled = false;
				DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties);
			}
			m_status = 0;
		}

		public void SetName()
		{
			if (!string.IsNullOrEmpty(m_changeName))
			{
				ServerDispatch.RequestChangeName(m_changeName);
			}
			m_status = 1;
			m_result = -1;
			m_waitingTime = 0f;
		}

		public void EndEditing(string newName)
		{
			if (m_nameInput != null && !m_nameInput.wasCanceled && !string.IsNullOrEmpty(newName))
			{
				m_changeName = newName;
				if (m_userName != null)
				{
					m_userName.text = newName;
				}
			}
		}

		private void Event_ChangeNameResponse(CheckNameResponse response)
		{
			m_result = response.Result;
		}
	}
}
