using System;
using System.Collections.Generic;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Player;
using UnityEngine;

namespace SonicDash
{
	public class PlayerStats : MonoSingleton<PlayerStats>
	{
		public enum GenericStat
		{
			RealMoneyPurchases = 0,
			NumberOfRuns = 1,
			RingsCollected = 2,
			RingsBanked = 3,
			DistanceRun = 4,
			TimeRun = 5,
			RSRCollected = 6,
			CharactersUnlocked = 7,
			CharactersFullyUpgraded = 8,
			SpritesUnlocked = 9,
			SpritesEvolved = 10,
			SpritesFullyEvolved = 11,
			DailyEventPlayed = 12,
			ProgressEventPlayed = 13,
			MissionsCompleted = 14,
			EnemiesDestroyed = 15,
			BeeDestroyed = 16,
			CrabDestroyed = 17,
			MotoBugDestroyed = 18,
			UsedDash = 19,
			DashDistance = 20,
			Deaths = 21,
			UsedRevive = 22,
			ChangedLane = 23,
			SwappedCharacters = 24,
			UsedSprite = 25,
			UsedDurableSprite = 26,
			UsedConsumableSprite = 27,
			JumpedInTheAir = 28,
			JumpedObstacle = 29,
			JumpedEnemy = 30,
			UsedRoll = 31,
			RollDistance = 32,
			DroppedRings = 33,
			UsedSpring = 34,
			RankingEventPlayed = 35,
			GlobalEventPlayed = 36,
			OrbsCollected = 37,
			CollectedPowerup = 38,
			UsedDashpad = 39,
			EnteredHoop = 40,
			UsedEnerbeam = 41,
			EnerbeamDistance = 42,
			RailGrindDistance = 43,
			NearMiss = 44,
			Stages = 45,
			Junctions = 46,
			PaidRevive = 47,
			RSRSpentReviving = 48,
			FreeCharacterAbilityRevive = 49,
			FreeSpriteRevive = 50,
			FreeVIPRevive = 51,
			FreeVideoRevive = 52,
			MissionSkipped = 53,
			SmashedObjectsDuringDash = 54,
			CollectedMagnet = 55,
			CollectedScoreDoubler = 56,
			CollectedShield = 57,
			RingsCollectedWithMagnet = 58,
			DamageAvoidedDistance = 59,
			UsedEvolvedSprite = 60,
			NumSessions = 61,
			TimeGameOpen = 62,
			HeadStartUsed = 63,
			FinalDashUsed = 64,
			RingsBundleSmallCollected = 65,
			RingsBundleBigCollected = 66,
			RingsMissedAprox = 67,
			RSRMissedAprox = 68,
			RailGrindDistanceGround = 69,
			RailGrindDistanceRails = 70,
			FramesDrawnRunning = 71,
			ComboAccumulation = 72,
			InboxVisit = 73,
			RateUsDialogShown = 74,
			MinesDestroyed = 75,
			BossHit = 76,
			EggmanHit = 77,
			TurboChargeRewarded = 78
		}

