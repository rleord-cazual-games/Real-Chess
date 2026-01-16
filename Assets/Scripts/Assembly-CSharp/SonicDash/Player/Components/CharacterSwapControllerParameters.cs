using System;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class CharacterSwapControllerParameters
	{
		[SerializeField]
		public float m_fallBackDistance = 20f;

		[SerializeField]
		public AnimationCurve m_leavingCurve;

		[SerializeField]
		public AnimationCurve m_arrivingCurve;

		[SerializeField]
		public Vector3 m_swapOffsetFromCenterLane;

		[SerializeField]
		public float m_characterSwapTime = 2f;
	}
}
