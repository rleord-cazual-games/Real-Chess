using UnityEngine;

namespace SonicDash.Splines.Type
{
	public static class Bezier
	{
		public struct BezierControls
		{
			public Vector3 controlPt0;

			public Vector3 controlPt1;

			public Vector3 controlPt2;

			public Vector3 controlPt3;
		}

		public static Vector3 PointAlongBezier(float t, ref BezierControls controls)
		{
			float num = t * t;
			float num2 = num * t;
			float num3 = 1f - t;
			float num4 = num3 * num3;
			float num5 = num4 * num3;
			float num6 = 3f * num4;
			float num7 = 3f * num3;
			float x = num5 * controls.controlPt0.x + num6 * t * controls.controlPt1.x + num7 * num * controls.controlPt2.x + num2 * controls.controlPt3.x;
			float y = num5 * controls.controlPt0.y + num6 * t * controls.controlPt1.y + num7 * num * controls.controlPt2.y + num2 * controls.controlPt3.y;
			float z = num5 * controls.controlPt0.z + num6 * t * controls.controlPt1.z + num7 * num * controls.controlPt2.z + num2 * controls.controlPt3.z;
			return new Vector3(x, y, z);
		}

		public static Vector3 TangentAlongBezier(float t, BezierControls controls)
		{
			float num = t * t;
			float num2 = 1f - t;
			float num3 = num2 * num2;
			Vector3 result = (controls.controlPt1 - controls.controlPt0) * num3 + (controls.controlPt2 - controls.controlPt1) * 2f * t * num2 + (controls.controlPt3 - controls.controlPt2) * num;
			result.Normalize();
			return result;
		}

		public static float PointAndTangentAlongBezier(ref Vector3 point, ref Vector3 tangent, float t, BezierControls controls)
		{
			float num = t * t;
			float num2 = num * t;
			float num3 = 1f - t;
			float num4 = num3 * num3;
			float num5 = num4 * num3;
			point = num5 * controls.controlPt0 + 3f * num4 * t * controls.controlPt1 + 3f * num3 * num * controls.controlPt2 + num2 * controls.controlPt3;
			tangent = (controls.controlPt1 - controls.controlPt0) * num4 + (controls.controlPt2 - controls.controlPt1) * 2f * t * num3 + (controls.controlPt3 - controls.controlPt2) * num;
			float magnitude = tangent.magnitude;
			if (magnitude > 1E-05f)
			{
				tangent /= magnitude;
			}
			else
			{
				tangent = Vector3.zero;
			}
			return magnitude;
		}

		public static Vector3 DerivativeAlongBezier(float t, BezierControls controls)
		{
			float num = t * t;
			float num2 = 1f - t;
			float num3 = num2 * num2;
			return 3f * (controls.controlPt1 - controls.controlPt0) * num3 + 3f * (controls.controlPt2 - controls.controlPt1) * 2f * t * num2 + 3f * (controls.controlPt3 - controls.controlPt2) * num;
		}

		public static Vector3 SecondDerivativeAlongBezier(float t, BezierControls controls)
		{
			float num = 1f - t;
			return 6f * (controls.controlPt2 - 2f * controls.controlPt1 + controls.controlPt0) * num + 6f * (controls.controlPt3 - 2f * controls.controlPt2 + controls.controlPt1) * t;
		}

		public static float CalculateSegmentLengthRecursive(float start, float end, BezierControls controls)
		{
			Vector3 vector = PointAlongBezier(start, ref controls);
			Vector3 vector2 = PointAlongBezier(end, ref controls);
			float magnitude = (vector2 - vector).magnitude;
			float num = (start + end) * 0.5f;
			Vector3 vector3 = PointAlongBezier(num, ref controls);
			float num2 = (vector - vector3).magnitude + (vector2 - vector3).magnitude;
			if ((double)num2 > 0.1 && (double)Mathf.Abs(magnitude - num2) > 1E-06)
			{
				return CalculateSegmentLengthRecursive(start, num, controls) + CalculateSegmentLengthRecursive(num, end, controls);
			}
			return num2;
		}

