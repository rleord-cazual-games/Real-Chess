using SonicDash.Inventory;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class InboxNotification : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_notificationElement;

		[SerializeField]
		private GameObject m_inboxButtonCallout;

		private bool m_inboxCalloutActive;

		private bool m_inboxCalloutNeeded;

		public int NumInboxItems
		{
			get
			{
				if (MonoSingleton<InboxManager>.Instance != null)
				{
					return MonoSingleton<InboxManager>.Instance.NumItems;
				}
				return 0;
			}
			set
			{
			}
		}

		private void Update()
		{
			if (MonoSingleton<InboxManager>.Instance != null && m_notificationElement != null)
			{
				if (MonoSingleton<InboxManager>.Instance.NumItems > 0)
				{
					m_notificationElement.SetActive(true);
					m_inboxCalloutNeeded = true;
				}
				else
				{
					m_notificationElement.SetActive(false);
					m_inboxCalloutNeeded = false;
				}
			}
		}

		private void LateUpdate()
		{
			if (m_inboxButtonCallout != null)
			{
				if (m_inboxCalloutNeeded && !m_inboxCalloutActive)
				{
					m_inboxButtonCallout.SetActive(true);
					m_inboxCalloutActive = true;
				}
				if (m_inboxCalloutActive && !m_inboxCalloutNeeded)
				{
					m_inboxButtonCallout.SetActive(false);
					m_inboxCalloutActive = false;
				}
			}
		}
	}
}
