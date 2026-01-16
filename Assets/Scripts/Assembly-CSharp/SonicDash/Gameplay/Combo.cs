using System;
using System.Collections;
using SonicDash.Inventory;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class Combo : MonoSingleton<Combo>
	{
		[SerializeField]
		private float m_comboLostBaseTime = 1f;

		[SerializeField]
		private int m_baseComboScore = 20;

		[SerializeField]
		private int m_additionalComboScore = 5;

		[SerializeField]
		private int m_numCombosPerLevel = 5;

		[SerializeField]
		private bool[] m_isComboCriteria = new bool[EnumUtilities.GetCount<Scoring.ScoreCriteria>()];

		[SerializeField]
		private float m_protectionReviveTimer = 4f;

		[SerializeField]
		private float m_tunnelResumeTimer = 3f;

		private int m_totalComboCount;

		private int m_currentLevelComboCount;

		private int m_currentLevel;

		private float m_currentComboTime;

		private float m_maxComboTime;

		private int m_maxComboAmountThisRun;

		private bool m_timerIsPaused;

		private bool m_pendingComboStart;

		private Scoring.ScoreCriteria m_pendingCriteria = Scoring.ScoreCriteria.Combo;

		private float m_pendingScore;

		public float ComboTimer
		{
			get
			{
				return m_currentComboTime;
			}
		}

		public float MaxComboTimer
		{
			get
			{
				return m_maxComboTime;
			}
		}

		public int ComboCount
		{
			get
			{
				return m_totalComboCount;
			}
		}

		public int ComboLevel
		{
			get
			{
				return m_currentLevel;
			}
		}

		public int MaxComboAmountThisRun
		{
			get
			{
				return m_maxComboAmountThisRun;
			}
		}

		public event Action<Scoring.ScoreCriteria, int> OnComboStart = delegate
		{
		};

		public event Action<Scoring.ScoreCriteria, int> OnComboIncrease = delegate
		{
		};

		public event Action<int> OnComboLevelIncrease = delegate
		{
		};

		public event Action OnComboEnd = delegate
		{
		};

		public void BreakCombo()
		{
			this.OnComboEnd();
			m_totalComboCount = 0;
			m_currentLevelComboCount = 0;
			m_currentLevel = 0;
			m_currentComboTime = 0f;
			m_maxComboTime = 0f;
			m_pendingComboStart = false;
		}

		public void PauseTimer()
		{
			StopAllCoroutines();
			m_timerIsPaused = true;
		}

		public void ResumeTimer(float timer)
		{
			if (m_timerIsPaused)
			{
				StartCoroutine(ResumeTimerAfterPause(m_protectionReviveTimer, true));
			}
		}

		public void ScoreAddedHandler(Scoring.ScoreCriteria criteria, float quantity, int scoreDelta)
		{
			if (criteria != Scoring.ScoreCriteria.Combo && m_isComboCriteria[(int)criteria])
			{
				float scorePerQuantityUnit = m_baseComboScore + m_currentLevel * m_additionalComboScore;
				float num = 0f;
				SpriteInstance instance;
				ComboWindowBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<ComboWindowBehaviour>(out instance);
				if (equippedBehaviour != null)
				{
					num += equippedBehaviour.GetExtraDuration(instance);
				}
				m_currentComboTime = m_comboLostBaseTime + num;
				m_maxComboTime = m_currentComboTime;
				scorePerQuantityUnit = MonoSingleton<Scoring>.Instance.AddSpecificScoreBeforeMultipliers(Scoring.ScoreCriteria.Combo, 1f, scorePerQuantityUnit);
				if (m_totalComboCount == 0)
				{
					m_pendingComboStart = true;
					m_pendingCriteria = criteria;
					m_pendingScore = scorePerQuantityUnit;
				}
				else
				{
					this.OnComboIncrease(criteria, (int)scorePerQuantityUnit);
				}
				m_totalComboCount++;
				m_currentLevelComboCount++;
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.ComboAccumulation, 1L);
				if (m_totalComboCount > m_maxComboAmountThisRun)
				{
					m_maxComboAmountThisRun = m_totalComboCount;
				}
				if (m_currentLevelComboCount >= m_numCombosPerLevel)
				{
					m_currentLevel++;
					this.OnComboLevelIncrease(m_currentLevel);
					m_currentLevelComboCount = 0;
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_timerIsPaused = false;
			StartCoroutine(DoAwake());
			HLEventDispatch.RegisterInterest("ResetRunning", this);
			HLEventDispatch.RegisterInterest("StartBankRings", this);
			HLEventDispatch.RegisterInterest("EndTeamSwap", this);
		}

		private void Update()
		{
			if (!m_timerIsPaused)
			{
				m_currentComboTime -= Time.deltaTime;
				if (m_pendingComboStart)
				{
					this.OnComboStart(m_pendingCriteria, (int)m_pendingScore);
					m_pendingComboStart = false;
				}
				else if (m_currentComboTime <= 0f && m_totalComboCount > 0)
				{
					BreakCombo();
				}
			}
		}

		private void OnDestroy()
		{
			MonoSingleton<Scoring>.Instance.OnScoreAdded -= ScoreAddedHandler;
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private IEnumerator DoAwake()
		{
			yield return StartCoroutine(MonoSingleton<Scoring>.WaitOnInstance());
			MonoSingleton<Scoring>.Instance.OnScoreAdded += ScoreAddedHandler;
		}

		private void Event_ResetRunning()
		{
			m_maxComboAmountThisRun = 0;
			m_timerIsPaused = false;
			this.OnComboEnd();
		}

		private void Event_StartBankRings()
		{
			StopAllCoroutines();
			m_timerIsPaused = true;
		}

		private void Event_EndTeamSwap()
		{
			StartCoroutine(ResumeTimerAfterPause(m_tunnelResumeTimer, false));
		}

		private IEnumerator ResumeTimerAfterPause(float seconds, bool refillCombo)
		{
			if (refillCombo)
			{
				m_currentComboTime = m_maxComboTime;
			}
			yield return new WaitForSeconds(seconds);
			m_timerIsPaused = false;
		}
	}
}
