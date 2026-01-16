using UnityEngine;

namespace SonicDash.Utils
{
	public static class Vector3Extensions
	{
		public static Vector3 LerpUnclamped(this Vector3 from, Vector3 to, float t)
		{
			return new Vector3(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t, from.z + (to.z - from.z) * t);
		}

		public static Vector3 SmoothDampIndependentAxis(this Vector3 current, Vector3 target, ref Vector3 currentVelocity, Vector3 smoothTime)
		{
			if (Time.deltaTime == 0f)
			{
				return current;
			}
			float currentVelocity2 = currentVelocity.x;
			float currentVelocity3 = currentVelocity.y;
			float currentVelocity4 = currentVelocity.z;
			Vector3 zero = Vector3.zero;
			zero.x = Mathf.SmoothDamp(current.x, target.x, ref currentVelocity2, smoothTime.x);
			zero.y = Mathf.SmoothDamp(current.y, target.y, ref currentVelocity3, smoothTime.y);
			zero.z = Mathf.SmoothDamp(current.z, target.z, ref currentVelocity4, smoothTime.z);
			currentVelocity.x = currentVelocity2;
			currentVelocity.y = currentVelocity3;
			currentVelocity.z = currentVelocity4;
			return zero;
		}

		public static Vector3 SmoothDampAngleIndependentAxis(this Vector3 current, Vector3 target, ref Vector3 currentVelocity, Vector3 smoothTime)
		{
			if (Time.deltaTime == 0f)
			{
				return current;
			}
			float currentVelocity2 = currentVelocity.x;
			float currentVelocity3 = currentVelocity.y;
			float currentVelocity4 = currentVelocity.z;
			Vector3 zero = Vector3.zero;
			zero.x = Mathf.SmoothDampAngle(current.x, target.x, ref currentVelocity2, smoothTime.x);
			zero.y = Mathf.SmoothDampAngle(current.y, target.y, ref currentVelocity3, smoothTime.y);
			zero.z = Mathf.SmoothDampAngle(current.z, target.z, ref currentVelocity4, smoothTime.z);
			currentVelocity.x = currentVelocity2;
			currentVelocity.y = currentVelocity3;
			currentVelocity.z = currentVelocity4;
			return zero;
		}

		public static Vector3 ExtractTranslationFromMatrix(ref Matrix4x4 matrix)
		{
			Vector3 result = default(Vector3);
			result.x = matrix.m03;
			result.y = matrix.m13;
			result.z = matrix.m23;
			return result;
		}
	}
}
