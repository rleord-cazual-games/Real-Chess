using System;
using SonicDash.UI;
using UnityEngine;

namespace SonicDash.Player
{
	[Serializable]
	public class CharacterParameters
	{
		[SerializeField]
		public bool m_debugInvincible;

		[SerializeField]
		public OverlayPageIdentifier m_enerbeamTutorialPage;

		[SerializeField]
		public float m_variableGapProportionOfTotalJumpDistance = 0.75f;

		[SerializeField]
		public bool m_fallUnderTrack;

		[SerializeField]
		public float m_dashingChargePerRing = 10f;

		[SerializeField]
		public float m_dashDuration = 5f;

		[SerializeField]
		public float m_dashingSpeedMultiplier = 1.3f;

		[SerializeField]
		public float m_dashEndClearDistance = 30f;

		[SerializeField]
		public float m_afterReviveClearDistance = 30f;

		[SerializeField]
		public float m_smashModeDuration = 10f;

		[SerializeField]
		public float m_magnetModeDuration = 10f;

		[SerializeField]
		public float m_shieldModeDuration = 10f;

		[SerializeField]
		public float m_shieldBreakTime = 0.25f;

		[SerializeField]
		public float m_scoreDoublerModeDuration = 10f;

		[SerializeField]
		public int[] m_reviveCosts = new int[3] { 1, 2, 4 };

		[SerializeField]
		public int m_numAdRevives = 1;

		[SerializeField]
		public float m_cooldownTimeBetweenNearMisses;

		[SerializeField]
		public RigidbodyInterpolation m_rigidbodyInterpolation = RigidbodyInterpolation.Interpolate;
	}
}
