using UnityEngine;

namespace SonicDash
{
	public class NotificationUIHelper : MonoBehaviour
	{
		public void AcceptNotifications()
		{
			MonoSingleton<NotificationManager>.Instance.NotificationResult(true);
		}

		public void RejectNotifications()
		{
			MonoSingleton<NotificationManager>.Instance.NotificationResult(false);
		}
	}
}