		public static float CalculateLengthBruteForce(BezierControls controls, int iterations)
		{
			float num = 0f;
			for (int i = 0; i < iterations; i++)
			{
				float t = (float)i / (float)iterations;
				Vector3 vector = PointAlongBezier(t, ref controls);
				float t2 = (float)(i + 1) / (float)iterations;
				Vector3 vector2 = PointAlongBezier(t2, ref controls);
				num += (vector2 - vector).magnitude;
			}
			return num;
		}

		public static float CalculateLength(BezierControls controls)
		{
			return CalculateSegmentLengthRecursive(0f, 1f, controls);
		}

		public static void SplitSpline(ref BezierControls spline0, ref BezierControls spline1, BezierControls controls, float ratio)
		{
			Vector3 vector = controls.controlPt0 + ratio * (controls.controlPt1 - controls.controlPt0);
			Vector3 vector2 = controls.controlPt1 + ratio * (controls.controlPt2 - controls.controlPt1);
			Vector3 vector3 = controls.controlPt2 + ratio * (controls.controlPt3 - controls.controlPt2);
			Vector3 vector4 = vector + ratio * (vector2 - vector);
			Vector3 vector5 = vector2 + ratio * (vector3 - vector2);
			Vector3 vector6 = vector4 + ratio * (vector5 - vector4);
			spline0.controlPt0 = controls.controlPt0;
			spline0.controlPt1 = vector;
			spline0.controlPt2 = vector4;
			spline0.controlPt3 = vector6;
			spline1.controlPt0 = vector6;
			spline1.controlPt1 = vector5;
			spline1.controlPt2 = vector3;
			spline1.controlPt3 = controls.controlPt3;
		}

		public static BezierControls CombineSplines(BezierControls spline0, BezierControls spline1)
		{
			float num = 0.5f;
			Vector3 vector = 0.5f * (spline0.controlPt1 - spline0.controlPt0);
			BezierControls controls = default(BezierControls);
			controls.controlPt0 = spline0.controlPt0;
			controls.controlPt1 = spline0.controlPt1;
			controls.controlPt2 = spline1.controlPt2;
			controls.controlPt3 = spline1.controlPt3;
			Vector3 vector2 = PointAlongBezier(num, ref controls);
			Vector3 vector3 = controls.controlPt1 + num * (controls.controlPt2 - controls.controlPt1);
			float num2 = num * num;
			float num3 = num * num2;
			float num4 = 1f - num;
			float num5 = num4 * num4;
			float num6 = num5 * num4;
			float num7 = Mathf.Abs((num3 + num6) / (num3 + num6 - 1f));
			Vector3 vector4 = vector2 + (vector2 - vector3) / num7;
			Vector3 vector5 = vector4 + (1f + num7) * (spline0.controlPt3 - vector4);
			Vector3 vector6 = spline0.controlPt3 - vector * 0.5f;
			Vector3 vector7 = spline0.controlPt3 + vector * 0.5f;
			Vector3 vector8 = vector5 + 2f * (vector6 - vector5);
			Vector3 vector9 = vector5 + 2f * (vector7 - vector5);
			controls.controlPt1 = controls.controlPt0 + 2f * (vector8 - controls.controlPt0);
			controls.controlPt2 = controls.controlPt3 + 2f * (vector9 - controls.controlPt3);
			return controls;
		}

		public static float FindNearestPointOnSpline(Vector3 point, BezierControls controls)
		{
			return FindNearestPointOnSpline(point, controls, 0.001f);
		}

		public static float FindNearestPointOnSpline(Vector3 point, BezierControls controls, float epsilon)
		{
			float num = 0.5f;
			float num2 = 0.5f;
			int num3 = 1000;
			while (num2 > epsilon && num3 > 0)
			{
				num3--;
				Vector3 vector = PointAlongBezier(num, ref controls);
				Vector3 vector2 = PointAlongBezier(num - num2 * 0.5f, ref controls);
				Vector3 vector3 = PointAlongBezier(num + num2 * 0.5f, ref controls);
				if ((vector - point).sqrMagnitude > (vector2 - point).sqrMagnitude || (vector - point).sqrMagnitude > (vector3 - point).sqrMagnitude)
				{
					num = ((!((vector2 - point).sqrMagnitude < (vector3 - point).sqrMagnitude)) ? (num + num2 * 0.5f) : (num - num2 * 0.5f));
				}
				num2 *= 0.5f;
			}
			return num;
		}

