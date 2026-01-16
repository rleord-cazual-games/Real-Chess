using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class GooglePlayButtonHandler : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_logInText;

		[SerializeField]
		private GameObject m_logOutText;

		[SerializeField]
		private bool m_onlyShowIfLoggedOut;

		public void Click()
		{
			if (SLPluginSocial.IsGooglePlayLoggedIn())
			{
				SLPluginSocial.GooglePlayLogout();
				if (m_logInText != null)
				{
					m_logInText.SetActive(true);
				}
				if (m_logOutText != null)
				{
					m_logOutText.SetActive(false);
				}
			}
			else
			{
				SLPluginSocial.GooglePlayLogin();
			}
		}

		protected void Awake()
		{
			HLEventDispatch.RegisterInterest("OnSocialLoginSuccess", this);
		}

		protected void OnDisable()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		protected void OnEnable()
		{
			bool flag = SLPluginSocial.IsGooglePlayLoggedIn();
			if (m_logInText != null)
			{
				m_logInText.SetActive(!flag);
			}
			if (m_logOutText != null)
			{
				m_logOutText.SetActive(flag);
			}
			if (m_onlyShowIfLoggedOut && flag)
			{
				base.gameObject.SetActive(false);
			}
		}

		private void Event_OnSocialLoginSuccess(SLSocialUser user)
		{
			OnEnable();
		}
	}
}
