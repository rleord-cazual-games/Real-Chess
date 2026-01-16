using System;
using System.Collections.Generic;
using SonicDash;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class TriggerNotificationDebugHandler : MonoBehaviour
{
	public NotificationManager.NotificationType m_notificationType = NotificationManager.NotificationType.TicketsRefilled;

	private void Awake()
	{
		GetComponent<Button>().onClick.AddListener(Click);
	}

	public void Click()
	{
		MonoSingleton<NotificationManager>.Instance.TryEnableNotificationScheduling();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("action", "GoToPage");
		dictionary.Add("pageName", "sprite_drop");
		Dictionary<string, string> actionAndParams = dictionary;
		DateTime fireDate = DateTime.UtcNow.AddSeconds(10.0);
		MonoSingleton<NotificationManager>.Instance.ScheduleNotification("Test Notification!", fireDate, m_notificationType, string.Empty, actionAndParams);
	}
}
