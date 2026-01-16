using System;
using System.Collections.Generic;
using SonicDash.Splines.Type;
using UnityEngine;

namespace SonicDash.Splines
{
	[ExecuteInEditMode]
	public class Spline : BaseSpline
	{
		public enum LaneSurfaceTag
		{
			Grass = 0
		}

		public const float m_laneToPavementDistance = 2.25f;

		public const int MinSplineId = 0;

		public const int MaxSplineId = 10;

		[SerializeField]
		public bool m_knotLengthDirtyFlag;

		[SerializeField]
		public int m_UID;

		[SerializeField]
		private List<Knot> m_knots;

		private float m_totalLength;

		public static float LaneToPavementDistance
		{
			get
			{
				return 2.25f;
			}
		}

		public int UID
		{
			get
			{
				return m_UID;
			}
		}

		public override int KnotCount
		{
			get
			{
				return m_knots.Count;
			}
		}

		public List<Knot> Knots
		{
			get
			{
				return m_knots;
			}
		}

		public Knot this[int knotIndex]
		{
			get
			{
				return m_knots[knotIndex];
			}
		}

		public override float TotalLength
		{
			get
			{
				return m_totalLength;
			}
		}

		public int RouteNodeIndex { get; set; }

		public void Awake()
		{
			InitSurfaceListsIfRequired();
			m_totalLength = CalculateTotalLength();
		}

		public void InitSurfaceListsIfRequired()
		{
		}

		public override float GetKnotLUTValue(int knotIndex, int lutIndex)
		{
			return m_knots[knotIndex].GetLUTValue(lutIndex);
		}

		public override float GetKnotLength(int knotIndex)
		{
			return m_knots[knotIndex].Length;
		}

		public override KnotTrackType.Type GetKnotType(int index)
		{
			KnotTrackType component = m_knots[index].GetComponent<KnotTrackType>();
			return (component != null) ? component.m_type : KnotTrackType.Type.Track;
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

		public Vector3 GetApproximateMidPoint()
		{
			return (Knots[0].transform.position + Knots[KnotCount - 1].transform.position) * 0.5f;
		}

		public LaneSurfaceTag GetLaneSurfaceTag(bool reverse)
		{
			return LaneSurfaceTag.Grass;
		}

		private void Start()
		{
		}

		public Knot GetHeadKnot()
		{
			if (m_knots != null && m_knots.Count > 0)
			{
				return m_knots[0];
			}
			return null;
		}

		public override LightweightTransform GetTailKnot()
		{
			if (m_knots != null && m_knots.Count > 0)
			{
				Knot knot = m_knots[m_knots.Count - 1];
				return new LightweightTransform(knot.transform);
			}
			return default(LightweightTransform);
		}

		public int GetKnotIndex(Knot knotToFind)
		{
			if (m_knots == null)
			{
				throw new UnityException("No knots to search in " + base.gameObject.name);
			}
			if (knotToFind.Spline != this)
			{
				throw new UnityException(string.Concat("knot ", knotToFind, " is part of spline ", knotToFind.Spline, ", not us, ", ToString()));
			}
			int num = 0;
			for (int i = 0; i < m_knots.Count; i++)
			{
				if (m_knots[i] == knotToFind)
				{
					return num;
				}
				num++;
			}
			throw new UnityException("Couldn't find position of knot " + knotToFind.gameObject.name);
		}

		public bool ContainsKnot(Knot knotToFind)
		{
			if (m_knots == null)
			{
				return false;
			}
			if (knotToFind.Spline != this)
			{
				return false;
			}
			int num = 0;
			foreach (Knot knot in m_knots)
			{
				if (knot == knotToFind)
				{
					return true;
				}
				num++;
			}
			return false;
		}

		public Knot GetKnotBefore(Knot knot)
		{
			int knotIndex = GetKnotIndex(knot);
			if (knotIndex > 0)
			{
				return m_knots[knotIndex - 1];
			}
			return null;
		}

		public Knot GetKnotAfter(Knot knot)
		{
			int knotIndex = GetKnotIndex(knot);
			if (knotIndex + 1 < m_knots.Count)
			{
				return m_knots[knotIndex + 1];
			}
			return null;
		}

		public override LightweightTransform GetKnotTransform(int index)
		{
			return new LightweightTransform(m_knots[index].transform);
		}

		public override SplinePosition FindAdjacentPointOnSpline(Vector3 position, Vector3 forward)
		{
			for (int i = 0; i < KnotCount - 1; i++)
			{
				Vector3 lhs = position - m_knots[i].GetPosition();
				Vector3 lhs2 = position - m_knots[i + 1].GetPosition();
				float num = Vector3.Dot(lhs, forward);
				if (Mathf.Abs(num) <= 0.01f)
				{
					return new SplinePosition
					{
						m_valid = true,
						m_position = m_knots[i].GetPosition(),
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
						m_position = m_knots[i + 1].GetPosition(),
						m_spline = this,
						m_knotIndex = i + 1,
						m_t = 0f
					};
				}
				if ((!(num >= 0f) || !(num2 >= 0f)) && (!(num < 0f) || !(num2 < 0f)))
				{
					Bezier.BezierControls controls = GetBezierControlsForKnots(i, i + 1);
					float t = FindAdjacentPointOnSegment(forward, position, m_knots[i], controls);
					Vector3 position2 = Bezier.PointAlongBezier(t, ref controls);
					return new SplinePosition
					{
						m_valid = true,
						m_position = position2,
						m_spline = this,
						m_knotIndex = i,
						m_t = t,
						m_splineDistance = (position - m_knots[i + 1].GetPosition()).magnitude
					};
				}
			}
			return default(SplinePosition);
		}

		private float FindAdjacentPointOnSegment(Vector3 forward, Vector3 pointOnPlane, Knot segmentKnot, Bezier.BezierControls curveControls)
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
			result.controlPt0 = m_knots[knot0].transform.position;
			result.controlPt1 = m_knots[knot0].transform.position + m_knots[knot0].GetTangentNext();
			result.controlPt2 = m_knots[knot1].transform.position + m_knots[knot1].GetTangentPrev();
			result.controlPt3 = m_knots[knot1].transform.position;
			return result;
		}

