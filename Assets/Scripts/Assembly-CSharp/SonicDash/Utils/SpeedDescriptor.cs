using System;
using UnityEngine;

namespace SonicDash.Utils
{
	public class SpeedDescriptor : MonoBehaviour
	{
		[Serializable]
		public class SpeedHolder
		{
			public AnimationCurve m_ProgressCurve;

			public float m_minSpeed;

			public float m_MaxSpeed;

			public float m_Duration;
		}

		public int m_overrideLevel = -1;

		[SerializeField]
		private SpeedHolder[] m_speeds;

		private float m_progress;

		public void IncreaseProgress(float amount)
		{
			m_progress += amount;
		}

		public void ResetProgress()
		{
			m_progress = 0f;
		}

		public void SetProgressToLevel(int level, bool fromStart)
		{
			float neededProgressForLevel = GetNeededProgressForLevel(level);
			if (!fromStart)
			{
				float num = m_progress - neededProgressForLevel;
				float num2 = ((!(num < 0f)) ? num : 0f) % m_speeds[level].m_Duration;
				m_progress = neededProgressForLevel + num2;
			}
			else
			{
				m_progress = neededProgressForLevel;
			}
		}

		public float GetSpeed()
		{
			float localProgress;
			SpeedHolder speedHolder = m_speeds[GetProgressLevel(out localProgress)];
			float num = speedHolder.m_MaxSpeed - speedHolder.m_minSpeed;
			return speedHolder.m_ProgressCurve.Evaluate(localProgress / speedHolder.m_Duration) * num + speedHolder.m_minSpeed;
		}

		public float GetProgress()
		{
			return m_progress;
		}

		public int GetProgressLevel(out float localProgress)
		{
			return GetProgressLevelWithExtraProgress(0f, out localProgress);
		}

		public int GetProgressLevelWithExtraProgress(float extraProgress, out float localProgress)
		{
			float num = 0f;
			localProgress = 0f;
			for (int i = 0; i < m_speeds.Length - 1; i++)
			{
				SpeedHolder speedHolder = m_speeds[i];
				if (m_progress + extraProgress < num + speedHolder.m_Duration)
				{
					localProgress = m_progress + extraProgress - num;
					return i;
				}
				num += speedHolder.m_Duration;
			}
			localProgress = m_progress + extraProgress - num;
			return m_speeds.Length - 1;
		}

		public float GetSpeedAtProgress(float progress)
		{
			float progress2 = m_progress;
			m_progress = progress;
			float speed = GetSpeed();
			m_progress = progress2;
			return speed;
		}

		public float GetNeededProgressForLevel(int level)
		{
			float num = 0f;
			for (int i = 0; i < level; i++)
			{
				SpeedHolder speedHolder = m_speeds[i];
				num += speedHolder.m_Duration;
			}
			return num;
		}

		public float GetMaxProgress()
		{
			return GetNeededProgressForLevel(m_speeds.Length);
		}
	}
}
