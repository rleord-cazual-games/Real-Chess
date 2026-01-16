using System;
using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash
{
	public class NotificationScheduler : MonoSingleton<NotificationScheduler>
	{
		[Serializable]
		public class PlayReminderNotification
		{
			public bool m_enabled = true;

			public int m_triggerAfterDays = 3;

			public LanguageStringIdentifier[] m_notificationTextPool;
		}

		[Serializable]
		public class BoomBoostNotification
		{
			public bool m_enabled = true;

			public int m_boomBoostTimeLeftReminderInMinutes = 60;

			public LanguageStringIdentifier[] m_notificationTextPool;
		}

		[SerializeField]
		private PlayReminderNotification[] m_playReminderNotifications;

		[SerializeField]
		private PlayReminderNotification m_redStarRingNotification;

		[SerializeField]
		private BoomBoostNotification m_boomBoostNotification;

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			HLEventDispatch.RegisterInterest("OnSpriteDropRefresh", this);
			HLEventDispatch.RegisterInterest("OnTicketsRefreshed", this);
			HLEventDispatch.RegisterInterest("PlayersAgeSet", this);
			HLEventDispatch.RegisterInterest("PlayersAgeRangeSet", this);
		}

		public void RefreshReminders()
		{
			SchedulePlayReminders();
			ScheduleRSRReminders();
			Event_OnSpriteDropRefresh();
			Event_OnTicketsRefreshed();
			OnBoomBoostTimeAltered();
		}

		private void Event_PlayersAgeSet(PlayerStateWriter writer)
		{
			RefreshReminders();
		}

		private void Event_PlayersAgeRangeSet(PlayerStateWriter writer)
		{
			RefreshReminders();
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			RefreshReminders();
		}

		private void SchedulePlayReminders()
		{
			MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.PlayReminder);
			for (int i = 0; i < m_playReminderNotifications.Length; i++)
			{
				SchedulePlayReminderNotification(m_playReminderNotifications[i], NotificationManager.NotificationType.PlayReminder);
			}
		}

		private void ScheduleRSRReminders()
		{
			MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.RedStarRingReminder);
			SchedulePlayReminderNotification(m_redStarRingNotification, NotificationManager.NotificationType.RedStarRingReminder);
		}

		private void SchedulePlayReminderNotification(PlayReminderNotification notification, NotificationManager.NotificationType type)
		{
			if (notification.m_enabled && PlayerState.Instance.IsNotificationEnabled(type))
			{
				DateTime fireDate = DateTime.UtcNow.Add(TimeSpan.FromDays(notification.m_triggerAfterDays));
				int num = notification.m_notificationTextPool.Length;
				if (num > 0)
				{
					int num2 = UnityEngine.Random.Range(0, num - 1);
					string message = HLLanguage.Strings.GetString(notification.m_notificationTextPool[num2]);
					MonoSingleton<NotificationManager>.Instance.ScheduleNotification(message, fireDate, type);
				}
			}
		}

		private void Event_OnSpriteDropRefresh()
		{
			MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.FreeSpriteDrop);
			if (PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.FreeSpriteDrop) && !MonoSingleton<SpriteDropManager>.Instance.IsSpriteDropReady())
			{
				DateTime fireDate = DateTime.UtcNow.Add(MonoSingleton<SpriteDropManager>.Instance.GetTimeUntilNextSpriteDrop());
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("action", "GoToPage");
				dictionary.Add("pageName", "sprite_drop");
				Dictionary<string, string> actionAndParams = dictionary;
				MonoSingleton<NotificationManager>.Instance.ScheduleNotification(HLLanguage.Strings.GetString(LanguageStringIdentifier.NOTIFICATION_NEW_SPRITE_AVAILABLE), fireDate, NotificationManager.NotificationType.FreeSpriteDrop, string.Empty, actionAndParams);
			}
		}

		public void Event_OnTicketsRefreshed()
		{
			MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.TicketsRefilled);
			if (PlayerState.Instance.Tickets < MonoSingleton<TicketManager>.Instance.MaxPlayerTickets && PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.TicketsRefilled))
			{
				TimeSpan timeUntilNextTicket = MonoSingleton<TicketManager>.Instance.GetTimeUntilNextTicket();
				int num = Math.Max(MonoSingleton<TicketManager>.Instance.MaxPlayerTickets - PlayerState.Instance.Tickets - 1, 0);
				timeUntilNextTicket += TimeSpan.FromSeconds((float)num * MonoSingleton<TicketManager>.Instance.TicketRefreshTime);
				DateTime fireDate = DateTime.UtcNow.Add(timeUntilNextTicket);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("action", "GoToPage");
				dictionary.Add("pageName", "events");
				Dictionary<string, string> actionAndParams = dictionary;
				MonoSingleton<NotificationManager>.Instance.ScheduleNotification(HLLanguage.Strings.GetString(LanguageStringIdentifier.NOTIFICATION_TICKETS_REFILLED), fireDate, NotificationManager.NotificationType.TicketsRefilled, string.Empty, actionAndParams);
			}
		}

		public void OnBoomBoostTimeAltered()
		{
			MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.BoomBoostReminder);
			if (m_boomBoostNotification.m_enabled && PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.BoomBoostReminder) && MonoSingleton<VipManager>.Instance.IsVip)
			{
				int num = m_boomBoostNotification.m_notificationTextPool.Length;
				if (num > 0)
				{
					int remainingVIPTimeInSeconds = MonoSingleton<VipManager>.Instance.GetRemainingVIPTimeInSeconds();
					DateTime fireDate = DateTime.UtcNow.AddSeconds(remainingVIPTimeInSeconds).AddMinutes(-m_boomBoostNotification.m_boomBoostTimeLeftReminderInMinutes);
					int num2 = UnityEngine.Random.Range(0, num - 1);
					string message = HLLanguage.Strings.GetString(m_boomBoostNotification.m_notificationTextPool[num2]);
					MonoSingleton<NotificationManager>.Instance.ScheduleNotification(message, fireDate, NotificationManager.NotificationType.BoomBoostReminder);
				}
			}
		}

		public void SetNotificationEnabled(NotificationManager.NotificationType notificationType, bool enabled)
		{
			MonoSingleton<NotificationManager>.Instance.SetNotificationEnabled(notificationType, enabled);
			if (enabled)
			{
				switch (notificationType)
				{
				case NotificationManager.NotificationType.PlayReminder:
					SchedulePlayReminders();
					break;
				case NotificationManager.NotificationType.TicketsRefilled:
					Event_OnTicketsRefreshed();
					break;
				case NotificationManager.NotificationType.FreeSpriteDrop:
					Event_OnSpriteDropRefresh();
					break;
				case NotificationManager.NotificationType.EventIsEnding:
					break;
				case NotificationManager.NotificationType.CollectPrize:
					break;
				case NotificationManager.NotificationType.PushNotifications:
					break;
				case NotificationManager.NotificationType.RedStarRingReminder:
					ScheduleRSRReminders();
					break;
				case NotificationManager.NotificationType.BoomBoostReminder:
					OnBoomBoostTimeAltered();
					break;
				}
			}
		}
	}
}