		public override float PointAndTangentAlongSpline(ref Vector3 point, ref Vector3 tangent, int knot, float t)
		{
			Bezier.BezierControls bezierControlsForKnots = GetBezierControlsForKnots(knot, knot + 1);
			return Bezier.PointAndTangentAlongBezier(ref point, ref tangent, t, bezierControlsForKnots);
		}

		public float PointAndTangentAlongSpline(ref Vector3 point, ref Vector3 tangent, int knot, float t, bool reverse)
		{
			float result = PointAndTangentAlongSpline(ref point, ref tangent, knot, t);
			if (reverse)
			{
				tangent = -tangent;
			}
			return result;
		}

		public float CalculateTotalLength()
		{
			float num = 0f;
			if (Knots == null)
			{
				return 0f;
			}
			for (int i = 0; i < Knots.Count; i++)
			{
				num += Knots[i].Length;
			}
			return num;
		}

		public Vector3 PointOnSpline(float t)
		{
			if (t <= 0f)
			{
				return m_knots[0].GetPosition();
			}
			if (t >= 1f)
			{
				return m_knots[m_knots.Count - 1].GetPosition();
			}
			float num = m_totalLength * t;
			float num2 = 0f;
			for (int i = 0; i < m_knots.Count; i++)
			{
				num2 += m_knots[i].Length;
				if (num2 >= num)
				{
					float num3 = num2 - m_knots[i].Length;
					float num4 = num - num3;
					float t2 = num4 / m_knots[i].Length;
					Vector3 point = Vector3.zero;
					Vector3 tangent = Vector3.zero;
					PointAndTangentAlongSpline(ref point, ref tangent, i, t2);
					return point;
				}
			}
			return m_knots[0].GetPosition();
		}

		private Vector3 PointOnSegmentUsingLinearTime(Knot segmentStartKnot, Bezier.BezierControls curveControls, float t)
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
			throw new NotImplementedException();
		}
	}
}
