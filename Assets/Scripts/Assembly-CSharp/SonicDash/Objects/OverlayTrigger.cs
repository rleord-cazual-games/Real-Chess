using SonicDash.FTUE;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class OverlayTrigger : MonoBehaviour, Visitable
	{
		public enum TriggerBehaviour
		{
			OpenPage = 0,
			ClosePage = 1
		}

		[SerializeField]
		private OverlayPageIdentifier m_page;

		[SerializeField]
		private TriggerBehaviour m_behaviour;

		[SerializeField]
		private bool m_LeftDisabled;

		[SerializeField]
		private bool m_RightDisabled;

		[SerializeField]
		private bool m_JumpDisabled;

		[SerializeField]
		private bool m_RollDisabled;

		[SerializeField]
		private bool m_SetToMiddleLane;

		[SerializeField]
		private bool m_CompleteKnucklesTutorial;

		[SerializeField]
		private bool m_CompleteShadowTutorial;

		[SerializeField]
		private bool m_CompleteBossTutorial;

		private static nwPrefabPool.PoolIdentifier s_triggerPool;

		[HideInInspector]
		public FTUEActionTelemetryEvent m_ftueEvent;

		public OverlayPageIdentifier Page
		{
			get
			{
				return m_page;
			}
			set
			{
				m_page = value;
			}
		}

		public TriggerBehaviour Behaviour
		{
			get
			{
				return m_behaviour;
			}
			set
			{
				m_behaviour = value;
			}
		}

		public bool LeftDisabled
		{
			get
			{
				return m_LeftDisabled;
			}
			set
			{
				m_LeftDisabled = value;
			}
		}

		public bool RightDisabled
		{
			get
			{
				return m_RightDisabled;
			}
			set
			{
				m_RightDisabled = value;
			}
		}

		public bool JumpDisabled
		{
			get
			{
				return m_JumpDisabled;
			}
			set
			{
				m_JumpDisabled = value;
			}
		}

		public bool RollDisabled
		{
			get
			{
				return m_RollDisabled;
			}
			set
			{
				m_RollDisabled = value;
			}
		}

		public bool SetToMiddleLane
		{
			get
			{
				return m_SetToMiddleLane;
			}
			set
			{
				m_SetToMiddleLane = value;
			}
		}

		public bool CompleteKnucklesTutorial
		{
			get
			{
				return m_CompleteKnucklesTutorial;
			}
			set
			{
				m_CompleteKnucklesTutorial = value;
			}
		}

		public bool CompleteShadowTutorial
		{
			get
			{
				return m_CompleteShadowTutorial;
			}
			set
			{
				m_CompleteShadowTutorial = value;
			}
		}

		public bool CompleteBossTutorial
		{
			get
			{
				return m_CompleteBossTutorial;
			}
			set
			{
				m_CompleteBossTutorial = value;
			}
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static OverlayTrigger Spawn(OverlayTrigger source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_triggerPool == null)
			{
				s_triggerPool = prefabPool.GetPool("OverlayTrigger");
			}
			OverlayTrigger component = prefabPool.Spawn(s_triggerPool).GetComponent<OverlayTrigger>();
			component.Page = source.Page;
			component.Behaviour = source.Behaviour;
			component.LeftDisabled = source.LeftDisabled;
			component.RightDisabled = source.RightDisabled;
			component.JumpDisabled = source.JumpDisabled;
			component.RollDisabled = source.RollDisabled;
			component.SetToMiddleLane = source.SetToMiddleLane;
			component.CompleteKnucklesTutorial = source.CompleteKnucklesTutorial;
			component.CompleteShadowTutorial = source.CompleteShadowTutorial;
			component.CompleteBossTutorial = source.CompleteBossTutorial;
			component.transform.SetParent(parent);
			FTUEActionTelemetryEvent component2 = source.gameObject.GetComponent<FTUEActionTelemetryEvent>();
			if (component2 != null)
			{
				component.m_ftueEvent = component.gameObject.AddComponent<FTUEActionTelemetryEvent>();
				component.m_ftueEvent.StepName = component2.StepName;
				component.m_ftueEvent.StepID = component2.StepID;
				component.m_ftueEvent.EventPriority = component2.EventPriority;
				component.m_ftueEvent.RequiresFTUEToBeActive = component2.RequiresFTUEToBeActive;
				component.m_ftueEvent.PhaseToSendOn = component2.PhaseToSendOn;
			}
			return component;
		}

		public void Trigger()
		{
			if (!MonoSingleton<Team>.Instance.CurrentCharacter.EnableInput)
			{
				return;
			}
			if (m_page != OverlayPageIdentifier.None)
			{
				if (Behaviour == TriggerBehaviour.OpenPage)
				{
					if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.knuckle_slam))
					{
						OverlaySystem.Instance.HidePage(OverlayPageIdentifier.knuckle_slam);
					}
					OverlaySystem.Instance.ShowPage(Page);
				}
				else
				{
					OverlaySystem.Instance.HidePage(Page);
				}
			}
			if (CompleteKnucklesTutorial)
			{
				MonoSingleton<FTUEManager>.Instance.CompleteKnucklesTutorial();
			}
			if (CompleteShadowTutorial)
			{
				MonoSingleton<FTUEManager>.Instance.CompleteShadowTutorial();
			}
			if (CompleteBossTutorial)
			{
				MonoSingleton<FTUEManager>.Instance.CompleteBossTutorial();
			}
			if (SetToMiddleLane)
			{
				if (MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.GetCurrentLane() == TrackPiece.Lane.Right)
				{
					MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.SwitchLanes(TrackRunner.Direction.Left, true);
				}
				if (MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.GetCurrentLane() == TrackPiece.Lane.Left)
				{
					MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.SwitchLanes(TrackRunner.Direction.Right, true);
				}
			}
			MonoSingleton<FTUEManager>.Instance.LeftDisabled = m_LeftDisabled;
			MonoSingleton<FTUEManager>.Instance.RightDisabled = m_RightDisabled;
			MonoSingleton<FTUEManager>.Instance.JumpDisabled = m_JumpDisabled;
			MonoSingleton<FTUEManager>.Instance.RollDisabled = m_RollDisabled;
			if (m_ftueEvent != null)
			{
				m_ftueEvent.TriggerFTUEActionTelemetryEvent();
			}
		}
	}
}
