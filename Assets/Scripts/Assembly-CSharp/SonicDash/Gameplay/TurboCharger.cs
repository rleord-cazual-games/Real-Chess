using System;
using Hardlight;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class TurboCharger : MonoSingleton<TurboCharger>
	{
		[Serializable]
		private class TurboChargePrizes
		{
			[SerializeField]
			public float m_addtionalMultiplier = 2f;

			[SerializeField]
			public int m_weight = 1;
		}

		private bool m_turboWasChargeActive;

		[SerializeField]
		private TurboChargePrizes[] m_multiplierPrizes;

		[SerializeField]
		private int m_turboChargeDurationInMinutes = 60;

		[SerializeField]
		private int[] m_prizeWinningSequence;

		public bool IsTurboChargerPermittedForThisUser()
		{
			return true;
		}

		public bool IsTurboChargeAdReadyForThisUser()
		{
			if (IsTurboChargerPermittedForThisUser())
			{
				return Ads.IsRewardedReady();
			}
			return false;
		}

		public float GetCurrentTurboChargeAdditionalMultiplier()
		{
			if (HasTurboChargeAdditionalMultiplier())
			{
				return PlayerState.Instance.TurboChargeAdditionalMultiplier;
			}
			return 0f;
		}

		public bool HasTurboChargeAdditionalMultiplier()
		{
			TimeSpan timeSpan = HLTime.GetCurrentTime().CurrentTime - PlayerState.Instance.TurboChargeAquiredTime.CurrentTime;
			if (timeSpan < TimeSpan.FromMinutes(m_turboChargeDurationInMinutes))
			{
				return true;
			}
			return false;
		}

		public TimeSpan GetRemainingTurboChargeTime()
		{
			TimeSpan timeSpan = HLTime.GetCurrentTime().CurrentTime - PlayerState.Instance.TurboChargeAquiredTime.CurrentTime;
			TimeSpan timeSpan2 = TimeSpan.FromMinutes(m_turboChargeDurationInMinutes);
			if (timeSpan > timeSpan2)
			{
				return TimeSpan.Zero;
			}
			return timeSpan2 - timeSpan;
		}

		public float GetBestMultiplier()
		{
			float num = 0f;
			for (int i = 0; i < m_multiplierPrizes.Length; i++)
			{
				num = Mathf.Max(m_multiplierPrizes[i].m_addtionalMultiplier, num);
			}
			return num;
		}

		public bool IsCurrentTurboChargeAdditionalMultiplierAtMaximum()
		{
			if (HasTurboChargeAdditionalMultiplier())
			{
				return Mathf.Abs(GetBestMultiplier() - GetCurrentTurboChargeAdditionalMultiplier()) < 0.001f;
			}
			return false;
		}

		private void Update()
		{
			if (PlayerState.Instance != null)
			{
				bool flag = HasTurboChargeAdditionalMultiplier();
				if (m_turboWasChargeActive != flag)
				{
					m_turboWasChargeActive = flag;
					HLEventDispatch.GenerateEvent("OnTurboChargeModified");
				}
			}
		}

		private float GetRandomTurboChargePrize()
		{
			int num = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TurboChargeRewarded_TotalProfile);
			if (num < m_prizeWinningSequence.Length)
			{
				int num2 = m_prizeWinningSequence[num];
				if (num2 < m_multiplierPrizes.Length)
				{
					return m_multiplierPrizes[num2].m_addtionalMultiplier;
				}
			}
			int num3 = 0;
			for (int i = 0; i < m_multiplierPrizes.Length; i++)
			{
				num3 += m_multiplierPrizes[i].m_weight;
			}
			int num4 = UnityEngine.Random.Range(0, num3);
			for (int j = 0; j < m_multiplierPrizes.Length; j++)
			{
				if (m_multiplierPrizes[j].m_weight > num4)
				{
					return m_multiplierPrizes[j].m_addtionalMultiplier;
				}
				num4 -= m_multiplierPrizes[j].m_weight;
			}
			return m_multiplierPrizes[m_multiplierPrizes.Length - 1].m_addtionalMultiplier;
		}

		public void WatchAdForTurboCharge()
		{
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("TurboCharge");
			purchaseContext.PayWithIncentivisedAd = true;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, RewardContent);
		}

		private bool RewardContent(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				float randomTurboChargePrize = GetRandomTurboChargePrize();
				writer.PlayerState.SetTurboCharger(HLTime.GetCurrentTime(), randomTurboChargePrize);
				HLEventDispatch.GenerateEvent("OnTurboChargeModified");
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.TurboChargeRewarded, 1L);
			}
			return true;
		}
	}
}
