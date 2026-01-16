using System;
using UnityEngine;

namespace SonicDash.Vip
{
	public class VipManager : MonoSingleton<VipManager>
	{
		[SerializeField]
		private int m_vipSubscriptionDays = 30;

		[SerializeField]
		private int m_vipTicketCapIncrease = 4;

		[SerializeField]
		private int m_vipFreeRevives = 1;

		public int CurrentVipTicketCapIncrease
		{
			get
			{
				if (IsVip)
				{
					return m_vipTicketCapIncrease;
				}
				return 0;
			}
		}

		public int VipTicketCapIncreaseValue
		{
			get
			{
				return m_vipTicketCapIncrease;
			}
		}

		public int CurrentVipFreeRevives
		{
			get
			{
				if (IsVip)
				{
					return m_vipFreeRevives;
				}
				return 0;
			}
		}

		public bool IsVip
		{
			get
			{
				if (PlayerState.Instance == null)
				{
					return false;
				}
				DateTime dateTime = PlayerState.Instance.VipSubscriptionDate.AddHours(PlayerState.Instance.VipDurationHours);
				return HLTime.GetCurrentTime().CurrentTime >= PlayerState.Instance.VipSubscriptionDate && HLTime.GetCurrentTime().CurrentTime <= dateTime;
			}
		}

		public int SubscriptionDays
		{
			get
			{
				return m_vipSubscriptionDays;
			}
		}

		public int GetRemainingVIPTimeInSeconds()
		{
			DateTime dateTime = PlayerState.Instance.VipSubscriptionDate.AddHours(PlayerState.Instance.VipDurationHours);
			if (!(HLTime.GetCurrentTime().CurrentTime >= PlayerState.Instance.VipSubscriptionDate) || !(HLTime.GetCurrentTime().CurrentTime <= dateTime))
			{
				return 0;
			}
			return (int)(dateTime - HLTime.GetCurrentTime().CurrentTime).TotalSeconds;
		}

		public DateTime GetExpiryTime()
		{
			DateTime dateTime = PlayerState.Instance.VipSubscriptionDate.AddHours(PlayerState.Instance.VipDurationHours);
			if (!(HLTime.GetCurrentTime().CurrentTime >= PlayerState.Instance.VipSubscriptionDate) || !(HLTime.GetCurrentTime().CurrentTime <= dateTime))
			{
				return new DateTime(0L);
			}
			return dateTime;
		}

		public void PurchaseVipModeSubscription(PlayerStateWriter writer)
		{
			PurchaseVipMode(m_vipSubscriptionDays * 24, writer);
		}

		public void PurchaseVipMode(int hours, PlayerStateWriter writer)
		{
			if (!IsVip)
			{
				writer.PlayerState.SetVipSubscriptionDate(HLTime.GetCurrentTime().CurrentTime);
				writer.PlayerState.SetVipDurationHours(0);
			}
			int vipDurationHours = PlayerState.Instance.VipDurationHours + hours;
			writer.PlayerState.SetVipDurationHours(vipDurationHours);
			int count = MonoSingleton<TicketManager>.Instance.MaxPlayerTickets - PlayerState.Instance.Tickets;
			writer.PlayerState.AddTickets(count);
			MonoSingleton<NotificationScheduler>.Instance.OnBoomBoostTimeAltered();
		}
	}
}
