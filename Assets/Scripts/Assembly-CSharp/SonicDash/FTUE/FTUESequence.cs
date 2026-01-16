using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace SonicDash.FTUE
{
	public class FTUESequence : MonoBehaviour
	{
		[Serializable]
		public class FTUESequenceEvent : UnityEvent<BaseEventData>
		{
		}

		[SerializeField]
		private FTUEManager.Phase m_activePhase;

		[BitMask(typeof(FTUEManager.Phase))]
		[SerializeField]
		private FTUEManager.Phase m_PhasesInactiveOn;

		[SerializeField]
		private bool m_autoCompletePhase;

		[SerializeField]
		private FTUESequenceEvent m_onSequenceStart;

		[SerializeField]
		private FTUESequenceEvent m_onSequenceComplete;

		[SerializeField]
		private FTUESequenceEvent m_onSequenceWaiting;

		[SerializeField]
		private FTUESequenceStep[] m_steps;

		private int m_currentStepIndex;

		private bool m_stepActive;

		private bool m_seqenceActive;

		private void OnEnable()
		{
			HLEventDispatch.RegisterInterest("OnPhaseStart", this);
			HLEventDispatch.RegisterInterest("OnPhaseComplete", this);
			if (MonoSingleton<FTUEManager>.Instance.IsPhaseActive(m_activePhase) && !MonoSingleton<FTUEManager>.Instance.IsAnyPhaseActive(m_PhasesInactiveOn))
			{
				StartSequence();
			}
			else if (!MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(m_activePhase))
			{
				m_onSequenceWaiting.Invoke(null);
			}
		}

		protected void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Event_OnPhaseStart()
		{
			if (MonoSingleton<FTUEManager>.Instance.IsPhaseActive(m_activePhase) && !MonoSingleton<FTUEManager>.Instance.IsAnyPhaseActive(m_PhasesInactiveOn) && !m_seqenceActive)
			{
				StartSequence();
			}
		}

		private void Event_OnPhaseComplete()
		{
			if (!MonoSingleton<FTUEManager>.Instance.IsPhaseActive(m_activePhase) && !MonoSingleton<FTUEManager>.Instance.IsAnyPhaseActive(m_PhasesInactiveOn) && m_seqenceActive)
			{
				m_onSequenceComplete.Invoke(null);
				m_seqenceActive = false;
				m_stepActive = false;
			}
		}

		private void StartSequence()
		{
			m_currentStepIndex = 0;
			m_stepActive = false;
			m_seqenceActive = true;
			m_onSequenceStart.Invoke(null);
			if (m_steps.Length > 0 && m_steps[0] != null)
			{
				m_steps[0].StartStep();
				m_stepActive = true;
			}
		}

		private void CompleteSequence()
		{
			m_seqenceActive = false;
			m_onSequenceComplete.Invoke(null);
			if (m_autoCompletePhase)
			{
				MonoSingleton<FTUEManager>.Instance.CompletePhase(m_activePhase);
			}
		}

		private void Update()
		{
			if (!m_seqenceActive || m_currentStepIndex >= m_steps.Length)
			{
				return;
			}
			if (m_stepActive)
			{
				if (m_steps[m_currentStepIndex].IsComplete)
				{
					m_stepActive = false;
					m_currentStepIndex++;
					if (m_currentStepIndex >= m_steps.Length)
					{
						CompleteSequence();
					}
				}
			}
			else if (m_steps[m_currentStepIndex] != null)
			{
				m_steps[m_currentStepIndex].StartStep();
				m_stepActive = true;
			}
		}

		public void Complete()
		{
			if (m_seqenceActive)
			{
				CompleteSequence();
			}
		}
	}
}
