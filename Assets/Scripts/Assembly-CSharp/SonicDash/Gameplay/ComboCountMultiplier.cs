using UnityEngine;

namespace SonicDash.Gameplay
{
	public class ComboCountMultiplier : BonusAbilityObject
	{
		[SerializeField]
		[Range(1f, 50f)]
		private int m_multiplier = 2;

		[SerializeField]
		private Scoring.ScoreCriteria m_affectsScoreModifier;

		public int Multiplier
		{
			get
			{
				if (m_unlocked)
				{
					return m_multiplier;
				}
				return 1;
			}
			private set
			{
				m_multiplier = value;
			}
		}

		public Scoring.ScoreCriteria AffectsScoreModifier
		{
			get
			{
				return m_affectsScoreModifier;
			}
			set
			{
				m_affectsScoreModifier = value;
			}
		}
	}
}
