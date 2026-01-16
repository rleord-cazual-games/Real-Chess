using System;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class ShakeCameraTransition : SimpleCameraTransition
	{
		[Serializable]
		public struct CameraShakeTransitionData
		{
			public AnimationCurve m_shakeCurve;

			public Vector2 m_amplitude;

			public Vector2 m_frequency;
		}

		[SerializeField]
		protected CameraShakeTransitionData m_shakeData;

		public override void Prepare(Camera camera, CameraProxy newProxy)
		{
			base.Prepare(camera, newProxy);
		}

		public override LightweightTransform ProcessTransformTransition(LightweightTransform from, LightweightTransform to)
		{
			LightweightTransform result = base.ProcessTransformTransition(from, to);
			if (m_positionLerpProgress < 1f && m_shakeData.m_shakeCurve != null)
			{
				float num = m_shakeData.m_shakeCurve.Evaluate(m_positionLerpProgress);
				Vector2 vector = m_shakeData.m_frequency * (float)Math.PI * 2f * m_transitionData.m_movementTime;
				vector *= m_positionLerpProgress;
				Vector2 vector2 = new Vector2(Mathf.Sin(vector.x) * m_shakeData.m_amplitude.x, Mathf.Sin(vector.y) * m_shakeData.m_amplitude.y);
				vector2 *= num;
				Vector3 location = result.Location;
				location.x += vector2.x;
				location.y += vector2.y;
				result.Location = location;
			}
			return result;
		}
	}
}
