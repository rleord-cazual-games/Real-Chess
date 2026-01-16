using System;
using SonicDash.Gameplay;
using SonicDash.Inventory;
using SonicDash.Objects;
using SonicDash.Splines;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class EnerbeamController
	{
		private EnerbeamControllerParameters m_parameters;

		private Character m_character;

		private GameObject m_whipModel;

		private SonicDash.Track.Track m_parentTrack;

		private BeamRunner m_beamTracker;

		private SpeedDescriptor m_movementSpeedDescriptor;

		private bool m_enabled;

		private Vector3 m_launchOffset = Vector3.zero;

		private Vector3 m_launchOffsetVelocity = Vector3.zero;

		private float m_currentHangingAngle;

		private float m_currentHangingAngleVelocity;

		private float m_characterRotation;

		private float m_characterRotationVelocity;

		public SonicDash.Track.Track.Type TrackType
		{
			get
			{
				return m_parentTrack.TrackType;
			}
		}

		public BeamRunner Runner
		{
			get
			{
				return m_beamTracker;
			}
		}

		public float EnerbeamHangingDistance
		{
			get
			{
				return m_parameters.m_enerbeamHangingDistance;
			}
		}

		public float EnerbeamLaunchTime
		{
			get
			{
				return m_parameters.m_enerbeamLaunchTime;
			}
		}

		public float EnerbeamInitialPullTime
		{
			get
			{
				return m_parameters.m_enerbeamLaunchPull;
			}
		}

		public float EnerbeamMaxAngle
		{
			get
			{
				return m_parameters.m_enerbeamMaxAngle;
			}
		}

		public float SplineProgress
		{
			get
			{
				return m_beamTracker.Tracker.SplineRatio;
			}
		}

		public bool Enabled
		{
			get
			{
				return m_enabled;
			}
			set
			{
				SpriteInstance instance;
				EnerbeamDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<EnerbeamDurationBehaviour>(out instance);
				if (equippedBehaviour != null && instance != null && Enabled != value)
				{
					instance.SetEffectActive(value);
				}
				m_enabled = value;
				if (m_whipModel != null)
				{
					m_whipModel.SetActive(value);
				}
			}
		}

		public TrackSegment GetCurrentSegment()
		{
			return (m_beamTracker != null) ? m_beamTracker.Segment : null;
		}

		public TrackPiece GetCurrentPiece()
		{
			return (m_beamTracker != null) ? m_beamTracker.Piece : null;
		}

		public TrackPiece.Lane GetCurrentLane()
		{
			return TrackPiece.Lane.Middle;
		}

		public SonicDash.Track.Track GetCurrentTrack()
		{
			return m_parentTrack;
		}

		public int CalcEnerbeamTrackLength()
		{
			int num = 0;
			SpriteInstance instance;
			EnerbeamDurationBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<EnerbeamDurationBehaviour>(out instance);
			if ((bool)equippedBehaviour)
			{
				num = equippedBehaviour.GetExtraDuration(instance);
			}
			return m_parameters.m_enerbeamMinLength + num;
		}

		public void Initialise(Character character, SpeedDescriptor speedDescriptor)
		{
			EnerbeamControllerParametersOverride componentInChildren = character.GetComponentInChildren<EnerbeamControllerParametersOverride>();
			m_parameters = ((!(null == componentInChildren)) ? componentInChildren.m_enerbeamParameters : MonoSingleton<CharacterDefaultParameters>.Instance.m_enerbeamControllerParameters);
			m_character = character;
			if (m_whipModel == null)
			{
				m_whipModel = UnityEngine.Object.Instantiate(m_parameters.m_enerbeamWhipModel);
				if (m_character.HandBone != null)
				{
					m_whipModel.transform.SetParent(m_character.HandBone.transform);
					m_whipModel.transform.localPosition = Vector3.zero;
					m_whipModel.transform.localRotation = Quaternion.identity;
					m_whipModel.transform.localScale = Vector3.one;
					Transform transform = m_whipModel.transform.Find("enerbeam_mesh");
					transform.gameObject.GetComponent<Renderer>().material.SetColor("enerbeam_color", m_character.EnerbeamWhipColour);
				}
			}
			m_movementSpeedDescriptor = speedDescriptor;
			Reset();
		}

		public void Reset()
		{
			if (m_whipModel != null)
			{
				m_whipModel.SetActive(false);
			}
			Enabled = false;
			m_parentTrack = TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Enerbeam);
		}

		public void Shutdown()
		{
			UnityEngine.Object.Destroy(m_whipModel);
			m_whipModel = null;
		}

		public void FixedUpdate(float timeDelta)
		{
			if (Enabled && !(timeDelta <= 0f) && UpdateTracker())
			{
				UpdateCharacterPosition(timeDelta);
			}
		}

		public void LateUpdate()
		{
			UpdateWhipModel();
		}

		public void Update(float timeDelta)
		{
		}

		private bool UpdateTracker()
		{
			float speed = m_movementSpeedDescriptor.GetSpeed();
			speed -= m_launchOffset.magnitude * m_parameters.m_enerbeamLaunchWhipLengthDragFactor;
			speed = Mathf.Max(speed, 0f);
			float speed2 = speed * m_parameters.m_enerbeamSpeedMultiplier;
			if (m_beamTracker != null && m_beamTracker.Valid)
			{
				if (m_beamTracker.NextSpline == null)
				{
					m_beamTracker.FindNextSpline(m_parentTrack);
				}
				bool flag = m_beamTracker.Tracker.AdvanceAlongSpline(speed2, m_beamTracker.NextSpline);
				m_beamTracker.Tracker.GetTransform(ref m_beamTracker.m_position, ref m_beamTracker.m_orientation);
				if (flag && !MoveOntoNextSegment(m_beamTracker))
				{
					m_character.AnimationController.LeaveEnerbeam();
					m_character.EnerbeamFinished();
					return false;
				}
			}
			return true;
		}

		private void UpdateCharacterPosition(float timeDelta)
		{
			if (!(m_character == null))
			{
				float value = SimpleGestureMonitor.Instance.Tilt.x * m_parameters.m_enerbeamTiltSensitivity;
				value = Mathf.Clamp(value, -1f, 1f);
				float num = value * m_parameters.m_enerbeamMaxAngle;
				float num2 = (num - m_currentHangingAngle) * m_parameters.m_enerbeamUserPull;
				float num3 = m_currentHangingAngleVelocity * (0f - m_parameters.m_enerbeamAirResistance);
				m_currentHangingAngleVelocity += (num2 + num3) * timeDelta;
				m_currentHangingAngle += m_currentHangingAngleVelocity * timeDelta;
				Quaternion identity = Quaternion.identity;
				identity.eulerAngles = Vector3.forward * m_currentHangingAngle;
				Vector3 vector = identity * (Vector3.down * m_parameters.m_enerbeamHangingDistance);
				Vector3 vector2 = m_beamTracker.m_position + vector;
				vector2 -= Vector3.forward * m_parameters.m_enerbeamHangingBehindDistance;
				m_launchOffset = Vector3.SmoothDamp(m_launchOffset, Vector3.zero, ref m_launchOffsetVelocity, m_parameters.m_enerbeamLaunchPull);
				m_character.CharacterRigidBody.MovePosition(vector2 + m_launchOffset);
				m_characterRotation = Mathf.SmoothDamp(m_characterRotation, m_currentHangingAngleVelocity * m_parameters.m_enerbeamCharacterRotationFactor, ref m_characterRotationVelocity, m_parameters.m_enerbeamCharacterRotationSmoothing);
				Quaternion quaternion = Quaternion.AngleAxis(m_characterRotation, Vector3.up);
				m_character.CharacterRigidBody.MoveRotation(quaternion * identity);
				LightWeightRingStreak.MagnetizeRingsAtDistanceFromCharacter(m_character.transform.position, m_parameters.m_enerbeamMagnetRange, m_parameters.m_enerbeamMagnetAttractionTime, Magnetizer.MagneticObject.All);
			}
		}

		private void UpdateWhipModel()
		{
			if (Enabled && m_whipModel != null && m_whipModel.transform.parent != null && m_beamTracker != null && m_beamTracker.Valid)
			{
				Vector3 position = m_whipModel.transform.parent.position;
				Vector3 position2 = m_beamTracker.m_position;
				Vector3 a = position2 - position;
				m_whipModel.transform.LookAt(position2);
				Vector3 localScale = m_whipModel.transform.localScale;
				localScale.z = Vector3.Magnitude(a) * 0.5f;
				m_whipModel.transform.localScale = localScale;
			}
		}

		public bool SetUpHanger(SonicDash.Track.Track parentTrack)
		{
			m_parentTrack = parentTrack;
			TrackSegment trackSegment = m_parentTrack.FindNearestSegment(m_character.transform.position);
			if (trackSegment == null)
			{
				return false;
			}
			m_beamTracker = new BeamRunner(m_character.transform.position, m_parentTrack, trackSegment);
			m_currentHangingAngle = 0f;
			m_currentHangingAngleVelocity = 0f;
			m_characterRotation = 0f;
			m_characterRotationVelocity = 0f;
			RecalculatePosition(parentTrack, m_character.transform.position);
			m_launchOffset = m_character.transform.position - m_beamTracker.m_position;
			return true;
		}

		private void RecalculatePosition(SonicDash.Track.Track parentTrack, Vector3 newPosition)
		{
			m_parentTrack = parentTrack;
			BaseSpline.SplinePosition position = default(BaseSpline.SplinePosition);
			float num = float.MaxValue;
			int num2 = 0;
			for (int i = 0; i < m_parentTrack.m_segments.Count; i++)
			{
				TrackSegment trackSegment = m_parentTrack.m_segments[i];
				if (!(trackSegment == null))
				{
					TrackPiece trackPiece = trackSegment.Pieces[1];
					BaseSpline.SplinePosition splinePosition = trackPiece.Spline.FindNearestPointOnSpline(newPosition);
					if (Vector3.Distance(splinePosition.m_position, newPosition) < num)
					{
						position = splinePosition;
						num = Vector3.Distance(splinePosition.m_position, newPosition);
						num2 = i;
					}
				}
			}
			if (num2 < m_parentTrack.m_segments.Count)
			{
				m_beamTracker.SetSegment(m_parentTrack, m_parentTrack.m_segments[num2]);
				m_beamTracker.SetPosition(position);
			}
		}

		private bool MoveOntoNextSegment(BeamRunner tracker)
		{
			TrackSegment nextSegment = m_parentTrack.GetNextSegment(tracker.Segment);
			if (nextSegment == null)
			{
				return false;
			}
			tracker.SetSegment(m_parentTrack, nextSegment);
			return true;
		}
	}
}
