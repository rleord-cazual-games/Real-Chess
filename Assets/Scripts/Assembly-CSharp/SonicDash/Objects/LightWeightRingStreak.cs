using System;
using System.Collections.Generic;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.Rings;
using SonicDash.Splines;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class LightWeightRingStreak : MonoBehaviour, Visitable
	{
		[SerializeField]
		protected Ring[] m_ringPoints;

		[SerializeField]
		protected Vector3 m_endPointOffset = Vector3.zero;

		[SerializeField]
		protected GameObject m_ownerSpring;

		[SerializeField]
		protected bool m_isEnerbeamStreak;

		[Range(-60f, 60f)]
		[SerializeField]
		protected float m_beamStartAngle;

		[Range(-60f, 60f)]
		[SerializeField]
		protected float m_beamEndAngle;

		private TrackObject m_trackObject;

		private bool m_ringsActive;

		private bool m_fixedUp;

		private static List<LightWeightRingStreak> s_streakList;

		private static nwPrefabPool.PoolIdentifier s_streakPool;

		public Vector3 EndPoint
		{
			get
			{
				return base.transform.position + base.transform.rotation * m_endPointOffset;
			}
		}

		static LightWeightRingStreak()
		{
			s_streakList = new List<LightWeightRingStreak>(20);
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		private void Awake()
		{
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		public void Copy(LightWeightRingStreak other)
		{
			m_ownerSpring = other.m_ownerSpring;
			m_isEnerbeamStreak = other.m_isEnerbeamStreak;
			m_beamStartAngle = other.m_beamStartAngle;
			m_beamEndAngle = other.m_beamEndAngle;
			m_ringsActive = other.m_ringsActive;
			m_ringPoints = new Ring[other.m_ringPoints.Length];
			Array.Copy(other.m_ringPoints, m_ringPoints, other.m_ringPoints.Length);
			m_endPointOffset = other.m_endPointOffset;
		}

		public static LightWeightRingStreak Spawn(LightWeightRingStreak source, nwPrefabPool prefabPool, Transform parent, TrackSection trackSection)
		{
			if (s_streakPool == null)
			{
				s_streakPool = prefabPool.GetPool("Ring Streak");
			}
			LightWeightRingStreak component = prefabPool.Spawn(s_streakPool).GetComponent<LightWeightRingStreak>();
			component.Copy(source);
			component.InitialiseRings();
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			component.m_trackObject = component.GetComponent<TrackObject>();
			component.m_trackObject.OnSpawned(source.gameObject, trackSection);
			component.m_fixedUp = false;
			s_streakList.Add(component);
			return component;
		}

		public static void Despawn(LightWeightRingStreak streak, nwPrefabPool prefabPool)
		{
			s_streakList.Remove(streak);
		}

		private void InitialiseRings()
		{
			for (int i = 0; i < m_ringPoints.Length; i++)
			{
				m_ringPoints[i].Active = true;
			}
			m_ringsActive = m_ringPoints.Length != 0;
		}

		public static void FixUp(List<TrackObject> trackObjects, TrackSection trackSection)
		{
			for (int i = 0; i < s_streakList.Count; i++)
			{
				LightWeightRingStreak lightWeightRingStreak = s_streakList[i];
				if (!lightWeightRingStreak.m_fixedUp)
				{
					trackObjects.Remove(lightWeightRingStreak.m_trackObject);
					trackSection.AddObject(lightWeightRingStreak.m_trackObject, true);
					lightWeightRingStreak.m_fixedUp = true;
				}
			}
		}

		public static void UpdateRingPositions(TrackSection trackSection)
		{
			for (int i = 0; i < s_streakList.Count; i++)
			{
				if (!(s_streakList[i].m_trackObject.Section != trackSection))
				{
					s_streakList[i].SetRingPositions();
				}
			}
		}

		private void SetRingPositions()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			Transform transform = base.transform;
			if (m_ownerSpring != null)
			{
				if (currentCharacter != null && currentCharacter.TrackRunner.CurrentSpeed > 0f)
				{
					float currentSpeed = currentCharacter.TrackRunner.CurrentSpeed;
					float num = -9.8f * currentCharacter.MainTrackMovementController.Parameters.m_springJumpGravityMultiplier;
					float num2 = Mathf.Sqrt(-2f * num * currentCharacter.MainTrackMovementController.Parameters.m_springJumpArcHeight);
					float num3 = Math.Abs(num2 / num) * 2f;
					float num4 = num3 / (float)m_ringPoints.Length;
					float num5 = currentSpeed * num3 / (float)m_ringPoints.Length;
					for (int i = 0; i < m_ringPoints.Length; i++)
					{
						float num6 = num4 * (float)i;
						float y = num2 * num6 + 0.5f * num * num6 * num6;
						Vector3 vector = new Vector3(0f, y, (float)i * num5);
						m_ringPoints[i].Position = transform.position + transform.rotation * vector;
					}
				}
				return;
			}
			Vector3 obstaclePosition;
			bool flag = FindObstacle(out obstaclePosition);
			float y2 = 1f;
			float z = 1f;
			float num7 = m_beamEndAngle;
			float num8 = m_beamStartAngle;
			if (currentCharacter != null)
			{
				num7 = Mathf.Clamp(num7, 0f - currentCharacter.EnerbeamMaxAngle, currentCharacter.EnerbeamMaxAngle);
				num8 = Mathf.Clamp(num8, 0f - currentCharacter.EnerbeamMaxAngle, currentCharacter.EnerbeamMaxAngle);
			}
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 0f;
			float num12 = 0f;
			if (currentCharacter != null)
			{
				num9 = currentCharacter.TrackRunner.CurrentSpeed;
				num10 = currentCharacter.JumpHeight;
				num11 = currentCharacter.JumpTimeLength;
				num12 = currentCharacter.EnerbeamHangingDistance;
			}
			else
			{
				num9 = TrackResourcesManager.Instance.GetSpeedDescriptor().GetSpeedAtProgress(0f);
				CharacterDefaultParameters instance = MonoSingleton<CharacterDefaultParameters>.Instance;
				num10 = instance.m_mainTrackMovementControllerParameters.m_jumpHeight;
				int num13 = instance.m_mainTrackMovementControllerParameters.m_jumpingHeight.keys.Length;
				num11 = instance.m_mainTrackMovementControllerParameters.m_jumpingHeight.keys[num13 - 1].time;
				num12 = instance.m_enerbeamControllerParameters.m_enerbeamHangingDistance;
			}
			Vector3 b = new Vector3(1f, y2, z);
			float num14 = 1f / (float)(m_ringPoints.Length - 1);
			for (int j = 0; j < m_ringPoints.Length; j++)
			{
				Vector3 vector2 = transform.rotation * Vector3.Scale(m_ringPoints[j].Offset, b);
				m_ringPoints[j].Position = transform.position + vector2;
				if (!m_isEnerbeamStreak)
				{
					float num15 = 0f;
					if (flag)
					{
						num15 = RingArcOffset(num9, num11, (m_ringPoints[j].Position - obstaclePosition).magnitude, num10);
					}
					m_ringPoints[j].Position += m_ringPoints[j].Up * (Settings.Offset + num15);
				}
				else
				{
					Vector3 newPosition;
					Vector3 tangent;
					ResnapToSpline(m_ringPoints[j].Position, out newPosition, out tangent);
					float num16 = (float)j * num14;
					num16 = (1f - Mathf.Cos(num16 * (float)Math.PI)) * 0.5f;
					float angle = Mathf.Lerp(num8, num7, num16);
					Vector3 vector3 = Quaternion.AngleAxis(angle, tangent) * -m_ringPoints[j].Up;
					m_ringPoints[j].Position = newPosition + vector3 * num12;
				}
			}
		}

		private bool FindObstacle(out Vector3 obstaclePosition)
		{
			TrackPiece.Lane lane = m_trackObject.m_lane;
			for (int i = 0; i < m_trackObject.Section.Segments.Count; i++)
			{
				TrackSegment trackSegment = m_trackObject.Section.Segments[i];
				for (int j = 0; j < trackSegment.TrackObstacles.Count; j++)
				{
					if (!(trackSegment.TrackObstacles[j] == null) && IsObstacleBlockingLane(trackSegment.TrackObstacles[j], lane))
					{
						obstaclePosition = trackSegment.TrackObstacles[j].transform.position;
						if (IsObstacleInStreak(obstaclePosition))
						{
							return true;
						}
					}
				}
				for (int k = 0; k < trackSegment.Pieces.Length; k++)
				{
					if (trackSegment.Pieces[k] != null)
					{
						obstaclePosition = trackSegment.Pieces[k].transform.position + new Vector3(0f, 0f, 15f);
						if (trackSegment.Pieces[k].PieceLane == lane && trackSegment.Pieces[k].PieceType == TrackPiece.Type.Gap && IsObstacleInStreak(obstaclePosition))
						{
							return true;
						}
					}
				}
			}
			obstaclePosition = Vector3.zero;
			return false;
		}

		protected bool IsObstacleBlockingLane(TrackObstacle obstacle, TrackPiece.Lane lane)
		{
			if (obstacle != null)
			{
				TrackObstacle.Type type = obstacle.m_type;
				if (type == TrackObstacle.Type.Medium || type == TrackObstacle.Type.High)
				{
					return false;
				}
				switch (obstacle.m_placement)
				{
				case TrackObstacle.Placement.DoubleLeft:
					return lane != TrackPiece.Lane.Right;
				case TrackObstacle.Placement.DoubleRight:
					return lane != TrackPiece.Lane.Left;
				case TrackObstacle.Placement.DoubleSides:
					return lane != TrackPiece.Lane.Middle;
				case TrackObstacle.Placement.Single:
					return obstacle.m_lane == lane;
				case TrackObstacle.Placement.Triple:
					return true;
				}
				if (obstacle.m_lane == lane)
				{
					return true;
				}
			}
			return false;
		}

		protected float RingArcOffset(float playerSpeed, float jumpTime, float distance, float jumpHeight)
		{
			float num = playerSpeed * jumpTime;
			float value = distance / num;
			value = Mathf.Clamp(value, 0f, 1f);
			return jumpHeight * (1f - Mathf.Pow(value, 2f));
		}

		public void ResnapToSpline(Vector3 ringPosition, out Vector3 newPosition, out Vector3 tangent)
		{
			newPosition = ringPosition;
			BaseSpline.SplinePosition splinePosition = default(BaseSpline.SplinePosition);
			float num = float.MaxValue;
			Vector3 vector = default(Vector3);
			for (int i = 0; i < m_trackObject.Section.Segments.Count; i++)
			{
				TrackSegment trackSegment = m_trackObject.Section.Segments[i];
				if (!(trackSegment == null))
				{
					TrackPiece trackPiece = trackSegment.Pieces[1];
					BaseSpline.SplinePosition splinePosition2 = trackPiece.Spline.FindNearestPointOnSpline(newPosition);
					Vector3 point = default(Vector3);
					Vector3 tangent2 = default(Vector3);
					trackPiece.Spline.PointAndTangentAlongSpline(ref point, ref tangent2, splinePosition2.m_knotIndex, splinePosition2.m_t);
					if (Vector3.Distance(splinePosition2.m_position, newPosition) < num)
					{
						splinePosition = splinePosition2;
						num = Vector3.Distance(splinePosition2.m_position, newPosition);
						vector = tangent2;
					}
				}
			}
			newPosition = splinePosition.m_position;
			tangent = vector;
		}

		protected bool IsObstacleInStreak(Vector3 obstaclePos)
		{
			Vector3 position = base.transform.position;
			Vector3 vector = position + m_endPointOffset;
			return Vector3.Dot(vector - position, obstaclePos - position) > 0f && Vector3.Dot(position - vector, obstaclePos - vector) > 0f;
		}

		private void Update()
		{
			if (!Application.isPlaying || !m_ringsActive || MonoSingleton<Team>.Instance.CurrentCharacter == null || !MonoSingleton<GameFlow>.Instance.RunInProgress)
			{
				return;
			}
			float num = Settings.StreakCullDistance * Settings.StreakCullDistance;
			Vector3 currentPosition = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition;
			if ((currentPosition - base.transform.position).sqrMagnitude > num)
			{
				return;
			}
			UpdateMagnetizedRings(MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition);
			int num2 = 0;
			for (int i = 0; i < m_ringPoints.Length; i++)
			{
				if (!m_ringPoints[i].Active)
				{
					continue;
				}
				num2++;
				float sqrMagnitude = (m_ringPoints[i].Position - currentPosition).sqrMagnitude;
				if (!(sqrMagnitude > num))
				{
					m_ringPoints[i].CheckCollection(MonoSingleton<Team>.Instance.CurrentCharacter.PreviousPosition, currentPosition);
					if (m_ringPoints[i].Active)
					{
						Render.AddRing(m_ringPoints[i]);
					}
				}
			}
			if (num2 == 0)
			{
				m_ringsActive = false;
			}
		}

		public void UpdateMagnetizedRings(Vector3 charPosition)
		{
			charPosition.y += Settings.Offset;
			for (int i = 0; i < m_ringPoints.Length; i++)
			{
				if (m_ringPoints[i].Magnetized)
				{
					m_ringPoints[i].TimeMoving += Time.deltaTime;
					m_ringPoints[i].Position = Vector3.Lerp(m_ringPoints[i].OriginalPosition, charPosition, m_ringPoints[i].TimeMoving * m_ringPoints[i].AttractionTimeReciprocal);
				}
			}
		}

		private static bool IsRingTypeAttracted(Ring.Type type, Magnetizer.MagneticObject attractedTo)
		{
			switch (attractedTo)
			{
			case Magnetizer.MagneticObject.All:
				return true;
			case Magnetizer.MagneticObject.Rings:
				if (type == Ring.Type.Gold)
				{
					return true;
				}
				break;
			}
			return false;
		}

		public static void MagnetizeRingsAtDistanceFromCharacter(Vector3 charPosition, float distance, float attractionTime, Magnetizer.MagneticObject attractedTo)
		{
			float num = distance * distance;
			for (int i = 0; i < s_streakList.Count; i++)
			{
				for (int j = 0; j < s_streakList[i].m_ringPoints.Length; j++)
				{
					Vector3 vector = charPosition - s_streakList[i].m_ringPoints[j].Position;
					if (!s_streakList[i].m_ringPoints[j].Magnetized && vector.sqrMagnitude < num && IsRingTypeAttracted(s_streakList[i].m_ringPoints[j].RingType, attractedTo))
					{
						s_streakList[i].m_ringPoints[j].Magnetized = true;
						s_streakList[i].m_ringPoints[j].AttractionTimeReciprocal = 1f / attractionTime;
						s_streakList[i].m_ringPoints[j].OriginalPosition = s_streakList[i].m_ringPoints[j].Position;
					}
				}
			}
		}

		public static void MagnetizeRingsAheadAndBehindAtDistanceFromCharacter(Vector3 charPosition, float distance, float attractionTime, Magnetizer.MagneticObject attractedTo, Vector3 forwardDirection, float columnWidth)
		{
			float num = distance * distance;
			Vector3 value = Vector3.Cross(forwardDirection, Vector3.up);
			value = Vector3.Normalize(value);
			for (int i = 0; i < s_streakList.Count; i++)
			{
				for (int j = 0; j < s_streakList[i].m_ringPoints.Length; j++)
				{
					Vector3 rhs = charPosition - s_streakList[i].m_ringPoints[j].Position;
					if (!s_streakList[i].m_ringPoints[j].Magnetized && rhs.sqrMagnitude < num)
					{
						float f = Vector3.Dot(value, rhs);
						if (Mathf.Abs(f) <= columnWidth && IsRingTypeAttracted(s_streakList[i].m_ringPoints[j].RingType, attractedTo))
						{
							s_streakList[i].m_ringPoints[j].Magnetized = true;
							s_streakList[i].m_ringPoints[j].AttractionTimeReciprocal = 1f / attractionTime;
							s_streakList[i].m_ringPoints[j].OriginalPosition = s_streakList[i].m_ringPoints[j].Position;
						}
					}
				}
			}
		}

		public int GetNumOfActiveRings()
		{
			int num = 0;
			for (int i = 0; i < m_ringPoints.Length; i++)
			{
				if (m_ringPoints[i].Active)
				{
					num++;
				}
			}
			return num;
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Vector3 vector = Vector3Extensions.ExtractTranslationFromMatrix(ref resetTransform);
			for (int i = 0; i < m_ringPoints.Length; i++)
			{
				m_ringPoints[i].Position += vector;
			}
		}
	}
}
