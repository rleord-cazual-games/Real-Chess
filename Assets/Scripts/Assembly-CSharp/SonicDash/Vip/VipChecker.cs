using System;
using UnityEngine;

namespace SonicDash.Vip
{
	public class VipChecker : MonoBehaviour
	{
		public bool IsVip
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null)
				{
					return MonoSingleton<VipManager>.Instance.IsVip;
				}
				return false;
			}
			private set
			{
			}
		}

		public bool IsNotVip
		{
			get
			{
				return !IsVip;
			}
			private set
			{
			}
		}

		public string VipTime
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null && MonoSingleton<VipManager>.Instance.IsVip)
				{
					DateTime dateTime = PlayerState.Instance.VipSubscriptionDate.AddHours(PlayerState.Instance.VipDurationHours);
					TimeSpan timespan = dateTime - HLTime.GetCurrentTime().CurrentTime;
					return TimeDisplayUtility.FormatTimeRemaining(timespan);
				}
				return string.Empty;
			}
			private set
			{
			}
		}
	}
}
