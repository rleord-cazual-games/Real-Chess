using UnityEngine;

namespace SonicDash.Utils
{
	public static class QuaternionExtensions
	{
		public static Quaternion SmoothDamp(this Quaternion current, Quaternion target, ref Vector3 velocity, float smoothTime)
		{
			if (smoothTime == 0f)
			{
				return target;
			}
			if (current == target)
			{
				return target;
			}
			Vector3 current2 = current * Vector3.forward;
			Vector3 target2 = target * Vector3.forward;
			Vector3 forward = Vector3.SmoothDamp(current2, target2, ref velocity, smoothTime);
			return Quaternion.LookRotation(forward, Vector3.up);
		}

		public static Quaternion ExtractRotationFromMatrix(ref Matrix4x4 matrix)
		{
			Vector3 forward = default(Vector3);
			forward.x = matrix.m02;
			forward.y = matrix.m12;
			forward.z = matrix.m22;
			Vector3 upwards = default(Vector3);
			upwards.x = matrix.m01;
			upwards.y = matrix.m11;
			upwards.z = matrix.m21;
			return Quaternion.LookRotation(forward, upwards);
		}
	}
}
