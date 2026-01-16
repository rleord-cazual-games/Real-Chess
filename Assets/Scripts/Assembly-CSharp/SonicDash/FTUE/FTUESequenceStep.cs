using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace SonicDash.FTUE
{
	public class FTUESequenceStep : MonoBehaviour
	{
		[Serializable]
		public class FTUESequenceStepEvent : UnityEvent<BaseEventData>
		{
		}

		[SerializeField]
		private FTUESequenceStepEvent m_onStart;

		[SerializeField]
		private FTUESequenceStepEvent m_onComplete;

		private bool m_active;

		public bool IsComplete { get; private set; }

		public void StartStep()
		{
			IsComplete = false;
			m_active = true;
			m_onStart.Invoke(null);
		}

		public void Complete()
		{
			if (m_active)
			{
				IsComplete = true;
				m_active = false;
				m_onComplete.Invoke(null);
			}
		}

		public void Reset()
		{
			IsComplete = false;
		}
	}
}
