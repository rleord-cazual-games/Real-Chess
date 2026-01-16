using System;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class AnimationControllerParameters
	{
		[SerializeField]
		public AnimationCurve m_leanCurve;

		[SerializeField]
		public AnimationCurve m_gradientAnimationMultiplier;

		[SerializeField]
		public float m_reviveFromGapAnimationLength = 3.8f;

		[SerializeField]
		public float m_reviveFromGroundAnimationLength = 2.43f;
	}
}
