using SonicDash.Player;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class CameraEnerbeam : MonoBehaviour
	{
		[SerializeField]
		private float m_latitudinalRotationAngle = 180f;

		[SerializeField]
		private float m_longditudinalRotationAngle;

		[SerializeField]
		private float m_distanceFromTarget = 10f;

		[SerializeField]
		private Vector3 m_lookAheadOffset = Vector3.zero;

		[SerializeField]
		private bool m_rotateWithCharacter;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("How much of the camera roll is applied to the camera. The roll is taken from the follow target.")]
		private float m_rollMultiplier;

		[SerializeField]
		[Tooltip("x value for smoothing to the side of the follow target, y value for smoothing when the player changes height and z value for smoothing in forward direction")]
		private Vector3 m_movementSmoothing = Vector3.zero;

		private Vector3 m_positionSmoothingVec = Vector3.zero;

		private void Start()
		{
		}

		private void Update()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (!(currentCharacter == null))
			{
				Transform transform = currentCharacter.transform;
				Quaternion quaternion = ((!m_rotateWithCharacter) ? Quaternion.identity : transform.rotation);
				Quaternion quaternion2 = Quaternion.AngleAxis(m_latitudinalRotationAngle, Vector3.up) * Quaternion.AngleAxis(m_longditudinalRotationAngle, Vector3.right);
				Vector3 vector = quaternion2 * Vector3.forward;
				vector = quaternion * vector;
				Vector3 vector2 = transform.position + vector * m_distanceFromTarget;
				Vector3 target = transform.InverseTransformPoint(vector2);
				Vector3 current = transform.InverseTransformPoint(base.transform.position);
				Vector3 position = current.SmoothDampIndependentAxis(target, ref m_positionSmoothingVec, m_movementSmoothing);
				Vector3 position2 = transform.TransformPoint(position);
				Vector3 vector3 = transform.position + quaternion * m_lookAheadOffset;
				Vector3 forward = vector3 - vector2;
				forward.Normalize();
				base.transform.position = position2;
				Vector3 upwards = Vector3.Lerp(Vector3.up, transform.up, m_rollMultiplier);
				base.transform.rotation = Quaternion.LookRotation(forward, upwards);
			}
		}
	}
}
