using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class CameraFollow : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_followTarget;

		[SerializeField]
		private float m_latitudinalRotationAngle;

		[SerializeField]
		private float m_longditudinalRotationAngle;

		[SerializeField]
		private float m_distanceFromTarget = 10f;

		[SerializeField]
		[Tooltip("x value for smoothing to the side of the follow target, y value for smoothing when the player changes height and z value for smoothing in forward direction")]
		private Vector3 m_movementSmoothing = Vector3.zero;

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
		private bool m_followEnerbeam = true;

		[SerializeField]
		private Vector3 m_enerbeamOffset = new Vector3(0f, -3f, 0f);

		[SerializeField]
		private Vector3 m_enerbeamLookAhead = new Vector3(0f, 0f, 4f);

		[SerializeField]
		private Vector3 m_enerbeamMovementSmoothing = Vector3.zero;

		private Vector3 m_positionSmoothingVec = Vector3.zero;

		private Vector3 m_rotationSmoothingVec = Vector3.zero;

		private Vector3 m_globalSmoothingVec = Vector3.zero;

		public void Start()
		{
		}

		public void Update()
		{
			Vector3 lookAheadOffset = m_lookAheadOffset;
			Vector3 movementSmoothing = m_movementSmoothing;
			bool flag = false;
			LightweightTransform lightweightTransform;
			if (m_followTarget == null)
			{
				Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
				if (currentCharacter == null)
				{
					return;
				}
				lightweightTransform = new LightweightTransform(currentCharacter.transform);
				if (currentCharacter.isOnEnerbeam() && m_followEnerbeam)
				{
					Vector3 enerbeamPosition;
					Quaternion enerbeamRotation;
					currentCharacter.GetEnerbeamTransform(out enerbeamPosition, out enerbeamRotation);
					lightweightTransform = new LightweightTransform(enerbeamPosition + m_enerbeamOffset, enerbeamRotation);
					lookAheadOffset += m_enerbeamLookAhead;
					flag = true;
				}
			}
			else
			{
				lightweightTransform = new LightweightTransform(m_followTarget.transform);
			}
			Vector3 position = base.transform.position;
			Quaternion rotation = base.transform.rotation;
			Quaternion quaternion = Quaternion.AngleAxis(m_latitudinalRotationAngle, Vector3.up) * Quaternion.AngleAxis(m_longditudinalRotationAngle, Vector3.right);
			Vector3 vector = quaternion * Vector3.forward;
			vector = lightweightTransform.Orientation * vector;
			Vector3 vector2 = lightweightTransform.Location + vector * m_distanceFromTarget;
			Vector3 target = Quaternion.Inverse(rotation) * (vector2 - position);
			Vector3 zero = Vector3.zero;
			Vector3 vector3 = zero.SmoothDampIndependentAxis(target, ref m_positionSmoothingVec, movementSmoothing);
			Vector3 vector4 = rotation * vector3 + position;
			if (flag)
			{
				Quaternion trackRotation = TracksManager.Instance.GetTrackRotation(SonicDash.Track.Track.Type.Enerbeam);
				Vector3 target2 = Quaternion.Inverse(trackRotation) * (vector4 - position);
				Vector3 zero2 = Vector3.zero;
				Vector3 vector5 = zero2.SmoothDampIndependentAxis(target2, ref m_globalSmoothingVec, m_enerbeamMovementSmoothing);
				vector4 = trackRotation * vector5 + position;
			}
			base.transform.position = vector4;
			Vector3 vector6 = lightweightTransform.Location + lightweightTransform.Orientation * lookAheadOffset;
			Vector3 forward = vector6 - vector4;
			forward.Normalize();
			Vector3 upwards = Vector3.Lerp(Vector3.up, lightweightTransform.Up, m_rollMultiplier);
			Vector3 eulerAngles = Quaternion.LookRotation(forward, upwards).eulerAngles;
			Vector3 eulerAngles2 = rotation.eulerAngles;
			Vector3 euler = eulerAngles2.SmoothDampAngleIndependentAxis(eulerAngles, ref m_rotationSmoothingVec, m_rotationSmoothing);
			base.transform.rotation = Quaternion.Euler(euler);
		}
	}
}