		public enum Stat
		{
			RealMoneyPurchases_TotalProfile = 0,
			NumberOfRuns_Session = 1,
			NumberOfRuns_TotalProfile = 2,
			RingsCollected_Run = 3,
			RingsCollected_Session = 4,
			RingsCollected_TotalDevice = 5,
			RingsCollected_TotalProfile = 6,
			RingsBanked_Run = 7,
			RingsBanked_Session = 8,
			RingsBanked_TotalDevice = 9,
			RingsBanked_TotalProfile = 10,
			DistanceRun_Run = 11,
			DistanceRun_Session = 12,
			DistanceRun_TotalDevice = 13,
			DistanceRun_TotalProfile = 14,
			Sonic_DistanceRun_Run = 15,
			Sonic_DistanceRun_Session = 16,
			Sonic_DistanceRun_TotalDevice = 17,
			Sonic_DistanceRun_TotalProfile = 18,
			Tails_DistanceRun_Run = 19,
			Tails_DistanceRun_Session = 20,
			Tails_DistanceRun_TotalDevice = 21,
			Tails_DistanceRun_TotalProfile = 22,
			Knuckles_DistanceRun_Run = 23,
			Knuckles_DistanceRun_Session = 24,
			Knuckles_DistanceRun_TotalDevice = 25,
			Knuckles_DistanceRun_TotalProfile = 26,
			Amy_DistanceRun_Run = 27,
			Amy_DistanceRun_Session = 28,
			Amy_DistanceRun_TotalDevice = 29,
			Amy_DistanceRun_TotalProfile = 30,
			Sticks_DistanceRun_Run = 31,
			Sticks_DistanceRun_Session = 32,
			Sticks_DistanceRun_TotalDevice = 33,
			Sticks_DistanceRun_TotalProfile = 34,
			TimeRun_Stage = 35,
			TimeRun_Run = 36,
			TimeRun_TotalProfile = 37,
			RSRCollected_Run = 38,
			RSRCollected_Session = 39,
			RSRCollected_TotalDevice = 40,
			RSRCollected_TotalProfile = 41,
			CharactersUnlocked_TotalProfile = 42,
			CharactersFullyUpgraded_TotalProfile = 43,
			SpritesUnlocked_TotalProfile = 44,
			SpritesEvolved_TotalProfile = 45,
			SpritesFullyEvolved_TotalProfile = 46,
			DailyEventPlayed_TotalProfile = 47,
			ProgressEventPlayed_TotalProfile = 48,
			MissionsCompleted_TotalProfile = 49,
			EnemiesDestroyed_Run = 50,
			BeeDestroyed_Run = 51,
			CrabDestroyed_Run = 52,
			MotoBugDestroyed_Run = 53,
			UsedDash_Run = 54,
			Sonic_UsedDash_Run = 55,
			Tails_UsedDash_Run = 56,
			Knuckles_UsedDash_Run = 57,
			Amy_UsedDash_Run = 58,
			Sticks_UsedDash_Run = 59,
			DashDistance_Run = 60,
			Deaths_Run = 61,
			Sonic_Deaths_Run = 62,
			Tails_Deaths_Run = 63,
			Knuckles_Deaths_Run = 64,
			Amy_Deaths_Run = 65,
			Sticks_Deaths_Run = 66,
			UsedRevive_Run = 67,
			UsedRevive_Session = 68,
			UsedRevive_TotalDevice = 69,
			UsedRevive_TotalProfile = 70,
			ChangedLane_Run = 71,
			SwappedCharacters_Run = 72,
			SwappedCharacters_Session = 73,
			SwappedCharacters_TotalDevice = 74,
			SwappedCharacters_TotalProfile = 75,
			UsedSprite_TotalProfile = 76,
			UsedDurableSprite_TotalProfile = 77,
			UsedConsumableSprite_TotalProfile = 78,
			JumpedInTheAir_Run = 79,
			JumpedObstacle_Run = 80,
			JumpedEnemy_Run = 81,
			UsedRoll_Run = 82,
			RollDistance_Run = 83,
			DroppedRings_Run = 84,
			UsedSpring_Run = 85,
			RankingEventPlayed_TotalProfile = 86,
			GlobalEventPlayed_TotalProfile = 87,
			OrbsCollected_Run = 88,
			CollectedPowerup_Run = 89,
			UsedDashpad_Run = 90,
			EnteredHoop_Run = 91,
			UsedEnerbeam_Run = 92,
			EnerbeamDistance_Run = 93,
			RailGrindDistance_Run = 94,
			NearMiss_Run = 95,
			Stages_Run = 96,
			Sonic_Stages_Run = 97,
			Tails_Stages_Run = 98,
			Knucles_Stages_Run = 99,
			Amy_Stages_Run = 100,
			Sticks_Stages_Run = 101,
			Junctions_Run = 102,
			PaidRevive_Stage = 103,
			PaidRevive_Run = 104,
			RSRSpentReviving_Stage = 105,
			RSRSpentReviving_Run = 106,
			FreeCharacterAbilityRevive_Stage = 107,
			FreeCharacterAbilityRevive_Run = 108,
			FreeSpriteRevive_Stage = 109,
			FreeSpriteRevive_Run = 110,
			FreeVIPRevive_Stage = 111,
			FreeVIPRevive_Run = 112,
			FreeVideoRevive_Stage = 113,
			FreeVideoRevive_Run = 114,
			MissionSkipped_TotalProfile = 115,
			DistanceRun_Stage = 116,
			RingsCollected_Stage = 117,
			RingsBanked_Stage = 118,
			RSRCollected_Stage = 119,
			OrbsCollected_Stage = 120,
			Deaths_Stage = 121,
			UsedRevive_Stage = 122,
			UsedDash_Stage = 123,
			SmashedObjectsDuringDash_Stage = 124,
			UsedEnerbeam_Stage = 125,
			CollectedMagnet_Stage = 126,
			CollectedMagnet_Run = 127,
			CollectedShield_Stage = 128,
			CollectedShield_Run = 129,
			CollectedScoreDoubler_Stage = 130,
			CollectedScoreDoubler_Run = 131,
			RingsCollectedWithMagnet_Stage = 132,
			DamageAvoidedDistance_Run = 133,
			UsedEvolvedSprite_Run = 134,
			NumSessions_TotalProfile = 135,
			TimeGameOpen_Session = 136,
			TimeGameOpen_TotalProfile = 137,
			TimeRun_Session = 138,
			HeadStartUsed_Run = 139,
			HeadStartUsed_Stage = 140,
			HeadStartUsed_TotalProfile = 141,
			FinalDashUsed_Run = 142,
			FinalDashUsed_Stage = 143,
			FinalDashUsed_TotalProfile = 144,
			RSRCollected_BetweenRevives = 145,
			RingsBundleSmallCollected_Run = 146,
			RingsBundleSmallCollected_Stage = 147,
			RingsBundleSmallCollected_TotalProfile = 148,
			RingsBundleBigCollected_Run = 149,
			RingsBundleBigCollected_Stage = 150,
			RingsBundleBigCollected_TotalProfile = 151,
			RingsMissedAprox_Run = 152,
			RingsMissedAprox_Stage = 153,
			RingsMissedAprox_TotalProfile = 154,
			RSRMissedAprox_Run = 155,
			RSRMissedAprox_Stage = 156,
			RSRMissedAprox_TotalProfile = 157,
			RailGrindDistanceGround_Run = 158,
			RailGrindDistanceRails_Run = 159,
			FramesDrawnRunning_Run = 160,
			ComboAccumulation_Run = 161,
			InboxVisit_Session = 162,
			RateUsDialogShown_TotalProfile = 163,
			Shadow_DistanceRun_Run = 164,
			Shadow_DistanceRun_Session = 165,
			Shadow_DistanceRun_TotalDevice = 166,
			Shadow_DistanceRun_TotalProfile = 167,
			Shadow_UsedDash_Run = 168,
			Shadow_Deaths_Run = 169,
			Shadow_Stages_Run = 170,
			MinesDestroyed_Run = 171,
			BossHit_Run = 172,
			BossHit_Session = 173,
			BossHit_TotalProfile = 174,
			EggmanHit_Run = 175,
			EggmanHit_Session = 176,
			EggmanHit_TotalProfile = 177,
			RealMoneyPurchases_Session = 178,
			SmashedObjectsDuringDash_Run = 179,
			SmashedObjectsDuringDash_TotalProfile = 180,
			RingsCollectedWithMagnet_Run = 181,
			RingsCollectedWithMagnet_TotalProfile = 182,
			UsedConsumableSprite_Run = 183,
			UsedSprite_Run = 184,
			UsedDurableSprite_Run = 185,
			TurboChargeRewarded_Session = 186,
			TurboChargeRewarded_TotalProfile = 187
		}

