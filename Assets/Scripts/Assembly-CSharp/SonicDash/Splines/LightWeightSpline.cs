using System;
using SonicDash.Splines.Type;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Splines
{
	[ExecuteInEditMode]
	public class LightWeightSpline : BaseSpline
	{
		[Serializable]
		public class LightWeightKnot
		{
			[SerializeField]
			private Matrix4x4 m_localtransform;

			[SerializeField]
			private KnotTrackType.Type m_type;

			[SerializeField]
			private float m_length;

			[SerializeField]
			private Vector3 m_controlPointNext;

			[SerializeField]
			private Vector3 m_controlPointPrev;

			[SerializeField]
			private float[] m_tLut;

			public LightweightTransform Transform { get; set; }

			public Vector3 TangentNext { get; set; }

			public Vector3 TangentPrev { get; set; }

			public Matrix4x4 LocalTransform
			{
				get
				{
					return m_localtransform;
				}
			}

			public KnotTrackType.Type Type
			{
				get
				{
					return m_type;
				}
			}

			public float Length
			{
				get
				{
					return m_length;
				}
			}

			public Vector3 ControlPointPrev
			{
				get
				{
					return m_controlPointPrev;
				}
			}

			public Vector3 ControlPointNext
			{
				get
				{
					return m_controlPointNext;
				}
			}

			public float[] TLUT
			{
				get
				{
					return m_tLut;
				}
			}

			public void Initialise(Matrix4x4 localTransform, KnotTrackType.Type knotType, float length, Vector3 controlPointPrev, Vector3 controlPointNext, float[] lut)
			{
				m_localtransform = localTransform;
				m_type = knotType;
				m_length = length;
				m_tLut = lut;
				m_controlPointNext = controlPointNext;
				m_controlPointPrev = controlPointPrev;
			}

			public float GetLUTValue(int index)
			{
				if (m_tLut == null)
				{
					return 0f;
				}
				if (index >= m_tLut.Length)
				{
					return 1f;
				}
				if (index < 0)
				{
					return 0f;
				}
				return m_tLut[index];
			}
		}

		[SerializeField]
		private LightWeightKnot[] m_knots;

		[SerializeField]
		private float m_totalLength;

		public override int KnotCount
		{
			get
			{
				return m_knots.Length;
			}
		}

		public LightWeightKnot[] Knots
		{
			get
			{
				return m_knots;
			}
		}

		public override float TotalLength
		{
			get
			{
				return m_totalLength;
			}
		}

		public override LightweightTransform GetKnotTransform(int index)
		{
			return m_knots[index].Transform;
		}

		public override KnotTrackType.Type GetKnotType(int index)
		{
			return m_knots[index].Type;
		}

		public override float GetKnotLUTValue(int knotIndex, int lutIndex)
		{
			return m_knots[knotIndex].TLUT[lutIndex];
		}

		public override float GetKnotLength(int knotIndex)
		{
			return m_knots[knotIndex].Length;
		}

		public override float FindRatio(int knot, float t)
		{
			if (Knots[knot].GetLUTValue(0) <= t && Knots[knot].GetLUTValue(1) > t)
			{
				return 0f;
			}
			int num = 64;
			int num2 = num;
			while (num2 > 0)
			{
				num2 /= 2;
				if (Knots[knot].GetLUTValue(num) <= t && Knots[knot].GetLUTValue(num + 1) > t)
				{
					return (float)num / 128f;
				}
				num = ((!(Knots[knot].GetLUTValue(num) < t)) ? (num - num2) : (num + num2));
			}
			return 1f;
		}

		public override LightweightTransform GetTailKnot()
		{
			return m_knots[m_knots.Length - 1].Transform;
		}

		public override SplinePosition FindAdjacentPointOnSpline(Vector3 position, Vector3 forward)
		{
			for (int i = 0; i < KnotCount - 1; i++)
			{
				Vector3 lhs = position - m_knots[i].Transform.Location;
				Vector3 lhs2 = position - m_knots[i + 1].Transform.Location;
				float num = Vector3.Dot(lhs, forward);
				if (Mathf.Abs(num) <= 0.01f)
				{
					return new SplinePosition
					{
						m_valid = true,
						m_position = m_knots[i].Transform.Location,
						m_spline = this,
						m_knotIndex = i,
						m_t = 0f
					};
				}
				float num2 = Vector3.Dot(lhs2, forward);
				if (Mathf.Abs(num2) <= 0.01f)
				{
					return new SplinePosition
					{
						m_valid = true,
						m_position = m_knots[i + 1].Transform.Location,
						m_spline = this,
						m_knotIndex = i + 1,
						m_t = 0f
					};
				}
				if ((!(num >= 0f) || !(num2 >= 0f)) && (!(num < 0f) || !(num2 < 0f)))
				{
					Bezier.BezierControls controls = GetBezierControlsForKnots(i, i + 1);
					float t = FindAdjacentPointOnSegment(forward, position, controls);
					Vector3 position2 = Bezier.PointAlongBezier(t, ref controls);
					return new SplinePosition
					{
						m_valid = true,
						m_position = position2,
						m_spline = this,
						m_knotIndex = i,
						m_t = t,
						m_splineDistance = (position - m_knots[i + 1].Transform.Location).magnitude
					};
				}
			}
			return default(SplinePosition);
		}

		private float FindAdjacentPointOnSegment(Vector3 forward, Vector3 pointOnPlane, Bezier.BezierControls curveControls)
		{
			float num = 0.5f;
			for (float num2 = 0.5f; num2 > 1E-07f; num2 *= 0.5f)
			{
				Vector3 vector = Bezier.PointAlongBezier(num, ref curveControls);
				Vector3 vector2 = Bezier.PointAlongBezier(num - num2, ref curveControls);
				Vector3 vector3 = Bezier.PointAlongBezier(num + num2, ref curveControls);
				Vector3 lhs = pointOnPlane - vector;
				Vector3 lhs2 = pointOnPlane - vector2;
				Vector3 lhs3 = pointOnPlane - vector3;
				float num3 = Vector3.Dot(lhs, forward);
				if (Mathf.Abs(num3) <= 0.01f)
				{
					return num;
				}
				float f = Vector3.Dot(lhs2, forward);
				if (Mathf.Abs(f) <= 0.01f)
				{
					return num - num2;
				}
				float f2 = Vector3.Dot(lhs3, forward);
				if (Mathf.Abs(f2) <= 0.01f)
				{
					return num + num2;
				}
				num = ((!(num3 <= 0f)) ? (num + num2 * 0.5f) : (num - num2 * 0.5f));
			}
			return num;
		}

		public override SplinePosition FindNearestPointOnSpline(Vector3 position)
		{
			float num = float.MaxValue;
			Vector3 position2 = Vector3.zero;
			int knotIndex = -1;
			float t = 0f;
			for (int i = 0; i < KnotCount - 1; i++)
			{
				Bezier.BezierControls controls = GetBezierControlsForKnots(i, i + 1);
				float num2 = Bezier.FindNearestPointOnSpline(position, controls);
				Vector3 vector = Bezier.PointAlongBezier(num2, ref controls);
				if ((vector - position).sqrMagnitude < num)
				{
					position2 = vector;
					num = (vector - position).sqrMagnitude;
					knotIndex = i;
					t = num2;
				}
			}
			return new SplinePosition
			{
				m_valid = true,
				m_position = position2,
				m_offset = Vector3.zero,
				m_spline = this,
				m_knotIndex = knotIndex,
				m_t = t
			};
		}

		public override Bezier.BezierControls GetBezierControlsForKnots(int knot0, int knot1)
		{
			Bezier.BezierControls result = default(Bezier.BezierControls);
			result.controlPt0 = m_knots[knot0].Transform.Location;
			result.controlPt1 = m_knots[knot0].Transform.Location + m_knots[knot0].TangentNext;
			result.controlPt2 = m_knots[knot1].Transform.Location + m_knots[knot1].TangentPrev;
			result.controlPt3 = m_knots[knot1].Transform.Location;
			return result;
		}

		public override float PointAndTangentAlongSpline(ref Vector3 point, ref Vector3 tangent, int knot, float t)
		{
			Bezier.BezierControls bezierControlsForKnots = GetBezierControlsForKnots(knot, knot + 1);
			return Bezier.PointAndTangentAlongBezier(ref point, ref tangent, t, bezierControlsForKnots);
		}

		private Vector3 PointOnSegmentUsingLinearTime(LightWeightKnot segmentStartKnot, Bezier.BezierControls curveControls, float t)
		{
			float num = t * 128f;
			int num2 = (int)num;
			float num3 = 0f;
			float t2 = num - (float)num2;
			num3 = Mathf.Lerp(segmentStartKnot.GetLUTValue(num2), segmentStartKnot.GetLUTValue(num2 + 1), t2);
			return Bezier.PointAlongBezier(num3, ref curveControls);
		}

		public override void RecalulatePositions()
		{
			for (int i = 0; i < m_knots.Length; i++)
			{
				Matrix4x4 localTransform = m_knots[i].LocalTransform;
				Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
				Matrix4x4 matrix = localToWorldMatrix * localTransform;
				Vector3 vector = Vector3Extensions.ExtractTranslationFromMatrix(ref matrix);
				Quaternion rot = QuaternionExtensions.ExtractRotationFromMatrix(ref matrix);
				m_knots[i].Transform = new LightweightTransform(vector, rot);
				m_knots[i].TangentNext = matrix.MultiplyPoint3x4(m_knots[i].ControlPointNext) - vector;
				m_knots[i].TangentPrev = matrix.MultiplyPoint3x4(m_knots[i].ControlPointPrev) - vector;
			}
		}
	}
}
