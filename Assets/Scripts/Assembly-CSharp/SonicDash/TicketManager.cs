using System;
using SonicDash.Events;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash
{
	public class TicketManager : MonoSingleton<TicketManager>
	{
		[SerializeField]
		private int m_startingTickets = 1;

		[SerializeField]
		private int m_maxPlayerTickets = 8;

		[SerializeField]
		private float m_ticketRefreshTime = 420f;

		[SerializeField]
		private int m_maxNumAdvertsWithinTimeLimit = 1;

		[SerializeField]
		private float m_advertTimeLimitInHours = 24f;

		[SerializeField]
		private int m_advertTicketReward = 1;

		public int StartingTickets
		{
			get
			{
				return m_startingTickets;
			}
		}

		public int BuyTicketCost
		{
			get
			{
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct("Ticket");
				int cost;
				VendorProduct.ProductCost.Type type;
				product.CalculateCost(0, out cost, out type);
				return cost;
			}
		}

		public int MaxPlayerTickets
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null)
				{
					return m_maxPlayerTickets + MonoSingleton<VipManager>.Instance.CurrentVipTicketCapIncrease;
				}
				return m_maxPlayerTickets;
			}
		}

		public int AdvertTicketReward
		{
			get
			{
				return m_advertTicketReward;
			}
		}

		public float TicketRefreshTime
		{
			get
			{
				return m_ticketRefreshTime;
			}
		}

		public bool CanRunEvent(SonicDash.Events.Event theEvent)
		{
			return PlayerState.Instance.Tickets >= theEvent.Cost;
		}

		public bool TicketsFull()
		{
			return PlayerState.Instance.Tickets >= MaxPlayerTickets;
		}

		public TimeSpan GetTimeUntilNextTicket()
		{
			TimeSpan result = new TimeSpan(0L);
			DateTime lastTicketRefresh = PlayerState.Instance.LastTicketRefresh;
			if (lastTicketRefresh.CompareTo(DateTime.MinValue) != 0)
			{
				return lastTicketRefresh.AddSeconds(m_ticketRefreshTime).Subtract(DateTime.Now);
			}
			return result;
		}

		public int CalcRefillCost()
		{
			int tickets = PlayerState.Instance.Tickets;
			if (tickets < MaxPlayerTickets)
			{
				return BuyTicketCost * (MaxPlayerTickets - tickets);
			}
			return 0;
		}

		public int CalcRefillTicketsNumber()
		{
			int tickets = PlayerState.Instance.Tickets;
			if (tickets < MaxPlayerTickets)
			{
				return MaxPlayerTickets - tickets;
			}
			return 0;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
		}

		protected void Update()
		{
			if (PlayerState.Instance == null || MonoSingleton<VipManager>.Instance == null || (MonoSingleton<GameFlow>.Instance != null && MonoSingleton<GameFlow>.Instance.RunInProgress))
			{
				return;
			}
			DateTime lastTicketRefresh = PlayerState.Instance.LastTicketRefresh;
			if (lastTicketRefresh.CompareTo(DateTime.MinValue) != 0)
			{
				float num = (float)DateTime.Now.Subtract(lastTicketRefresh).TotalSeconds;
				if (num > m_ticketRefreshTime)
				{
					int num2 = (int)(num / m_ticketRefreshTime);
					float num3 = (float)num2 * m_ticketRefreshTime;
					lastTicketRefresh = lastTicketRefresh.AddSeconds(num3);
					AddRefreshedTickets(lastTicketRefresh, num2);
				}
			}
			else
			{
				AddRefreshedTickets(DateTime.Now, 0);
			}
			if (PlayerState.Instance.NumTicketAdsUsed <= 0)
			{
				return;
			}
			DateTime lastWatchedTicketAd = PlayerState.Instance.LastWatchedTicketAd;
			bool flag = false;
			if (lastWatchedTicketAd.CompareTo(DateTime.MinValue) == 0)
			{
				flag = true;
			}
			else
			{
				float num4 = (float)DateTime.Now.Subtract(lastWatchedTicketAd).TotalHours;
				if (num4 > m_advertTimeLimitInHours)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("ResetEventTicketsAdCount"))
			{
				playerStateWriter.PlayerState.ResetWatchedLastTicketRefresh(DateTime.Now);
			}
		}

		public void WatchedAdvert(PlayerStateWriter writer)
		{
			writer.PlayerState.SetWatchedLastTicketRefresh(DateTime.Now);
		}

		public bool IsAllowedToWatchAdvert()
		{
			if (PlayerState.Instance.NumTicketAdsUsed >= m_maxNumAdvertsWithinTimeLimit)
			{
				return false;
			}
			return true;
		}

		public void SpendTickets(PlayerStateWriter writer, int ticketCost)
		{
			writer.PlayerState.AddTickets(-ticketCost);
			HLEventDispatch.GenerateEvent("OnTicketsRefreshed");
		}

		private void AddRefreshedTickets(DateTime lastUpdate, int newTickets)
		{
			int value = PlayerState.Instance.Tickets + newTickets;
			value = Mathf.Clamp(value, 0, MaxPlayerTickets);
			using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
			{
				nonCriticalPlayerStateWriter.PlayerState.SetTickets(value);
				nonCriticalPlayerStateWriter.PlayerState.SetLastTicketRefresh(lastUpdate);
			}
			HLEventDispatch.GenerateEvent("OnTicketsRefreshed");
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetTickets(MonoSingleton<TicketManager>.Instance.StartingTickets);
			writer.PlayerState.SetLastTicketRefresh(DateTime.Now);
			writer.PlayerState.ResetWatchedLastTicketRefresh(DateTime.Now);
		}
	}
}
