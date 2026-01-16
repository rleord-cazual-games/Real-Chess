using SonicDash.Events;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	[RequireComponent(typeof(Button))]
	public class EventDialogUIButton : MonoBehaviour
	{
		[SerializeField]
		private Button m_button;

		[SerializeField]
		private DialogContentController m_contentController;

		private SonicDash.Events.Event m_event;

		private void Start()
		{
			m_button = GetComponentsInChildren<Button>()[0];
			m_button.onClick.AddListener(ShowEventInfo);
		}

		public void ShowEventInfo()
		{
			if (m_event == null && m_contentController != null)
			{
				m_event = m_contentController.CurrentEvent;
			}
			if (ServerDispatch.EnsureConnectionNotifyUser(null) && m_event != null)
			{
				EventInfo.SetEvent(m_event);
				MonoSingleton<EventsController>.Instance.DelayedRefreshEventData(m_event.EventId, 0f);
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.Events_Info);
			}
		}
	}
}
