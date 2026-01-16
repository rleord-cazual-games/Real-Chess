using System;
using SonicDash.Analytics;
using SonicDash.Cameras;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.UI.Content;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class MainTrackMovementController
	{
		private enum State
		{
			Running = 0,
			Jumping = 1,
			Slamming = 2,
			Rolling = 3,
			Falling = 4,
			DeathRebounding = 5,
			DeathTrip = 6,
			DeathLayingOnTrack = 7,
			DeathFalling = 8,
			RailGrinding = 9,
			RailGrindingLaneChanging = 10,
			JumpingToRails = 11,
			SpringJump = 12,
			DecideResurrection = 13,
			Resurrecting = 14,
			AnimatedResurrecting = 15,
			DashFixedJump = 16,
			JumpingToEnerbeam = 17,
			PerformingIntro = 18,
			DashPadding = 19,
			RunIntoGap = 20
		}

		public enum CauseOfDeath
		{
			DeathNotDead = 0,
			DeathFall = 1,
			DeathOnTrack = 2,
			DeathTallCollision = 3
		}

		private enum FloorCheckResult
		{
			AboveTrack = 0,
			OnTrack = 1,
			BelowTrack = 2,
			FallingIntoGap = 3
		}

		private MainTrackMovementControllerParameters m_parameters;

		private StateMachine<State> m_stateMachine;

		private TrackRunner m_trackRunner;

		private float m_previousJumpHeight;

		private Vector3 m_previousPosition = Vector3.zero;

		private LightweightTransform m_previousVirtualTransform;

		private Vector3 m_accelerationStartDirection = Vector3.zero;

		private float m_lerpToTargetPosition = 1f;

		private CurveRunner m_jumpPattern;

		private CurveRunner m_slamPattern;

		private CurveRunner m_rollingPattern;

		private CurveRunner m_dashpaddingPattern;

		private CurveRunner m_accelerationCurve;

		private CurveRunner m_deathReboundPatternY;

		private CurveRunner m_deathTripPatternY;

		private Character m_character;

		private float m_fallingVelocity;

		private float m_initialFallVelocity;

		private float m_vulnerableToEnemysGracePeriodTimer;

		private CauseOfDeath m_causeOfDeath;

		private bool m_dashSegmentChecked;

		private int m_rollsInCurrentRollStreak;

		private float m_rollStreakCoolDownTimer;

		private float m_reviveSpeedMultiplierCountdown;

		private CharacterAnimationEvents m_characterAnimationEvents;

		private Vector3 m_sourceRevivePosition = Vector3.zero;

		private float m_dashFixedJumpLength;

		private float m_dashFixedJumpHeight;

		private float m_dashFixedJumpTime;

		private float m_dashFixedJumpVeriticalSpeed;

		private float m_deathFallTimer;

		private bool m_wasAboveTrack;

		private float m_jumpHeight;

		private Vector3 m_jumpDirection = Vector3.zero;

		private Vector3 m_jumpStartPosition;

		private float m_maxTime;

		private float m_apexTime;

		private float m_initialVeriticalSpeed;

		private bool m_abortingJump;

		private bool m_speedingUpToFullRun;

		private bool m_shortIntro;

		private TrackRunner.Direction? m_pendingInputDirection;

		private GameObject m_rollUnderAssistObstacle;

		private Vector3 m_springJumpStartPosition;

		private float m_springJumpVeriticalSpeed;

		private float m_apexHeight;

		public bool Enabled { get; set; }

		public bool TrackerPaused { get; set; }

		public float SpeedMultiplier { get; private set; }

		public bool IsRolling { get; private set; }

		public bool IsJumping
		{
			get
			{
				return m_stateMachine.getState() == 1;
			}
		}

		public bool IsSpringJumping
		{
			get
			{
				return m_stateMachine.getState() == 12;
			}
		}

		public bool IsSpringJumpingToRails
		{
			get
			{
				return m_stateMachine.getState() == 11;
			}
		}

		public bool IsRailHopping
		{
			get
			{
				return m_stateMachine.getState() == 10;
			}
		}

		public bool IsFallingState
		{
			get
			{
				return m_stateMachine.getState() == 4;
			}
		}

		public bool IsDeadState
		{
			get
			{
				return m_stateMachine.getState() == 7 || m_stateMachine.getState() == 5 || m_stateMachine.getState() == 6 || m_stateMachine.getState() == 8 || m_stateMachine.getState() == 13 || m_stateMachine.getState() == 20;
			}
		}

		public CauseOfDeath CauseOfDeathValue
		{
			get
			{
				return m_causeOfDeath;
			}
		}

		public CharacterAnimationEvents AnimationEvents
		{
			get
			{
				return m_characterAnimationEvents;
			}
		}

		public MainTrackMovementControllerParameters Parameters
		{
			get
			{
				return m_parameters;
			}
		}

		public TrackRunner TrackRunner
		{
			get
			{
				return m_trackRunner;
			}
		}

		public float JumpTimeLength
		{
			get
			{
				return m_parameters.m_jumpingHeight.keys[m_parameters.m_jumpingHeight.keys.Length - 1].time;
			}
		}

		public float JumpHeight
		{
			get
			{
				return m_parameters.m_jumpHeight;
			}
		}

		public float SpringJumpHeight
		{
			get
			{
				return m_parameters.m_springJumpArcHeight;
			}
		}

		public string StateName
		{
			get
			{
				return (m_stateMachine == null) ? "none" : m_stateMachine.getState().ToString();
			}
		}

		public void Initialise(Character character, SpeedDescriptor speedDescriptor)
		{
			m_character = character;
			MainTrackMovementControllerParametersOverride componentInChildren = character.GetComponentInChildren<MainTrackMovementControllerParametersOverride>();
			m_parameters = ((!(null == componentInChildren)) ? componentInChildren.m_mainTrackMovementParameters : MonoSingleton<CharacterDefaultParameters>.Instance.m_mainTrackMovementControllerParameters);
			SonicDash.Track.Track track = TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main);
			m_trackRunner = new TrackRunner(track, TrackPiece.Lane.Any, m_character.transform.position, speedDescriptor, m_parameters.m_laneChangeRatio, m_parameters.m_laneChangeRatioRails, m_parameters.m_laneChangeAcceptableHightLimit);
			m_jumpPattern = new CurveRunner(m_parameters.m_jumpingHeight, 0f, 1f);
			m_slamPattern = new CurveRunner(m_parameters.m_slamSpeed);
			m_rollingPattern = new CurveRunner(m_parameters.m_rollingSpeedMultiplier);
			m_dashpaddingPattern = new CurveRunner(m_parameters.m_dashpaddingSpeedMultiplier);
			m_dashpaddingPattern.Reset(m_dashpaddingPattern.GetDuration());
			m_accelerationCurve = new CurveRunner(m_parameters.m_postEventAcceleration, 0f, 1f);
			m_accelerationCurve.Reset(m_accelerationCurve.GetDuration());
			m_deathReboundPatternY = new CurveRunner(m_parameters.m_deathReboundVelocityY);
			m_deathTripPatternY = new CurveRunner(m_parameters.m_deathTripVelocityY);
			m_stateMachine = new StateMachine<State>(this);
			m_stateMachine.RegisterExtendedMethod("UpdateInput");
			m_stateMachine.RegisterExtendedMethod("GetMovementMultiplier");
			m_stateMachine.RegisterExtendedMethod("OnCollisionEnter");
			m_stateMachine.RegisterExtendedMethod("isVulnerableToEnemies");
			SpeedMultiplier = 0f;
			m_causeOfDeath = CauseOfDeath.DeathNotDead;
			m_characterAnimationEvents = m_character.GetComponentInChildren<CharacterAnimationEvents>();
		}

		public void Reset(Vector3 closestPostion, TrackPiece.Lane lane, SpeedDescriptor speedDescriptor)
		{
			SonicDash.Track.Track track = TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main);
			m_trackRunner = new TrackRunner(track, TrackPiece.Lane.Any, m_character.transform.position, speedDescriptor, m_parameters.m_laneChangeRatio, m_parameters.m_laneChangeRatioRails, m_parameters.m_laneChangeAcceptableHightLimit);
			m_character.CharacterRigidBody.position = m_trackRunner.Position;
			m_character.CharacterRigidBody.rotation = m_trackRunner.Orientation;
			m_previousPosition = m_character.CharacterRigidBody.position;
			m_trackRunner.Reset();
			m_stateMachine.SetState(0);
			m_accelerationCurve.Reset(m_accelerationCurve.GetDuration());
			m_jumpPattern.Reset(0f);
			m_slamPattern.Reset(0f);
			m_rollingPattern.Reset(0f);
			m_dashpaddingPattern.Reset(m_dashpaddingPattern.GetDuration());
			m_accelerationCurve.Reset(0f);
			m_reviveSpeedMultiplierCountdown = 0f;
			m_accelerationStartDirection = Vector3.zero;
			Enabled = true;
			m_causeOfDeath = CauseOfDeath.DeathNotDead;
		}

		public void SetReviveCountDown()
		{
			m_reviveSpeedMultiplierCountdown = m_parameters.m_speedMultiplierOnRevive.m_Duration;
			MonoSingleton<Combo>.Instance.ResumeTimer(m_reviveSpeedMultiplierCountdown);
		}

		public void ForceDeath()
		{
			m_stateMachine.SetState(5);
		}

		private void UpdateAutoJump()
		{
			if (m_character.TrackRunner.CurrentModifiedSpeed == 0f || (!MonoSingleton<Dashing>.Instance.IsDashing && !m_character.Invincibility.JustRespawned))
			{
				return;
			}
			if (m_character.CurrentPiece.PieceType == TrackPiece.Type.Gap && ((double)m_character.TrackRunner.SplineProgress > 0.25 || m_character.TrackRunner.isOverGap()) && (double)m_character.TrackRunner.SplineProgress < 0.5 && (m_stateMachine.getState() == 0 || m_stateMachine.getState() == 9 || m_stateMachine.getState() == 10))
			{
				if (m_character.CurrentPiece.Spline.KnotCount >= 3)
				{
					Vector3 location = m_character.CurrentPiece.Spline.GetKnotTransform(2).Location;
					m_dashFixedJumpLength = (Quaternion.Inverse(m_character.CurrentSegment.transform.rotation) * (location - m_character.CurrentPosition)).z;
					m_dashFixedJumpHeight = 0f;
					m_stateMachine.SetState(16);
				}
			}
			else if (m_character.TrackRunner.IsTargetLaneCurrentPositionGap(m_character.TrackRunner.GetTargetLane()) && m_character.TargetPiece.Spline.KnotCount >= 3)
			{
				Vector3 location2 = m_character.TargetPiece.Spline.GetKnotTransform(2).Location;
				m_dashFixedJumpLength = (Quaternion.Inverse(m_character.CurrentSegment.transform.rotation) * (location2 - m_character.CurrentPosition)).z;
				m_dashFixedJumpHeight = 0f;
				m_stateMachine.SetState(16);
			}
			if ((double)m_character.TrackRunner.SplineProgress < 0.25)
			{
				m_dashSegmentChecked = false;
			}
			else
			{
				if (m_dashSegmentChecked || !((double)m_character.TrackRunner.SplineProgress > 0.25) || m_stateMachine.getState() != 0)
				{
					return;
				}
				m_dashSegmentChecked = true;
				TrackSegment nextSegment = m_character.CurrentTrack.GetNextSegment(m_character.CurrentSegment);
				if (!(nextSegment != null))
				{
					return;
				}
				for (int i = 0; i < nextSegment.TrackObstacles.Count; i++)
				{
					if (nextSegment.DiffLevelWithPrevious(m_character.CurrentSegment, (int)m_character.CurrentLane.GetValueOrDefault()) < 0)
					{
						Vector3 vector = Quaternion.Inverse(nextSegment.transform.rotation) * (nextSegment.GetPiece(m_character.CurrentLane.GetValueOrDefault()).transform.position - m_character.CurrentPosition);
						m_dashFixedJumpLength = vector.z;
						m_dashFixedJumpHeight = vector.y;
						m_stateMachine.SetState(16);
						break;
					}
				}
			}
		}

		public void Update(float timeDelta)
		{
			if (!(null == m_character.CharacterRigidBody) && Enabled && m_character.EnableInput)
			{
				UpdateInput();
			}
		}

		public void FixedUpdate(float timeDelta)
		{
			m_rollStreakCoolDownTimer += Time.deltaTime;
			if (null == m_character.CharacterRigidBody)
			{
				return;
			}
			m_previousPosition = m_character.CharacterRigidBody.position;
			if (!Enabled)
			{
				return;
			}
			m_stateMachine.UpdateStateChanges();
			m_accelerationCurve.Update();
			m_vulnerableToEnemysGracePeriodTimer = Mathf.Max(m_vulnerableToEnemysGracePeriodTimer - Time.deltaTime, 0f);
			float num = 0f;
			if (!TrackerPaused)
			{
				num = GetMovementMultiplier();
				if (m_character.isOnRails())
				{
					num *= m_parameters.m_railsSpeedMultiplier;
				}
				if (m_reviveSpeedMultiplierCountdown > 0f)
				{
					m_reviveSpeedMultiplierCountdown -= timeDelta;
					if (m_reviveSpeedMultiplierCountdown < 0f)
					{
						m_reviveSpeedMultiplierCountdown = 0f;
					}
					float time = (m_parameters.m_speedMultiplierOnRevive.m_Duration - m_reviveSpeedMultiplierCountdown) / m_parameters.m_speedMultiplierOnRevive.m_Duration;
					float t = m_parameters.m_speedMultiplierOnRevive.m_ProgressCurve.Evaluate(time);
					t = Mathf.Lerp(m_parameters.m_speedMultiplierOnRevive.m_minSpeed, m_parameters.m_speedMultiplierOnRevive.m_MaxSpeed, t);
					num *= t;
				}
			}
			SpeedMultiplier = num;
			m_trackRunner.Update(m_character.CharacterRigidBody.position, num);
			m_lerpToTargetPosition += TimeDelta.Delta * 0.5f;
			m_lerpToTargetPosition = Mathf.Clamp01(m_lerpToTargetPosition);
			m_stateMachine.Update();
			CalculateVirtualTrackPosition(out m_previousVirtualTransform);
			if (!m_trackRunner.LaneValid)
			{
				UpdateInvalidState();
			}
			UpdateAutoJump();
		}

		public void TriggerDashpadding()
		{
			m_stateMachine.SetState(19, true);
		}

		public void RejoinTrack(Vector3 closestPosition, TrackPiece.Lane lane)
		{
			SonicDash.Track.Track track = TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main);
			m_trackRunner.RecalculatePosition(track, closestPosition, lane);
			m_lerpToTargetPosition = 0f;
			Vector3 accelerationStartDirection = m_character.CharacterRigidBody.position - m_previousPosition;
			m_accelerationStartDirection = accelerationStartDirection;
			CalculateVirtualTrackPosition(out m_previousVirtualTransform);
		}

		public void CancelLaneSwitch()
		{
			m_trackRunner.CancelSwitch();
		}

		public void TriggerDeathState(bool tripForward)
		{
			m_stateMachine.SetState((!tripForward) ? 5 : 6);
		}

		public void TriggerJumpToRails()
		{
			m_stateMachine.SetState(11);
		}

		public void TriggerSpringJump()
		{
			m_stateMachine.SetState(12);
		}

		public void TriggerRailGrinding()
		{
			m_stateMachine.SetState(9);
		}

		public void TriggerJumpToEnerbeam()
		{
			m_stateMachine.SetState(17);
		}

		public void TriggerIntro(bool shortVersion)
		{
			m_stateMachine.SetState(18);
			m_shortIntro = shortVersion;
		}

		public void TriggerLeaveIntro()
		{
			m_accelerationCurve.Reset(0f);
			m_speedingUpToFullRun = true;
		}

		public void TriggerFalling()
		{
			m_stateMachine.SetState(4);
		}

		private TrackRunner.Direction? UpdateInputSwitchLanes(bool simulateSwipeLeft = false, bool simulateSwipeRight = false)
		{
			float acceptableHeightDelta = m_character.CharacterRigidBody.position.y - m_trackRunner.Position.y;
			if ((SimpleGestureMonitor.Instance.SwipeLeftDetected || simulateSwipeLeft) && !MonoSingleton<FTUEManager>.Instance.LeftDisabled)
			{
				TrackPiece.Lane lane = TrackPiece.Lane.Right;
				if (m_trackRunner.GetCurrentLane() == TrackPiece.Lane.Right)
				{
					lane = TrackPiece.Lane.Middle;
				}
				else if (m_trackRunner.GetCurrentLane() == TrackPiece.Lane.Middle)
				{
					lane = TrackPiece.Lane.Left;
				}
				if (lane != TrackPiece.Lane.Right && MonoSingleton<Dashing>.Instance.IsDashing && m_trackRunner.IsTargetLaneCurrentPositionGap(lane))
				{
					return null;
				}
				if (m_trackRunner.SwitchLanes(TrackRunner.Direction.Left, false, acceptableHeightDelta))
				{
					return TrackRunner.Direction.Left;
				}
			}
			else if ((SimpleGestureMonitor.Instance.SwipeRightDetected || simulateSwipeRight) && !MonoSingleton<FTUEManager>.Instance.RightDisabled)
			{
				TrackPiece.Lane lane2 = TrackPiece.Lane.Left;
				if (m_trackRunner.GetCurrentLane() == TrackPiece.Lane.Left)
				{
					lane2 = TrackPiece.Lane.Middle;
				}
				else if (m_trackRunner.GetCurrentLane() == TrackPiece.Lane.Middle)
				{
					lane2 = TrackPiece.Lane.Right;
				}
				if (lane2 != TrackPiece.Lane.Left && MonoSingleton<Dashing>.Instance.IsDashing && m_trackRunner.IsTargetLaneCurrentPositionGap(lane2))
				{
					return null;
				}
				if (m_trackRunner.SwitchLanes(TrackRunner.Direction.Right, false, acceptableHeightDelta))
				{
					return TrackRunner.Direction.Right;
				}
			}
			return null;
		}

		private void UpdateInput()
		{
			m_stateMachine.CallExtendedMethod("UpdateInput");
		}

		private void RollIfPossible()
		{
			if (IsRollPossible())
			{
				m_stateMachine.SetState(3, true);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedRoll, 1L);
			}
		}

		private bool IsRollPossible()
		{
			if (MonoSingleton<Dashing>.Instance.IsDashing)
			{
				return false;
			}
			if (m_rollsInCurrentRollStreak >= m_parameters.m_numRollsPerRollStreak)
			{
				return false;
			}
			if (m_parameters.m_minTimeBetweenRollStreaks >= m_rollStreakCoolDownTimer)
			{
				return false;
			}
			if (MonoSingleton<FTUEManager>.Instance.RollDisabled)
			{
				return false;
			}
			return true;
		}

		public void ForceJump()
		{
			JumpIfPossible();
		}

		public void ForceRoll()
		{
			RollIfPossible();
		}

		public void ForceSlam()
		{
			SlamIfPossible();
		}

		private void JumpIfPossible()
		{
			if (!MonoSingleton<Dashing>.Instance.IsDashing && !MonoSingleton<FTUEManager>.Instance.JumpDisabled)
			{
				m_stateMachine.SetState(1);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.JumpedInTheAir, 1L);
			}
		}

		private void SlamIfPossible()
		{
			if (!MonoSingleton<Dashing>.Instance.IsDashing && !MonoSingleton<FTUEManager>.Instance.RollDisabled)
			{
				m_stateMachine.SetState(2);
			}
		}

		public void OnCollisionEnter(TrackCollisionController.CollisionData collisionData)
		{
			if (collisionData.m_result == TrackCollisionController.Result.Hard && collisionData.m_collider.transform.parent != null)
			{
				TrackObstacle componentInParent = collisionData.m_collider.GetComponentInParent<TrackObstacle>();
				if (componentInParent.m_type == TrackObstacle.Type.HalfHeightGapBlocker || componentInParent.m_type == TrackObstacle.Type.HeightGapBlocker)
				{
					m_causeOfDeath = CauseOfDeath.DeathTallCollision;
				}
			}
			m_stateMachine.CallExtendedMethod("OnCollisionEnter", collisionData);
		}

		public bool isVulnerabletoEnemies()
		{
			if (MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress)
			{
				return false;
			}
			if (m_vulnerableToEnemysGracePeriodTimer > 0f)
			{
				return false;
			}
			bool validResult;
			bool flag = m_stateMachine.CallExtendedMethod<bool>("isVulnerableToEnemies", out validResult);
			if (!validResult || flag)
			{
				return true;
			}
			return false;
		}

		public bool isAbleToResurrect()
		{
			return MonoSingleton<Team>.Instance.CanRevive(true) || MonoSingleton<Team>.Instance.CanRevive(false);
		}

		public bool IsResurrecting()
		{
			return m_stateMachine.getState() == 14 || m_stateMachine.getState() == 15;
		}

		public bool IsJumpingToEnerbeam()
		{
			return m_stateMachine.getState() == 17;
		}

		public bool IsSlamming()
		{
			return m_stateMachine.getState() == 2;
		}

		private void UpdateInvalidState()
		{
			if (m_trackRunner.TrackType != SonicDash.Track.Track.Type.Main)
			{
				RejoinTrack(TrackRunner.Position, TrackPiece.Lane.Any);
				m_stateMachine.SetState(4);
			}
		}

		private float GetMovementMultiplier()
		{
			bool validResult;
			float num = m_stateMachine.CallExtendedMethod<float>("GetMovementMultiplier", out validResult);
			if (!validResult)
			{
				num = 1f;
			}
			m_dashpaddingPattern.Update();
			if (m_stateMachine.getState() != 12)
			{
				if (MonoSingleton<Dashing>.Instance.IsDashing)
				{
					num *= MonoSingleton<Team>.Instance.CurrentCharacter.DashingSpeedMultiplier;
				}
				else if (!m_dashpaddingPattern.Finished)
				{
					num *= m_dashpaddingPattern.Evaluate();
				}
			}
			return num;
		}

		private void CalculateVirtualTrackPosition(out LightweightTransform transform)
		{
			Vector3 a = m_character.CharacterRigidBody.position + m_accelerationStartDirection;
			if (a.y < m_trackRunner.Position.y)
			{
				a.y = m_trackRunner.Position.y;
			}
			transform = default(LightweightTransform);
			transform.Location = Vector3.Lerp(a, m_trackRunner.Position, m_lerpToTargetPosition);
			transform.Orientation = m_trackRunner.Orientation;
		}

		private FloorCheckResult CheckForFloor(Vector3 position, out float distanceToTrack, bool landOnTrack, bool fallIfUnderTrack)
		{
			Vector3 vector = m_trackRunner.Position;
			if (m_trackRunner.ChangingLanes && m_trackRunner.ChangingLaneProgress > 0.5f)
			{
				vector = m_trackRunner.getLaneTransform(m_trackRunner.GetTargetLane()).Location;
			}
			float num = ((!m_character.isOverGap()) ? m_parameters.m_groundIntersectionTolerance : 0f);
			distanceToTrack = position.y - vector.y;
			bool flag = position.y < vector.y && Mathf.Abs(distanceToTrack) <= num;
			bool flag2 = position.y >= vector.y && Mathf.Abs(distanceToTrack) <= 0.01f;
			if (!m_character.isOverGap() && (flag || flag2))
			{
				if (landOnTrack)
				{
					m_stateMachine.SetState(m_character.isOnRails() ? 9 : 0);
					m_character.AnimationController.TriggerLanding();
				}
				return FloorCheckResult.OnTrack;
			}
			if (position.y < vector.y - num || (m_character.isOverGap() && (flag || flag2)))
			{
				if (fallIfUnderTrack)
				{
					if (position.y < m_trackRunner.getLowestTrackerPosition().y)
					{
						if (TrackRunner.GetCurrentTrack().TrackType == SonicDash.Track.Track.Type.Main)
						{
							if (m_character.IsDebugInvincible() || MonoSingleton<Dashing>.Instance.IsDashing)
							{
								return FloorCheckResult.OnTrack;
							}
							m_stateMachine.SetState(8);
						}
						else
						{
							RejoinTrack(position, TrackRunner.GetCurrentLane());
							m_stateMachine.SetState(4, true);
						}
					}
					else
					{
						m_stateMachine.SetState(4);
					}
				}
				return (!m_character.isOverGap()) ? FloorCheckResult.BelowTrack : FloorCheckResult.FallingIntoGap;
			}
			return FloorCheckResult.AboveTrack;
		}

		public void ResetToOrigin(Matrix4x4 resetTransform)
		{
			m_previousPosition = resetTransform.MultiplyPoint3x4(m_previousPosition);
			m_previousVirtualTransform.Location = resetTransform.MultiplyPoint3x4(m_previousVirtualTransform.Location);
			m_previousVirtualTransform.Orientation = QuaternionExtensions.ExtractRotationFromMatrix(ref resetTransform) * m_previousVirtualTransform.Orientation;
		}

		private void Enter_AnimatedResurrecting()
		{
			m_character.EnableInput = false;
			m_character.AnimationController.SetTailsReviveTrigger();
			m_sourceRevivePosition = m_character.TrackRunner.Position;
			m_character.TrackRunner.AdvanceCurrentLaneToNearestNonGap(m_character.transform.position);
			m_character.AnimationController.TriggerForceTailsRevive();
		}

		private void Exit_AnimatedResurrecting()
		{
			m_character.EnableInput = true;
		}

		private void Update_AnimatedResurrecting()
		{
			float num = ((m_causeOfDeath != CauseOfDeath.DeathFall) ? m_character.AnimationController.ReviveFromGroundAnimDuration : m_character.AnimationController.ReviveFromGapAnimDuration);
			float num2 = m_stateMachine.getTimeInState() / num;
			if (num2 > 1f)
			{
				MonoSingleton<MenuBloomTransition>.Instance.StartTransition(0.13f);
				m_character.ClearPlaceablesAfterRevive();
				HLEventDispatch.GenerateEvent("OnRevive", null);
				m_character.Revive();
				m_stateMachine.SetState(0);
			}
			else
			{
				float t = m_parameters.m_animatedReviveHorizontalMovement.Evaluate(num2);
				Vector3 position = Vector3.Lerp(m_sourceRevivePosition, m_character.TrackRunner.Position, t);
				m_character.transform.position = position;
			}
		}

		private float GetMovementMultiplier_AnimatedResurrecting()
		{
			return 0f;
		}

		private void Enter_DashFixedJump()
		{
			float num = -9.8f * m_parameters.m_dashFixedJumpGravityMultiplier;
			m_dashFixedJumpTime = m_dashFixedJumpLength / m_character.TrackRunner.CurrentModifiedSpeed;
			m_dashFixedJumpVeriticalSpeed = (m_dashFixedJumpHeight - 0.5f * num * m_dashFixedJumpTime * m_dashFixedJumpTime) / m_dashFixedJumpTime;
			m_character.AnimationController.EnterJump();
		}

		private void Update_DashFixedJump()
		{
			float num = -9.8f * m_parameters.m_dashFixedJumpGravityMultiplier;
			Vector3 position = m_character.CharacterRigidBody.position;
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 vector = transform.Location - m_character.CharacterRigidBody.position;
			vector -= Vector3.Project(vector, Vector3.up);
			position += vector;
			m_dashFixedJumpVeriticalSpeed += num * Time.deltaTime;
			position += Vector3.up * m_dashFixedJumpVeriticalSpeed * Time.deltaTime;
			m_dashFixedJumpTime -= Time.deltaTime;
			if (m_dashFixedJumpTime <= 0f)
			{
				m_stateMachine.SetState(m_character.isOnRails() ? 9 : 0);
				m_character.AnimationController.TriggerLanding();
			}
			m_character.CharacterRigidBody.MovePosition(position);
		}

		private void Exit_DashFixedJump()
		{
		}

		private float GetMovementMultiplier_DashFixedJump()
		{
			return 1f;
		}

		private void Enter_DashPadding()
		{
			m_dashpaddingPattern.Reset(0f);
			if (IsRolling)
			{
				m_character.AnimationController.TriggerRollPFX();
			}
			else
			{
				m_character.AnimationController.EnterRoll();
			}
			m_character.AnimationController.SetFall(0f);
			m_character.TrackCollisionController.EnableRollingCollider();
			IsRolling = true;
			m_rollsInCurrentRollStreak++;
		}

		private void Exit_DashPadding()
		{
			m_character.AnimationController.ExitRoll();
			m_character.TrackCollisionController.EnableStandardCollider();
			IsRolling = false;
			if (m_rollsInCurrentRollStreak > 1)
			{
				m_rollStreakCoolDownTimer = 0f;
			}
			m_rollsInCurrentRollStreak = 0;
			m_vulnerableToEnemysGracePeriodTimer = m_parameters.m_rollEnemyInvulnerabilityGraceTime;
		}

		private void UpdateInput_DashPadding()
		{
			UpdateInput_Rolling();
		}

		private void Update_DashPadding()
		{
			Update_Running();
			if (m_dashpaddingPattern.Finished)
			{
				UpdateLeaveRolling();
			}
		}

		private void OnCollisionEnter_DashPadding(TrackCollisionController.CollisionData data)
		{
		}

		private float GetMovementMultiplier_DashPadding()
		{
			return 1f;
		}

		private bool isVulnerableToEnemies_DashPadding()
		{
			return false;
		}

		private void Enter_DeathFalling()
		{
			m_deathFallTimer = 0f;
			m_fallingVelocity = m_initialFallVelocity;
			m_initialFallVelocity = 0f;
			m_character.AnimationController.SetFall(0f);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.Deaths, 1L);
			MonoSingleton<FTUEManager>.Instance.FirstRunTelemetry();
			m_character.BreakCombo(true);
		}

		private void Update_DeathFalling()
		{
			Vector3 position = m_character.CharacterRigidBody.position;
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 vector = transform.Location - m_character.CharacterRigidBody.position;
			vector -= Vector3.Project(vector, Vector3.up);
			position += vector;
			m_fallingVelocity -= m_parameters.m_fallingAcceleration * Time.deltaTime;
			Vector3 vector2 = Vector3.up * m_fallingVelocity * TimeDelta.Delta;
			position += vector2;
			m_character.CharacterRigidBody.MovePosition(position);
			m_deathFallTimer += Time.deltaTime;
			if (m_deathFallTimer > m_parameters.m_deathFallTime && m_character.IsAlive)
			{
				m_causeOfDeath = CauseOfDeath.DeathFall;
				if (isAbleToResurrect())
				{
					m_stateMachine.SetState(13);
					return;
				}
				m_character.GenerateOnPlayerDeathEvent();
				m_character.KillPlayer();
			}
		}

		private float GetMovementMultiplier_DeathFalling()
		{
			return 0f;
		}

		private void Enter_DeathLayingOnTrack()
		{
			m_character.AnimationController.TriggerDeathFinish();
			m_character.AnimationController.SetFall(0f);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.Deaths, 1L);
			MonoSingleton<FTUEManager>.Instance.FirstRunTelemetry();
		}

		private void Update_DeathLayingOnTrack()
		{
			if (MonoSingleton<BonusReviveController>.Instance.CanUseCharacterBonusRevive(m_character.GetCharacterType()))
			{
				m_stateMachine.SetState(13);
			}
			else if (m_stateMachine.getTimeInState() > m_parameters.m_deathLyingOnTrackDelay)
			{
				if (m_causeOfDeath != CauseOfDeath.DeathTallCollision)
				{
					m_causeOfDeath = CauseOfDeath.DeathOnTrack;
				}
				if (isAbleToResurrect())
				{
					m_stateMachine.SetState(13);
					return;
				}
				m_character.GenerateOnPlayerDeathEvent();
				m_character.KillPlayer();
			}
		}

		private float GetMovementMultiplier_DeathLayingOnTrack()
		{
			return 0f;
		}

		private void Enter_DeathRebounding()
		{
			m_character.AnimationController.TriggerReboundDeath();
			m_deathReboundPatternY.Reset(0f);
			m_character.AnimationController.SetFall(0f);
			m_character.BreakCombo(true);
		}

		private void Update_DeathRebounding()
		{
			m_deathReboundPatternY.Update();
			Vector3 direction = new Vector3(0f, m_deathReboundPatternY.Evaluate(), m_parameters.m_deathReboundZVelocity);
			Vector3 vector = m_character.transform.TransformDirection(direction) * Time.deltaTime;
			Vector3 vector2 = m_character.transform.position + vector;
			if (direction.y < 0f)
			{
				m_trackRunner.RecalculatePosition(m_trackRunner.GetCurrentTrack(), vector2, TrackPiece.Lane.Any);
				float distanceToTrack;
				switch (CheckForFloor(vector2, out distanceToTrack, false, false))
				{
				case FloorCheckResult.OnTrack:
				case FloorCheckResult.BelowTrack:
					m_stateMachine.SetState(7);
					vector2.y = m_trackRunner.Position.y;
					break;
				case FloorCheckResult.FallingIntoGap:
					m_stateMachine.SetState(8);
					break;
				}
			}
			m_character.transform.position = vector2;
		}

		private float GetMovementMultiplier_DeathRebounding()
		{
			return 0f;
		}

		private void Enter_DeathTrip()
		{
			m_character.AnimationController.TriggerTripDeath();
			m_deathTripPatternY.Reset(0f);
			m_character.AnimationController.SetFall(0f);
			m_character.BreakCombo(true);
		}

		private void Update_DeathTrip()
		{
			m_deathTripPatternY.Update();
			Vector3 direction = new Vector3(0f, m_deathTripPatternY.Evaluate(), m_character.TrackRunner.CurrentSpeed * m_parameters.m_deathTripZVelocitySpeedMultiplier);
			Vector3 vector = m_character.transform.TransformDirection(direction) * Time.deltaTime;
			Vector3 vector2 = m_character.transform.position + vector;
			if (direction.y < 0f)
			{
				m_trackRunner.RecalculatePosition(m_trackRunner.GetCurrentTrack(), vector2, TrackPiece.Lane.Any);
				float num = vector2.y - m_trackRunner.Position.y;
				if (!m_character.isOverGap() && (vector2.y < m_trackRunner.Position.y || num <= 0.01f))
				{
					m_stateMachine.SetState(7);
					vector2.y = m_trackRunner.Position.y;
				}
			}
			m_character.transform.position = vector2;
		}

		private float GetMovementMultiplier_DeathTrip()
		{
			return 0f;
		}

		private void Enter_DecideResurrection()
		{
			TrackRunner.IncreaseSpeed = false;
			m_character.GenerateOnPlayerDeathEvent();
			if (MonoSingleton<BonusReviveController>.Instance.UseCharacterBonusRevive(m_character.GetCharacterType()))
			{
				m_stateMachine.SetState(15);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.FreeCharacterAbilityRevive, 1L);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedRevive, 1L);
				Telemetry.A24_RunRevive("Free", "CharacterAbility", 0);
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_freerevive);
				return;
			}
			SpriteInstance instance;
			FreeReviveBehaviour freeReviveBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<FreeReviveBehaviour>(out instance);
			if ((bool)freeReviveBehaviour && freeReviveBehaviour.HasFreeRevive())
			{
				freeReviveBehaviour.UseFreeRevive();
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.FreeSpriteRevive, 1L);
				MonoSingleton<Team>.Instance.FreeRevive("Sprite Ability");
				int revivesUsed = freeReviveBehaviour.InitialNumRevives - freeReviveBehaviour.RevivesRemaining;
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.sprite_ingame_feedback, delegate(OverlayPage overlayPage)
				{
					((SpriteBehaviourOverlay)overlayPage).SetUpFreeReviveOverlay(instance.DisplayImage, instance.Parent.PrimaryColour, revivesUsed, freeReviveBehaviour.InitialNumRevives);
				});
			}
			else
			{
				m_character.EnableInput = false;
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.revive);
			}
		}

		public void Resurrect()
		{
			m_stateMachine.SetState(14);
		}

		public void ResurrectNoDialog()
		{
			m_stateMachine.SetState(14);
		}

		private float GetMovementMultiplier_DecideResurrection()
		{
			return 0f;
		}

		private void Enter_Falling()
		{
			m_fallingVelocity = m_initialFallVelocity;
			m_initialFallVelocity = 0f;
			m_wasAboveTrack = false;
			m_character.AnimationController.SetFall(2f);
		}

		private void Exit_Falling()
		{
			if (m_character.JumpDetector != null)
			{
				m_character.JumpDetector.gameObject.SetActive(false);
			}
		}

		private void UpdateInput_Falling()
		{
			UpdateInputSwitchLanes();
			if (!m_character.isOnRails() && SimpleGestureMonitor.Instance.SwipeDownDetected && !MonoSingleton<Dashing>.Instance.IsDashing && !MonoSingleton<FTUEManager>.Instance.RollDisabled)
			{
				m_stateMachine.SetState(2);
			}
		}

		private void Update_Falling()
		{
			Vector3 position = m_character.CharacterRigidBody.position;
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 vector = transform.Location - m_previousVirtualTransform.Location;
			vector -= Vector3.Project(vector, Vector3.up);
			position += vector;
			Vector3 vector2 = Vector3.Normalize(transform.Location - position);
			m_fallingVelocity -= m_parameters.m_fallingAcceleration * Time.deltaTime;
			Vector3 vector3 = -vector2 * m_fallingVelocity * TimeDelta.Delta;
			position += vector3;
			bool flag = false;
			float distanceToTrack;
			switch (CheckForFloor(position, out distanceToTrack, false, false))
			{
			case FloorCheckResult.AboveTrack:
				m_wasAboveTrack = true;
				break;
			case FloorCheckResult.BelowTrack:
				flag = true;
				if (m_wasAboveTrack || m_character.IsDebugInvincible() || MonoSingleton<Dashing>.Instance.IsDashing)
				{
					m_stateMachine.SetState(m_character.isOnRails() ? 9 : 0);
					m_character.AnimationController.TriggerLanding();
				}
				else if (TrackRunner.GetCurrentTrack().TrackType != SonicDash.Track.Track.Type.Main)
				{
					RejoinTrack(position, TrackRunner.GetCurrentLane());
				}
				else
				{
					m_stateMachine.SetState(8);
				}
				break;
			case FloorCheckResult.OnTrack:
				m_stateMachine.SetState(m_character.isOnRails() ? 9 : 0);
				m_character.AnimationController.TriggerLanding();
				flag = true;
				break;
			case FloorCheckResult.FallingIntoGap:
				flag = true;
				if (TrackRunner.GetCurrentTrack().TrackType != SonicDash.Track.Track.Type.Main)
				{
					RejoinTrack(position, TrackRunner.GetCurrentLane());
				}
				else
				{
					m_stateMachine.SetState(8);
				}
				break;
			}
			if (flag && CameraStateMachine.Instance.IsInState(CameraStates.EnerBeamFollowing))
			{
				CameraStateMachine.Instance.SetState(CameraStates.Following);
			}
			Quaternion rotation = m_character.CharacterRigidBody.rotation;
			Quaternion orientation = m_character.TrackRunner.Orientation;
			Vector3 view = orientation * Vector3.forward;
			orientation.SetLookRotation(view, Vector3.up);
			rotation = Quaternion.Lerp(rotation, orientation, Time.deltaTime * 4f);
			m_character.CharacterRigidBody.MovePosition(position);
			m_character.CharacterRigidBody.MoveRotation(rotation);
		}

		private void OnCollisionEnter_Falling(TrackCollisionController.CollisionData data)
		{
			Ray ray = new Ray(m_character.HeadBone.transform.position, m_character.transform.forward);
			RaycastHit hitInfo;
			if (data.m_collider.Raycast(ray, out hitInfo, 10f))
			{
				m_stateMachine.SetState(5);
			}
			else if (m_parameters.m_replaceTripWithSofthit)
			{
				m_character.TakeSoftHit(true);
			}
			else
			{
				m_stateMachine.SetState(6);
			}
		}

		private float GetMovementMultiplier_Falling()
		{
			return 1f;
		}

		private bool isVulnerableToEnemies_Falling()
		{
			return false;
		}

		private void Enter_Jumping()
		{
			m_jumpPattern.Reset(0f);
			m_previousJumpHeight = 0f;
			m_character.AnimationController.EnterJump();
			m_jumpHeight = m_parameters.m_jumpHeight;
			m_jumpDirection = m_character.TrackRunner.Orientation * Vector3.up;
			if (m_character.JumpDetector != null)
			{
				m_character.JumpDetector.gameObject.SetActive(true);
			}
		}

		private void UpdateInput_Jumping()
		{
			UpdateInputSwitchLanes();
			if (!m_character.isOnRails() && SimpleGestureMonitor.Instance.SwipeDownDetected)
			{
				SlamIfPossible();
			}
		}

		private void Update_Jumping()
		{
			m_jumpPattern.Update();
			Vector3 position = m_character.CharacterRigidBody.position;
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 vector = transform.Location - m_previousVirtualTransform.Location;
			vector -= Vector3.Project(vector, m_jumpDirection);
			position += vector;
			float num = m_jumpPattern.Evaluate();
			float num2 = num * m_jumpHeight;
			float num3 = num2 - m_previousJumpHeight;
			m_previousJumpHeight = num2;
			position += m_jumpDirection * num3;
			m_character.CharacterRigidBody.MovePosition(position);
			Quaternion rot = Quaternion.Euler(new Vector3(0f, m_trackRunner.Orientation.eulerAngles.y, 0f));
			m_character.CharacterRigidBody.MoveRotation(rot);
			float distanceToTrack;
			if (CheckForFloor(position, out distanceToTrack, true, false) != FloorCheckResult.OnTrack && m_jumpPattern.Finished)
			{
				m_stateMachine.SetState(4);
			}
		}

		private void OnCollisionEnter_Jumping(TrackCollisionController.CollisionData data)
		{
			Ray ray = new Ray(m_character.HeadBone.transform.position, m_character.transform.forward);
			RaycastHit hitInfo;
			if (data.m_collider.Raycast(ray, out hitInfo, 10f))
			{
				m_stateMachine.SetState(5);
			}
			else if (m_parameters.m_replaceTripWithSofthit)
			{
				m_character.TakeSoftHit(true);
			}
			else
			{
				m_stateMachine.SetState(6);
			}
		}

		private void Exit_Jumping()
		{
			if (m_stateMachine.GetPendingState() != 4 && m_character.JumpDetector != null)
			{
				m_character.JumpDetector.gameObject.SetActive(false);
			}
			m_character.AnimationController.ExitJump();
		}

		private float GetMovementMultiplier_Jumping()
		{
			return 1f;
		}

		private bool isVulnerableToEnemies_Jumping()
		{
			return false;
		}

		private void Enter_JumpingToEnerbeam()
		{
			m_character.AnimationController.JumpOnEnerbeam();
			LightingManager.Instance.SetCloudsActive(true);
		}

		private void Update_JumpingToEnerbeam()
		{
			float timeInState = m_stateMachine.getTimeInState();
			if (timeInState > m_character.EnerbeamLaunchTime)
			{
				m_character.MoveToBeam();
				CameraStateMachine.Instance.SetState(CameraStates.EnerBeamFollowing);
				return;
			}
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 location = transform.Location;
			if (Mathf.Abs(location.y - m_character.CharacterRigidBody.position.y) > 1f)
			{
				location.y = m_character.CharacterRigidBody.position.y;
			}
			m_character.CharacterRigidBody.MovePosition(location);
			m_character.CharacterRigidBody.MoveRotation(transform.Orientation);
		}

		private void Exit_JumpingToEnerbeam()
		{
		}

		private float GetMovementMultiplier_JumpingToEnerbeam()
		{
			return 1f;
		}

		private void Enter_JumpingToRails()
		{
			m_abortingJump = false;
			SonicDash.Track.Track track = TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Rails);
			TrackRunner.RecalculatePosition(track, m_character.transform.position, TrackPiece.Lane.Any);
			m_character.AnimationController.SetSpringToGround(false);
			m_character.AnimationController.GoingToRails();
			LightingManager.Instance.SetCloudsActive(true);
			m_jumpStartPosition = m_character.transform.position;
			float num = -9.8f * m_parameters.m_jumpToRailsGravityMultiplier;
			float num2 = (TrackRunner.Position - m_jumpStartPosition).y + m_parameters.m_jumpToRailsArcHeightAboveRails;
			float num3 = Mathf.Sqrt(-2f * num * num2);
			m_apexTime = (0f - num3) / num;
			float num4 = Mathf.Sqrt(2f * m_parameters.m_jumpToRailsArcHeightAboveRails / (0f - num));
			m_maxTime = num4 + m_apexTime;
			m_initialVeriticalSpeed = num3;
			m_character.EnterHighRails();
		}

		private void UpdateInput_JumpingToRails()
		{
			UpdateInputSwitchLanes();
		}

		private void Update_JumpingToRails()
		{
			Vector3 vector = TrackRunner.Position - m_jumpStartPosition;
			Vector3 vector2 = vector;
			vector2.y = 0f;
			float timeInState = m_stateMachine.getTimeInState();
			float num = -9.8f * m_parameters.m_jumpToRailsGravityMultiplier;
			float num2 = m_initialVeriticalSpeed * timeInState + 0.5f * num * timeInState * timeInState;
			float num3 = vector2.magnitude / m_maxTime;
			float num4 = num3 * timeInState;
			vector2.Normalize();
			Vector3 vector3 = vector2 * num4 + Vector3.up * num2;
			m_character.CharacterRigidBody.MovePosition(m_jumpStartPosition + vector3);
			m_character.AnimationController.SetSpringJumpValue((!(timeInState > m_apexTime)) ? (timeInState / m_apexTime) : ((timeInState - m_apexTime) / (m_maxTime - m_apexTime) + 1f));
			if (timeInState > m_maxTime)
			{
				m_character.AnimationController.TriggerLanding();
				m_stateMachine.SetState(9);
			}
		}

		private void Exit_JumpingToRails()
		{
			if (!m_abortingJump)
			{
				m_character.AnimationController.EnterRailGlide();
			}
			m_character.AnimationController.SetSpringJumpValue(0f);
		}

		private float GetMovementMultiplier_JumpingToRails()
		{
			return 0f;
		}

		private void Enter_PerformingIntro()
		{
			m_character.AnimationController.ExitJump();
			m_character.AnimationController.SetFall(0f);
			m_character.AnimationController.TriggerIntro(m_shortIntro);
			m_speedingUpToFullRun = false;
		}

		private void Update_PerformingIntro()
		{
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			m_character.CharacterRigidBody.MovePosition(transform.Location);
			m_character.CharacterRigidBody.MoveRotation(transform.Orientation);
			if (m_speedingUpToFullRun && m_accelerationCurve.Finished)
			{
				m_stateMachine.SetState(0);
			}
		}

		private void OnCollisionEnter_PerformingIntro(TrackCollisionController.CollisionData data)
		{
			m_stateMachine.SetState(5);
		}

		private float GetMovementMultiplier_PerformingIntro()
		{
			if (m_speedingUpToFullRun)
			{
				return Mathf.Lerp(m_parameters.m_introSpeedMultiplier, 1f, m_accelerationCurve.Evaluate());
			}
			return m_parameters.m_introSpeedMultiplier;
		}

		private void Enter_RailGrinding()
		{
			m_character.AnimationController.EnterRailGlide();
			m_character.AnimationController.ExitJump();
			m_character.AnimationController.SetFall(0f);
			m_character.CharacterRigidBody.MovePosition(TrackRunner.Position);
		}

		private void Exit_RailGrinding()
		{
			if (m_stateMachine.GetPendingState() != 10)
			{
				m_character.AnimationController.ExitRailGlide();
			}
		}

		private void UpdateInput_RailGrinding()
		{
			TrackRunner.Direction? direction = UpdateInputSwitchLanes();
			if (direction.HasValue && direction.HasValue)
			{
				switch (direction.Value)
				{
				case TrackRunner.Direction.Left:
				case TrackRunner.Direction.Right:
					m_stateMachine.SetState(10);
					break;
				}
			}
			if (SimpleGestureMonitor.Instance.SwipeUpDetected)
			{
				JumpIfPossible();
			}
		}

		private void Update_RailGrinding()
		{
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 location = transform.Location;
			if (Mathf.Abs(location.y - m_character.CharacterRigidBody.position.y) > 1f)
			{
				location.y = m_character.CharacterRigidBody.position.y;
			}
			if (m_stateMachine.HasPendingState())
			{
				location.y = m_character.CharacterRigidBody.position.y;
				m_character.CharacterRigidBody.MovePosition(location);
				m_character.CharacterRigidBody.MoveRotation(transform.Orientation);
				return;
			}
			if (!TrackRunner.ChangingLanes)
			{
				float distanceToTrack;
				switch (CheckForFloor(location, out distanceToTrack, false, false))
				{
				case FloorCheckResult.AboveTrack:
					m_stateMachine.SetState(4);
					location.y = m_character.CharacterRigidBody.position.y;
					break;
				case FloorCheckResult.OnTrack:
				case FloorCheckResult.BelowTrack:
					if (m_character.TrackRunner.LaneValid && !m_character.isOnRails())
					{
						m_stateMachine.SetState(0);
					}
					location.y -= distanceToTrack;
					break;
				}
			}
			m_character.CharacterRigidBody.MovePosition(location);
			m_character.CharacterRigidBody.MoveRotation(transform.Orientation);
		}

		private void Enter_RailGrindingLaneChanging()
		{
			m_character.AnimationController.TriggerRailsHop();
			m_character.AnimationController.ExitRailGlide();
			m_pendingInputDirection = null;
		}

		private void Exit_RailGrindingLaneChanging()
		{
			if (m_pendingInputDirection.HasValue)
			{
				bool simulateSwipeLeft = m_pendingInputDirection.Value == TrackRunner.Direction.Left;
				bool simulateSwipeRight = m_pendingInputDirection.Value == TrackRunner.Direction.Right;
				if (UpdateInputSwitchLanes(simulateSwipeLeft, simulateSwipeRight).HasValue)
				{
					m_stateMachine.SetState(10, true);
				}
				m_pendingInputDirection = null;
			}
			else if (m_stateMachine.GetPendingState() != 9)
			{
				m_character.AnimationController.ExitRailGlide();
			}
		}

		private void UpdateInput_RailGrindingLaneChanging()
		{
			if (SimpleGestureMonitor.Instance.SwipeLeftDetected)
			{
				m_pendingInputDirection = TrackRunner.Direction.Left;
			}
			else if (SimpleGestureMonitor.Instance.SwipeRightDetected)
			{
				m_pendingInputDirection = TrackRunner.Direction.Right;
			}
		}

		private void Update_RailGrindingLaneChanging()
		{
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 position = transform.Location;
			if (TrackRunner.ChangingLanes)
			{
				Vector3 location = m_character.TrackRunner.getLaneTransform(TrackRunner.GetCurrentLane()).Location;
				Vector3 location2 = m_character.TrackRunner.getLaneTransform(TrackRunner.GetTargetLane()).Location;
				Vector3 vector = Vector3.Lerp(location, location2, TrackRunner.ChangingLaneProgress);
				float num = m_parameters.m_railsLaneChangeJumpHeight.Evaluate(TrackRunner.ChangingLaneProgress);
				vector += Vector3.up * num;
				position = vector;
			}
			else
			{
				HandleGridingFloorCheck(ref position);
			}
			m_character.CharacterRigidBody.MovePosition(position);
			m_character.CharacterRigidBody.MoveRotation(transform.Orientation);
		}

		private void HandleGridingFloorCheck(ref Vector3 position)
		{
			float distanceToTrack;
			switch (CheckForFloor(position, out distanceToTrack, true, false))
			{
			case FloorCheckResult.AboveTrack:
				m_stateMachine.SetState(4);
				position.y = m_character.CharacterRigidBody.position.y;
				break;
			case FloorCheckResult.OnTrack:
			case FloorCheckResult.BelowTrack:
				position.y -= distanceToTrack;
				break;
			}
		}

		private void Enter_Resurrecting()
		{
			m_character.TrackRunner.AdvanceCurrentLaneToNearestNonGap(m_character.transform.position);
			MonoSingleton<MenuBloomTransition>.Instance.StartTransition(0.13f);
			m_character.ClearPlaceablesAfterRevive();
			HLEventDispatch.GenerateEvent("OnRevive", null);
			m_character.Revive();
			m_stateMachine.SetState(0);
			m_character.AnimationController.Reset();
			m_character.AnimationController.Revive();
		}

		private void Exit_Resurrecting()
		{
			m_character.EnableInput = true;
		}

		private float GetMovementMultiplier_Resurrecting()
		{
			return 0f;
		}

		private void Enter_Rolling()
		{
			m_rollingPattern.Reset(0f);
			if (IsRolling)
			{
				m_character.AnimationController.TriggerRollPFX();
			}
			else
			{
				m_character.AnimationController.EnterRoll();
			}
			if (m_character.GetCharacterType() == CharacterDefines.Type.Shadow)
			{
				MonoSingleton<ShadowMineSweepController>.Instance.SpawnAttack();
			}
			m_character.AnimationController.SetFall(0f);
			m_character.TrackCollisionController.EnableRollingCollider();
			IsRolling = true;
			m_rollsInCurrentRollStreak++;
			m_rollUnderAssistObstacle = null;
		}

		private void Exit_Rolling()
		{
			m_character.AnimationController.ExitRoll();
			m_character.TrackCollisionController.EnableStandardCollider();
			IsRolling = false;
			if (m_rollsInCurrentRollStreak > 1)
			{
				m_rollStreakCoolDownTimer = 0f;
			}
			m_rollsInCurrentRollStreak = 0;
			m_vulnerableToEnemysGracePeriodTimer = m_parameters.m_rollEnemyInvulnerabilityGraceTime;
		}

		private void UpdateInput_Rolling()
		{
			UpdateInputSwitchLanes();
			if (SimpleGestureMonitor.Instance.SwipeUpDetected)
			{
				JumpIfPossible();
			}
			if (SimpleGestureMonitor.Instance.SwipeDownDetected && IsRollPossible())
			{
				Enter_Rolling();
			}
		}

		private void Update_Rolling()
		{
			Update_Running();
			m_rollingPattern.Update();
			if (m_rollingPattern.Finished)
			{
				UpdateLeaveRolling();
			}
		}

		private GameObject GetClosestObjectToRollUnder(Vector3 direction, float angle)
		{
			BitFlags32 typeFlags = 0;
			typeFlags.setIndex(2, true);
			typeFlags.setIndex(3, true);
			float distance = TrackRunner.CurrentSpeed * m_parameters.m_rollUnderAssistTime;
			float closestDistance;
			TrackObstacle nearestObstacleInArc = TrackRunner.GetCurrentTrack().GetNearestObstacleInArc(TrackRunner.GetCurrentSegment(), m_character.CharacterRigidBody.position, direction, 90f, distance, TrackRunner.GetCurrentLane(), typeFlags, out closestDistance);
			float closestDistance2;
			Enemy closestEnemyOfTypeInArc = Enemy.GetClosestEnemyOfTypeInArc(m_character.CharacterRigidBody.position, direction, angle, distance, Enemy.Kind.Bee, TrackRunner.GetCurrentLane(), out closestDistance2);
			if (closestEnemyOfTypeInArc != null && closestEnemyOfTypeInArc != null)
			{
				return (!(closestDistance2 < closestDistance)) ? nearestObstacleInArc.gameObject : closestEnemyOfTypeInArc.gameObject;
			}
			if (closestEnemyOfTypeInArc != null)
			{
				return closestEnemyOfTypeInArc.gameObject;
			}
			if (nearestObstacleInArc != null)
			{
				return nearestObstacleInArc.gameObject;
			}
			return null;
		}

		private void UpdateLeaveRolling()
		{
			if (m_rollUnderAssistObstacle == null)
			{
				BitFlags32 bitFlags = 0;
				bitFlags.setIndex(2, true);
				bitFlags.setIndex(3, true);
				Vector3 forward = m_character.CharacterRigidBody.transform.forward;
				GameObject closestObjectToRollUnder = GetClosestObjectToRollUnder(forward, 90f);
				if (closestObjectToRollUnder != null)
				{
					m_rollUnderAssistObstacle = closestObjectToRollUnder;
					return;
				}
				closestObjectToRollUnder = GetClosestObjectToRollUnder(-forward, 90f);
				if (closestObjectToRollUnder != null)
				{
					m_rollUnderAssistObstacle = closestObjectToRollUnder;
				}
				else
				{
					m_stateMachine.SetState(0);
				}
			}
			else
			{
				float num = Vector3.Dot(m_character.CharacterRigidBody.transform.forward, m_rollUnderAssistObstacle.transform.position - m_character.CharacterRigidBody.position);
				if (num < 0f && (m_rollUnderAssistObstacle.transform.position - m_character.CharacterRigidBody.position).sqrMagnitude > Mathf.Pow(TrackSettings.GridSize * 0.5f, 2f))
				{
					m_stateMachine.SetState(0);
				}
			}
		}

		private void OnCollisionEnter_Rolling(TrackCollisionController.CollisionData data)
		{
			m_stateMachine.SetState(5);
		}

		private float GetMovementMultiplier_Rolling()
		{
			return m_rollingPattern.Evaluate();
		}

		private bool isVulnerableToEnemies_Rolling()
		{
			return false;
		}

		private void Enter_RunIntoGap()
		{
			m_deathFallTimer = 0f;
			m_character.AnimationController.SetFall(0f);
			m_character.AnimationController.TriggerFallIntoGap();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.Deaths, 1L);
			MonoSingleton<FTUEManager>.Instance.FirstRunTelemetry();
			m_character.BreakCombo(true);
		}

		private void Update_RunIntoGap()
		{
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			m_character.CharacterRigidBody.MovePosition(transform.Location);
			m_deathFallTimer += Time.deltaTime;
			if (m_deathFallTimer > m_parameters.m_deathFallTime && m_character.IsAlive)
			{
				m_causeOfDeath = CauseOfDeath.DeathFall;
				if (isAbleToResurrect())
				{
					m_stateMachine.SetState(13);
					return;
				}
				m_character.GenerateOnPlayerDeathEvent();
				m_character.KillPlayer();
			}
		}

		private float GetMovementMultiplier_RunIntoGap()
		{
			return 0f;
		}

		private void UpdateInput_Running()
		{
			UpdateInputSwitchLanes();
			if (SimpleGestureMonitor.Instance.SwipeUpDetected)
			{
				JumpIfPossible();
			}
			else if (SimpleGestureMonitor.Instance.SwipeDownDetected)
			{
				RollIfPossible();
			}
		}

		private void Enter_Running()
		{
			m_character.AnimationController.ExitJump();
			m_character.AnimationController.SetFall(0f);
			m_character.transform.position = TrackRunner.Position;
			if (m_character.JumpDetector != null)
			{
				m_character.JumpDetector.gameObject.SetActive(false);
			}
		}

		private void Update_Running()
		{
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 location = transform.Location;
			if (Mathf.Abs(location.y - m_character.CharacterRigidBody.position.y) > 1f)
			{
				location.y = m_character.CharacterRigidBody.position.y;
			}
			if (m_stateMachine.HasPendingState())
			{
				location.y = m_character.CharacterRigidBody.position.y;
				m_character.CharacterRigidBody.position = location;
				m_character.CharacterRigidBody.rotation = transform.Orientation;
				return;
			}
			float distanceToTrack;
			switch (CheckForFloor(location, out distanceToTrack, false, false))
			{
			case FloorCheckResult.AboveTrack:
				m_stateMachine.SetState(4);
				location.y = m_character.CharacterRigidBody.position.y;
				break;
			case FloorCheckResult.OnTrack:
			case FloorCheckResult.BelowTrack:
				if (m_character.TrackRunner.LaneValid && m_character.isOnRails())
				{
					m_stateMachine.SetState(9);
				}
				location.y -= distanceToTrack;
				break;
			case FloorCheckResult.FallingIntoGap:
				m_stateMachine.SetState(20);
				break;
			}
			m_character.CharacterRigidBody.MovePosition(location);
			m_character.CharacterRigidBody.MoveRotation(transform.Orientation);
		}

		private void OnCollisionEnter_Running(TrackCollisionController.CollisionData data)
		{
			m_stateMachine.SetState(5);
		}

		private float GetMovementMultiplier_Running()
		{
			return 1f;
		}

		private void Enter_Slamming()
		{
			m_slamPattern.Reset(0f);
			m_character.AnimationController.ExitJump();
			m_character.AnimationController.EnterRoll();
			m_character.AnimationController.TriggerSlam();
		}

		private void Exit_Slamming()
		{
			if (m_stateMachine.GetPendingState() != 3)
			{
				m_character.AnimationController.ExitRoll();
			}
		}

		private void UpdateInput_Slamming()
		{
			UpdateInputSwitchLanes();
		}

		private void Update_Slamming()
		{
			m_slamPattern.Update();
			Vector3 position = m_character.CharacterRigidBody.position;
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 vector = transform.Location - m_previousVirtualTransform.Location;
			vector -= Vector3.Project(vector, Vector3.up);
			position += vector;
			float num = m_slamPattern.Evaluate();
			Vector3 vector2 = Vector3.down * num * TimeDelta.Delta;
			position += vector2;
			float distanceToTrack;
			switch (CheckForFloor(position, out distanceToTrack, false, false))
			{
			case FloorCheckResult.OnTrack:
			case FloorCheckResult.BelowTrack:
				position.y = m_trackRunner.Position.y;
				m_character.AnimationController.TriggerSlamEnd();
				RollIfPossible();
				HLEventDispatch.GenerateEvent("OnGroundSlam");
				break;
			case FloorCheckResult.FallingIntoGap:
				m_stateMachine.SetState(4);
				break;
			}
			m_character.CharacterRigidBody.MovePosition(position);
		}

		private void OnCollisionEnter_Slamming(TrackCollisionController.CollisionData data)
		{
			m_stateMachine.SetState(5);
		}

		private float GetMovementMultiplier_Slamming()
		{
			return 1f;
		}

		private bool isVulnerableToEnemies_Slamming()
		{
			return false;
		}

		private void Enter_SpringJump()
		{
			float num = -9.8f * m_parameters.m_springJumpGravityMultiplier;
			m_springJumpStartPosition = m_character.transform.position;
			m_apexHeight = m_springJumpStartPosition.y + m_parameters.m_springJumpArcHeight;
			m_character.AnimationController.SetSpringToGround(true);
			m_springJumpVeriticalSpeed = Mathf.Sqrt(-2f * num * m_parameters.m_springJumpArcHeight);
			CameraStateMachine.Instance.SetState(CameraStates.SpringJumping);
		}

		private void UpdateInput_SpringJump()
		{
			UpdateInputSwitchLanes();
			if (SimpleGestureMonitor.Instance.SwipeDownDetected)
			{
				SlamIfPossible();
			}
		}

		private void Update_SpringJump()
		{
			float num = -9.8f * m_parameters.m_springJumpGravityMultiplier;
			Vector3 position = m_character.CharacterRigidBody.position;
			LightweightTransform transform;
			CalculateVirtualTrackPosition(out transform);
			Vector3 vector = transform.Location - m_character.CharacterRigidBody.position;
			vector -= Vector3.Project(vector, Vector3.up);
			position += vector;
			m_springJumpVeriticalSpeed += num * Time.deltaTime;
			position += Vector3.up * m_springJumpVeriticalSpeed * Time.deltaTime;
			if (m_springJumpVeriticalSpeed <= 0f)
			{
				float y = TrackRunner.Position.y;
				float springJumpValue = Mathf.Abs(m_apexHeight - position.y) / Mathf.Abs(m_apexHeight - y) + 1f;
				m_character.AnimationController.SetSpringJumpValue(springJumpValue);
				float distanceToTrack;
				switch (CheckForFloor(position, out distanceToTrack, false, false))
				{
				case FloorCheckResult.OnTrack:
				case FloorCheckResult.BelowTrack:
					m_stateMachine.SetState(m_character.isOnRails() ? 9 : 0);
					m_character.AnimationController.TriggerLanding();
					break;
				case FloorCheckResult.FallingIntoGap:
					m_stateMachine.SetState(8);
					break;
				}
			}
			else
			{
				float springJumpValue2 = Mathf.Clamp01((position.y - m_springJumpStartPosition.y) / m_parameters.m_springJumpArcHeight);
				m_character.AnimationController.SetSpringJumpValue(springJumpValue2);
			}
			m_character.CharacterRigidBody.MovePosition(position);
			LightWeightRingStreak.MagnetizeRingsAheadAndBehindAtDistanceFromCharacter(position, 2f, 0.1f, Magnetizer.MagneticObject.All, m_character.transform.forward, 0.5f);
		}

		private void Exit_SpringJump()
		{
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.Touchdown, 1f);
			m_character.AnimationController.SetSpringJumpValue(0f);
		}

		private float GetMovementMultiplier_SpringJump()
		{
			return 1f;
		}
	}
}
