using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class RotateAroundPlayerCameraTransition : CameraTransition
	{
		[SerializeField]
		private AnimationCurve m_smoothingRotation;

		[SerializeField]
		private AnimationCurve m_smoothingDistance;

		[SerializeField]
		private AnimationCurve m_smoothingFOV;

		[SerializeField]
		private float m_duration;

		private float m_lerpProgress;

		private float m_fovOffset;

		private Vector2 m_rotationOffset;

		private Vector2 m_positionOffset;

		private float m_initialPivotDistance;

		public override void Prepare(Camera camera, CameraProxy newProxy)
		{
			Vector3 forward = camera.transform.forward;
			Vector3 forward2 = newProxy.transform.forward;
			Vector2 vector = new Vector2(forward.x, forward.z);
			vector.Normalize();
			Vector2 vector2 = new Vector2(forward2.x, forward2.z);
			vector2.Normalize();
			float num = Vector2.Angle(vector2, vector);
			if (Vector3.Cross(vector2, vector).z > 0f)
			{
				num = 0f - num;
			}
			float num2 = Mathf.Asin(Vector3.Normalize(camera.transform.forward).y);
			float num3 = Mathf.Asin(Vector3.Normalize(newProxy.transform.forward).y);
			float newY = 57.29578f * (num2 - num3);
			m_rotationOffset.Set(num, newY);
			Vector3 value = camera.transform.position - MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
			Vector3 value2 = newProxy.transform.position - MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
			m_initialPivotDistance = value.magnitude;
			Vector2 vector3 = new Vector2(value.x, value.z);
			vector3.Normalize();
			Vector2 vector4 = new Vector2(value2.x, value2.z);
			vector4.Normalize();
			float num4 = Vector2.Angle(vector4, vector3);
			if (Vector3.Cross(vector4, vector3).z > 0f)
			{
				num4 = 0f - num4;
			}
			float num5 = Mathf.Asin(Vector3.Normalize(value).y);
			float num6 = Mathf.Asin(Vector3.Normalize(value2).y);
			float newY2 = 57.29578f * (num5 - num6);
			m_positionOffset.Set(num4, newY2);
			bool flag = m_positionOffset.x < 0f;
			bool flag2 = m_rotationOffset.x < 0f;
			if (flag != flag2)
			{
				m_rotationOffset.x = ((!flag2) ? (m_rotationOffset.x - 360f) : (m_rotationOffset.x + 360f));
			}
			m_lerpProgress = 0f;
			base.TransitionInProgress = true;
			if (CameraController.Instance.MainCamera != null)
			{
				m_fovOffset = CameraController.Instance.MainCamera.fieldOfView - newProxy.getFieldOfView();
			}
		}

		public override LightweightTransform ProcessTransformTransition(LightweightTransform from, LightweightTransform to)
		{
			LightweightTransform result = to;
			if (m_lerpProgress < 1f && m_smoothingDistance != null && m_smoothingRotation != null)
			{
				if (m_duration == 0f)
				{
					m_lerpProgress = 1f;
				}
				else
				{
					m_lerpProgress += Time.deltaTime / m_duration;
					m_lerpProgress = Mathf.Clamp01(m_lerpProgress);
				}
				float t = m_smoothingDistance.Evaluate(m_lerpProgress);
				float t2 = m_smoothingRotation.Evaluate(m_lerpProgress);
				Vector3 vector = to.Location - MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
				Quaternion quaternion = Quaternion.LookRotation(vector);
				float magnitude = vector.magnitude;
				Vector2 vector2 = Vector2.Lerp(m_positionOffset, Vector2.zero, t2);
				vector.Normalize();
				vector = Quaternion.AngleAxis(vector2.y, Vector3.left) * vector;
				vector = Quaternion.AngleAxis(vector2.x, Vector3.up) * vector;
				Quaternion quaternion2 = quaternion;
				quaternion2 = Quaternion.AngleAxis(vector2.y, quaternion * Vector3.left) * quaternion2;
				quaternion2 = Quaternion.AngleAxis(vector2.x, Vector3.up) * quaternion2;
				float num = Mathf.Lerp(m_initialPivotDistance, magnitude, t);
				result.Location = MonoSingleton<Team>.Instance.CurrentCharacter.transform.position + quaternion2 * Vector3.forward * num;
				Vector2 vector3 = Vector2.Lerp(m_rotationOffset, Vector2.zero, t2);
				result.Orientation = result.Orientation;
				result.Orientation = Quaternion.AngleAxis(vector3.y, result.Orientation * Vector3.left) * result.Orientation;
				result.Orientation = Quaternion.AngleAxis(vector3.x, Vector3.up) * result.Orientation;
			}
			base.TransitionInProgress = m_lerpProgress < 1f;
			return result;
		}

		public override float ProcessFOVTransition(float from, float to)
		{
			if (m_lerpProgress < 1f && m_smoothingFOV != null)
			{
				to += Mathf.Lerp(m_fovOffset, 0f, m_smoothingFOV.Evaluate(m_lerpProgress));
			}
			return to;
		}
	}
}
