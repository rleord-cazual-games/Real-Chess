using System;
using System.Collections;
using System.Collections.Generic;
using SonicDash.Analytics;
using UnityEngine;

public class NotificationUtilities
{
	private static readonly DateTime m_unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private static AndroidJavaClass m_notificationHandler = null;

	public static void RegisterForNotifications()
	{
		if (m_notificationHandler == null)
		{
			try
			{
				m_notificationHandler = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.notifications.HLNotificationInterface");
			}
			catch (AndroidJavaException)
			{
				m_notificationHandler = null;
			}
		}
	}

	public static void ScheduleLocalNotification(string message, DateTime fireDate, string type, string id, Dictionary<string, string> actionAndParams)
	{
		RegisterForNotifications();
		if (m_notificationHandler == null)
		{
			return;
		}
		if (actionAndParams != null)
		{
			foreach (KeyValuePair<string, string> actionAndParam in actionAndParams)
			{
				m_notificationHandler.CallStatic("ScheduleNotificationParams", actionAndParam.Key, actionAndParam.Value);
			}
		}
		m_notificationHandler.CallStatic("ScheduleNotification", message, DateTimeToUnixTimestamp(fireDate), type, id);
	}

	public static void CancelAllNotifications()
	{
		RegisterForNotifications();
		if (m_notificationHandler != null)
		{
			m_notificationHandler.CallStatic("CancelAllNotifications");
		}
	}

	public static void CancelNotifications(string type)
	{
		RegisterForNotifications();
		if (m_notificationHandler != null)
		{
			m_notificationHandler.CallStatic("CancelNotificationByType", type);
		}
	}

	public static void CancelNotification(string type, string id)
	{
		RegisterForNotifications();
		if (m_notificationHandler != null)
		{
			m_notificationHandler.CallStatic("CancelNotification", type, id);
		}
	}

	public static void HandleReceivedNotifications(bool booting)
	{
		RegisterForNotifications();
		if (m_notificationHandler == null)
		{
			return;
		}
		int num = m_notificationHandler.CallStatic<int>("GetNotificationsSize", new object[0]);
		if (num > 0)
		{
			IDictionary dictionary = new Dictionary<string, string>();
			for (int i = 0; i < num; i++)
			{
				string key = m_notificationHandler.CallStatic<string>("GetNotificationsKey", new object[1] { i });
				string value = m_notificationHandler.CallStatic<string>("GetNotificationsValue", new object[1] { i });
				dictionary.Add(key, value);
			}
			if (dictionary.Contains("type"))
			{
				string deepLinkId = dictionary["type"].ToString();
				MonoSingleton<Telemetry>.Instance.SetDeepLinkId(deepLinkId);
			}
			if (dictionary.Contains("action"))
			{
				string action = dictionary["action"].ToString();
				DeepLinkingUtilities.HandleReceivedNotifications(booting, action, dictionary);
			}
		}
	}

	private static long DateTimeToUnixTimestamp(DateTime time)
	{
		return (long)(time - m_unixEpoch).TotalMilliseconds;
	}
}
