using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class StageScoreMultiplier : MonoSingleton<StageScoreMultiplier>
	{
		private Scoring.ScoreCriteria? m_currentScoringBonusCriteria;

		private float m_currentScoringBonusMultiplier;

		private LanguageStringIdentifier m_currentCriteriaStringIdentifier;

		private Scoring.ScoreCriteria? m_nextScoringBonusCriteria;

		private float m_nextScoringBonusMultiplier;

		private LanguageStringIdentifier m_nextCriteriaStringIdentifier;

		private float m_durationLeft;

		[SerializeField]
		private Scoring.ScoreCriteria[] m_possibleCriterias = new Scoring.ScoreCriteria[4]
		{
			Scoring.ScoreCriteria.RingsCollected,
			Scoring.ScoreCriteria.EnemiesDestroyed,
			Scoring.ScoreCriteria.DistanceCovered,
			Scoring.ScoreCriteria.Combo
		};

		[SerializeField]
		private float[] m_possibleMultipliers = new float[4] { 2f, 2f, 2f, 2f };

		[SerializeField]
		private LanguageStringIdentifier[] m_possibleCriteriasDescriptions;

		[SerializeField]
		private float m_duration = 600000f;

		public Scoring.ScoreCriteria? GetCurrentCriteria
		{
			get
			{
				return m_currentScoringBonusCriteria;
			}
		}

		public LanguageStringIdentifier GetCurrentCriteriaStringIdentifier
		{
			get
			{
				return m_currentCriteriaStringIdentifier;
			}
		}

		public Scoring.ScoreCriteria? GetNextCriteria
		{
			get
			{
				return m_nextScoringBonusCriteria;
			}
		}

		public LanguageStringIdentifier GetNextCriteriaStringIdentifier
		{
			get
			{
				return m_nextCriteriaStringIdentifier;
			}
		}

		public float GetNextMultiplierValue
		{
			get
			{
				return m_nextScoringBonusMultiplier;
			}
		}

		public float GetCurrentMultiplier(Scoring.ScoreCriteria criteria)
		{
			if (criteria == m_currentScoringBonusCriteria.GetValueOrDefault() && m_durationLeft > 0f)
			{
				return m_currentScoringBonusMultiplier;
			}
			return 1f;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("EnterTunnel", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this);
		}

		private void Update()
		{
			if (m_durationLeft > 0f)
			{
				m_durationLeft -= Time.deltaTime;
			}
			if (m_durationLeft < 0f)
			{
				m_durationLeft = 0f;
			}
		}

		private void SelectNextCriteria()
		{
			int num = Random.Range(0, m_possibleCriterias.Length);
			m_nextScoringBonusCriteria = m_possibleCriterias[num];
			m_nextScoringBonusMultiplier = m_possibleMultipliers[num];
			m_nextCriteriaStringIdentifier = m_possibleCriteriasDescriptions[num];
		}

		private void Event_EnterTunnel()
		{
			SelectNextCriteria();
		}

		private void Event_ExitTunnel()
		{
			m_currentScoringBonusCriteria = m_nextScoringBonusCriteria;
			m_currentScoringBonusMultiplier = m_nextScoringBonusMultiplier;
			m_currentCriteriaStringIdentifier = m_nextCriteriaStringIdentifier;
			m_durationLeft = m_duration;
			m_nextScoringBonusCriteria = null;
			m_nextScoringBonusMultiplier = 1f;
		}
	}
}
