using UnityEngine;

namespace SonicDash.Utils
{
	public class CurveRunner
	{
		private AnimationCurve m_pattern;

		private float m_currentTime;

		private float m_oneOverEndTime;

		private float m_endTime;

		public bool Finished
		{
			get
			{
				return m_currentTime >= m_endTime;
			}
		}

		public float Progress
		{
			get
			{
				return m_currentTime * m_oneOverEndTime;
			}
		}

		public CurveRunner(AnimationCurve pattern)
		{
			m_pattern = pattern;
			m_endTime = pattern[pattern.length - 1].time;
			m_oneOverEndTime = 1f / m_endTime;
		}

		public CurveRunner(AnimationCurve pattern, float clampEndFrameValue)
			: this(pattern)
		{
			Keyframe keyframe = pattern[pattern.length - 1];
			keyframe.value = clampEndFrameValue;
		}

		public CurveRunner(AnimationCurve pattern, float clampStartFrameValue, float clampEndFrameValue)
			: this(pattern, clampEndFrameValue)
		{
			Keyframe keyframe = pattern[0];
			keyframe.value = clampStartFrameValue;
		}

		public void Reset(float startTime)
		{
			m_currentTime = startTime;
		}

		public void Update()
		{
			m_currentTime += Time.deltaTime;
		}

		public float Evaluate()
		{
			return m_pattern.Evaluate(m_currentTime);
		}

		public void Invert()
		{
			m_currentTime = m_endTime - m_currentTime;
		}

		public float GetTime()
		{
			return m_currentTime;
		}

		public float GetDuration()
		{
			return m_endTime;
		}
	}
}
