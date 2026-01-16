using System;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class EnerbeamControllerParameters
	{
		[SerializeField]
		public float m_enerbeamSpeedMultiplier = 1.4f;

		[SerializeField]
		public float m_enerbeamHangingDistance = 3f;

		[SerializeField]
		public float m_enerbeamHangingBehindDistance = 3f;

		[SerializeField]
		[Tooltip("Length of enerbeam track with no upgrade points.")]
		public int m_enerbeamMinLength = 5;

		[SerializeField]
		[Tooltip("Extra sections added to an enerbeam track for each upgrade point.")]
		public int m_enerbeamExtraLengthPerLevel = 1;

		[SerializeField]
		[Tooltip("How long the player runs before jumping to the enerbeam")]
		public float m_enerbeamLaunchTime = 1f;

		[SerializeField]
		[Tooltip("How fast the player is pulled up to the enerbeam once they jump")]
		public float m_enerbeamLaunchPull = 1f;

		[SerializeField]
		[Tooltip("How much the additional length of the enerbear whip causes drag ( on launch onto enerbeam)")]
		public float m_enerbeamLaunchWhipLengthDragFactor = 1f;

		[SerializeField]
		[Tooltip("Multiplier applied to the device's tilt when used for enerbeam control")]
		[Range(0f, 5f)]
		public float m_enerbeamTiltSensitivity = 1.5f;

		[SerializeField]
		[Tooltip("Maximum angle applied to player on enerbeam when tilting the screen.")]
		public float m_enerbeamMaxAngle = 60f;

		[SerializeField]
		[Tooltip("Multiplier applied to pull from user controls on enerbeam")]
		public float m_enerbeamUserPull = 1f;

		[SerializeField]
		public float m_enerbeamCharacterRotationFactor = 1f;

		[SerializeField]
		public float m_enerbeamCharacterRotationSmoothing = 0.1f;

		[SerializeField]
		public float m_enerbeamMagnetRange = 10f;

		[SerializeField]
		public float m_enerbeamMagnetAttractionTime = 0.4f;

		[SerializeField]
		public float m_enerbeamAirResistance = 0.4f;

		[SerializeField]
		public GameObject m_enerbeamWhipModel;
	}
}
