using SonicDash.Analytics;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	public class TurboChargerDialog : DialogPage
	{
		[SerializeField]
		private UnityEvent m_onNoBoosterActive;

		[SerializeField]
		private UnityEvent m_onBoosterActive;

		private int m_videosWatched;

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (MonoSingleton<TurboCharger>.Instance.HasTurboChargeAdditionalMultiplier())
			{
				m_onBoosterActive.Invoke();
			}
			else
			{
				m_onNoBoosterActive.Invoke();
			}
			MonoSingleton<FTUEManager>.Instance.CompletePhase(FTUEManager.Phase.FTUE_TurboCharger, true);
		}

		public override void Close()
		{
			base.Close();
			Telemetry.TurboChargerClosed(m_videosWatched);
		}

		public void TriggerTurboChargeAd()
		{
			MonoSingleton<TurboCharger>.Instance.WatchAdForTurboCharge();
			m_videosWatched++;
		}
	}
}
