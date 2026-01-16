using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class CameraSplineTrackFollow : MonoBehaviour
	{
		[SerializeField]
		private float m_latitudinalRotationAngle;

		[SerializeField]
		private float m_longditudinalRotationAngle;

		[SerializeField]
		private float m_distanceFromTarget = 10f;

		[SerializeField]
		private float m_laneChangeSmoothing = 0.2f;

		[SerializeField]
		private float m_yAxisFallingSmoothing;

		[SerializeField]
		private AnimationCurve m_yAxisAscendingSmoothing;

		[SerializeField]
		private Vector3 m_lookAheadOffset = Vector3.zero;

		[SerializeField]
		[Tooltip("x value for pitch smoothing, y value for yaw smoothing, z value for roll smoothing")]
		private Vector3 m_rotationSmoothing = Vector3.zero;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("How much of the camera roll is applied to the camera. The roll is taken from the follow target.")]
		private float m_rollMultiplier;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_middleLaneWeight;

		[SerializeField]
		private bool m_followJumping;

		[SerializeField]
		private float m_groundLockThreshold = 1f;

		[SerializeField]
		private float m_groundUnlockCharacterThreshold = 1f;

		[SerializeField]
		private float m_groundUnlockTrackerThreshold = 1f;

		[SerializeField]
		private float m_lockTransitionOffsetOnGroundSmoothing = 0.25f;

		[SerializeField]
		private float m_lockTransitionOffsetInAirSmoothing = 2.5f;

		[SerializeField]
		private float m_yAxisSpringJumpSmoothing;

		private Vector3 m_positionSmoothingVec = Vector3.zero;

		private Vector3 m_rotationSmoothingVec = Vector3.zero;

		private float m_middleLaneWeightToUse;

		private float m_middleLaneWeightSmoothVelocity;

		private Vector3 m_lastTrackerPosition = Vector3.zero;

		private Vector3 m_lastCharacterPosition = Vector3.zero;

		private bool m_lockedToTracker = true;

		private float m_lockTransitionOffsetY;

		private float m_lockTransitionOffsetYVelocity;

		private float m_unlockDistanceFromTracker;

		private bool m_usingLocalPosition = true;

		private float m_yOffset;

		private float m_yOffsetVelocity;

		public void Start()
		{
			m_middleLaneWeightToUse = m_middleLaneWeight;
			HLEventDispatch.RegisterInterest("ResetToOrigin", this);
			HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
		}

		public void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		public void Update()
		{
			if (Time.timeScale == 0f)
			{
				return;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (currentCharacter == null)
			{
				return;
			}
			Transform transform = currentCharacter.transform;
			float target = m_middleLaneWeight;
			if (currentCharacter.TrackRunner.GetCurrentPiece() != null)
			{
				TrackPiece.Type pieceType = currentCharacter.TrackRunner.GetCurrentPiece().PieceType;
				if (pieceType == TrackPiece.Type.TurnLeft || pieceType == TrackPiece.Type.TurnRight)
				{
					target = 0f;
				}
			}
			m_middleLaneWeightToUse = Mathf.SmoothDamp(m_middleLaneWeightToUse, target, ref m_middleLaneWeightSmoothVelocity, 0.1f);
			CalculateTrackerLockAndOffset();
			Vector3 vector = CalculateFollowPosition();
			Vector3 vector2 = vector + CalculateCameraOffsetFromFollowPosition();
			Vector3 target2 = transform.InverseTransformPoint(vector2);
			Vector3 current = transform.InverseTransformPoint(base.transform.position);
			Vector3 smoothTime = CalculateMovementSmoothingVector(vector2);
			Vector3 position = current.SmoothDampIndependentAxis(target2, ref m_positionSmoothingVec, smoothTime);
			Vector3 position2 = transform.TransformPoint(position);
			Vector3 vector3 = vector + CalulateCameraLookAtOffsetFromFollowPosition();
			float virualPositionYValueForRotation = GetVirualPositionYValueForRotation(target2.y, position.y);
			Vector3 position3 = new Vector3(target2.x, virualPositionYValueForRotation, position.z);
			Vector3 vector4 = transform.TransformPoint(position3);
			Vector3 forward = vector3 - vector4;
			forward.Normalize();
			Vector3 upwards = Vector3.Lerp(Vector3.up, transform.up, m_rollMultiplier);
			Vector3 eulerAngles = Quaternion.LookRotation(forward, upwards).eulerAngles;
			Vector3 eulerAngles2 = base.transform.rotation.eulerAngles;
			Vector3 euler = eulerAngles2.SmoothDampAngleIndependentAxis(eulerAngles, ref m_rotationSmoothingVec, m_rotationSmoothing);
			base.transform.position = position2;
			base.transform.rotation = Quaternion.Euler(euler);
			m_lastCharacterPosition = currentCharacter.transform.position;
		}

		private float GetVirualPositionYValueForRotation(float localTargetPosition, float localSmoothedPosition)
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			float num = 0f;
			if (currentCharacter.MainTrackMovementController.IsSpringJumpingToRails)
			{
				if (m_usingLocalPosition)
				{
					m_usingLocalPosition = false;
					m_yOffset = localTargetPosition - localSmoothedPosition;
				}
				m_yOffset = Mathf.SmoothDamp(m_yOffset, 0f, ref m_yOffsetVelocity, 0.1f);
				return localSmoothedPosition + m_yOffset;
			}
			if (!m_usingLocalPosition)
			{
				m_usingLocalPosition = true;
				m_yOffset = localSmoothedPosition - localTargetPosition;
			}
			m_yOffset = Mathf.SmoothDamp(m_yOffset, 0f, ref m_yOffsetVelocity, 0.1f);
			return localTargetPosition + m_yOffset;
		}

		private Vector3 CalculateMovementSmoothingVector(Vector3 targetPosition)
		{
			Vector3 zero = Vector3.zero;
			zero.x = m_laneChangeSmoothing;
			if (targetPosition.y < base.transform.position.y)
			{
				zero.y = m_yAxisFallingSmoothing;
			}
			else
			{
				Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
				if (currentCharacter.MainTrackMovementController.IsSpringJumpingToRails)
				{
					zero.y = m_yAxisSpringJumpSmoothing;
				}
				else if (!currentCharacter.MainTrackMovementController.IsSpringJumping)
				{
					zero.y = m_yAxisAscendingSmoothing.Evaluate(m_unlockDistanceFromTracker);
				}
			}
			return zero;
		}

		private void CalculateTrackerLockAndOffset()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			float y = currentCharacter.TrackRunner.Position.y;
			float y2 = currentCharacter.transform.position.y;
			bool flag = Mathf.Abs(y - y2) > m_groundUnlockCharacterThreshold;
			bool flag2 = Mathf.Abs(y - m_lastTrackerPosition.y) > m_groundUnlockTrackerThreshold;
			bool isSpringJumping = currentCharacter.MainTrackMovementController.IsSpringJumping;
			bool isRailHopping = currentCharacter.MainTrackMovementController.IsRailHopping;
			m_unlockDistanceFromTracker = Mathf.Abs(y - m_lastTrackerPosition.y);
			if (m_lockedToTracker && (flag || isSpringJumping || flag2 || isRailHopping))
			{
				m_lockedToTracker = false;
				m_lockTransitionOffsetY = m_lastTrackerPosition.y - y2;
				if (y > m_lastTrackerPosition.y)
				{
					m_lockTransitionOffsetY = 0f;
				}
			}
			else if (!m_lockedToTracker && (currentCharacter.transform.position - currentCharacter.TrackRunner.Position).magnitude <= m_groundLockThreshold)
			{
				m_lockedToTracker = true;
				m_lockTransitionOffsetY = y2 - y;
			}
			m_lastTrackerPosition = currentCharacter.TrackRunner.Position;
			if (currentCharacter.MainTrackMovementController.IsJumping && !m_lockedToTracker)
			{
				m_lockTransitionOffsetY -= (currentCharacter.transform.position - m_lastCharacterPosition).y;
			}
			float smoothTime = ((!m_lockedToTracker) ? m_lockTransitionOffsetInAirSmoothing : m_lockTransitionOffsetOnGroundSmoothing);
			m_lockTransitionOffsetY = Mathf.SmoothDamp(m_lockTransitionOffsetY, 0f, ref m_lockTransitionOffsetYVelocity, smoothTime);
		}

		private Vector3 CalculateFollowPosition()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			Transform transform = currentCharacter.transform;
			Vector3 position = transform.position;
			if (!m_followJumping)
			{
				position.y = ((!m_lockedToTracker) ? position.y : currentCharacter.TrackRunner.Position.y);
				position.y += m_lockTransitionOffsetY;
			}
			LightweightTransform laneTransform = currentCharacter.TrackRunner.getLaneTransform(TrackPiece.Lane.Middle);
			Vector3 vector = Vector3.Lerp(position, laneTransform.Location, m_middleLaneWeightToUse);
			Vector3 lhs = vector - position;
			lhs = Vector3.Dot(lhs, transform.right) * transform.right;
			vector = position + lhs;
			if (currentCharacter.TrackRunner.GetCurrentTrack().TrackType == SonicDash.Track.Track.Type.Main)
			{
				vector.y = Mathf.Max(vector.y, currentCharacter.TrackRunner.getLowestTrackerPosition().y);
			}
			return vector;
		}

		private Vector3 CalculateCameraOffsetFromFollowPosition()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			Vector3 eulerAngles = currentCharacter.transform.rotation.eulerAngles;
			Quaternion quaternion = Quaternion.AngleAxis(m_latitudinalRotationAngle, Vector3.up) * Quaternion.AngleAxis(m_longditudinalRotationAngle, Vector3.right);
			Vector3 vector = quaternion * Vector3.forward;
			vector = Quaternion.AngleAxis(eulerAngles.y, Vector3.up) * vector;
			return vector * m_distanceFromTarget;
		}

		private Vector3 CalulateCameraLookAtOffsetFromFollowPosition()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			Quaternion quaternion = Quaternion.AngleAxis(currentCharacter.transform.rotation.eulerAngles.y, Vector3.up);
			return quaternion * m_lookAheadOffset;
		}

		private void Event_ResetToOrigin(Matrix4x4 resetTransform)
		{
			Matrix4x4 matrix = resetTransform * base.transform.localToWorldMatrix;
			base.transform.position = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
			base.transform.rotation = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
			m_lastTrackerPosition = resetTransform.MultiplyPoint3x4(m_lastTrackerPosition);
			m_lastCharacterPosition = resetTransform.MultiplyPoint3x4(m_lastCharacterPosition);
		}

		private void Event_TeamSwapCharacterSelected()
		{
			base.transform.position = MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
			base.transform.eulerAngles = Vector3.zero;
			m_lastCharacterPosition = MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
			m_lastTrackerPosition = m_lastCharacterPosition;
			m_positionSmoothingVec = Vector3.zero;
		}
	}
}
