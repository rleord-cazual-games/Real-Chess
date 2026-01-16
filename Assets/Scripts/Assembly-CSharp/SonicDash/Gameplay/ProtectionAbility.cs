using UnityEngine;

namespace SonicDash.Gameplay
{
	public class ProtectionAbility : BonusAbilityObject
	{
		public enum ThreatType
		{
			None = 0,
			Crabmeat = 1,
			MotoBug = 2,
			Spike = 3,
			Mine = 4,
			BuzzBomber = 5
		}

		[SerializeField]
		private ThreatType m_protectsAgainst;

		public ThreatType ProtectsAgainst
		{
			get
			{
				return m_protectsAgainst;
			}
			set
			{
				m_protectsAgainst = value;
			}
		}
	}
}
