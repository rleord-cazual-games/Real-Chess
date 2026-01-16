using System;
using CTNetTypes;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.UI.Content;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class Scoring : MonoSingleton<Scoring>
	{
		public class CharacterScore
		{
			private float[] m_scoringEventsAmount = new float[EnumUtilities.GetCount<ScoreCriteria>()];

			private float[] m_scoringEventsValues = new float[EnumUtilities.GetCount<ScoreCriteria>()];

			public CharacterScore(Character character)
			{
			}

			public void AddSpecific(ScoreCriteria criteria, float quantity, float scorePerQuantityUnit)
			{
				m_scoringEventsAmount[(int)criteria] += quantity;
				float num = 1f;
				if (MonoSingleton<Team>.Instance.CurrentCharacter.IsInScoreDoublerMode())
				{
					num *= 2f;
				}
				SpriteInstance instance;
				GlobalMultiplierBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<GlobalMultiplierBehaviour>(out instance);
				float num2 = 0f;
				if (equippedBehaviour != null)
				{
					num2 = equippedBehaviour.GetExtraMultiplier(instance);
				}
				num *= PlayerState.Instance.GlobalMultiplier + num2 + MonoSingleton<Scoring>.Instance.TurboBoostScoreForThisRunOnly;
				float num3 = 1f;
				if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
				{
					for (int i = 0; i < 3; i++)
					{
						CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.GetCharacterType(i);
						num3 += ((characterType != CharacterDefines.Type.None) ? (MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplier(characterType, criteria) - 1f) : 0f);
					}
				}
				m_scoringEventsValues[(int)criteria] += quantity * scorePerQuantityUnit * num3 * num;
			}

			public void Add(ScoreCriteria criteria, float quantity)
			{
				m_scoringEventsAmount[(int)criteria] += quantity;
				float num = 1f;
				if (MonoSingleton<Team>.Instance.CurrentCharacter.IsInScoreDoublerMode())
				{
					num *= 2f;
				}
				SpriteInstance instance;
				GlobalMultiplierBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<GlobalMultiplierBehaviour>(out instance);
				float num2 = 0f;
				if (equippedBehaviour != null)
				{
					num2 = equippedBehaviour.GetExtraMultiplier(instance);
				}
				num *= PlayerState.Instance.GlobalMultiplier + num2 + MonoSingleton<Scoring>.Instance.TurboBoostScoreForThisRunOnly;
				float num3 = 1f;
				if (MonoSingleton<CharacterAbilityLevels>.Instance != null)
				{
					for (int i = 0; i < 3; i++)
					{
						CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.GetCharacterType(i);
						num3 += ((characterType != CharacterDefines.Type.None) ? (MonoSingleton<CharacterAbilityLevels>.Instance.GetUpgradableMultiplier(characterType, criteria) - 1f) : 0f);
					}
				}
				m_scoringEventsValues[(int)criteria] += quantity * MonoSingleton<Scoring>.Instance.GetBaseScoreValue(criteria) * num3 * num;
			}

			public long GetScoringEventsAmount(ScoreCriteria criteria)
			{
				return (long)Math.Round(m_scoringEventsAmount[(int)criteria]);
			}

			public void ResetScore(ScoreCriteria criteria)
			{
				m_scoringEventsAmount[(int)criteria] = 0f;
				m_scoringEventsValues[(int)criteria] = 0f;
			}

			public long GetScore(int criteria)
			{
				return (long)Math.Floor(m_scoringEventsValues[criteria]);
			}

			public long TotalScore()
			{
				long num = 0L;
				for (int i = 0; i < m_scoringEventsValues.Length; i++)
				{
					num += GetScore(i);
				}
				return num;
			}
		}

		public enum ScoreCriteria
		{
			DistanceCovered = 0,
			RingsCollected = 1,
			OrbsCollected = 2,
			EnemiesDestroyed = 3,
			ObstacleDestroyed = 4,
			DashPadHit = 5,
			SpringHit = 6,
			NearMiss = 7,
			Combo = 8,
			Hoop = 9,
			Touchdown = 10,
			Smash = 11,
			Mine = 12,
			BossMine = 13
		}

		public int m_maxRingsBankingMultiplier = 5;

		[SerializeField]
		private float[] m_baseScoreValues = new float[EnumUtilities.GetCount<ScoreCriteria>()];

		private CharacterScore[] m_preRunCharacterScores = new CharacterScore[Enum.GetValues(typeof(CharacterDefines.Type)).Length];

		private CharacterScore[] m_characterScores = new CharacterScore[Enum.GetValues(typeof(CharacterDefines.Type)).Length];

		private long m_currentScore;

		private float m_pendingTime;

		private float m_pendingDistance;

		private bool m_swapping;

		private bool m_running;

		private TeamSnapshot m_startingTeamSnapshot;

		private const string BestScoreProperty = "Best_Score";

		private const string ExperiencePointsProperty = "Experience_Points";

		public float TurboBoostScoreForThisRunOnly { get; private set; }

		public bool NewBestScore { get; private set; }

		public long PreviousBestScore { get; private set; }

		public int CurrentHeldRings { get; private set; }

		public event Action<ScoreCriteria, float, int> OnScoreAdded = delegate
		{
		};

		public void ResetCurrentHeldRings()
		{
			CurrentHeldRings = 0;
		}

		public long GetTotalScore()
		{
			return m_currentScore;
		}

		public long GetTotalScoreFromCriteria(ScoreCriteria criteria)
		{
			long num = 0L;
			for (int i = 0; i < m_characterScores.Length; i++)
			{
				if (m_characterScores[i] != null)
				{
					num += m_characterScores[i].GetScore((int)criteria);
				}
			}
			return num;
		}

		public long GetCharacterScore(CharacterDefines.Type character)
		{
			if (m_characterScores[(int)character] != null)
			{
				return m_characterScores[(int)character].TotalScore();
			}
			return 0L;
		}

		public long GetCharacterScoreComponent(CharacterDefines.Type character, ScoreCriteria criteria)
		{
			if (m_characterScores[(int)character] != null)
			{
				return m_characterScores[(int)character].GetScore((int)criteria);
			}
			return 0L;
		}

		public bool CurrentScoreIsBestScore()
		{
			return m_currentScore == BestScore();
		}

		public TeamSnapshot GetStartingTeamSnapshot()
		{
			return m_startingTeamSnapshot;
		}

		public int AddSpecificScoreBeforeMultipliers(ScoreCriteria criteria, float quantity, float scorePerQuantityUnit)
		{
			long currentScore = m_currentScore;
			m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType].AddSpecific(criteria, quantity, scorePerQuantityUnit);
			RecalculateCurrentScore();
			int num = (int)(m_currentScore - currentScore);
			MonoSingleton<FloatingScoreManager>.Instance.ShowScore(num, criteria);
			this.OnScoreAdded(criteria, quantity, num);
			return num;
		}

		public void AddScore(ScoreCriteria criteria, float quantity)
		{
			switch (criteria)
			{
			case ScoreCriteria.RingsCollected:
			{
				float num = 1f;
				SpriteInstance instance;
				RingMultiplierBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<RingMultiplierBehaviour>(out instance);
				if ((bool)equippedBehaviour)
				{
					num = equippedBehaviour.GetMultiplier(instance);
				}
				quantity *= num;
				CurrentHeldRings += (int)quantity;
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RingsCollected, (long)quantity);
				break;
			}
			case ScoreCriteria.OrbsCollected:
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.OrbsCollected, (long)quantity);
				break;
			}
			long currentScore = m_currentScore;
			if (m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType] == null)
			{
				m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType] = new CharacterScore(MonoSingleton<Team>.Instance.CurrentCharacter);
			}
			if (criteria == ScoreCriteria.Smash || criteria == ScoreCriteria.Mine)
			{
				m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType].Add(ScoreCriteria.ObstacleDestroyed, quantity);
			}
			else
			{
				m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType].Add(criteria, quantity);
			}
			RecalculateCurrentScore();
			int num2 = (int)(m_currentScore - currentScore);
			MonoSingleton<FloatingScoreManager>.Instance.ShowScore(num2, criteria);
			this.OnScoreAdded(criteria, quantity, num2);
		}

		public long BestScore()
		{
			return PlayerState.Instance.BestScore;
		}

		public float GetBaseScoreValue(ScoreCriteria criteria)
		{
			return ((int)criteria >= m_baseScoreValues.Length) ? 1f : m_baseScoreValues[(int)criteria];
		}

		public float TeamScoreMultiplier()
		{
			return 1f;
		}

		protected void OnEnable()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this, HLEventDispatch.Priority.Highest);
			HLEventDispatch.RegisterInterest("StartTeamSwap", this);
			HLEventDispatch.RegisterInterest("EndTeamSwap", this);
			HLEventDispatch.RegisterInterest("StartBankRings", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this, HLEventDispatch.Priority.High);
		}

		protected void Update()
		{
			Team instance = MonoSingleton<Team>.Instance;
			if (!m_running || m_swapping || instance == null || instance.CurrentCharacter == null || instance.CurrentCharacter.CurrentSegment == null || instance.CurrentCharacter.CurrentSegment.SuppressScoring)
			{
				return;
			}
			float num = MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.CurrentSpeed * MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.SpeedMultiplier * Time.deltaTime;
			m_pendingTime += Time.deltaTime;
			if ((double)m_pendingTime > 0.001)
			{
				int num2 = Mathf.FloorToInt(m_pendingTime * 1000f);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.TimeRun, num2);
				m_pendingTime -= (float)num2 / 1000f;
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.FramesDrawnRunning, 1L);
			m_pendingDistance += num;
			if (!(m_pendingDistance > 1f))
			{
				return;
			}
			int num3 = Mathf.FloorToInt(m_pendingDistance);
			AddScore(ScoreCriteria.DistanceCovered, num3);
			if (MonoSingleton<Team>.Instance.CurrentCharacter.isOnRails())
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RailGrindDistance, num3);
				if (MonoSingleton<Team>.Instance.CurrentCharacter.CurrentTrack.TrackType == SonicDash.Track.Track.Type.Rails)
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RailGrindDistanceRails, num3);
				}
				else
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RailGrindDistanceGround, num3);
				}
			}
			else if (MonoSingleton<Team>.Instance.CurrentCharacter.isOnEnerbeam())
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.EnerbeamDistance, num3);
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.DistanceRun, num3);
			if (MonoSingleton<Dashing>.Instance.IsDashing)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.DashDistance, num3);
			}
			else if (MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.IsRolling)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RollDistance, num3);
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.DamageAvoidedDistance, num3);
			m_pendingDistance -= num3;
		}

		protected virtual void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this, HLEventDispatch.Priority.Highest);
		}

		private void RecalculateCurrentScore()
		{
			long num = 0L;
			for (int i = 0; i < m_characterScores.Length; i++)
			{
				if (m_characterScores[i] != null)
				{
					num += m_characterScores[i].TotalScore();
				}
			}
			m_currentScore = num;
		}

		private void BankRings()
		{
			BankRingsAmount(CurrentHeldRings);
		}

		public void BankRingsAmount(int amount)
		{
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RingsBanked, amount);
			ResetCurrentHeldRings();
		}

		private void Event_StartRunning()
		{
			m_running = true;
			m_currentScore = 0L;
			m_pendingDistance = 0f;
			m_pendingTime = 0f;
			for (int i = 0; i < m_characterScores.Length; i++)
			{
				m_characterScores[i] = null;
			}
			PreviousBestScore = PlayerState.Instance.BestScore;
			AddCurrentCharacter();
			PreRunSnapshotCurrentCharacter();
			OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_floating_score);
			m_startingTeamSnapshot = new TeamSnapshot();
			m_startingTeamSnapshot.SnapshotCurrentTeam();
			TurboBoostScoreForThisRunOnly = MonoSingleton<TurboCharger>.Instance.GetCurrentTurboChargeAdditionalMultiplier();
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			BankRings();
			m_running = false;
			Vendor.RewardContext rewardContext = new Vendor.RewardContext("GoldRing");
			rewardContext.Quantity = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.RingsBanked_Run);
			MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, null, "GoldRingsCollected");
			long totalScore = GetTotalScore();
			PlayerSnapshot playerSnapshot = GetStartingTeamSnapshot().toServerSnapshot();
			HiScoreReport hiScoreReport = new HiScoreReport();
			hiScoreReport.Score = totalScore;
			hiScoreReport.Snapshot = playerSnapshot;
			writer.AttachHiScoreData(hiScoreReport);
			NewBestScore = totalScore > PlayerState.Instance.BestScore;
			if (NewBestScore)
			{
				PreviousBestScore = PlayerState.Instance.BestScore;
				writer.PlayerState.SetBestScore(totalScore, playerSnapshot);
			}
			if (LeaderboardsMenu.Instance != null)
			{
				MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
			}
		}

		private void Event_ExitTunnel()
		{
			Telemetry.A7_RunStageEnd(false);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.Stages, 1L);
		}

		private void Event_StartTeamSwap()
		{
			m_swapping = true;
		}

		private void Event_EndTeamSwap()
		{
			m_swapping = false;
			AddCurrentCharacter();
		}

		private void Event_StartBankRings()
		{
			if (CurrentHeldRings != 0)
			{
				CurrentHeldRings *= Math.Min(m_maxRingsBankingMultiplier, (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Stages_Run));
				MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.BankRings((CurrentHeldRings <= 30) ? CurrentHeldRings : 30);
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_ringsbanked);
			}
			BankRings();
		}

		private void AddCurrentCharacter()
		{
			if (m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType] == null)
			{
				m_characterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType] = new CharacterScore(MonoSingleton<Team>.Instance.CurrentCharacter);
			}
		}

		private void PreRunSnapshotCurrentCharacter()
		{
			for (int i = 0; i < m_preRunCharacterScores.Length; i++)
			{
				m_preRunCharacterScores[i] = null;
			}
			if (m_preRunCharacterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType] == null)
			{
				m_preRunCharacterScores[(int)MonoSingleton<Team>.Instance.CurrentCharacterType] = new CharacterScore(MonoSingleton<Team>.Instance.CurrentCharacter);
			}
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetGlobalMultiplier(1f);
		}
	}
}
