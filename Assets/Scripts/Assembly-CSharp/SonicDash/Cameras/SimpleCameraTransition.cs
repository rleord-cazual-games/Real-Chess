using System;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class SimpleCameraTransition : CameraTransition
	{
		[Serializable]
		public struct CameraTransitionData
		{
			public AnimationCurve m_movementSmoothing;

			public float m_movementTime;

			public AnimationCurve m_rotationSmoothing;

			public float m_rotationTime;

			public AnimationCurve m_fovSmoothing;

			public float m_fovTime;

			public AnimationCurve m_objectToKeepInViewWeight;

			public GameObject m_rotationPivot;
		}

		[SerializeField]
		protected CameraTransitionData m_transitionData = default(CameraTransitionData);

		protected Quaternion m_initialPivotRotation = Quaternion.identity;

		protected float m_initialPivotDistance;

		protected Vector3 m_positionLerpOffset;

		protected float m_positionLerpProgress;

		protected Quaternion m_rotationalLerpOffset;

		protected float m_rotationalLerpProgress;

		protected float m_fovOffset;

		protected float m_fovLerpProgress;

		public override void Prepare(Camera camera, CameraProxy newProxy)
		{
			m_positionLerpOffset = camera.transform.position - newProxy.transform.position;
			m_positionLerpProgress = 0f;
			m_rotationalLerpOffset = Quaternion.Inverse(newProxy.transform.rotation) * camera.transform.rotation;
			m_rotationalLerpProgress = 0f;
			if (CameraController.Instance.MainCamera != null)
			{
				m_fovOffset = CameraController.Instance.MainCamera.fieldOfView - newProxy.getFieldOfView();
				m_fovLerpProgress = 0f;
			}
		}

		public override LightweightTransform ProcessTransformTransition(LightweightTransform from, LightweightTransform to)
		{
			LightweightTransform result = to;
			if (m_positionLerpProgress < 1f && m_transitionData.m_movementSmoothing != null)
			{
				if (m_transitionData.m_movementTime == 0f)
				{
					m_positionLerpProgress = 1f;
				}
				else
				{
					m_positionLerpProgress += Time.deltaTime / m_transitionData.m_movementTime;
					m_positionLerpProgress = Mathf.Clamp01(m_positionLerpProgress);
				}
				float t = m_transitionData.m_movementSmoothing.Evaluate(m_positionLerpProgress);
				if (m_transitionData.m_rotationPivot != null)
				{
					Vector3 forward = to.Location - m_transitionData.m_rotationPivot.transform.position;
					Quaternion b = Quaternion.LookRotation(forward);
					float magnitude = forward.magnitude;
					Quaternion quaternion = Quaternion.Slerp(m_initialPivotRotation, b, t);
					float num = Mathf.Lerp(m_initialPivotDistance, magnitude, t);
					result.Location = m_transitionData.m_rotationPivot.transform.position + quaternion * Vector3.forward * num;
				}
				else
				{
					result.Location = to.Location + Vector3.Lerp(m_positionLerpOffset, Vector3.zero, t);
				}
			}
			if (m_rotationalLerpProgress < 1f && m_transitionData.m_rotationSmoothing != null)
			{
				if (m_transitionData.m_rotationTime == 0f)
				{
					m_rotationalLerpProgress = 1f;
				}
				else
				{
					m_rotationalLerpProgress += Time.deltaTime / m_transitionData.m_rotationTime;
					m_rotationalLerpProgress = Mathf.Clamp01(m_rotationalLerpProgress);
				}
				float t2 = m_transitionData.m_rotationSmoothing.Evaluate(m_rotationalLerpProgress);
				result.Orientation = to.Orientation * Quaternion.Lerp(m_rotationalLerpOffset, Quaternion.identity, t2);
			}
			base.TransitionInProgress = m_fovLerpProgress < 1f || m_positionLerpProgress < 1f || m_rotationalLerpProgress < 1f;
			return result;
		}

		public override float ProcessFOVTransition(float from, float to)
		{
			if (m_fovLerpProgress < 1f && m_transitionData.m_fovSmoothing != null)
			{
				if (m_transitionData.m_fovTime == 0f)
				{
					m_fovLerpProgress = 1f;
				}
				else
				{
					m_fovLerpProgress += Time.deltaTime / m_transitionData.m_fovTime;
					m_fovLerpProgress = Mathf.Clamp01(m_fovLerpProgress);
				}
				float t = m_transitionData.m_fovSmoothing.Evaluate(m_fovLerpProgress);
				to += Mathf.Lerp(m_fovOffset, 0f, t);
			}
			return to;
		}

		private void calculatePreviousCameraFOVTransition(ref float fov)
		{
		}

		public void calculatePreviousCameraTransition(ref Vector3 targetPosition, ref Quaternion targetRotation)
		{
		}
	}
}
