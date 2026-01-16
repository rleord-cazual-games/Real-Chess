using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class SlowdownCheckpoint : MonoBehaviour, Visitable
	{
		private bool m_LeftDisabledBackup;

		private bool m_RightDisabledBackup;

		private bool m_JumpDisabledBackup;

		private bool m_RollDisabledBackup;

		[SerializeField]
		private bool m_tutorialEndCheckpoint;

		[SerializeField]
		private float m_DialogueBeforeSlowDownTime;

		[SerializeField]
		private float m_slowDownTime = 2f;

		[SerializeField]
		private bool m_endOnDash = true;

		[SerializeField]
		private bool m_endOnSwipeLeft;

		[SerializeField]
		private bool m_endOnSwipeRight;

		[SerializeField]
		private bool m_endOnSwipeUp;

		[SerializeField]
		private bool m_endOnSwipeDown;

		[SerializeField]
		private bool m_ignoreLane1;

		[SerializeField]
		private bool m_ignoreLane2;

		[SerializeField]
		private bool m_ignoreLane3;

		[SerializeField]
		private bool m_SetToMiddleLane;

		[SerializeField]
		private bool m_CancelDashOnEnter;

		[SerializeField]
		private bool m_ignoreIfActionPerformedThisRun;

		[SerializeField]
		private bool m_rewindTextCyclers;

		private static nwPrefabPool.PoolIdentifier s_checkpointPool;

		private bool m_active;

		private float m_timer;

		private bool m_ForceJumpNextFrame;

		private bool m_ForceRollNextFrame;

		[HideInInspector]
		public FTUEActionTelemetryEvent m_ftueEvent;

		public bool IgnoreIfActionPerformedThisRun
		{
			get
			{
				return m_ignoreIfActionPerformedThisRun;
			}
			set
			{
				m_ignoreIfActionPerformedThisRun = value;
			}
		}

		public bool TutorialEndCheckpoint
		{
			get
			{
				return m_tutorialEndCheckpoint;
			}
			set
			{
				m_tutorialEndCheckpoint = value;
			}
		}

		public float SlowDownTime
		{
			get
			{
				return m_slowDownTime;
			}
			set
			{
				m_slowDownTime = value;
			}
		}

		public float DialogueBeforeSlowDownTime
		{
			get
			{
				return m_DialogueBeforeSlowDownTime;
			}
			set
			{
				m_DialogueBeforeSlowDownTime = value;
			}
		}

		public bool EndOnDash
		{
			get
			{
				return m_endOnDash;
			}
			set
			{
				m_endOnDash = value;
			}
		}

		public bool EndOnSwipeLeft
		{
			get
			{
				return m_endOnSwipeLeft;
			}
			set
			{
				m_endOnSwipeLeft = value;
			}
		}

		public bool EndOnSwipeRight
		{
			get
			{
				return m_endOnSwipeRight;
			}
			set
			{
				m_endOnSwipeRight = value;
			}
		}

		public bool EndOnSwipeUp
		{
			get
			{
				return m_endOnSwipeUp;
			}
			set
			{
				m_endOnSwipeUp = value;
			}
		}

		public bool EndOnSwipeDown
		{
			get
			{
				return m_endOnSwipeDown;
			}
			set
			{
				m_endOnSwipeDown = value;
			}
		}

		public bool IgnoreOnLane1
		{
			get
			{
				return m_ignoreLane1;
			}
			set
			{
				m_ignoreLane1 = value;
			}
		}

		public bool IgnoreOnLane2
		{
			get
			{
				return m_ignoreLane2;
			}
			set
			{
				m_ignoreLane2 = value;
			}
		}

		public bool IgnoreOnLane3
		{
			get
			{
				return m_ignoreLane3;
			}
			set
			{
				m_ignoreLane3 = value;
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

		public bool CancelDashOnEnter
		{
			get
			{
				return m_CancelDashOnEnter;
			}
			set
			{
				m_CancelDashOnEnter = value;
			}
		}

		public bool RewindTextCyclers
		{
			get
			{
				return m_rewindTextCyclers;
			}
			set
			{
				m_rewindTextCyclers = value;
			}
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static SlowdownCheckpoint Spawn(SlowdownCheckpoint source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_checkpointPool == null)
			{
				s_checkpointPool = prefabPool.GetPool("SlowdownCheckpoint");
			}
			SlowdownCheckpoint component = prefabPool.Spawn(s_checkpointPool).GetComponent<SlowdownCheckpoint>();
			component.TutorialEndCheckpoint = source.TutorialEndCheckpoint;
			component.SlowDownTime = source.SlowDownTime;
			component.DialogueBeforeSlowDownTime = source.DialogueBeforeSlowDownTime;
			component.EndOnDash = source.EndOnDash;
			component.IgnoreOnLane1 = source.IgnoreOnLane1;
			component.IgnoreOnLane2 = source.IgnoreOnLane2;
			component.IgnoreOnLane3 = source.IgnoreOnLane3;
			component.EndOnSwipeLeft = source.EndOnSwipeLeft;
			component.EndOnSwipeRight = source.EndOnSwipeRight;
			component.EndOnSwipeUp = source.EndOnSwipeUp;
			component.EndOnSwipeDown = source.EndOnSwipeDown;
			component.SetToMiddleLane = source.SetToMiddleLane;
			component.CancelDashOnEnter = source.CancelDashOnEnter;
			component.IgnoreIfActionPerformedThisRun = source.IgnoreIfActionPerformedThisRun;
			component.RewindTextCyclers = source.RewindTextCyclers;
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
			component.transform.SetParent(parent);
			return component;
		}

		public void OnPlayerEnter()
		{
			TrackPiece.Lane? currentLane = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane;
			if ((m_ignoreLane1 && currentLane.GetValueOrDefault() == TrackPiece.Lane.Left && currentLane.HasValue) || (m_ignoreLane2 && currentLane == TrackPiece.Lane.Middle) || (m_ignoreLane3 && currentLane == TrackPiece.Lane.Right) || (IgnoreIfActionPerformedThisRun && ((EndOnDash && MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedDash_Run) > 0) || ((EndOnSwipeLeft || EndOnSwipeRight) && MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.ChangedLane_Run) > 0) || (EndOnSwipeUp && MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.JumpedInTheAir_Run) > 0) || (EndOnSwipeDown && MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.UsedRoll_Run) > 0))))
			{
				return;
			}
			if (TutorialEndCheckpoint)
			{
				MonoSingleton<FTUEManager>.Instance.TutorialCompletedThisRun();
			}
			if (!EndOnDash || !MonoSingleton<Dashing>.Instance.IsDashing)
			{
				if (EndOnDash)
				{
					MonoSingleton<Dashing>.Instance.FillDashMeter();
				}
				m_active = true;
				m_timer = 0f;
			}
			if (CancelDashOnEnter && MonoSingleton<Dashing>.Instance.IsDashing)
			{
				MonoSingleton<Dashing>.Instance.ResetState();
			}
			if (RewindTextCyclers)
			{
				HLEventDispatch.GenerateEvent("RewindTutorialMessage");
			}
			m_LeftDisabledBackup = MonoSingleton<FTUEManager>.Instance.LeftDisabled;
			m_RightDisabledBackup = MonoSingleton<FTUEManager>.Instance.RightDisabled;
			m_JumpDisabledBackup = MonoSingleton<FTUEManager>.Instance.JumpDisabled;
			m_RollDisabledBackup = MonoSingleton<FTUEManager>.Instance.RollDisabled;
			MonoSingleton<FTUEManager>.Instance.LeftDisabled = EndOnSwipeLeft;
			MonoSingleton<FTUEManager>.Instance.LeftDisabled = EndOnSwipeRight;
			HLEventDispatch.RegisterInterest("EndRunning", this);
		}

		public void Update()
		{
			if (!m_active || MonoSingleton<PauseSystem>.Instance.IsPaused)
			{
				return;
			}
			if (m_ForceJumpNextFrame)
			{
				MonoSingleton<FTUEManager>.Instance.JumpDisabled = false;
				MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.ForceJump();
				MonoSingleton<FTUEManager>.Instance.JumpDisabled = m_JumpDisabledBackup;
				m_active = false;
				HLEventDispatch.UnregisterInterest("EndRunning", this);
				m_ForceJumpNextFrame = false;
				return;
			}
			if (m_ForceRollNextFrame)
			{
				MonoSingleton<FTUEManager>.Instance.RollDisabled = false;
				if (MonoSingleton<Team>.Instance.CurrentCharacter.isInAir())
				{
					MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.ForceSlam();
					if (MonoSingleton<FTUEManager>.Instance.ShowKnucklesTutorial)
					{
						OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.knuckle_slam);
					}
				}
				else
				{
					MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.ForceRoll();
				}
				MonoSingleton<FTUEManager>.Instance.RollDisabled = m_RollDisabledBackup;
				m_active = false;
				HLEventDispatch.UnregisterInterest("EndRunning", this);
				m_ForceRollNextFrame = false;
				return;
			}
			if (!m_tutorialEndCheckpoint)
			{
				bool flag = m_timer <= DialogueBeforeSlowDownTime;
				m_timer = Mathf.Clamp(m_timer + Time.unscaledDeltaTime, 0f, SlowDownTime + DialogueBeforeSlowDownTime);
				if (m_timer > DialogueBeforeSlowDownTime)
				{
					if (flag)
					{
						MonoSingleton<FTUEManager>.Instance.LeftDisabled = !EndOnSwipeLeft;
						MonoSingleton<FTUEManager>.Instance.RightDisabled = !EndOnSwipeRight;
						MonoSingleton<FTUEManager>.Instance.JumpDisabled = !EndOnSwipeUp;
						MonoSingleton<FTUEManager>.Instance.RollDisabled = !EndOnSwipeDown;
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
					}
					TimeScaler.Game = 1f - (m_timer - DialogueBeforeSlowDownTime) / SlowDownTime;
				}
			}
			if (TimeScaler.Game <= 0f && EndOnDash && !MonoSingleton<Dashing>.Instance.CanDash())
			{
				m_active = false;
				HLEventDispatch.UnregisterInterest("EndRunning", this);
				TimeScaler.Game = 1f;
				return;
			}
			if (EndOnSwipeLeft)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.gesture_left);
			}
			if (EndOnSwipeRight)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.gesture_right);
			}
			if (EndOnSwipeUp)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.gesture_up);
			}
			if (EndOnSwipeDown)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.gesture_down);
			}
			if (EndOnDash)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ftue_text_box);
			}
			if ((!EndOnDash || !MonoSingleton<Dashing>.Instance.IsDashing) && (!EndOnSwipeLeft || !SimpleGestureMonitor.Instance.SwipeLeftDetected) && (!EndOnSwipeRight || !SimpleGestureMonitor.Instance.SwipeRightDetected) && (!EndOnSwipeUp || !SimpleGestureMonitor.Instance.SwipeUpDetected) && (!EndOnSwipeDown || !SimpleGestureMonitor.Instance.SwipeDownDetected))
			{
				return;
			}
			TimeScaler.Game = 1f;
			MonoSingleton<FTUEManager>.Instance.LeftDisabled &= m_LeftDisabledBackup;
			MonoSingleton<FTUEManager>.Instance.RightDisabled &= m_RightDisabledBackup;
			MonoSingleton<FTUEManager>.Instance.JumpDisabled = m_JumpDisabledBackup;
			MonoSingleton<FTUEManager>.Instance.RollDisabled = m_RollDisabledBackup;
			if (EndOnSwipeUp)
			{
				m_ForceJumpNextFrame = true;
				MonoSingleton<FTUEManager>.Instance.JumpDisabled = true;
			}
			else if (EndOnSwipeDown)
			{
				m_ForceRollNextFrame = true;
				MonoSingleton<FTUEManager>.Instance.RollDisabled = true;
			}
			else
			{
				m_active = false;
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ftue_text_box))
			{
				OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(373239160);
				if (guiPageIfLoaded != null)
				{
					guiPageIfLoaded.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_left))
			{
				OverlayPage guiPageIfLoaded2 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(1002433610);
				if (guiPageIfLoaded2 != null)
				{
					guiPageIfLoaded2.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_right))
			{
				OverlayPage guiPageIfLoaded3 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(-2004409410);
				if (guiPageIfLoaded3 != null)
				{
					guiPageIfLoaded3.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_up))
			{
				OverlayPage guiPageIfLoaded4 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(-2126985199);
				if (guiPageIfLoaded4 != null)
				{
					guiPageIfLoaded4.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_down))
			{
				OverlayPage guiPageIfLoaded5 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(1562876697);
				if (guiPageIfLoaded5 != null)
				{
					guiPageIfLoaded5.Close();
				}
			}
			if (m_ftueEvent != null)
			{
				m_ftueEvent.TriggerFTUEActionTelemetryEvent();
			}
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			HLEventDispatch.UnregisterInterest("EndRunning", this);
			TimeScaler.Game = 1f;
			m_active = false;
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ftue_text_box))
			{
				OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(373239160);
				if (guiPageIfLoaded != null)
				{
					guiPageIfLoaded.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_left))
			{
				OverlayPage guiPageIfLoaded2 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(1002433610);
				if (guiPageIfLoaded2 != null)
				{
					guiPageIfLoaded2.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_right))
			{
				OverlayPage guiPageIfLoaded3 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(-2004409410);
				if (guiPageIfLoaded3 != null)
				{
					guiPageIfLoaded3.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_up))
			{
				OverlayPage guiPageIfLoaded4 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(-2126985199);
				if (guiPageIfLoaded4 != null)
				{
					guiPageIfLoaded4.Close();
				}
			}
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.gesture_down))
			{
				OverlayPage guiPageIfLoaded5 = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(1562876697);
				if (guiPageIfLoaded5 != null)
				{
					guiPageIfLoaded5.Close();
				}
			}
		}
	}
}
