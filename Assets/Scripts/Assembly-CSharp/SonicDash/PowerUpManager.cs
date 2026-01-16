using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash
{
	public class PowerUpManager : MonoSingleton<PowerUpManager>
	{
		[Range(0f, 100f)]
		public float m_basePowerUpChancePercent = 5f;

		[Range(0f, 100f)]
		public float m_rsrBaseChancePercent = 5f;

		[Range(0f, 100f)]
		public float m_ringsBigBundleChancePercent = 10f;

		[Range(0f, 100f)]
		public float m_ringsSmallBundleChancePercent = 15f;

		public int m_rsrMaxPerRun = 2;

		public int m_rsrMaxPerSession = 5;

		public int m_rsrMaxPerDay = 10;

		private int m_numRSRSOnTrack;

		private HLTime.HLDateTime m_lastDaySpawnedRSR = HLTime.GetCurrentTime();

		private int m_numRSRCollectedToday;

		public int RSRCollectedToday
		{
			get
			{
				return m_numRSRCollectedToday;
			}
			set
			{
			}
		}

		public bool CanSpawnNoRandomPowerUp(PowerUp.Type newType, bool isMainTrack, PowerUp source)
		{
			if (source.PowerUpType == PowerUp.Type.RandomRSRorRingBundles || source.PowerUpType == PowerUp.Type.RedStarRing || source.PowerUpType == PowerUp.Type.RingsLarge || source.PowerUpType == PowerUp.Type.RingsSmall)
			{
				return PickRSROrBundles() == newType;
			}
			return PickRandomPowerUp(isMainTrack, source) == newType;
		}

		public PowerUp.Type? PickRandomPowerUp(bool isMainTrack, PowerUp source)
		{
			float num = m_basePowerUpChancePercent;
			float num2 = m_basePowerUpChancePercent;
			float num3 = m_basePowerUpChancePercent;
			float num4 = m_basePowerUpChancePercent;
			SpriteInstance instance;
			RingMagnetChanceBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMagnetChanceBehaviour>(out instance);
			if ((bool)equippedBehaviour)
			{
				num += equippedBehaviour.GetExtraChance(instance);
			}
			ShieldChanceBehaviour equippedBehaviour2 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<ShieldChanceBehaviour>(out instance);
			if ((bool)equippedBehaviour2)
			{
				num2 += equippedBehaviour2.GetExtraChance(instance);
			}
			EnerbeamChanceBehaviour equippedBehaviour3 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<EnerbeamChanceBehaviour>(out instance);
			if ((bool)equippedBehaviour3)
			{
				num3 += equippedBehaviour3.GetExtraChance(instance);
			}
			TwoTimesMultiplierChanceBehaviour equippedBehaviour4 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<TwoTimesMultiplierChanceBehaviour>(out instance);
			if ((bool)equippedBehaviour4)
			{
				num4 += equippedBehaviour4.GetFrequencyFactor(instance);
			}
			if (!TracksManager.Instance.CanSpawnEnerbeam() || MonoSingleton<FTUEManager>.Instance.ShowJunctionTutorial || !isMainTrack)
			{
				num3 = 0f;
			}
			float num5 = 0f;
			if (source.PowerUpType == PowerUp.Type.RandomPowerUp)
			{
				if (!source.RandomIncludesEnerbeam)
				{
					num3 = 0f;
				}
				else
				{
					num5 += 1f;
				}
				if (!source.RandomIncludesMagnet)
				{
					num = 0f;
				}
				else
				{
					num5 += 1f;
				}
				if (!source.RandomIncludesShield)
				{
					num2 = 0f;
				}
				else
				{
					num5 += 1f;
				}
				if (!source.RandomIncludesScoreDoubler)
				{
					num4 = 0f;
				}
				else
				{
					num5 += 1f;
				}
			}
			IncreasePowerupChancesMax equippedBehaviour5 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<IncreasePowerupChancesMax>(out instance);
			if (equippedBehaviour5 != null)
			{
				if (source.PowerUpType != PowerUp.Type.RandomPowerUp)
				{
					return source.PowerUpType;
				}
				float num6 = 100f / num5;
				if (num3 != 0f)
				{
					num3 = num6;
				}
				if (num != 0f)
				{
					num = num6;
				}
				if (num2 != 0f)
				{
					num2 = num6;
				}
				if (num4 != 0f)
				{
					num4 = num6;
				}
			}
			float num7 = 0f;
			float num8 = Random.Range(0f, 100f);
			num7 += num3;
			if (num8 < num7)
			{
				return PowerUp.Type.Enerbeam;
			}
			num7 += num;
			if (num8 < num7)
			{
				return PowerUp.Type.Magnet;
			}
			num7 += num2;
			if (num8 < num7)
			{
				return PowerUp.Type.Shield;
			}
			num7 += num4;
			if (num8 < num7)
			{
				return PowerUp.Type.ScoreDoubler;
			}
			return null;
		}

		public PowerUp.Type? PickRSROrBundles()
		{
			float num = m_rsrBaseChancePercent;
			float ringsBigBundleChancePercent = m_ringsBigBundleChancePercent;
			float ringsSmallBundleChancePercent = m_ringsSmallBundleChancePercent;
			CheckChangeDay();
			if (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Run) + m_numRSRSOnTrack >= m_rsrMaxPerRun || MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_Session) + m_numRSRSOnTrack >= m_rsrMaxPerSession || m_numRSRCollectedToday + m_numRSRSOnTrack >= m_rsrMaxPerDay)
			{
				num = 0f;
			}
			float num2 = 0f;
			float num3 = Random.Range(0f, 100f);
			num2 += num;
			if (num3 < num2)
			{
				return PowerUp.Type.RedStarRing;
			}
			num2 += ringsBigBundleChancePercent;
			if (num3 < num2)
			{
				return PowerUp.Type.RingsLarge;
			}
			num2 += ringsSmallBundleChancePercent;
			if (num3 < num2)
			{
				return PowerUp.Type.RingsSmall;
			}
			return null;
		}

		public void RSRSpawned()
		{
			m_numRSRSOnTrack++;
		}

		public void RSRDespawned()
		{
			m_numRSRSOnTrack--;
		}

		public void RSRCollected()
		{
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RSRCollected, 1L);
			m_numRSRCollectedToday++;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("ResetRunning", this);
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("OnPlayerDeath", this, HLEventDispatch.Priority.Highest);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void CheckChangeDay()
		{
			HLTime.HLDateTime currentTime = HLTime.GetCurrentTime();
			if ((currentTime.IsTrustedTime && !m_lastDaySpawnedRSR.IsTrustedTime) || (currentTime.IsTrustedTime && (currentTime.CurrentTime - m_lastDaySpawnedRSR.CurrentTime).TotalDays >= 1.0))
			{
				m_lastDaySpawnedRSR = currentTime;
				m_numRSRCollectedToday = 0;
			}
		}

		private void Event_ResetRunning()
		{
			m_numRSRSOnTrack = 0;
		}

		private void Event_StartRunning()
		{
			CheckChangeDay();
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			m_lastDaySpawnedRSR = state.LastDaySpawnedRSR;
			m_numRSRCollectedToday = state.NumRSRCollectedToday;
		}

		private void Event_OnPlayerDeath(PlayerStateWriter writer)
		{
			BankRedStarRings(writer);
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			if (reason.Equals("Cancelled"))
			{
				BankRedStarRings(writer);
			}
		}

		private void BankRedStarRings(PlayerStateWriter writer)
		{
			Vendor.RewardContext rewardContext = new Vendor.RewardContext("RedStarRing");
			rewardContext.Quantity = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RSRCollected_BetweenRevives);
			MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, null, "RSRCollected");
			writer.PlayerState.SetLastDataSpawnedRSR(m_lastDaySpawnedRSR);
			writer.PlayerState.setNumRSRCollectedToday(m_numRSRCollectedToday);
		}
	}
}
