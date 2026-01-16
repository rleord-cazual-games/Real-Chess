using System.Collections;
using SonicDash.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class FacebookButtonHandler : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_logInText;

		[SerializeField]
		private GameObject m_logOutText;

		[SerializeField]
		private bool m_onlyShowIfLoggedOut;

		private bool m_buttonClicked;

		private static bool s_loginHandled;

		public void Click()
		{
			if (SLPluginSocial.IsSocialLoggedIn())
			{
				SLPluginSocial.Logout();
				return;
			}
			m_buttonClicked = true;
			SLPluginSocial.Login();
		}

		protected void Awake()
		{
			HLEventDispatch.RegisterInterest("OnSocialLogoutSuccess", this);
			HLEventDispatch.RegisterInterest("OnSocialLoginSuccess", this);
		}

		protected void OnDisable()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		protected void OnEnable()
		{
			HLEventDispatch.UnregisterAllInterests(this);
			HLEventDispatch.RegisterInterest("OnSocialLogoutSuccess", this);
			HLEventDispatch.RegisterInterest("OnSocialLoginSuccess", this);
			bool flag = SLPluginSocial.IsSocialLoggedIn();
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
			if (user.network == SLSocialNetworkType.Facebook)
			{
				HandlePlayersNotRewarded();
				if (m_logInText != null)
				{
					m_logInText.SetActive(false);
				}
				if (m_logOutText != null)
				{
					m_logOutText.SetActive(true);
				}
				if (base.gameObject.activeInHierarchy)
				{
					StartCoroutine(RewardFacebookLogin());
					m_buttonClicked = false;
				}
				else if (m_buttonClicked && !HasPlayerBeenRewardedBefore())
				{
					DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.facebook_login_confirm);
					m_buttonClicked = false;
				}
			}
		}

		private void Event_OnSocialLogoutSuccess(SLSocialUser user)
		{
			if (user.network == SLSocialNetworkType.Facebook)
			{
				if (m_logInText != null)
				{
					m_logInText.SetActive(true);
				}
				if (m_logOutText != null)
				{
					m_logOutText.SetActive(false);
				}
				base.gameObject.SetActive(true);
			}
		}

		private IEnumerator RewardFacebookLogin()
		{
			yield return new WaitForSeconds(0.5f);
			if (!HasPlayerBeenRewardedBefore())
			{
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.facebook_login_confirm);
			}
		}

		private bool HasPlayerBeenRewardedBefore()
		{
			return PlayerState.Instance.FacebookLoginRewarded;
		}

		private void HandlePlayersNotRewarded()
		{
			if (!s_loginHandled)
			{
				s_loginHandled = true;
				if (!m_buttonClicked && !HasPlayerBeenRewardedBefore())
				{
					DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.facebook_login_confirm);
				}
			}
		}
	}
}
