using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace SonicDash.FTUE
{
	public class FTUEUIComponent : MonoBehaviour
	{
		[Serializable]
		public class FTUEUIComponentEvent : UnityEvent<BaseEventData>
		{
		}

		[BitMask(typeof(FTUEManager.Phase))]
		[SerializeField]
		private FTUEManager.Phase m_PhasesActiveOn;

		[SerializeField]
		private bool m_ActiveIfReplayingGameplayTutorial;

		[SerializeField]
		private FTUEUIComponentEvent m_onActivate;

		[SerializeField]
		private FTUEUIComponentEvent m_onDeactivate;

		[SerializeField]
		private FTUEUIComponentEvent m_onWaiting;

		private bool m_active;

		protected void Awake()
		{
			HLEventDispatch.RegisterInterest("OnPhaseStart", this);
			HLEventDispatch.RegisterInterest("OnPhaseComplete", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this, HLEventDispatch.Priority.Lowest);
		}

		public void UpdateActivation()
		{
			bool flag = ShouldBeActive();
			if (m_active != flag)
			{
				if (flag && m_onActivate != null)
				{
					m_onActivate.Invoke(null);
					m_active = true;
				}
				else if (!flag && m_onDeactivate != null)
				{
					m_onDeactivate.Invoke(null);
					m_active = false;
				}
			}
			else if (ShouldBeWaiting())
			{
				m_onWaiting.Invoke(null);
			}
		}

		private bool ShouldBeActive()
		{
			if (IsPartOfPhase())
			{
				return true;
			}
			if (m_ActiveIfReplayingGameplayTutorial && MonoSingleton<FTUEManager>.Instance.GetIsReplayingTutorial())
			{
				return true;
			}
			return false;
		}

		private bool ShouldBeWaiting()
		{
			if (IsWaiting())
			{
				return true;
			}
			return false;
		}

		protected void OnEnable()
		{
			UpdateActivation();
		}

		protected void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		public void ResetAndRevaluate()
		{
			m_active = false;
			UpdateActivation();
		}

		private bool IsPartOfPhase()
		{
			if (PlayerState.Instance == null)
			{
				return false;
			}
			return MonoSingleton<FTUEManager>.Instance.IsAnyPhaseActive(m_PhasesActiveOn);
		}

		private bool IsWaiting()
		{
			if (PlayerState.Instance == null)
			{
				return false;
			}
			if (MonoSingleton<FTUEManager>.Instance.IsAnyPhaseActive(m_PhasesActiveOn))
			{
				return false;
			}
			if (MonoSingleton<FTUEManager>.Instance.IsAnyPhaseComplete(m_PhasesActiveOn))
			{
				return false;
			}
			return true;
		}

		private void Event_OnPhaseStart()
		{
			bool flag = ShouldBeActive();
			if (!m_active && flag && m_onActivate != null)
			{
				m_onActivate.Invoke(null);
				m_active = true;
			}
		}

		private void Event_OnPhaseComplete()
		{
			bool flag = ShouldBeActive();
			if (m_active && !flag && m_onDeactivate != null)
			{
				m_onDeactivate.Invoke(null);
				m_active = false;
			}
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			ResetAndRevaluate();
		}
	}
}
