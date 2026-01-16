using System;
using System.Collections.Generic;
using HLPlugin;
using Hardlight.Localisation;
using SonicDash.AgeRangeLimit;
using SonicDash.Analytics;
using SonicDash.UI;

namespace SonicDash
{
	public class NotificationManager : MonoSingleton<NotificationManager>
	{
		public enum NotificationType
		{
			PlayReminder = 0,
			TicketsRefilled = 1,
			FreeSpriteDrop = 2,
			EventIsEnding = 3,
			CollectPrize = 4,
			PushNotifications = 5,
			RedStarRingReminder = 6,
			BoomBoostReminder = 7
		}

		private bool m_promptedForNotifications;

		private void Start()
		{
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateMigrated", this);
			HLEventDispatch.RegisterInterest("InitialGameLoadCompletePreGui", this);
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			if (propertyList.PropertyValid("PromptedForNotifications"))
			{
				m_promptedForNotifications = propertyList.AsBool("PromptedForNotifications");
			}
		}

		private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			propertyList.AddProperty("PromptedForNotifications", m_promptedForNotifications);
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			foreach (NotificationType value in Enum.GetValues(typeof(NotificationType)))
			{
				if (!MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Notifications))
				{
					writer.PlayerState.SetNotificationEnabled(value, true);
				}
				else
				{
					writer.PlayerState.SetNotificationEnabled(value, false);
				}
			}
			writer.PlayerState.SetDeviceNotificationPromptShown(false);
			writer.PlayerState.SetInGameNotificationPromptShown(false);
		}

		private void Event_PlayerStateMigrated(PlayerStateWriter writer, PlayerState migrationState, int newVersion)
		{
			if (migrationState.ProfileAPIVersion == 1 && newVersion == 2)
			{
				if (migrationState.SeenEventRewardPopup)
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.CollectPrize, migrationState.EventOverNotificationEnabled);
				}
				if (migrationState.SeenTicketsOverPopup)
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.TicketsRefilled, migrationState.TicketNotificationEnabled);
				}
				if (migrationState.SeenEventNearlyOverPopup)
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.EventIsEnding, migrationState.EventNearlyOverNotificationEnabled);
				}
				writer.PlayerState.SetNotificationEnabled(NotificationType.FreeSpriteDrop, migrationState.SpriteNotificationEnabled);
				writer.PlayerState.SetNotificationEnabled(NotificationType.PlayReminder, true);
				writer.PlayerState.SetDeviceNotificationPromptShown(true);
			}
			if (migrationState.ProfileAPIVersion == 4 && newVersion == 5)
			{
				writer.PlayerState.SetNotificationEnabled(NotificationType.PushNotifications, true);
			}
			if (migrationState.ProfileAPIVersion == 6 && newVersion == 7)
			{
				bool value;
				if (migrationState.NotificationsEnabled.TryGetValue("PlayReminder", out value))
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.PlayReminder, value);
					writer.PlayerState.SetNotificationEnabled(NotificationType.RedStarRingReminder, value);
					writer.PlayerState.SetInGameNotificationPromptShown(true);
				}
				else
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.PlayReminder, true);
					writer.PlayerState.SetNotificationEnabled(NotificationType.RedStarRingReminder, true);
				}
				if (migrationState.NotificationsEnabled.TryGetValue("TicketsRefilled", out value))
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.TicketsRefilled, value);
					writer.PlayerState.SetInGameNotificationPromptShown(true);
				}
				if (migrationState.NotificationsEnabled.TryGetValue("FreeSpriteDrop", out value))
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.FreeSpriteDrop, value);
					writer.PlayerState.SetInGameNotificationPromptShown(true);
				}
				if (migrationState.NotificationsEnabled.TryGetValue("EventIsEnding", out value))
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.EventIsEnding, value);
					writer.PlayerState.SetInGameNotificationPromptShown(true);
				}
				if (migrationState.NotificationsEnabled.TryGetValue("CollectPrize", out value))
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.CollectPrize, value);
					writer.PlayerState.SetInGameNotificationPromptShown(true);
				}
				if (migrationState.NotificationsEnabled.TryGetValue("PushNotifications", out value))
				{
					writer.PlayerState.SetNotificationEnabled(NotificationType.PushNotifications, value);
					writer.PlayerState.SetInGameNotificationPromptShown(true);
				}
			}
		}

		private void Event_InitialGameLoadCompletePreGui()
		{
			if (m_promptedForNotifications)
			{
				NotificationUtilities.RegisterForNotifications();
			}
			else if (PlayerState.Instance.DeviceNotificationPromptShown)
			{
				TryPromptForNotifications();
			}
			NotificationUtilities.HandleReceivedNotifications(true);
		}

		public void OnApplicationPause(bool paused)
		{
			if (!paused)
			{
				NotificationUtilities.HandleReceivedNotifications(false);
			}
		}

		public void TryPromptForNotifications()
		{
			if (PlayerState.Instance.NotificationsEnabledFlags != 0 && !m_promptedForNotifications)
			{
				NotificationUtilities.RegisterForNotifications();
				m_promptedForNotifications = true;
			}
		}

		public bool HasPromptedForNotifications()
		{
			return m_promptedForNotifications;
		}

		public static string GetDevicePushNotificationToken()
		{
			if (PlayerState.Instance.IsPushNotificationEnabled())
			{
				return HLPlugin.Utils.GetPushNotificationToken();
			}
			return string.Empty;
		}

		public static bool IsDevicePushNotificationTokenAvailable()
		{
			if (PlayerState.Instance.IsPushNotificationEnabled())
			{
				return HLPlugin.Utils.IsPushNotificationTokenAvailable();
			}
			return true;
		}

		public bool TryEnableNotificationScheduling()
		{
			if (PlayerState.Instance.InGameNotificationPromptShown)
			{
				if (PlayerState.Instance.NotificationsEnabledFlags != 0 && !HasPromptedForNotifications())
				{
					DialogSystem.Instance.ShowPage(DialogPageIdentifier.notification_prompt);
					return true;
				}
				return false;
			}
			if (HasPromptedForNotifications() && !HLPlugin.Utils.AreNotificationsEnabled())
			{
				return false;
			}
			DialogSystem.Instance.ShowPage(DialogPageIdentifier.notification_prompt);
			return true;
		}

		public void NotificationResult(bool confirmed)
		{
			Telemetry.A25_NotificationDialogShown(confirmed);
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Notification enabling"))
			{
				foreach (NotificationType value in Enum.GetValues(typeof(NotificationType)))
				{
					playerStateWriter.PlayerState.SetNotificationEnabled(value, confirmed);
				}
				playerStateWriter.PlayerState.SetInGameNotificationPromptShown(true);
			}
			if (confirmed)
			{
				MonoSingleton<NotificationScheduler>.Instance.RefreshReminders();
			}
			TryPromptForNotifications();
		}

		public void UserRegisteredNotificationSettings(bool positiveResponse)
		{
			if (!PlayerState.Instance.DeviceNotificationPromptShown)
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("SetDeviceNotificationPromptShown"))
				{
					playerStateWriter.PlayerState.SetDeviceNotificationPromptShown(true);
				}
				if (!positiveResponse)
				{
					DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
					displayProperties.m_confirmationCallback = RegistrationConfirm;
					displayProperties.m_titleID = LanguageStringIdentifier.NOTIFICATION_DEVICE_OFF_TITLE;
					displayProperties.m_informationLabelID = LanguageStringIdentifier.NOTIFICATION_DEVICE_OFF_BODY;
					displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
					displayProperties.m_negativeButtonLabelID = LanguageStringIdentifier.ACTION_NO;
					displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_YES;
					displayProperties.m_negativeButtonEnabled = true;
					displayProperties.m_closeButtonEnabled = false;
					DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
				}
			}
		}

		public void RegistrationConfirm()
		{
			HLPlugin.Utils.OpenAppSettings();
		}

		public void SetNotificationEnabled(NotificationType notificationType, bool enabled)
		{
			using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
			{
				nonCriticalPlayerStateWriter.PlayerState.SetNotificationEnabled(notificationType, enabled);
			}
			if (enabled)
			{
				MonoSingleton<NotificationManager>.Instance.TryPromptForNotifications();
			}
			else
			{
				MonoSingleton<NotificationManager>.Instance.CancelNotifications(notificationType);
			}
			if (notificationType == NotificationType.PushNotifications)
			{
				MonoSingleton<ServerDispatch>.Instance.RequestResendPushToken();
			}
		}

		public void ScheduleNotification(string message, DateTime fireDate, NotificationType notificationType)
		{
			if (HLPlugin.Utils.AreNotificationsEnabled() && !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Notifications))
			{
				ScheduleNotification(message, fireDate, notificationType, string.Empty, null);
			}
		}

		public void ScheduleNotification(string message, DateTime fireDate, NotificationType notificationType, string id, Dictionary<string, string> actionAndParams)
		{
			if (HLPlugin.Utils.AreNotificationsEnabled() && !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Notifications) && PlayerState.Instance.IsNotificationEnabled(notificationType))
			{
				NotificationUtilities.ScheduleLocalNotification(message, fireDate, notificationType.ToString(), id, actionAndParams);
			}
		}

		public void CancelAllNotifications()
		{
			NotificationUtilities.CancelAllNotifications();
		}

		public void CancelNotifications(NotificationType type)
		{
			NotificationUtilities.CancelNotifications(type.ToString());
		}

		public void CancelNotification(NotificationType type, string id)
		{
			NotificationUtilities.CancelNotification(type.ToString(), id);
		}
	}
}
