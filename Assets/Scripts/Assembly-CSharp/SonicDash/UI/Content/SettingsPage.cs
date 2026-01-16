using System;
using HLPlugin;
using Hardlight;
using Hardlight.Localisation;
using SonicDash.AgeRangeLimit;
using SonicDash.FTUE;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class SettingsPage : MenuPage
	{
		[SerializeField]
		private Toggle m_MusicToggle;

		[SerializeField]
		private Toggle m_SFXToggle;

		[SerializeField]
		private Toggle m_spriteNotification;

		[SerializeField]
		private Toggle m_ticketNotification;

		[SerializeField]
		private Toggle m_eventOverNotification;

		[SerializeField]
		private Toggle m_pushNotification;

		[SerializeField]
		private Toggle m_playReminderNotification;

		[SerializeField]
		private Toggle m_rsrReminderNotification;

		[SerializeField]
		private Toggle m_boomBoostReminderNotification;

		[SerializeField]
		private GameObject m_notificationAlert;

		[SerializeField]
		private Button m_resetTutorialButton;

		[SerializeField]
		private Text m_VersionText;

		[SerializeField]
		private Text m_buildNumber;

		[SerializeField]
		private Text m_AccountNumText;

		[SerializeField]
		private GameObject m_OptOutPanel;

		[SerializeField]
		private GameObject m_noConnectionHint;

		[NonSerialized]
		[HideInInspector]
		public bool m_notificationAgeLimit;

		private bool m_pageActive;

		[DefaultPropertyValue(false)]
		public bool IsLoggedInToGameCenter
		{
			get
			{
				return SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.GameCenter);
			}
			set
			{
			}
		}

		[DefaultPropertyValue(true)]
		public bool IsLoggedOutOfGameCenter
		{
			get
			{
				return !SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.GameCenter);
			}
			set
			{
			}
		}

		protected override void Start()
		{
			base.Start();
			HLEventDispatch.RegisterInterest("PlayersAgeRangeSet", this);
			m_noConnectionHint.SetActive(false);
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			m_notificationAgeLimit = !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Notifications);
			if (m_MusicToggle != null)
			{
				m_MusicToggle.isOn = MonoSingleton<GlobalSettings>.Instance.MusicVolume > 0f;
			}
			if (m_SFXToggle != null)
			{
				m_SFXToggle.isOn = MonoSingleton<GlobalSettings>.Instance.SfxVolume > 0f;
			}
			if (m_VersionText != null)
			{
				m_VersionText.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SETTINGS_VERSION_NUMBER), "1.7.14");
			}
			if (m_buildNumber != null)
			{
				if (MonoSingleton<ServerDispatch>.Instance != null)
				{
					m_buildNumber.text = string.Format("{0} ({1})", "1811822973", ((int)MonoSingleton<ServerDispatch>.Instance.GetSynchState()/*cast due to .constrained prefix*/).ToString());
				}
				else
				{
					m_buildNumber.text = "1811822973";
				}
			}
			if (m_AccountNumText != null)
			{
				m_AccountNumText.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SETTINGS_ACCOUNT_ID), ServerDispatch.SafeLocalPlayerID.ToString());
			}
			if (m_spriteNotification != null)
			{
				m_spriteNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.FreeSpriteDrop);
			}
			if (m_ticketNotification != null)
			{
				m_ticketNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.TicketsRefilled);
			}
			if (m_eventOverNotification != null)
			{
				m_eventOverNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.EventIsEnding);
			}
			if (m_pushNotification != null)
			{
				m_pushNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.PushNotifications);
			}
			if (m_playReminderNotification != null)
			{
				m_playReminderNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.PlayReminder);
			}
			if (m_rsrReminderNotification != null)
			{
				m_rsrReminderNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.RedStarRingReminder);
			}
			if (m_boomBoostReminderNotification != null)
			{
				m_boomBoostReminderNotification.isOn = PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.BoomBoostReminder);
			}
			if (m_resetTutorialButton != null)
			{
				m_resetTutorialButton.interactable = MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.Tutorial_Gameplay | FTUEManager.Phase.Tutorial_Junction);
			}
			if (m_OptOutPanel != null)
			{
				m_OptOutPanel.SetActive(MonoSingleton<DashLegalPlugin>.Instance.LegalModuleInstance.IsCountryGDPR());
			}
			UpdateNotificationAlert();
			m_pageActive = true;
		}

		public override void Hide()
		{
			using (new PlayerStateWriter("Saving Settings"))
			{
			}
			m_pageActive = false;
			base.Hide();
		}

		public void SendSupportEmail()
		{
			string arg = WWW.EscapeURL("Sonic Dash 2: Sonic Boom Customer Service Request").Replace("+", "%20");
			string format = "Sonic Boom Version: {0} \nAccount Number: {1} \nDevice: {2} \nOperating System: {3} \nPlease add feedback below:\n\n";
			format = string.Format(format, "1.7.14", ServerDispatch.SafeLocalPlayerID.ToString(), SystemInfo.deviceModel, SystemInfo.operatingSystem);
			format = WWW.EscapeURL(format).Replace("+", "%20");
			Application.OpenURL(string.Format("mailto:help@sega.net?subject={0}&body={1}", arg, format));
		}

		public void ToggleMusicVolume()
		{
			if (m_pageActive && MonoSingleton<GlobalSettings>.Instance != null && m_MusicToggle != null)
			{
				if (m_MusicToggle.isOn)
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeMusicVolume(1f);
				}
				else
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeMusicVolume(0f);
				}
			}
		}

		public void ToggleSfxVolume()
		{
			if (m_pageActive && MonoSingleton<GlobalSettings>.Instance != null && m_SFXToggle != null)
			{
				if (m_SFXToggle.isOn)
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeSfxVolume(1f);
				}
				else
				{
					MonoSingleton<GlobalSettings>.Instance.ChangeSfxVolume(0f);
				}
			}
		}

		public void ToggleSpriteNotification()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.FreeSpriteDrop, m_spriteNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void ToggleTicketNotification()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.TicketsRefilled, m_ticketNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void ToggleEventOverNotification()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.CollectPrize, m_eventOverNotification.isOn);
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.EventIsEnding, m_eventOverNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void TogglePushNotification()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.PushNotifications, m_pushNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void TogglePlayReminder()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.PlayReminder, m_playReminderNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void ToggleRSRReminder()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.RedStarRingReminder, m_rsrReminderNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void ToggleBoomBoostReminder()
		{
			if (m_pageActive)
			{
				MonoSingleton<NotificationScheduler>.Instance.SetNotificationEnabled(NotificationManager.NotificationType.BoomBoostReminder, m_boomBoostReminderNotification.isOn);
				UpdateNotificationAlert();
			}
		}

		public void ReplayTutorial()
		{
			MonoSingleton<FTUEManager>.Instance.ReplayTutorial();
		}

		public void DisplayAchievements()
		{
			MonoSingleton<AchievementsManager>.Instance.ReportAllProgress();
			SLPluginSocial.DisplayAchievements();
		}

		public void OpenAppSettings()
		{
			HLPlugin.Utils.OpenAppSettings();
		}

		public void UpdateNotificationAlert()
		{
			if (!(m_notificationAlert != null))
			{
				return;
			}
			if (HLPlugin.Utils.AreNotificationsEnabled())
			{
				m_notificationAlert.SetActive(false);
				return;
			}
			bool active = false;
			if (m_spriteNotification != null && m_spriteNotification.isOn)
			{
				active = true;
			}
			else if (m_ticketNotification != null && m_ticketNotification.isOn)
			{
				active = true;
			}
			else if (m_eventOverNotification != null && m_eventOverNotification.isOn)
			{
				active = true;
			}
			else if (m_pushNotification != null && m_pushNotification.isOn)
			{
				active = true;
			}
			m_notificationAlert.SetActive(active);
		}

		public void OnApplicationPause(bool paused)
		{
			if (!paused)
			{
				UpdateNotificationAlert();
			}
		}

		private void Event_PlayersAgeRangeSet(PlayerStateWriter writer)
		{
			if (base.IsShowing)
			{
				m_notificationAgeLimit = !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Notifications);
			}
		}

		public void Action_OptOut()
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.withdraw_consent_confirmation);
		}

		public void Action_PrivacyPolicyClicked()
		{
			MonoSingleton<DashLegalPlugin>.Instance.LegalModuleInstance.RetrieveLegalDocumentURL(LegalModule.LegalDocumentType.PrivacyPolicy, OpenWebViewCallback);
		}

		public void Action_TermsOfUseClicked()
		{
			MonoSingleton<DashLegalPlugin>.Instance.LegalModuleInstance.RetrieveLegalDocumentURL(LegalModule.LegalDocumentType.TermsOfUse, OpenWebViewCallback);
		}

		public void Action_SetAgeClicked()
		{
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.age_gate, true);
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
