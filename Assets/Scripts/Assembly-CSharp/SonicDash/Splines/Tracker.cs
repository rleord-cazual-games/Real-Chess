using SonicDash.Splines.Type;
using UnityEngine;

namespace SonicDash.Splines
{
	public class Tracker
	{
		private const float MaxLookAheadDistance = 90f;

		private const int c_invalidConectionIndex = -1;

		private const int c_invalidLaneIndex = -100;

		private BaseSpline.SplinePosition m_position;

		private float m_segmentDistance;

		private bool m_reverse;

		private bool m_isPlayer;

		private Bezier.BezierControls m_curveControls;

		public BaseSpline PreviousSpline { get; private set; }

		public int KnotIndex
		{
			get
			{
				return m_position.m_knotIndex;
			}
		}

		public float T
		{
			get
			{
				return m_position.m_t;
			}
		}

		public float SegmentDistance
		{
			get
			{
				return m_segmentDistance;
			}
		}

		public float SplineDistance
		{
			get
			{
				return m_position.m_splineDistance;
			}
		}

		public float SplineRatio
		{
			get
			{
				return m_position.m_splineRatio;
			}
		}

		public bool IsPlayer
		{
			get
			{
				return m_isPlayer;
			}
		}

		public bool IsReverse
		{
			get
			{
				return m_reverse;
			}
			set
			{
				m_reverse = value;
			}
		}

		public float CurrentPositionRatio
		{
			get
			{
				return m_position.m_segmentRatio;
			}
		}

		public Tracker(Vector3 point, bool sendMessages, bool isPlayer)
		{
			m_isPlayer = isPlayer;
		}

		public Tracker()
		{
		}

		public Tracker(BaseSpline.SplinePosition position)
		{
			Reset(position);
		}

		public BaseSpline.SplinePosition GetSplinePosition()
		{
			return m_position;
		}

		public void Reset(BaseSpline.SplinePosition position)
		{
			m_position = position;
			m_position.m_segmentRatio = ((!(m_position.m_spline == null)) ? m_position.m_spline.FindRatio(m_position.m_knotIndex, m_position.m_t) : 0f);
			UpdateCurveControls();
			ResetParameters();
		}

		private void ResetParameters()
		{
			m_reverse = false;
			float currentSplineSegmentLength = GetCurrentSplineSegmentLength();
			m_segmentDistance = m_position.m_segmentRatio * currentSplineSegmentLength;
		}

		private void UpdateCurveControls()
		{
			if (m_position.m_knotIndex < m_position.m_spline.KnotCount && m_position.m_knotIndex + 1 < m_position.m_spline.KnotCount)
			{
				m_curveControls = m_position.m_spline.GetBezierControlsForKnots(m_position.m_knotIndex, m_position.m_knotIndex + 1);
			}
		}

		public BaseSpline GetSpline()
		{
			return m_position.m_spline;
		}

		public static bool IsInFront(Tracker tracker0, Tracker tracker1)
		{
			if (tracker0.IsReverse)
			{
				if (tracker0.m_position.m_knotIndex < tracker1.m_position.m_knotIndex)
				{
					return true;
				}
				if (tracker0.m_position.m_knotIndex > tracker1.m_position.m_knotIndex)
				{
					return false;
				}
				return tracker0.m_position.m_t < tracker1.m_position.m_t;
			}
			if (tracker0.m_position.m_knotIndex > tracker1.m_position.m_knotIndex)
			{
				return true;
			}
			if (tracker0.m_position.m_knotIndex < tracker1.m_position.m_knotIndex)
			{
				return false;
			}
			return tracker0.m_position.m_t > tracker1.m_position.m_t;
		}

		public static bool IsInFront(Tracker tracker0, BaseSpline spline1, int knotIndex1, float t1, bool reverse1)
		{
			if (tracker0.IsReverse)
			{
				if (tracker0.m_position.m_knotIndex < knotIndex1)
				{
					return true;
				}
				if (tracker0.m_position.m_knotIndex > knotIndex1)
				{
					return false;
				}
				return tracker0.m_position.m_t < t1;
			}
			if (tracker0.m_position.m_knotIndex > knotIndex1)
			{
				return true;
			}
			if (tracker0.m_position.m_knotIndex < knotIndex1)
			{
				return false;
			}
			return tracker0.m_position.m_t > t1;
		}

		public void GetTransform(ref Vector3 position, ref Quaternion rotation)
		{
			Bezier.BezierControls curveControls = m_curveControls;
			Vector3 tangent = Vector3.zero;
			Bezier.PointAndTangentAlongBezier(ref position, ref tangent, m_position.m_t, curveControls);
			Vector3 zero = Vector3.zero;
			rotation = Quaternion.LookRotation(upwards: (m_position.m_knotIndex < m_position.m_spline.KnotCount && m_position.m_knotIndex + 1 < m_position.m_spline.KnotCount) ? Vector3.Lerp(m_position.m_spline.GetKnotTransform(m_position.m_knotIndex).Up, m_position.m_spline.GetKnotTransform(m_position.m_knotIndex + 1).Up, m_position.m_segmentRatio) : m_position.m_spline.GetKnotTransform(m_position.m_spline.KnotCount - 1).Up, forward: tangent);
		}