		private long[] m_trackedStats = new long[Enum.GetNames(typeof(Stat)).Length];

		private string[] m_trackedStatsNames = Enum.GetNames(typeof(Stat));

		private Dictionary<string, Stat> m_trackedStatsDictionary = new Dictionary<string, Stat>();

		private List<int>[] m_statsPeriodDependencies = new List<int>[Enum.GetNames(typeof(GenericStat)).Length];

		private List<int>[,] m_statsCharacterDependencies = new List<int>[Enum.GetNames(typeof(GenericStat)).Length, Enum.GetNames(typeof(CharacterDefines.Type)).Length];

		private List<int> m_statsLinkedToPlayerState = new List<int>();

		private const string StageSuffix = "_Stage";

		private const string RunSuffix = "_Run";

		private const string SessionSuffix = "_Session";

		private const string BetweenRevivesSuffix = "_BetweenRevives";

		private const string TotalDeviceSuffix = "_TotalDevice";

		private const string TotalProfileSuffix = "_TotalProfile";

		private const string SavePropertyPrefix = "StatsProperty_";

		private float m_pendingTime;

		public long GetStat(Stat stat)
		{
			return m_trackedStats[(int)stat];
		}

		public long GetStatForCharacter(Stat stat, CharacterDefines.Type characterType)
		{
			string arg = Enum.GetName(typeof(CharacterDefines.Type), characterType);
			string arg2 = m_trackedStatsNames[(int)stat];
			string key = string.Format("{0}_{1}", arg, arg2);
			Stat stat2 = m_trackedStatsDictionary[key];
			return m_trackedStats[(int)stat2];
		}

