using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Converters
{
	[AddComponentMenu("Boom UI/Converters/Integer Counter")]
	public class IntCounter : ValueConverter<long>
	{
		[SerializeField]
		private long m_defaultStartValue;

		[SerializeField]
		private PropertyReference m_startValue;

		[SerializeField]
		private long m_defaultEndValue = 100L;

		[SerializeField]
		private PropertyReference m_endValue;

		[SerializeField]
		private PropertyReference m_midValue;

		[SerializeField]
		private float m_counterDuration = 1f;

		[SerializeField]
		private UnityEvent m_onFinished = new UnityEvent();

		[SerializeField]
		private UnityEvent m_onMidValueReached = new UnityEvent();

		private float m_time;

		private bool m_skip;

		private long m_outputAtEnd;

		public void StartCounter()
		{
			StartCoroutine(DoStartCounter());
		}

		public void ContinueCounter()
		{
			m_startValue.Clear();
			m_defaultStartValue = m_outputAtEnd;
			m_time = 0f;
			m_skip = false;
			StartCoroutine(DoStartCounter());
		}

		public void ResetCounter()
		{
			m_time = 0f;
			m_skip = false;
		}

		public void SkipCounter()
		{
			m_skip = true;
		}

		public override long Calculate()
		{
			long num = ((!m_startValue.isValid) ? m_defaultStartValue : Convert.ToInt64(m_startValue.Get()));
			long num2 = ((!m_endValue.isValid) ? m_defaultEndValue : Convert.ToInt64(m_endValue.Get()));
			return (long)Math.Round(Mathf.Lerp(num, num2, m_time / m_counterDuration));
		}

		private IEnumerator DoStartCounter()
		{
			long prevOutput = base.Output;
			while (m_time < m_counterDuration)
			{
				if (m_skip)
				{
					m_time = m_counterDuration;
					m_skip = false;
				}
				else
				{
					m_time = Mathf.Min(m_time + TimeDelta.Independent, m_counterDuration);
				}
				if (m_midValue.isValid)
				{
					long output = base.Output;
					if (prevOutput <= Convert.ToInt64(m_midValue.Get()) && output >= Convert.ToInt64(m_midValue.Get()))
					{
						m_onMidValueReached.Invoke();
					}
					prevOutput = output;
				}
				yield return null;
			}
			m_outputAtEnd = base.Output;
			m_onFinished.Invoke();
		}
	}
}