		public bool AdvanceAlongSpline(float speed, BaseSpline nextSpline)
		{
			bool end = false;
			if (m_position.m_spline != null)
			{
				float num = speed * Time.deltaTime;
				m_position.m_splineDistance += num;
				m_position.m_splineRatio = m_position.m_splineDistance / m_position.m_spline.TotalLength;
				if (m_reverse)
				{
					m_segmentDistance -= num;
				}
				else
				{
					m_segmentDistance += num;
				}
				float num2 = HandleEndOfSplineSegment(ref end, speed < 0f, num, nextSpline);
				m_position.m_segmentRatio = m_segmentDistance / num2;
				if (m_position.m_segmentRatio > 0f && m_position.m_segmentRatio < 1f)
				{
					float num3 = m_position.m_segmentRatio * 128f;
					int num4 = (int)num3;
					float num5 = 0f;
					float t = num3 - (float)num4;
					num5 = Mathf.Lerp(m_position.m_spline.GetKnotLUTValue(m_position.m_knotIndex, num4), m_position.m_spline.GetKnotLUTValue(m_position.m_knotIndex, num4 + 1), t);
					m_position.m_t = num5;
				}
				else
				{
					m_position.m_t = Mathf.Clamp(m_position.m_segmentRatio, 0f, 1f);
				}
			}
			return end;
		}

		public bool AdvanceToNextKnot(BaseSpline nextSpline)
		{
			bool result = false;
			if (m_position.m_knotIndex < m_position.m_spline.KnotCount - 2)
			{
				m_position.m_knotIndex++;
				UpdateCurveControls();
				float num = 0f;
				for (int i = 0; i < m_position.m_knotIndex - 2; i++)
				{
					num += m_position.m_spline.GetKnotLength(i);
				}
				m_position.m_splineDistance = num;
			}
			else if (nextSpline != null)
			{
				m_position.m_spline = nextSpline;
				m_position.m_knotIndex = 0;
				m_reverse = false;
				GetCurrentSplineSegmentLength();
				m_segmentDistance = 0f;
				m_position.m_splineDistance = 0f;
				result = true;
			}
			m_position.m_splineRatio = m_position.m_splineDistance / m_position.m_spline.TotalLength;
			m_position.m_position = m_position.m_spline.GetKnotTransform(m_position.m_knotIndex).Location;
			m_position.m_t = 0f;
			return result;
		}

		private float GetCurrentSplineSegmentLength()
		{
			return m_position.m_spline.GetKnotLength(m_position.m_knotIndex);
		}

		public float HandleEndOfSplineSegment(ref bool end, bool goingBackwards, float distanceTravelled, BaseSpline nextSpline)
		{
			float currentSplineSegmentLength = GetCurrentSplineSegmentLength();
			if (m_segmentDistance < 0f || m_segmentDistance > currentSplineSegmentLength)
			{
				if (m_segmentDistance < 0f)
				{
					if (m_position.m_knotIndex > 0)
					{
						m_position.m_knotIndex--;
						UpdateCurveControls();
						currentSplineSegmentLength = GetCurrentSplineSegmentLength();
						m_segmentDistance += currentSplineSegmentLength;
					}
					else
					{
						end = true;
					}
				}
				else
				{
					m_segmentDistance -= currentSplineSegmentLength;
					if (m_position.m_knotIndex < m_position.m_spline.KnotCount - 2)
					{
						m_position.m_knotIndex++;
						UpdateCurveControls();
						currentSplineSegmentLength = GetCurrentSplineSegmentLength();
					}
					else
					{
						end = true;
					}
				}
			}
			if (end && nextSpline != null)
			{
				bool flag = !m_reverse;
				bool flag2 = false;
				m_position.m_spline = nextSpline;
				if (flag)
				{
					m_position.m_knotIndex = 0;
					m_reverse = false;
					currentSplineSegmentLength = GetCurrentSplineSegmentLength();
					if (flag2)
					{
						m_segmentDistance = ((!m_reverse) ? distanceTravelled : (currentSplineSegmentLength - distanceTravelled));
					}
					else
					{
						m_segmentDistance = Mathf.Abs(m_segmentDistance);
					}
				}
				else
				{
					m_position.m_knotIndex = m_position.m_spline.KnotCount - 2;
					m_reverse = true;
					currentSplineSegmentLength = GetCurrentSplineSegmentLength();
					if (flag2)
					{
						m_segmentDistance = ((!m_reverse) ? distanceTravelled : (currentSplineSegmentLength - distanceTravelled));
					}
					else
					{
						currentSplineSegmentLength = GetCurrentSplineSegmentLength();
						m_segmentDistance = currentSplineSegmentLength - Mathf.Abs(m_segmentDistance);
					}
				}
				m_position.m_splineDistance = m_segmentDistance;
				m_position.m_splineRatio = m_position.m_splineDistance / m_position.m_spline.TotalLength;
				UpdateCurveControls();
			}
			return currentSplineSegmentLength;
		}
	}
}