		public static float NewtonRaphsonIterationX(float startPoint, BezierControls controls)
		{
			float num = startPoint;
			int num2 = 0;
			while (true)
			{
				Vector3 vector = DerivativeAlongBezier(num, controls);
				Vector3 vector2 = SecondDerivativeAlongBezier(num, controls);
				float num3 = num - vector.x / vector2.x;
				if (Mathf.Abs(num3 - num) < 0.001f)
				{
					return num;
				}
				num2++;
				if (num2 > 10)
				{
					break;
				}
				num = num3;
			}
			return 0f;
		}

		public static float NewtonRaphsonIterationZ(float startPoint, BezierControls controls)
		{
			float num = startPoint;
			int num2 = 0;
			while (true)
			{
				Vector3 vector = DerivativeAlongBezier(num, controls);
				Vector3 vector2 = SecondDerivativeAlongBezier(num, controls);
				float num3 = num - vector.z / vector2.z;
				if ((double)Mathf.Abs(num3 - num) < 0.001)
				{
					return num;
				}
				num2++;
				if (num2 > 10)
				{
					break;
				}
				num = num3;
			}
			return 0f;
		}

		public static void CalculateBounds(ref Vector3[] box, int numSteps, BezierControls controls)
		{
			BezierControls controls2 = default(BezierControls);
			controls2.controlPt0 = Vector3.zero;
			controls2.controlPt1 = controls.controlPt1 - controls.controlPt0;
			controls2.controlPt2 = controls.controlPt2 - controls.controlPt0;
			controls2.controlPt3 = controls.controlPt3 - controls.controlPt0;
			Quaternion quaternion = Quaternion.FromToRotation(controls2.controlPt3, Vector3.forward);
			controls2.controlPt1 = quaternion * controls2.controlPt1;
			controls2.controlPt2 = quaternion * controls2.controlPt2;
			controls2.controlPt3 = quaternion * controls2.controlPt3;
			Vector3 min = Vector3.zero;
			Vector3 max = Vector3.zero;
			CalculateBoundsAxisAligned(ref min, ref max, numSteps, controls2);
			box[0].Set(min.x, min.y, min.z);
			box[1].Set(min.x, min.y, max.z);
			box[2].Set(max.x, min.y, max.z);
			box[3].Set(max.x, min.y, min.z);
			box[4].Set(min.x, max.y, min.z);
			box[5].Set(min.x, max.y, max.z);
			box[6].Set(max.x, max.y, max.z);
			box[7].Set(max.x, max.y, min.z);
			for (int i = 0; i < 8; i++)
			{
				box[i] = Quaternion.Inverse(quaternion) * box[i];
				box[i] += controls.controlPt0;
			}
		}

		public static void CalculateBoundsAxisAligned(ref Vector3 min, ref Vector3 max, int numSteps, BezierControls controls)
		{
			int num = 0;
			float[] array = new float[16];
			for (int i = 0; i < numSteps + 1; i++)
			{
				float startPoint = (float)i / (float)numSteps;
				float num2 = NewtonRaphsonIterationX(startPoint, controls);
				if (num2 > 0f && num2 < 1f)
				{
					bool flag = false;
					for (int j = 0; j < num; j++)
					{
						if ((double)Mathf.Abs(num2 - array[j]) <= 0.001)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						array[num] = num2;
						num++;
					}
				}
				num2 = NewtonRaphsonIterationZ(startPoint, controls);
				if (!(num2 > 0f) || !(num2 < 1f))
				{
					continue;
				}
				bool flag2 = false;
				for (int k = 0; k < num; k++)
				{
					if ((double)Mathf.Abs(num2 - array[k]) <= 0.001)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					array[num] = num2;
					num++;
				}
			}
			min = Vector3.Min(controls.controlPt0, controls.controlPt3);
			max = Vector3.Max(controls.controlPt0, controls.controlPt3);
			for (int l = 0; l < num; l++)
			{
				float t = array[l];
				Vector3 rhs = PointAlongBezier(t, ref controls);
				min = Vector3.Min(min, rhs);
				max = Vector3.Max(max, rhs);
			}
		}
	}
}
