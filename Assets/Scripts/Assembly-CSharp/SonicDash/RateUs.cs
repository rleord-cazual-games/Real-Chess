using SonicDash.Analytics;
using SonicDash.UI;
using UnityEngine;

namespace SonicDash
{
	public class RateUs : MonoSingleton<RateUs>
	{
		[SerializeField]
		private string m_storeURL_iTunes = "https://itunes.apple.com/app/id968744559";

		[SerializeField]
		private string m_storeURL_GooglePlay = "https://play.google.com/store/apps/details?id=com.sega.sonicboomandroid";

		[SerializeField]
		private string m_storeURL_AmazonStore = "https://www.amazon.com/gp/product/B01M6Y3FD1";

		[SerializeField]
		private int m_numberOfRunsBeforeAsking = 2;

		private bool m_rateLater;

		public string StoreURL
		{
			get
			{
				return m_storeURL_GooglePlay;
			}
		}

		public bool TryShowRateUsDialog()
		{
			if (m_rateLater || PlayerState.Instance.AppRated)
			{
				return false;
			}
			if (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_Session) < m_numberOfRunsBeforeAsking)
			{
				return false;
			}
			if (!ServerDispatch.IsOnline)
			{
				return false;
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RateUsDialogShown, 1L);
			DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.rate_us);
			return true;
		}

		public void UserRequest_Rate()
		{
			Telemetry.A26_RateMeDialogShown("YES");
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("SetAppRated"))
			{
				playerStateWriter.PlayerState.SetAppRated("1.7.14");
			}
			Application.OpenURL(StoreURL);
		}

		public void UserRequest_DontRate()
		{
			Telemetry.A26_RateMeDialogShown("NEVER");
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("SetAppRated"))
			{
				playerStateWriter.PlayerState.SetAppRated(string.Empty);
			}
		}

		public void UserRequest_RateLater()
		{
			Telemetry.A26_RateMeDialogShown("NOT NOW");
			m_rateLater = true;
		}
	}
}
