using System;
using SonicDash.Splines;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player
{
	public class TrackRunner
	{
		public enum Direction
		{
			Left = 0,
			Right = 1
		}

		[Flags]
		public enum Flags
		{
			Initialised = 1,
			SwitchingLanes = 2,
			SwitchingLanesComplete = 4,
			RepeatLaneSwitch = 8,
			TrackValid = 0x10,
			LaneValid = 0x20,
			Gap = 0x40
		}

		private class Trackers
		{
			public Vector3 m_position = Vector3.zero;

			public Quaternion m_orientation = Quaternion.identity;

			public Vector3 m_lastKnownDirection = Vector3.zero;

			private TrackPiece.Lane m_lane = TrackPiece.Lane.Middle;

			private Tracker m_tracker;

			private TrackSegment m_segment;

			private TrackPiece m_piece;

			private BaseSpline m_nextSpline;

			private BaseSpline m_spline;

			private TrackSegment m_lastSegment;

			private KnotTrackType.Type m_lastKnotTrackType;

			private int m_lastKnotIndex;

			public bool Valid
			{
				get
				{
					return m_piece != null && m_segment != null && m_spline != null;
				}
			}

			public bool GoingReverse { get; set; }

			public Tracker Tracker
			{
				get
				{
					return m_tracker;
				}
			}

			public TrackPiece.Lane Lane
			{
				get
				{
					return m_lane;
				}
			}

			public TrackSegment Segment
			{
				get
				{
					return m_segment;
				}
			}

			public TrackPiece Piece
			{
				get
				{
					return m_piece;
				}
			}

			public BaseSpline NextSpline
			{
				get
				{
					return m_nextSpline;
				}
			}

			public BaseSpline CurrentSpline
			{
				get
				{
					return m_spline;
				}
			}

			public Trackers(Vector3 position, TrackPiece.Lane lane, SonicDash.Track.Track track, TrackSegment segment)
			{
				m_lane = lane;
				SetSegment(track, segment);
				BaseSpline.SplinePosition position2 = CurrentSpline.FindNearestPointOnSpline(position);
				m_tracker = new Tracker();
				SetPosition(position2);
			}

			public void SetSegment(SonicDash.Track.Track track, TrackSegment segment)
			{
				m_lastSegment = m_segment;
				m_spline = null;
				m_segment = null;
				m_piece = null;
				m_nextSpline = null;
				m_segment = segment;
				if (m_segment == null)
				{
					return;
				}
				m_piece = m_segment.GetPiece(m_lane);
				if (!(m_piece == null))
				{
					m_spline = m_piece.GetComponentInChildren<BaseSpline>();
					m_lastKnotIndex = 0;
					if (m_tracker != null && !(m_spline == null))
					{
						SetPosition(m_spline.FindNearestPointOnSpline(m_position));
					}
				}
			}

			public void FindNextSpline(SonicDash.Track.Track track)
			{
				m_nextSpline = null;
				TrackSegment trackSegment = ((!GoingReverse) ? track.GetNextSegment(Segment) : track.GetPreviousSegment(Segment));
				if (!(trackSegment == null))
				{
					TrackPiece piece = trackSegment.GetPiece(m_lane);
					if (!(piece == null))
					{
						m_nextSpline = piece.GetComponentInChildren<BaseSpline>();
					}
				}
			}

			public void SetPosition(BaseSpline.SplinePosition position)
			{
				m_tracker.Reset(position);
				Tracker.GetTransform(ref m_position, ref m_orientation);
			}

			public KnotTrackType.Type LastKnotTrackType()
			{
				BaseSpline.SplinePosition splinePosition = m_tracker.GetSplinePosition();
				if (m_lastSegment != m_segment || splinePosition.m_knotIndex != m_lastKnotIndex)
				{
					int num = splinePosition.m_knotIndex;
					if (num < splinePosition.m_spline.KnotCount - 1 && splinePosition.m_spline.GetKnotTransform(num).Location == splinePosition.m_spline.GetKnotTransform(num + 1).Location)
					{
						num++;
					}
					m_lastKnotTrackType = splinePosition.m_spline.GetKnotType(num);
					m_lastKnotIndex = splinePosition.m_knotIndex;
				}
				return m_lastKnotTrackType;
			}
		}

		private SonicDash.Track.Track m_parentTrack;

		private Trackers[] m_splineTrackers = new Trackers[3];

		private CurveRunner m_laneChangeRatio;

		private CurveRunner m_laneChangeRatioRails;

		private SpeedDescriptor m_movementSpeedDescriptor;

		private TrackPiece.Lane m_currentLane = TrackPiece.Lane.Middle;

		private TrackPiece.Lane m_targetLane = TrackPiece.Lane.Middle;

		private Direction m_lastSwitchDirection;

		private float m_laneChangeAcceptableHightLimit = 0.2f;

		private float m_laneChangeUnderneathHeightValue = 1f;

		private Flags m_flags;

		private CurveRunner m_currentLaneChangingPattern;

		private bool m_doingForcedChange;

		private const float DebugAdjacentTrackerSize = 0.2f;

		private const float DebugCurrentTrackerSize = 0.3f;

		private const float DebugTrackerPositionSize = 0.5f;

		private const float DebugAxisOffset = 0.25f;

		private const float DebugAxisLength = 0.7f;

		public Vector3 Position { get; private set; }

		public Quaternion Orientation { get; private set; }

		public Vector3 Up { get; private set; }

		public Vector3 Forward { get; private set; }

		public Vector3 Right { get; private set; }

		public bool ChangingLanes
		{
			get
			{
				return (m_flags & Flags.SwitchingLanes) != 0;
			}
		}

		public bool ChangingLanesComplete
		{
			get
			{
				return (m_flags & Flags.SwitchingLanesComplete) != 0;
			}
		}

		public float ChangingLaneProgress
		{
			get
			{
				return (!ChangingLanes) ? 1f : m_currentLaneChangingPattern.Progress;
			}
		}

		public Direction ChangingLanesDirection
		{
			get
			{
				return m_lastSwitchDirection;
			}
		}

		public float CurrentSpeed { get; private set; }

		public float CurrentModifiedSpeed { get; private set; }

		public SonicDash.Track.Track.Type TrackType
		{
			get
			{
				return m_parentTrack.TrackType;
			}
		}

		public bool TrackValid
		{
			get
			{
				return (m_flags & Flags.TrackValid) != 0;
			}
		}

		public bool LaneValid
		{
			get
			{
				return (m_flags & Flags.LaneValid) != 0;
			}
		}

		public bool IsGap
		{
			get
			{
				return (m_flags & Flags.Gap) != 0;
			}
		}

		public bool IncreaseSpeed { get; set; }

		public bool ForceNextSegmentMiddle { get; set; }

		public float SplineProgress
		{
			get
			{
				Trackers activeTracker = ActiveTracker;
				return activeTracker.Tracker.SplineRatio;
			}
		}

		public bool SetToMiddleLaneOnNextSegment { get; set; }

		private Trackers ActiveTracker
		{
			get
			{
				return m_splineTrackers[(int)m_currentLane];
			}
		}

		private Trackers TargetTracker
		{
			get
			{
				return m_splineTrackers[(int)m_targetLane];
			}
		}

		public TrackRunner(SonicDash.Track.Track trackToRun, TrackPiece.Lane lane, Vector3 position, SpeedDescriptor speedDescriptor, AnimationCurve laneChangeRatio, AnimationCurve laneChangeRatioRails, float laneChangeAcceptableHightLimit)
		{
			m_parentTrack = trackToRun;
			Position = position;
			Orientation = Quaternion.identity;
			IncreaseSpeed = true;
			Up = Vector3.up;
			Forward = Vector3.forward;
			Right = Vector3.right;
			if (laneChangeRatio != null)
			{
				m_laneChangeRatio = new CurveRunner(laneChangeRatio, 1f);
			}
			if (laneChangeRatioRails != null)
			{
				m_laneChangeRatioRails = new CurveRunner(laneChangeRatioRails, 1f);
			}
			m_movementSpeedDescriptor = speedDescriptor;
			m_laneChangeAcceptableHightLimit = laneChangeAcceptableHightLimit;
			SetUpRunner(lane);
		}

		public bool isOverGap()
		{
			return IsGap;
		}

		public LightweightTransform getLaneTransform(TrackPiece.Lane lane)
		{
			Trackers trackers = m_splineTrackers[(int)lane];
			return new LightweightTransform(trackers.m_position, trackers.m_orientation);
		}

		public void Update(Vector3 runnersPosition)
		{
			Update(runnersPosition, 1f);
		}

		public void Update(Vector3 runnersPosition, float speedMultiplier)
		{
			m_flags &= ~Flags.SwitchingLanesComplete;
			m_flags &= ~Flags.TrackValid;
			m_flags &= ~Flags.LaneValid;
			m_flags &= ~Flags.Gap;
			bool flag = false;
			CurrentSpeed = m_movementSpeedDescriptor.GetSpeed();
			CurrentModifiedSpeed = CurrentSpeed * speedMultiplier;
			float currentModifiedSpeed = CurrentModifiedSpeed;
			for (int i = 0; i < m_splineTrackers.Length; i++)
			{
				m_splineTrackers[i].GoingReverse = currentModifiedSpeed < 0f;
				m_splineTrackers[i].Tracker.IsReverse = currentModifiedSpeed < 0f;
			}
			currentModifiedSpeed = Mathf.Abs(currentModifiedSpeed);
			bool flag2 = true;
			if (ActiveTracker.NextSpline == null)
			{
				ActiveTracker.FindNextSpline(m_parentTrack);
			}
			if (ActiveTracker.Valid)
			{
				flag = ActiveTracker.Tracker.AdvanceAlongSpline(currentModifiedSpeed, ActiveTracker.NextSpline);
				if (flag)
				{
					for (int j = 0; j < m_splineTrackers.Length; j++)
					{
						MoveOntoNextSegment(m_splineTrackers[j]);
					}
				}
				if (ActiveTracker.Valid)
				{
					Vector3 position = ActiveTracker.m_position;
					ActiveTracker.Tracker.GetTransform(ref ActiveTracker.m_position, ref ActiveTracker.m_orientation);
					ActiveTracker.m_lastKnownDirection = ActiveTracker.m_position - position;
					flag2 = false;
				}
				else
				{
					ActiveTracker.m_lastKnownDirection.Normalize();
				}
			}
			if (flag2)
			{
				float num = currentModifiedSpeed * TimeDelta.Independent;
				ActiveTracker.m_position += ActiveTracker.m_lastKnownDirection * num;
			}
			for (int k = 0; k < m_splineTrackers.Length; k++)
			{
				if (ActiveTracker != m_splineTrackers[k])
				{
					GetNoneActiveLanePosition(m_splineTrackers[k]);
				}
			}
			if (SetToMiddleLaneOnNextSegment && flag)
			{
				SetToMiddleLane();
				SetToMiddleLaneOnNextSegment = false;
			}
			else
			{
				UpdateTransform();
			}
			if (flag2 && ActiveTracker.NextSpline != null)
			{
				bool flag3 = false;
				if (ActiveTracker.m_lastKnownDirection == Vector3.forward)
				{
					if (ActiveTracker.m_position.z > ActiveTracker.NextSpline.transform.position.z)
					{
						flag3 = true;
					}
				}
				else if (ActiveTracker.m_lastKnownDirection == Vector3.back)
				{
					if (ActiveTracker.m_position.z < ActiveTracker.NextSpline.transform.position.z)
					{
						flag3 = true;
					}
				}
				else if (ActiveTracker.m_lastKnownDirection == Vector3.left)
				{
					if (ActiveTracker.m_position.x < ActiveTracker.NextSpline.transform.position.x)
					{
						flag3 = true;
					}
				}
				else if (ActiveTracker.m_lastKnownDirection == Vector3.right && ActiveTracker.m_position.x > ActiveTracker.NextSpline.transform.position.x)
				{
					flag3 = true;
				}
				if (flag3)
				{
					for (int l = 0; l < m_splineTrackers.Length; l++)
					{
						MoveOntoNextSegment(m_splineTrackers[l]);
					}
					ActiveTracker.SetPosition(ActiveTracker.CurrentSpline.FindNearestPointOnSpline(ActiveTracker.m_position));
				}
			}
			bool flag4 = true;
			if (!ActiveTracker.Valid)
			{
				float num2 = float.MaxValue;
				for (int m = 0; m < m_splineTrackers.Length; m++)
				{
					if (m_splineTrackers[m].m_position.y < num2)
					{
						num2 = m_splineTrackers[m].m_position.y;
					}
				}
				if (Position.y <= num2)
				{
					flag4 = false;
				}
			}
			if (flag4)
			{
				m_flags |= Flags.TrackValid;
			}
			if (ActiveTracker.Valid)
			{
				m_flags |= Flags.LaneValid;
			}
			KnotTrackType.Type type = ActiveTracker.LastKnotTrackType();
			if (type == KnotTrackType.Type.Gap)
			{
				m_flags |= Flags.Gap;
			}
		}

		public void RecalculatePosition(Vector3 newPosition)
		{
			RecalculatePosition(GetCurrentTrack(), newPosition, GetCurrentLane());
		}

		public void RecalculatePosition(SonicDash.Track.Track parentTrack, Vector3 newPosition, TrackPiece.Lane lane)
		{
			if ((m_flags & Flags.Initialised) == 0)
			{
				SetUpRunner();
			}
			m_parentTrack = parentTrack;
			BaseSpline.SplinePosition[] array = new BaseSpline.SplinePosition[3]
			{
				default(BaseSpline.SplinePosition),
				default(BaseSpline.SplinePosition),
				default(BaseSpline.SplinePosition)
			};
			float[] array2 = new float[3]
			{
				float.MaxValue,
				float.MaxValue,
				float.MaxValue
			};
			int[] array3 = new int[3];
			for (int i = 0; i < m_parentTrack.m_segments.Count; i++)
			{
				TrackSegment trackSegment = m_parentTrack.m_segments[i];
				if (trackSegment == null)
				{
					continue;
				}
				for (int j = 0; j < trackSegment.Pieces.Length; j++)
				{
					TrackPiece trackPiece = trackSegment.Pieces[j];
					if (!(trackPiece == null) && !(trackPiece.Spline == null))
					{
						BaseSpline.SplinePosition splinePosition = trackPiece.Spline.FindNearestPointOnSpline(newPosition);
						float sqrMagnitude = (splinePosition.m_position - newPosition).sqrMagnitude;
						if (sqrMagnitude < array2[j])
						{
							array[j] = splinePosition;
							array2[j] = sqrMagnitude;
							array3[j] = i;
						}
					}
				}
			}
			int targetLane = 0;
			float num = float.MaxValue;
			if (lane == TrackPiece.Lane.Any)
			{
				for (int k = 0; k < array2.Length; k++)
				{
					if (array2[k] < num)
					{
						num = array2[k];
						targetLane = k;
					}
				}
			}
			else
			{
				num = array2[(int)lane];
				targetLane = (int)lane;
			}
			m_currentLane = (m_targetLane = (TrackPiece.Lane)targetLane);
			for (int l = 0; l < m_splineTrackers.Length; l++)
			{
				TrackSegment segment = m_parentTrack.m_segments[array3[(int)m_currentLane]];
				m_splineTrackers[l].SetSegment(m_parentTrack, segment);
				if (m_splineTrackers[l].Valid)
				{
					m_splineTrackers[l].SetPosition(array[l]);
				}
			}
			Position = m_splineTrackers[(int)m_currentLane].m_position;
			Orientation = m_splineTrackers[(int)m_currentLane].m_orientation;
		}

		public void Reset()
		{
			m_laneChangeRatio.Reset(0f);
			m_laneChangeRatioRails.Reset(0f);
			IncreaseSpeed = true;
			m_flags = (Flags)0;
			m_doingForcedChange = false;
		}

		public SonicDash.Track.Track GetCurrentTrack()
		{
			return m_parentTrack;
		}

		public TrackSegment GetCurrentSegment()
		{
			return ActiveTracker.Segment;
		}

		public TrackPiece GetCurrentPiece()
		{
			TrackSegment currentSegment = GetCurrentSegment();
			if (currentSegment == null)
			{
				return null;
			}
			return currentSegment.Pieces[(int)m_currentLane];
		}

		public TrackPiece GetTargetPiece()
		{
			TrackSegment currentSegment = GetCurrentSegment();
			if (currentSegment == null)
			{
				return null;
			}
			return currentSegment.Pieces[(int)m_targetLane];
		}

		public TrackPiece.Lane GetCurrentLane()
		{
			return m_currentLane;
		}

		public TrackPiece.Lane GetTargetLane()
		{
			return m_targetLane;
		}

		public bool IsLaneValid(TrackPiece.Lane lane)
		{
			return m_splineTrackers[(int)lane].Valid;
		}

		public void GetLanePosition(TrackPiece.Lane lane, out Vector3 position, out Quaternion orientation)
		{
			position = m_splineTrackers[(int)lane].m_position;
			orientation = m_splineTrackers[(int)lane].m_orientation;
		}

		public void DrawGizmos()
		{
			for (int i = 0; i < m_splineTrackers.Length; i++)
			{
				Gizmos.color = ((i != (int)m_currentLane) ? Color.yellow : Color.blue);
				float radius = ((i != (int)m_currentLane) ? 0.2f : 0.3f);
				Gizmos.DrawWireSphere(m_splineTrackers[i].m_position, radius);
			}
			Gizmos.color = (((m_flags & Flags.SwitchingLanes) != 0) ? Color.red : Color.green);
			Gizmos.DrawWireSphere(Position, 0.5f);
			DrawDirections();
		}

		public bool SwitchLanes(Direction direction, bool forced)
		{
			return SwitchLanes(direction, forced, 0f);
		}

		public bool SwitchLanes(Direction direction, bool forced, float acceptableHeightDelta)
		{
			m_flags &= ~Flags.RepeatLaneSwitch;
			TrackPiece piece = ActiveTracker.Piece;
			if (piece != null && (piece.PieceType == TrackPiece.Type.TurnLeft || piece.PieceType == TrackPiece.Type.TurnRight))
			{
				return false;
			}
			if ((m_flags & Flags.SwitchingLanes) != 0 && direction == m_lastSwitchDirection)
			{
				m_flags |= Flags.RepeatLaneSwitch;
				return false;
			}
			if (forced)
			{
				m_doingForcedChange = true;
			}
			if ((m_flags & Flags.SwitchingLanes) != 0 && m_doingForcedChange)
			{
				return false;
			}
			m_currentLaneChangingPattern = m_laneChangeRatio;
			TrackPiece currentPiece = GetCurrentPiece();
			if (currentPiece != null && currentPiece.IsRail)
			{
				m_currentLaneChangingPattern = m_laneChangeRatioRails;
			}
			TrackPiece.Lane lane = TrackPiece.Lane.Any;
			if (direction == Direction.Left)
			{
				if (m_targetLane == TrackPiece.Lane.Middle)
				{
					lane = TrackPiece.Lane.Left;
				}
				else if (m_targetLane == TrackPiece.Lane.Right)
				{
					lane = TrackPiece.Lane.Middle;
				}
			}
			else if (m_targetLane == TrackPiece.Lane.Middle)
			{
				lane = TrackPiece.Lane.Right;
			}
			else if (m_targetLane == TrackPiece.Lane.Left)
			{
				lane = TrackPiece.Lane.Middle;
			}
			if (lane == TrackPiece.Lane.Any)
			{
				return false;
			}
			TrackPiece piece2 = m_splineTrackers[(int)lane].Piece;
			if (piece2 != null && (piece2.PieceType == TrackPiece.Type.TurnLeft || piece2.PieceType == TrackPiece.Type.TurnRight))
			{
				return false;
			}
			if (!IsTargetLaneValid(lane, acceptableHeightDelta))
			{
				return false;
			}
			if ((m_flags & Flags.SwitchingLanes) != 0)
			{
				m_currentLane = m_targetLane;
				m_laneChangeRatio.Invert();
				m_laneChangeRatioRails.Invert();
			}
			else
			{
				m_laneChangeRatio.Reset(0f);
				m_laneChangeRatioRails.Reset(0f);
			}
			m_targetLane = lane;
			m_flags |= Flags.SwitchingLanes;
			m_lastSwitchDirection = direction;
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.ChangedLane, 1L);
			return true;
		}

		public void ForceMoveToLane(TrackPiece.Lane lane)
		{
			if (m_currentLane != lane)
			{
				Direction direction = Direction.Left;
				if (lane == TrackPiece.Lane.Right || (lane == TrackPiece.Lane.Middle && m_currentLane == TrackPiece.Lane.Left))
				{
					direction = Direction.Right;
				}
				SwitchLanes(direction, true);
			}
		}

		public void CancelSwitch()
		{
			if ((m_flags & Flags.SwitchingLanes) != 0)
			{
				TrackPiece.Lane targetLane = m_targetLane;
				m_targetLane = m_currentLane;
				m_currentLane = targetLane;
				m_laneChangeRatio.Invert();
				m_laneChangeRatioRails.Invert();
			}
		}

		public void FindNextSpline(SonicDash.Track.Track track)
		{
			ActiveTracker.FindNextSpline(track);
		}

		public bool IsTargetLaneCurrentPositionGap(TrackPiece.Lane target)
		{
			KnotTrackType.Type type = m_splineTrackers[(int)target].LastKnotTrackType();
			return type == KnotTrackType.Type.Gap;
		}

		public Vector3 getLowestTrackerPosition()
		{
			Vector3 position = m_splineTrackers[0].m_position;
			Vector3 position2 = m_splineTrackers[1].m_position;
			Vector3 position3 = m_splineTrackers[2].m_position;
			return (position.y < position2.y) ? ((!(position.y < position3.y)) ? position3 : position) : ((!(position2.y < position3.y)) ? position3 : position2);
		}

		public void AdvanceCurrentLaneToNearestNonGap(Vector3 startPosition)
		{
			RecalculatePosition(GetCurrentTrack(), startPosition, GetCurrentLane());
			bool flag = false;
			KnotTrackType.Type type = ActiveTracker.LastKnotTrackType();
			while (type == KnotTrackType.Type.Gap)
			{
				if (ActiveTracker.Tracker.AdvanceToNextKnot(ActiveTracker.NextSpline))
				{
					MoveOntoNextSegment(ActiveTracker);
				}
				type = ActiveTracker.LastKnotTrackType();
				flag = true;
			}
			if (flag)
			{
				RecalculatePosition(GetCurrentTrack(), ActiveTracker.Tracker.GetSplinePosition().m_position, GetCurrentLane());
			}
		}

		public float GetRailsLaneChangeDuration()
		{
			return m_laneChangeRatioRails.GetDuration();
		}

		private void UpdateTransform()
		{
			Vector3 position = TargetTracker.m_position;
			Vector3 position2 = ActiveTracker.m_position;
			Quaternion orientation = TargetTracker.m_orientation;
			Quaternion orientation2 = ActiveTracker.m_orientation;
			Vector3 vector = ((!(position.y > position2.y)) ? position2 : position);
			Quaternion quaternion = ((!(position.y > position2.y)) ? orientation2 : orientation);
			Up = quaternion * Vector3.up;
			Forward = quaternion * Vector3.forward;
			Right = quaternion * Vector3.right;
			Vector3 vector2 = vector - Position;
			if ((m_flags & Flags.SwitchingLanes) != 0)
			{
				vector2 -= Vector3.Project(vector2, Right);
			}
			Position += vector2;
			Orientation = quaternion;
			if ((m_flags & Flags.SwitchingLanes) == 0)
			{
				return;
			}
			ApplyPatternBasedMovement(position2, position, Right, m_currentLaneChangingPattern, Flags.SwitchingLanes);
			if ((m_flags & Flags.SwitchingLanes) == 0)
			{
				m_currentLane = m_targetLane;
				m_flags |= Flags.SwitchingLanesComplete;
				m_doingForcedChange = false;
				Position = position;
				Orientation = orientation;
				if ((m_flags & Flags.RepeatLaneSwitch) != 0)
				{
					m_flags &= ~Flags.RepeatLaneSwitch;
					SwitchLanes(m_lastSwitchDirection, false);
				}
			}
		}

		private void MoveOntoNextSegment(Trackers tracker)
		{
			tracker.SetSegment(segment: (!tracker.GoingReverse) ? m_parentTrack.GetNextSegment(tracker.Segment) : m_parentTrack.GetPreviousSegment(tracker.Segment), track: m_parentTrack);
		}

		private bool SetUpRunner(TrackPiece.Lane startLane = TrackPiece.Lane.Middle)
		{
			if (startLane == TrackPiece.Lane.Any)
			{
				startLane = TrackPiece.Lane.Middle;
			}
			if ((m_flags & Flags.Initialised) != 0)
			{
				return true;
			}
			TrackSegment trackSegment = m_parentTrack.FindNearestSegment(Position);
			if (trackSegment == null)
			{
				return false;
			}
			for (int i = 0; i < m_splineTrackers.Length; i++)
			{
				m_splineTrackers[i] = new Trackers(Position, (TrackPiece.Lane)i, m_parentTrack, trackSegment);
			}
			m_currentLane = startLane;
			m_targetLane = startLane;
			m_flags |= Flags.Initialised;
			Position = m_splineTrackers[(int)startLane].m_position;
			Orientation = m_splineTrackers[(int)startLane].m_orientation;
			return true;
		}

		private void SetToMiddleLane()
		{
			TrackSegment currentSegment = GetCurrentSegment();
			if (!(currentSegment == null))
			{
				m_currentLane = TrackPiece.Lane.Middle;
				m_targetLane = TrackPiece.Lane.Middle;
				Position = m_splineTrackers[1].m_position;
				Orientation = m_splineTrackers[1].m_orientation;
				ActiveTracker.m_position = Position;
				ActiveTracker.m_orientation = Orientation;
			}
		}

		private void ApplyPatternBasedMovement(Vector3 source, Vector3 destination, Vector3 absoluteDirection, CurveRunner pattern, Flags flag)
		{
			Vector3 vector = destination - source;
			Vector3 to = Vector3.Project(vector, absoluteDirection);
			pattern.Update();
			float t = pattern.Evaluate();
			Vector3 vector2 = Vector3.zero.LerpUnclamped(to, t);
			Vector3 vector3 = source + vector2 - Position;
			Vector3 vector4 = Vector3.Project(vector3, Right);
			Position += vector4;
			if (pattern.Finished)
			{
				m_flags &= ~flag;
			}
		}

		private bool IsTargetLaneValid(TrackPiece.Lane target, float acceptableHeightDelta)
		{
			if (!m_splineTrackers[(int)target].Valid && !ActiveTracker.Valid)
			{
				return false;
			}
			Vector3 position = m_splineTrackers[(int)target].m_position;
			Vector3 vector = position - Position;
			Vector3 lhs = Vector3.Project(vector, Up);
			float num = Vector3.Dot(lhs, Up);
			if (num <= 0f)
			{
				return true;
			}
			float num2 = acceptableHeightDelta + m_laneChangeAcceptableHightLimit;
			if (lhs.sqrMagnitude <= num2 * num2)
			{
				return true;
			}
			acceptableHeightDelta += m_laneChangeUnderneathHeightValue;
			bool flag = false;
			if (MonoSingleton<CharacterDefaultParameters>.Instance != null)
			{
				flag = MonoSingleton<CharacterDefaultParameters>.Instance.m_characterParameters.m_fallUnderTrack;
			}
			if (flag && lhs.sqrMagnitude > acceptableHeightDelta * acceptableHeightDelta)
			{
				return true;
			}
			return false;
		}

		private void GetNoneActiveLanePosition(Trackers tracker)
		{
			if (tracker.Valid)
			{
				Vector3 position = tracker.m_position;
				BaseSpline.SplinePosition position2 = tracker.CurrentSpline.FindAdjacentPointOnSpline(ActiveTracker.m_position, Forward);
				if (position2.m_valid)
				{
					tracker.SetPosition(position2);
					tracker.m_lastKnownDirection = (tracker.m_position - position).normalized;
				}
			}
			else if (ActiveTracker.Lane - tracker.Lane == 1)
			{
				tracker.m_position = ActiveTracker.m_position + Right * -1f * 1.6f;
				tracker.m_orientation = ActiveTracker.m_orientation;
			}
			else if (ActiveTracker.Lane - tracker.Lane == -1)
			{
				tracker.m_position = ActiveTracker.m_position + Right * 1.6f;
				tracker.m_orientation = ActiveTracker.m_orientation;
			}
		}

		private void DrawDirections()
		{
			Vector3 vector = Position + Up * 0.25f;
			Vector3 end = vector + Forward * 0.7f;
			Debug.DrawLine(vector, end, Color.blue, 0f, true);
			Vector3 end2 = vector + Up * 0.7f;
			Debug.DrawLine(vector, end2, Color.green, 0f, true);
			Vector3 end3 = vector + Right * 0.7f;
			Debug.DrawLine(vector, end3, Color.red, 0f, true);
		}
	}
}
