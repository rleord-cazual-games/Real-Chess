using System;
using Hardlight;
using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class PlayerConsentDialog : DialogPage
	{
		public static bool s_useUnderAgeText = true;

		[SerializeField]
		private Text m_overAgeBodyText;

		[SerializeField]
		private GameObject m_noConnectionHint;

		[NonSerialized]
		[HideInInspector]
		public bool useUnderAgeText = true;

		[NonSerialized]
		[HideInInspector]
		public bool useOverAgeText;

		public override void Show(object parameters)
		{
			useUnderAgeText = s_useUnderAgeText;
			useOverAgeText = !s_useUnderAgeText;
			m_overAgeBodyText.text = HLLanguage.Strings.GetString("DIALOG_PLAYER_CONSENT_BODY_1") + "\n\n" + HLLanguage.Strings.GetString("DIALOG_PLAYER_CONSENT_BODY_2") + "\n\n" + HLLanguage.Strings.GetString("DIALOG_PLAYER_CONSENT_BODY_3");
			base.Show(parameters);
			m_noConnectionHint.SetActive(false);
		}

		public void Action_Consent()
		{
			HLEventDispatch.GenerateEvent("LegalConsentGiven");
			Close();
		}

		public void Action_TermsOfUse()
		{
			MonoSingleton<DashLegalPlugin>.Instance.LegalModuleInstance.RetrieveLegalDocumentURL(LegalModule.LegalDocumentType.TermsOfUse, OpenWebViewCallback);
		}

		public void Action_PrivacyPolicy()
		{
			MonoSingleton<DashLegalPlugin>.Instance.LegalModuleInstance.RetrieveLegalDocumentURL(LegalModule.LegalDocumentType.PrivacyPolicy, OpenWebViewCallback);
		}

		private void OpenWebViewCallback(bool success, string URL)
		{
			if (!success)
			{
				m_noConnectionHint.SetActive(true);
			}
			else
			{
				DashLegalPlugin.OpenWebView(URL);
			}
		}
	}
}
