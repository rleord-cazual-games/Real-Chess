using System;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class MainTrackMovementControllerParameters
	{
		[SerializeField]
		public AnimationCurve m_laneChangeRatio;

		[SerializeField]
		public float m_fallingAcceleration = 50f;

		[SerializeField]
		public AnimationCurve m_jumpingHeight;

		[SerializeField]
		public AnimationCurve m_slamSpeed;

		[SerializeField]
		public AnimationCurve m_rollingSpeedMultiplier;

		[SerializeField]
		public float m_rollUnderAssistTime = 1f;

		[SerializeField]
		public float m_rollEnemyInvulnerabilityGraceTime = 1f;

		[SerializeField]
		public AnimationCurve m_dashpaddingSpeedMultiplier;

		[SerializeField]
		public AnimationCurve m_postEventAcceleration;

		[SerializeField]
		public float m_laneChangeAcceptableHightLimit = 0.2f;

		[SerializeField]
		public float m_jumpHeight = 2f;

		[SerializeField]
		public AnimationCurve m_jumpGradientMultiplier;

		[SerializeField]
		public float m_deathReboundZVelocity;

		[SerializeField]
		public AnimationCurve m_deathReboundVelocityY;

		[SerializeField]
		public float m_deathTripZVelocitySpeedMultiplier = 0.5f;

		[SerializeField]
		public AnimationCurve m_deathTripVelocityY;

		[SerializeField]
		public float m_deathFallTime = 2f;

		[SerializeField]
		public bool m_replaceTripWithSofthit = true;

		[SerializeField]
		public AnimationCurve m_laneChangeRatioRails;

		[SerializeField]
		public float m_groundIntersectionTolerance = 1f;

		[SerializeField]
		public AnimationCurve m_railsLaneChangeJumpHeight;

		[SerializeField]
		public float m_railsSpeedMultiplier = 1f;

		[SerializeField]
		[Range(0f, 199f)]
		public float m_jumpToRailsArcHeightAboveRails = 4f;

		[SerializeField]
		[Range(1f, 20f)]
		public float m_jumpToRailsGravityMultiplier = 10f;

		[SerializeField]
		[Range(0f, 199f)]
		public float m_springJumpArcHeight = 15f;

		[SerializeField]
		[Range(1f, 20f)]
		public float m_springJumpGravityMultiplier = 5f;

		[SerializeField]
		[Range(1f, 20f)]
		public float m_dashFixedJumpGravityMultiplier = 5f;

		[SerializeField]
		public float m_minTimeBetweenRollStreaks = 1f;

		[SerializeField]
		public int m_numRollsPerRollStreak = 3;

		[SerializeField]
		public float m_introSpeedMultiplier = 0.5f;

		[SerializeField]
		public float m_deathLyingOnTrackDelay = 1f;

		[SerializeField]
		public AnimationCurve m_animatedReviveHorizontalMovement;

		[SerializeField]
		public SpeedDescriptor.SpeedHolder m_speedMultiplierOnRevive;
	}
}
