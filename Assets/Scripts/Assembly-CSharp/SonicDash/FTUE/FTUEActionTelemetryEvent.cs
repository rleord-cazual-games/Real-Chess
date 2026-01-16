using SonicDash.Analytics;
using UnityEngine;

namespace SonicDash.FTUE
{
	public class FTUEActionTelemetryEvent : MonoBehaviour
	{
		[SerializeField]
		private string m_StepID;

		[SerializeField]
		private string m_StepName;

		[SerializeField]
		private int m_EventPriority;

		[SerializeField]
		private bool m_OnlyTriggerOnce = true;

		[SerializeField]
		private bool m_requiresFTUEToBeActive = true;

		[BitMask(typeof(FTUEManager.Phase))]
		[SerializeField]
		private FTUEManager.Phase m_PhasesToSendOn;

		public string StepID
		{
			get
			{
				return m_StepID;
			}
			set
			{
				m_StepID = value;
			}
		}

		public string StepName
		{
			get
			{
				return m_StepName;
			}
			set
			{
				m_StepName = value;
			}
		}

		public int EventPriority
		{
			get
			{
				return m_EventPriority;
			}
			set
			{
				m_EventPriority = value;
			}
		}

		public bool OnlyTriggerOnce
		{
			get
			{
				return m_OnlyTriggerOnce;
			}
			set
			{
				m_OnlyTriggerOnce = value;
			}
		}

		public bool RequiresFTUEToBeActive
		{
			get
			{
				return m_requiresFTUEToBeActive;
			}
			set
			{
				m_requiresFTUEToBeActive = value;
			}
		}

		public FTUEManager.Phase PhaseToSendOn
		{
			get
			{
				return m_PhasesToSendOn;
			}
			set
			{
				m_PhasesToSendOn = value;
			}
		}

		private bool CanSend()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return false;
			}
			if (m_StepID == null || m_StepName == null)
			{
				return false;
			}
			if (m_requiresFTUEToBeActive && !MonoSingleton<FTUEManager>.Instance.IsAnyPhaseActive(m_PhasesToSendOn))
			{
				return false;
			}
			return true;
		}

		public void TriggerFTUEActionTelemetryEvent()
		{
			if (CanSend() && !MonoSingleton<FTUEManager>.Instance.HasTelemetryEventBeenSent(m_StepID))
			{
				Telemetry.A1_LogFTUEEvent(m_StepID, m_StepName, m_EventPriority);
				if (m_OnlyTriggerOnce)
				{
					MonoSingleton<FTUEManager>.Instance.LogFTUITelemetryEvent(StepID);
				}
			}
		}
	}
}
