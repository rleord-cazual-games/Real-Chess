using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackMovable : MonoBehaviour
	{
		[SerializeField]
		private SpeedDescriptor m_speedDescriptor;

		[SerializeField]
		private float m_activationDistance;

		private TrackPlaceable m_placeable;

		private bool m_active;

		private TrackRunner m_trackRunner;

		private Track m_track;

		private float m_squaredDistanceToActivate;

		private float m_squaredPreviousDistance = float.PositiveInfinity;

		private TrackSegment m_previousSegment;

		private Enemy m_enemy;

		private bool m_forceStop;

		private Rigidbody m_rigidBody;

		public SpeedDescriptor SpeedDescriptor
		{
			get
			{
				return m_speedDescriptor;
			}
			set
			{
				m_speedDescriptor = value;
			}
		}

		public float ActivationDistance
		{
			get
			{
				return m_activationDistance;
			}
			set
			{
				m_activationDistance = value;
			}
		}

		public bool IsMovingAwayFromCharacter { get; set; }

		public bool HaveConfirmation { get; set; }

		private void Awake()
		{
			m_enemy = GetComponent<Enemy>();
			m_speedDescriptor = GetComponent<SpeedDescriptor>();
			m_placeable = GetComponent<TrackPlaceable>();
		}

		public void Initialize(TrackPiece.Lane lane)
		{
			m_active = false;
			m_previousSegment = null;
			m_rigidBody = GetComponent<Rigidbody>();
			m_track = base.transform.parent.parent.GetComponent<Track>();
			m_squaredDistanceToActivate = Mathf.Pow(m_activationDistance, 2f);
			m_trackRunner = new TrackRunner(m_track, m_placeable.m_lane, base.transform.position, m_speedDescriptor, null, null, 0f);
			m_trackRunner.RecalculatePosition(m_track, base.transform.position, lane);
		}

		public void ForceActivate()
		{
			m_active = true;
		}

		public void Clear()
		{
			m_trackRunner = null;
			m_active = false;
			m_speedDescriptor.ResetProgress();
		}

		public void EnforceMaxActivationDistance(float maxDistance)
		{
			if (m_activationDistance > maxDistance)
			{
				m_activationDistance = maxDistance;
			}
		}

		public void ForceStop()
		{
			m_forceStop = true;
		}

		private void Reset()
		{
			m_forceStop = false;
			m_speedDescriptor = GetComponent<SpeedDescriptor>();
		}

		private void Start()
		{
			m_squaredDistanceToActivate = Mathf.Pow(m_activationDistance, 2f);
			IsMovingAwayFromCharacter = false;
			m_forceStop = false;
			m_track = base.transform.parent.parent.GetComponent<Track>();
		}

		private void OnEnable()
		{
			m_forceStop = false;
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
		}

		private void OnDisable()
		{
			m_forceStop = false;
			HLEventDispatch.UnregisterInterest("ResetToOrigin", this);
		}

		private void FixedUpdate()
		{
			if (m_forceStop || TracksManager.Instance == null || !TracksManager.Instance.IsRunning)
			{
				return;
			}
			Vector3 vector = base.transform.position - MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
			if (!m_active)
			{
				if (MonoSingleton<Team>.Instance == null || MonoSingleton<Team>.Instance.CurrentCharacter == null)
				{
					return;
				}
				if (vector.sqrMagnitude < m_squaredDistanceToActivate)
				{
					if (m_enemy != null)
					{
						if (!HaveConfirmation)
						{
							m_enemy.DistanceActivated();
						}
						else
						{
							m_active = true;
							m_trackRunner.RecalculatePosition(m_track, base.transform.position, TrackPiece.Lane.Any);
						}
					}
					else
					{
						m_active = true;
						m_trackRunner.RecalculatePosition(m_track, base.transform.position, TrackPiece.Lane.Any);
					}
				}
			}
			else
			{
				HaveConfirmation = false;
				if (MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.IsDeadState)
				{
					return;
				}
				m_speedDescriptor.IncreaseProgress(Time.fixedDeltaTime);
				m_trackRunner.Update(base.transform.position);
				if (m_rigidBody != null)
				{
					m_rigidBody.MovePosition(m_trackRunner.Position);
				}
				else
				{
					base.transform.position = m_trackRunner.Position;
				}
				TrackSegment currentSegment = m_trackRunner.GetCurrentSegment();
				if (m_previousSegment != null && m_previousSegment != currentSegment && currentSegment != null)
				{
					TrackSegment.TransferPlaceable(m_previousSegment, currentSegment, m_placeable);
				}
				m_previousSegment = currentSegment;
			}
			if (vector.sqrMagnitude > m_squaredPreviousDistance)
			{
				IsMovingAwayFromCharacter = true;
			}
			else
			{
				IsMovingAwayFromCharacter = false;
			}
			m_squaredPreviousDistance = vector.sqrMagnitude;
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			if (base.gameObject.activeInHierarchy)
			{
				m_trackRunner.RecalculatePosition(base.transform.position);
			}
		}
	}
}
