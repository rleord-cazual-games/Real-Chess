using System;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Rings
{
	[Serializable]
	public class Settings : ScriptableObject
	{
		private static Settings s_instance;

		[SerializeField]
		private float m_ringSpacing = 1.5f;

		[SerializeField]
		private float m_ringYOffset = 0.4f;

		[SerializeField]
		private float m_streakCullDistance = 200f;

		[SerializeField]
		private float m_ringCullDistance = 50f;

		[SerializeField]
		private Vector3[] m_ringScale = new Vector3[Ring.TypeLength];

		[SerializeField]
		private float[] m_animationSpeed = new float[Ring.TypeLength];

		public static float Spacing
		{
			get
			{
				return Mathf.Max(0.1f, Instance.m_ringSpacing);
			}
		}

		public static float Offset
		{
			get
			{
				return Instance.m_ringYOffset;
			}
		}

		public static Vector3[] Scale
		{
			get
			{
				return Instance.m_ringScale;
			}
		}

		public static float[] AnimationSpeed
		{
			get
			{
				return Instance.m_animationSpeed;
			}
		}

		public static float StreakCullDistance
		{
			get
			{
				return Instance.m_streakCullDistance;
			}
		}

		public static float RingCullDistance
		{
			get
			{
				return Instance.m_ringCullDistance;
			}
		}

		public static Settings Instance
		{
			get
			{
				if (s_instance == null)
				{
					s_instance = Assets.Load<Settings>();
					if (s_instance == null)
					{
						s_instance = ScriptableObject.CreateInstance<Settings>();
						Reset();
					}
				}
				return s_instance;
			}
		}

		public static void Reset()
		{
			s_instance.m_ringSpacing = 0.75f;
			s_instance.m_ringYOffset = 0.4f;
			for (int i = 0; i < s_instance.m_ringScale.Length; i++)
			{
				s_instance.m_ringScale[i] = Vector3.one;
				s_instance.m_animationSpeed[i] = 25f;
			}
		}
	}
}
