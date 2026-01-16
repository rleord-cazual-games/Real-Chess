using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class MenuHud : OverlayPage
	{
		[SerializeField]
		protected UnityEvent m_showTickets = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_hideTickets = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_hideInbox = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_disableInbox = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_enableInbox = new UnityEvent();

		[SerializeField]
		private GameObject m_backButton;

		public int Rings
		{
			get
			{
				return (PlayerState.Instance != null) ? PlayerState.Instance.Rings : 0;
			}
			set
			{
			}
		}

		public int RedStarRings
		{
			get
			{
				return (PlayerState.Instance != null) ? PlayerState.Instance.RedStarRings : 0;
			}
			set
			{
			}
		}

		public int Tickets
		{
			get
			{
				return (PlayerState.Instance != null) ? PlayerState.Instance.Tickets : 0;
			}
			set
			{
			}
		}

		public void BuyTickets()
		{
			if (MonoSingleton<TicketManager>.Instance.TicketsFull())
			{
				TicketsConfirm.SetRefilled(false);
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.ticketsconfirm);
			}
			else
			{
				TicketsDialog.SetCurrentEvent(null);
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.tickets);
			}
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (MenuSystem.Instance.CurrentPageID == -2085005320)
			{
				HideInbox();
			}
		}

		protected override void HideComplete()
		{
			base.HideComplete();
			ShowInbox();
		}

		public void ShowTickets()
		{
			if (m_showTickets != null)
			{
				m_showTickets.Invoke();
			}
		}

		public void ShowInbox()
		{
			if (m_hideTickets != null)
			{
				m_hideTickets.Invoke();
			}
		}

		public void HideInbox()
		{
			if (m_hideInbox != null)
			{
				m_hideInbox.Invoke();
			}
		}

		public void DisableInbox()
		{
			if (m_disableInbox != null)
			{
				m_disableInbox.Invoke();
			}
		}

		public void EnableInbox()
		{
			if (m_enableInbox != null)
			{
				m_enableInbox.Invoke();
			}
		}

		public void PushPreviousMenuPage(MenuPageIdentifier defaultPage)
		{
			if (m_backButton != null)
			{
				OpenPreviousMenuPage component = m_backButton.GetComponent<OpenPreviousMenuPage>();
				if (component != null)
				{
					component.PushDefaultPage(defaultPage);
				}
			}
		}

		public void PopPreviousMenuPage()
		{
			if (m_backButton != null)
			{
				OpenPreviousMenuPage component = m_backButton.GetComponent<OpenPreviousMenuPage>();
				if (component != null)
				{
					component.PopDefaultPage();
				}
			}
		}
	}
}
