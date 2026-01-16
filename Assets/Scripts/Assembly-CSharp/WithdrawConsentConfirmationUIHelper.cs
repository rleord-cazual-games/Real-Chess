using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

public class WithdrawConsentConfirmationUIHelper : MonoBehaviour
{
	[SerializeField]
	private Text m_dialogBodyText;

	public void OnEnable()
	{
		if (!MonoSingleton<DashLegalPlugin>.Instance.RestrictedMode)
		{
			m_dialogBodyText.text = HLLanguage.Strings.GetString("WITHDRAW_CONSENT_CONFIRMATION_BODY_1") + "\n\n" + HLLanguage.Strings.GetString("WITHDRAW_CONSENT_CONFIRMATION_BODY_2");
		}
		else
		{
			m_dialogBodyText.text = HLLanguage.Strings.GetString("WITHDRAW_CONSENT_CONFIRMATION_UNDERAGE_BODY_1") + "\n\n" + HLLanguage.Strings.GetString("WITHDRAW_CONSENT_CONFIRMATION_UNDERAGE_BODY_2");
		}
	}

	public void Action_Yes()
	{
		HLEventDispatch.GenerateEvent("LegalConsentWithdrawn");
	}
}
