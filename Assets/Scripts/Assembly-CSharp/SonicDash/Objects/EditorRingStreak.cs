using SonicDash.Rings;
using UnityEngine;

namespace SonicDash.Objects
{
	[ExecuteInEditMode]
	public class EditorRingStreak : LightWeightRingStreak
	{
		[SerializeField]
		[Range(1f, 100f)]
		private int m_springArcRingCount = 20;

		[SerializeField]
		private Ring.Type[] m_springArcPattern;

		[SerializeField]
		[Range(0.2f, 1f)]
		private float m_visualJumpDuration = 0.4f;

		[SerializeField]
		[Range(10f, 40f)]
		private float m_visualPlayerSpeed = 20f;

		[SerializeField]
		[Range(1f, 5f)]
		private float m_visualJumpHeight = 2f;

		[SerializeField]
		private bool m_overrideRingSpacing;

		[SerializeField]
		[Range(0.1f, 4f)]
		private float m_ringSpacing = 2.5f;
	}
}