		public void IncreaseStatBy(GenericStat stat, long increment)
		{
			int count = m_statsPeriodDependencies[(int)stat].Count;
			for (int i = 0; i < count; i++)
			{
				m_trackedStats[m_statsPeriodDependencies[(int)stat][i]] += increment;
			}
			if (MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
			{
				int currentCharacterType = (int)MonoSingleton<Team>.Instance.CurrentCharacterType;
				for (int j = 0; j < m_statsCharacterDependencies[(int)stat, currentCharacterType].Count; j++)
				{
					m_trackedStats[m_statsCharacterDependencies[(int)stat, currentCharacterType][j]] += increment;
				}
			}
		}

		public void ResetStat(Stat stat)
		{
			m_trackedStats[(int)stat] = 0L;
		}

		public void WriteValuesToPlayerState(PlayerStateWriter writer)
		{
			for (int i = 0; i < m_statsLinkedToPlayerState.Count; i++)
			{
				int num = m_statsLinkedToPlayerState[i];
				string key = m_trackedStatsNames[num];
				writer.PlayerState.SetStat(key, m_trackedStats[num]);
			}
		}

		public void ResetStatsPerRun()
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				string text = m_trackedStatsNames[i];
				if (text.EndsWith("_Run"))
				{
					m_trackedStats[i] = 0L;
				}
			}
		}

		public void OnUsedRevive()
		{
			ResetStatsBetweenRevives();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(GenericStat.UsedRevive, 1L);
		}

