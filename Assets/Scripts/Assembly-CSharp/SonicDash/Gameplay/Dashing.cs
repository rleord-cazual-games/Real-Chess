using SonicDash.Cameras;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class Dashing : MonoSingleton<Dashing>
	{
		private enum State
		{
			Filling = 0,
			Charged = 1,
			Dashing = 2
		}

		public float m_gracePeriodTime;

		public float m_lowChargeRemainingWarningThreshold;

		private State m_state;

		[SerializeField]
		private float m_progressOnTurnBeforePausingDash = 0.15f;

		[SerializeField]
		private float m_extraChargeAwardedWhenPaused = 15f;

		private const float ChargeLimit = 100f;

		private float m_dashCharge;

		private bool m_dashRequested;

		private float m_dashPausedAt;

		private bool m_instantDashRequested;

		private bool m_doFinalDash;

		private bool m_doHeadStart;

		public bool IsDashing
		{
			get
			{
				return m_state == State.Dashing;
			}
		}

		public void RequestInstantDash()
		{
			m_instantDashRequested = true;
		}

		public void RequestDash()
		{
			m_dashRequested = true;
		}

		public void RequestFinalDash()
		{
			m_doFinalDash = true;
		}

		public void RequestHeadStart()
		{
			m_doHeadStart = true;
			RequestInstantDash();
		}

		public float IncreaseCharge(float amount)
		{
			SpriteInstance instance;
			DashBarFillBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<DashBarFillBehaviour>(out instance);
			if ((bool)equippedBehaviour)
			{
				amount *= equippedBehaviour.GetFillMultiplier(instance);
			}
			if (MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress)
			{
				amount *= MonoSingleton<FTUEManager>.Instance.GetDashMultiplier();
			}
			if (m_state == State.Filling)
			{
				m_dashCharge += amount;
				if (m_dashCharge > 100f)
				{
					m_dashCharge = 100f;
				}
			}
			return m_dashCharge;
		}

		public float GetChargeProgress()
		{
			return m_dashCharge / 100f;
		}

		public void FillDashMeter()
		{
			m_state = State.Filling;
			m_dashCharge = 100f;
		}

		public void DepleteDashMeter()
		{
			m_dashCharge = 0f;
		}

		public bool CanDash()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			return !currentCharacter.MainTrackMovementController.IsDeadState && !currentCharacter.MainTrackMovementController.IsFallingState && !currentCharacter.MainTrackMovementController.IsJumpingToEnerbeam() && !currentCharacter.MainTrackMovementController.IsSlamming() && !MonoSingleton<PauseSystem>.Instance.IsPaused;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
			HLEventDispatch.RegisterInterest("ExitTunnel", this);
			HLEventDispatch.RegisterInterest("StartTeamSwap", this);
			HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
			HLEventDispatch.RegisterInterest("OnRevive", this);
		}

		private void Update()
		{
			if (m_dashPausedAt != 0f && !IsForcedStopNeeded())
			{
				m_dashPausedAt = 0f;
				CameraStateMachine.Instance.SetState(CameraStates.Dashing);
			}
			if (m_instantDashRequested)
			{
				m_dashCharge = 100f;
				m_dashRequested = true;
				m_dashPausedAt = 0f;
				m_state = State.Charged;
				m_instantDashRequested = false;
			}
			if (m_state == State.Filling && m_dashCharge == 100f)
			{
				HLEventDispatch.GenerateEvent("OnDashFilled");
				m_state = State.Charged;
			}
			else if (m_state == State.Charged && !m_dashRequested)
			{
				if (SimpleGestureMonitor.Instance.DoubleTapDetected() && CanDash())
				{
					RequestDash();
				}
			}
			else if (m_state == State.Charged && m_dashRequested)
			{
				if (!CanStartDashingAndClearRequestIfNeeded())
				{
					return;
				}
				TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main).HideObjectsWhenDashing(false);
				HLEventDispatch.GenerateEvent("OnDashActivated");
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedDash, 1L);
				m_dashRequested = false;
				m_state = State.Dashing;
				MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.TriggerEnterDashing();
				CameraStateMachine.Instance.SetState(CameraStates.Dashing);
				if (!m_doFinalDash && !m_doHeadStart)
				{
					SpriteInstance instance;
					DashDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<DashDurationBehaviour>(out instance);
					if (equippedBehaviour != null && instance != null)
					{
						instance.SetEffectActive(true);
					}
				}
			}
			else if (m_state == State.Dashing && m_dashCharge > 0f && m_dashPausedAt == 0f && !MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.IsFallingState)
			{
				float num = MonoSingleton<Team>.Instance.CurrentCharacter.DashDuration;
				if (MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.IsDeadState)
				{
					m_dashCharge = 0f;
				}
				if (!m_doFinalDash && !m_doHeadStart)
				{
					SpriteInstance instance2;
					DashDurationBehaviour equippedBehaviour2 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<DashDurationBehaviour>(out instance2);
					if ((bool)equippedBehaviour2)
					{
						num += equippedBehaviour2.GetExtraDuration(instance2);
					}
				}
				float num2 = 100f / num;
				m_dashCharge -= num2 * Time.deltaTime;
				if (m_dashCharge <= m_lowChargeRemainingWarningThreshold)
				{
					MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.EndingDashing();
				}
				if (IsForcedStopNeeded())
				{
					m_dashPausedAt = Mathf.Min(m_dashCharge + m_extraChargeAwardedWhenPaused, 100f);
					m_dashCharge = m_dashPausedAt;
					CameraStateMachine.Instance.SetState(CameraStates.Following);
				}
				if (m_dashCharge < 0f)
				{
					m_dashCharge = 0f;
				}
			}
			if (m_state == State.Dashing && m_dashCharge == 0f && IsSafeToStopDashing())
			{
				TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main).HideObjectsWhenDashing(true);
				HLEventDispatch.GenerateEvent("OnDashEnded");
				MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.TriggerExitDashing();
				MonoSingleton<Team>.Instance.CurrentCharacter.ClearPlaceablesAfterDash();
				CameraStateMachine.Instance.SetState(CameraStates.Following);
				m_state = State.Filling;
				SpriteInstance instance3;
				DashDurationBehaviour equippedBehaviour3 = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<DashDurationBehaviour>(out instance3);
				if (equippedBehaviour3 != null && instance3 != null)
				{
					instance3.SetEffectActive(false);
				}
				if (m_doHeadStart)
				{
				}
				if (m_doFinalDash)
				{
				}
				m_doHeadStart = false;
				m_doFinalDash = false;
				m_instantDashRequested = false;
			}
		}

		private bool IsSafeToStopDashing()
		{
			if (MonoSingleton<Team>.Instance == null)
			{
				return false;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (currentCharacter.TrackRunner == null)
			{
				return false;
			}
			float num = currentCharacter.TrackRunner.CurrentModifiedSpeed * m_gracePeriodTime;
			float num2 = num * num;
			TrackSegment currentSegment = currentCharacter.CurrentSegment;
			if (currentSegment == null)
			{
				return false;
			}
			TrackSegment nextSegment = currentCharacter.CurrentTrack.GetNextSegment(currentSegment);
			if (nextSegment == null)
			{
				return false;
			}
			TrackSegment nextSegment2 = currentCharacter.CurrentTrack.GetNextSegment(nextSegment);
			if (nextSegment2 == null)
			{
				return false;
			}
			TrackPiece piece = currentSegment.GetPiece(currentCharacter.CurrentLane.GetValueOrDefault());
			if (piece == null)
			{
				return false;
			}
			TrackPiece piece2 = nextSegment.GetPiece(currentCharacter.CurrentLane.GetValueOrDefault());
			if (piece2 == null)
			{
				return false;
			}
			if (piece.PieceType == TrackPiece.Type.Gap || nextSegment.DiffLevelWithPrevious(currentSegment, (int)piece.PieceLane) < 0)
			{
				return false;
			}
			if ((piece2.transform.position - currentCharacter.CurrentPosition).sqrMagnitude < num2 && (piece2.PieceType == TrackPiece.Type.Gap || nextSegment2.DiffLevelWithPrevious(nextSegment, (int)piece2.PieceLane) < 0))
			{
				return false;
			}
			return true;
		}

		private bool CanStartDashingAndClearRequestIfNeeded()
		{
			if (MonoSingleton<Team>.Instance == null)
			{
				return false;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			TrackSegment currentSegment = currentCharacter.CurrentSegment;
			if (currentSegment == null)
			{
				return false;
			}
			TrackPiece piece = currentSegment.GetPiece(currentCharacter.CurrentLane.GetValueOrDefault());
			if (piece == null)
			{
				return false;
			}
			if (piece.PieceType == TrackPiece.Type.Tunnel || piece.PieceType == TrackPiece.Type.TurnLeft || piece.PieceType == TrackPiece.Type.TurnRight)
			{
				m_dashRequested = false;
				return false;
			}
			if (currentCharacter.isOnEnerbeam() || currentCharacter.MainTrackMovementController.IsJumpingToEnerbeam())
			{
				return false;
			}
			if (currentCharacter.MainTrackMovementController.IsResurrecting())
			{
				return false;
			}
			if (currentCharacter.MainTrackMovementController.IsDeadState)
			{
				m_dashRequested = false;
				return false;
			}
			return true;
		}

		private bool IsForcedStopNeeded()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (currentCharacter == null)
			{
				return false;
			}
			TrackSegment currentSegment = currentCharacter.CurrentSegment;
			if (currentSegment == null)
			{
				return false;
			}
			TrackPiece piece = currentSegment.GetPiece(currentCharacter.CurrentLane.GetValueOrDefault());
			if (piece == null)
			{
				return false;
			}
			if (piece.PieceType == TrackPiece.Type.Tunnel || ((piece.PieceType == TrackPiece.Type.TurnLeft || piece.PieceType == TrackPiece.Type.TurnRight) && MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegmentProgression >= m_progressOnTurnBeforePausingDash))
			{
				return true;
			}
			return false;
		}

		public void ResetState()
		{
			m_dashCharge = 0f;
			m_dashRequested = false;
			m_instantDashRequested = false;
			m_doHeadStart = false;
			m_doFinalDash = false;
			m_dashPausedAt = 0f;
			m_state = State.Filling;
			SpriteInstance instance;
			DashDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<DashDurationBehaviour>(out instance);
			if (equippedBehaviour != null && instance != null)
			{
				instance.SetEffectActive(false);
			}
		}

		private void Event_StartRunning()
		{
			ResetState();
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			ResetState();
		}

		private void Event_OnRevive()
		{
			if (m_doFinalDash)
			{
				ResetState();
				m_doFinalDash = true;
				RequestInstantDash();
			}
		}

		private void Event_ExitTunnel()
		{
			if (m_dashPausedAt > 0f)
			{
				m_dashPausedAt = 0f;
				CameraStateMachine.Instance.SetState(CameraStates.Dashing);
			}
		}

		private void Event_StartTeamSwap()
		{
			if (IsDashing)
			{
				MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.TriggerExitDashing();
			}
		}

		private void Event_TeamSwapCharacterSelected()
		{
			if (m_dashPausedAt > 0f)
			{
				MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.TriggerEnterDashing();
			}
		}
	}
}
