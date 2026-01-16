using System;
using SonicDash.FTUE;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.Vip
{
	public class DailyVipUpsellManager : MonoSingleton<DailyVipUpsellManager>
	{
		[SerializeField]
		private int m_firstVipUpsellCount;

		[SerializeField]
		private int m_numberRunsBeforeVIPUpsell = 7;

		public bool TryShowVipUpsell()
		{
			if (XPProgressManager.LevelUpShownSinceLastRun)
			{
				return false;
			}
			if (!MonoSingleton<VipManager>.Instance.IsVip && MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_Events) && MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile) >= m_numberRunsBeforeVIPUpsell)
			{
				using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
				{
					if (PlayerState.Instance.CurrentVipUpsellDailyDate != DateTime.Today)
					{
						nonCriticalPlayerStateWriter.PlayerState.ResetVipUpsellDailyDate(DateTime.Today);
					}
					else
					{
						nonCriticalPlayerStateWriter.PlayerState.IncrementVipUpsellDailyCounter();
					}
				}
				if (PlayerState.Instance.CurrentVipUpsellDailyCounter == m_firstVipUpsellCount)
				{
					DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.vip_main);
					return true;
				}
			}
			return false;
		}
	}
}