		private void Start()
		{
			InitializeLists();
			GeneratePeriodDependencies();
			GenerateCharacterDependencies();
			GenerateListOfStateLinkedStats();
			BuildDictionary();
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this, HLEventDispatch.Priority.High);
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this, HLEventDispatch.Priority.Low);
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			HLEventDispatch.RegisterInterest("StartRunning", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("ResetRunning", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this);
		}

		private void Update()
		{
			m_pendingTime += Time.unscaledDeltaTime;
			if ((double)m_pendingTime > 0.001)
			{
				int num = Mathf.FloorToInt(m_pendingTime * 1000f);
				IncreaseStatBy(GenericStat.TimeGameOpen, num);
				m_pendingTime -= (float)num / 1000f;
			}
		}

		private void OnApplicationPause(bool paused)
		{
			if (!paused && !Telemetry.IsSameSession)
			{
				ResetStatsPerSession();
			}
		}

		private void InitializeLists()
		{
			for (int i = 0; i < m_statsPeriodDependencies.Length; i++)
			{
				m_statsPeriodDependencies[i] = new List<int>();
				for (int j = 0; j < m_statsCharacterDependencies.GetLength(1); j++)
				{
					m_statsCharacterDependencies[i, j] = new List<int>();
				}
			}
		}

		private void GeneratePeriodDependencies()
		{
			for (int i = 0; i < m_statsPeriodDependencies.Length; i++)
			{
				string value = Enum.GetName(typeof(GenericStat), i) + "_";
				for (int j = 0; j < m_trackedStats.Length; j++)
				{
					string text = m_trackedStatsNames[j];
					if (text.StartsWith(value))
					{
						m_statsPeriodDependencies[i].Add(j);
					}
				}
			}
		}

		private void GenerateCharacterDependencies()
		{
			for (int i = 0; i < m_statsPeriodDependencies.Length; i++)
			{
				string value = Enum.GetName(typeof(GenericStat), i);
				for (int j = 0; j < m_trackedStats.Length; j++)
				{
					string text = m_trackedStatsNames[j];
					if (!text.Contains(value))
					{
						continue;
					}
					for (int k = 0; k < m_statsCharacterDependencies.GetLength(1); k++)
					{
						if (text.StartsWith(Enum.GetName(typeof(CharacterDefines.Type), k) + "_"))
						{
							m_statsCharacterDependencies[i, k].Add(j);
						}
					}
				}
			}
		}

		private void GenerateListOfStateLinkedStats()
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				string text = m_trackedStatsNames[i];
				if (text.EndsWith("_TotalProfile"))
				{
					m_statsLinkedToPlayerState.Add(i);
				}
			}
		}

		private void BuildDictionary()
		{
			for (int i = 0; i < m_trackedStatsNames.Length; i++)
			{
				m_trackedStatsDictionary.Add(m_trackedStatsNames[i], (Stat)i);
			}
		}

		public void ResetStatsPerSession()
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				string text = m_trackedStatsNames[i];
				if (text.EndsWith("_Session"))
				{
					m_trackedStats[i] = 0L;
				}
			}
		}

		private void ResetStatsPerStage()
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				string text = m_trackedStatsNames[i];
				if (text.EndsWith("_Stage"))
				{
					m_trackedStats[i] = 0L;
				}
			}
		}

		private void ResetStatsBetweenRevives()
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				string text = m_trackedStatsNames[i];
				if (text.EndsWith("_BetweenRevives"))
				{
					m_trackedStats[i] = 0L;
				}
			}
		}

		private void Event_StartRunning()
		{
			ResetStatsPerStage();
			ResetStatsPerRun();
			ResetStatsBetweenRevives();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(GenericStat.NumberOfRuns, 1L);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(GenericStat.Stages, 1L);
		}

		private void Event_ResetRunning()
		{
			ResetStatsPerStage();
			ResetStatsPerRun();
			ResetStatsBetweenRevives();
		}

		private void Event_ExitTunnel()
		{
			ResetStatsPerStage();
		}

		private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				string text = m_trackedStatsNames[i];
				if (text.EndsWith("_TotalDevice"))
				{
					propertyList.AddProperty("StatsProperty_" + text, m_trackedStats[i].ToString());
				}
			}
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			for (int i = 0; i < m_trackedStats.Length; i++)
			{
				m_trackedStats[i] = propertyList.AsLong("StatsProperty_" + m_trackedStatsNames[i]);
			}
			GetValuesFromPlayerState();
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			GetValuesFromPlayerState();
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			GetValuesFromPlayerState();
		}

		private void GetValuesFromPlayerState()
		{
			for (int i = 0; i < m_statsLinkedToPlayerState.Count; i++)
			{
				int num = m_statsLinkedToPlayerState[i];
				if (PlayerState.Instance.Stats.ContainsKey(m_trackedStatsNames[num]))
				{
					m_trackedStats[num] = PlayerState.Instance.Stats[m_trackedStatsNames[num]];
				}
				else
				{
					m_trackedStats[num] = 0L;
				}
			}
		}
	}
}
