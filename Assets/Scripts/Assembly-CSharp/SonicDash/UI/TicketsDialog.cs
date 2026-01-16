using System;
using Hardlight.Localisation;
using SonicDash.Events;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash.UI
{
	public class TicketsDialog : DialogPage
	{
		[SerializeField]
		private PropertyReference m_ticketCountdownText;

		[SerializeField]
		private PropertyReference m_nextTicket;

		[SerializeField]
		private PropertyReference m_refillCost;

		[SerializeField]
		private PropertyReference m_advertButton;

		[SerializeField]
		private PropertyReference m_refillText;

		[SerializeField]
		private PropertyReference m_buy1TicketText;

		[SerializeField]
		private PropertyReference m_buyTicketsText;

		[SerializeField]
		private PropertyReference m_vipModeButton;

		private bool m_refreshedText;

		private HLLocalisedString m_localisedString;

		private static SonicDash.Events.Event s_currentEvent;

		public static void SetCurrentEvent(SonicDash.Events.Event theEvent)
		{
			s_currentEvent = theEvent;
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			m_refreshedText = true;
		}

		public override void Hide()
		{
			base.Hide();
			m_refreshedText = false;
		}

		private void Update()
		{
			if (m_refreshedText)
			{
				RefreshText();
				if (m_vipModeButton != null)
				{
					if (MonoSingleton<VipManager>.Instance.IsVip)
					{
						m_vipModeButton.Set(false);
					}
					else
					{
						m_vipModeButton.Set(true);
					}
				}
			}
			if (!(MonoSingleton<TicketManager>.Instance != null) || !DialogSystem.Instance.IsPageOpen(DialogPageIdentifier.tickets))
			{
				return;
			}
			if (m_advertButton != null)
			{
				bool flag = MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd() && MonoSingleton<TicketManager>.Instance.IsAllowedToWatchAdvert();
				m_advertButton.Set(flag);
			}
			if (MonoSingleton<TicketManager>.Instance.TicketsFull())
			{
				if (DialogSystem.Instance.CurrentState == PageStackSystem<DialogPage>.State.Open && !DialogSystem.Instance.IsPageOpen(DialogPageIdentifier.ticketsconfirm))
				{
					TicketsConfirm.SetRefilled(false);
					DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.ticketsconfirm);
					Close();
				}
				return;
			}
			if (m_nextTicket != null && m_ticketCountdownText != null)
			{
				TimeSpan timeUntilNextTicket = MonoSingleton<TicketManager>.Instance.GetTimeUntilNextTicket();
				string text = "\n" + timeUntilNextTicket.Minutes.ToString("0") + " : " + timeUntilNextTicket.Seconds.ToString("00");
				HLLocalisedString component = m_nextTicket.target.gameObject.GetComponent<HLLocalisedString>();
				component.FormatString(text);
			}
			if (m_refillCost != null)
			{
				int num = MonoSingleton<TicketManager>.Instance.CalcRefillCost();
				m_refillCost.Set(num.ToString());
			}
		}

		public void RefillTickets()
		{
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("Ticket");
			purchaseContext.PromptWhenShortOfFunds = true;
			purchaseContext.PurchaseIndex = 0;
			purchaseContext.Quantity = MonoSingleton<TicketManager>.Instance.CalcRefillTicketsNumber();
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, PurchaseComplete);
			Close();
		}

		public bool PurchaseComplete(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success && MonoSingleton<TicketManager>.Instance.TicketsFull())
			{
				TicketsConfirm.SetRefilled(true);
				DialogSystem.Instance.EnqueuePageAfterCurrent(DialogPageIdentifier.ticketsconfirm);
			}
			return true;
		}

		public void WatchAdvert()
		{
			if (!MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd())
			{
				return;
			}
			DialogSystem.Instance.CloseAllPages();
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("Ticket");
			purchaseContext.PayWithIncentivisedAd = true;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, delegate(bool success, PlayerStateWriter writer, Vendor.VendorContext c)
			{
				if (success)
				{
					MonoSingleton<TicketManager>.Instance.WatchedAdvert(writer);
				}
				return true;
			});
		}

		private void RefreshText()
		{
			if (s_currentEvent == null)
			{
				if (m_refillText != null)
				{
					m_refillText.Set(true);
				}
				if (m_buy1TicketText != null)
				{
					m_buy1TicketText.Set(false);
				}
				if (m_buyTicketsText != null)
				{
					m_buyTicketsText.Set(false);
				}
				return;
			}
			if (m_refillText != null)
			{
				m_refillText.Set(false);
			}
			int num = s_currentEvent.Cost - PlayerState.Instance.Tickets;
			if (m_buy1TicketText != null)
			{
				m_buy1TicketText.Set(num == 1);
			}
			if (m_buyTicketsText != null)
			{
				m_buyTicketsText.Set(num > 1);
			}
			if (m_buyTicketsText != null && num > 1 && m_buyTicketsText.target != null)
			{
				m_localisedString = m_localisedString ?? m_buyTicketsText.target.gameObject.GetComponent<HLLocalisedString>();
				m_localisedString.FormatString(num.ToString());
			}
		}
	}
}
