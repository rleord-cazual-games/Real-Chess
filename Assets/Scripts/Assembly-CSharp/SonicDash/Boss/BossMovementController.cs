using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Boss
{
	public class BossMovementController : MonoBehaviour
	{
		private enum LookAt
		{
			MovementDirection = 0,
			CurrentCharacter = 1
		}

		[SerializeField]
		private float m_pullFactor = 20f;

		[SerializeField]
		private float m_airResistance = 0.001f;

		private TrackRunner m_trackRunner;

		private float m_targetSplineOffsetFromCharacter;

		private Vector3 m_targetOffsetFromSpline = Vector3.zero;

		private float m_targetMovementSpeed;

		private float m_currentSplineOffsetFromSonic = float.MaxValue;

		private bool m_immediatelyMoveTo;

		private Rigidbody m_rigidbody;

		private Vector3 m_virtualPositon = Vector3.zero;

		private bool m_recalculateSplinePosition;

		private float m_velocity;

		private LookAt m_lookAtDirection;

		public TrackRunner Runner
		{
			get
			{
				return m_trackRunner;
			}
		}

		private void Start()
		{
			m_rigidbody = GetComponent<Rigidbody>();
			m_trackRunner = new TrackRunner(TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main), TrackPiece.Lane.Middle, Vector3.zero, TrackResourcesManager.Instance.GetSpeedDescriptor(), null, null, 0f);
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
			HLEventDispatch.RegisterInterest("OnRevive", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void OnEnable()
		{
			m_trackRunner = new TrackRunner(TracksManager.Instance.GetTrack(SonicDash.Track.Track.Type.Main), TrackPiece.Lane.Middle, Vector3.zero, TrackResourcesManager.Instance.GetSpeedDescriptor(), null, null, 0f);
		}

		private void FixedUpdate()
		{
			if (MonoSingleton<Team>.Instance.CurrentCharacter == null)
			{
				return;
			}
			if (m_targetSplineOffsetFromCharacter != m_currentSplineOffsetFromSonic || m_recalculateSplinePosition)
			{
				m_trackRunner.RecalculatePosition(MonoSingleton<Team>.Instance.CurrentCharacter.transform.position + Vector3.forward * m_targetSplineOffsetFromCharacter);
				m_currentSplineOffsetFromSonic = m_targetSplineOffsetFromCharacter;
				m_recalculateSplinePosition = false;
			}
			Vector3 position = base.transform.position;
			Vector3 position2 = m_trackRunner.Position;
			m_trackRunner.Update(m_rigidbody.position, MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.SpeedMultiplier);
			Vector3 vector = m_trackRunner.Position - position2;
			vector.y = 0f;
			Vector3 vector2 = m_trackRunner.Position + m_targetOffsetFromSpline;
			Vector3 forward = Vector3.zero;
			if (m_immediatelyMoveTo)
			{
				m_rigidbody.position = vector2;
				m_virtualPositon = vector2;
				m_immediatelyMoveTo = false;
				m_velocity = 0f;
			}
			else
			{
				Vector3 current = m_virtualPositon - vector2;
				current += vector;
				current = Vector3.MoveTowards(current, Vector3.zero, m_targetMovementSpeed * Time.deltaTime);
				m_virtualPositon = vector2 + current;
				forward = m_virtualPositon - position;
				float num = forward.y * m_pullFactor;
				float num2 = m_velocity * (0f - m_airResistance);
				m_velocity += num + num2;
				Vector3 virtualPositon = m_virtualPositon;
				virtualPositon.y = m_rigidbody.position.y + m_velocity * Time.deltaTime;
				m_rigidbody.MovePosition(virtualPositon);
			}
			switch (m_lookAtDirection)
			{
			case LookAt.CurrentCharacter:
				if (MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null)
				{
					Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
					Vector3 forward2 = currentCharacter.CharacterRigidBody.position - m_rigidbody.position;
					Quaternion rot2 = Quaternion.LookRotation(forward2, Vector3.up);
					m_rigidbody.MoveRotation(rot2);
				}
				break;
			case LookAt.MovementDirection:
			{
				Quaternion rot = Quaternion.LookRotation(forward, Vector3.up);
				m_rigidbody.MoveRotation(rot);
				break;
			}
			}
		}

		public void MoveTo(float splineOffsetFromCharacter, Vector3 offsetFromSpline, float movementSpeed)
		{
			m_targetSplineOffsetFromCharacter = splineOffsetFromCharacter;
			m_targetOffsetFromSpline = offsetFromSpline;
			m_targetMovementSpeed = movementSpeed;
		}

		public void MoveToImmediate(float splineOffsetFromCharacter, Vector3 offsetFromSpline)
		{
			m_targetSplineOffsetFromCharacter = splineOffsetFromCharacter;
			m_targetOffsetFromSpline = offsetFromSpline;
			m_targetMovementSpeed = 0f;
			m_immediatelyMoveTo = true;
		}

		public bool IsAtDestination(float delta)
		{
			Vector3 vector = m_trackRunner.Position + m_targetOffsetFromSpline;
			return (vector - m_virtualPositon).sqrMagnitude <= delta * delta;
		}

		public void LookAtCharacter()
		{
			m_lookAtDirection = LookAt.CurrentCharacter;
		}

		public void LookInMovementDirection()
		{
			m_lookAtDirection = LookAt.MovementDirection;
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Matrix4x4 matrix = resetTransform * base.transform.localToWorldMatrix;
			base.transform.localPosition = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
			base.transform.localRotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
			Vector3 vector = Vector3Extensions.ExtractTranslationFromMatrix(ref resetTransform);
			m_virtualPositon += vector;
			m_trackRunner.RecalculatePosition(base.transform.localPosition);
		}

		private void Event_OnRevive()
		{
			m_recalculateSplinePosition = true;
		}
	}
}
