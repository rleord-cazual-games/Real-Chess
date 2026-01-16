using SonicDash.Splines.Type;
using UnityEngine;

namespace SonicDash.Splines
{
	public abstract class BaseSpline : MonoBehaviour
	{
		public struct SplinePosition
		{
			public bool m_valid;

			public Vector3 m_position;

			public Vector3 m_offset;

			public BaseSpline m_spline;

			public int m_knotIndex;

			public float m_t;

			public float m_segmentRatio;

			public float m_splineDistance;

			public float m_splineRatio;
		}

		public abstract int KnotCount { get; }

		public abstract float TotalLength { get; }

		public abstract LightweightTransform GetTailKnot();

		public abstract LightweightTransform GetKnotTransform(int index);

		public abstract KnotTrackType.Type GetKnotType(int index);

		public abstract SplinePosition FindNearestPointOnSpline(Vector3 position);

		public abstract float PointAndTangentAlongSpline(ref Vector3 point, ref Vector3 tangent, int knot, float t);

		public abstract SplinePosition FindAdjacentPointOnSpline(Vector3 position, Vector3 forward);

		public abstract float FindRatio(int knot, float t);

		public abstract Bezier.BezierControls GetBezierControlsForKnots(int knot0Index, int knot1Index);

		public abstract float GetKnotLUTValue(int knotIndex, int lutIndex);

		public abstract float GetKnotLength(int knotIndex);

		public abstract void RecalulatePositions();

		public static void GetTransform(ref Vector3 position, ref Quaternion rotation, SplinePosition splinePosition, bool reverse)
		{
			BaseSpline spline = splinePosition.m_spline;
			Bezier.BezierControls bezierControlsForKnots = spline.GetBezierControlsForKnots(splinePosition.m_knotIndex, splinePosition.m_knotIndex + 1);
			Vector3 tangent = Vector3.zero;
			Bezier.PointAndTangentAlongBezier(ref position, ref tangent, splinePosition.m_t, bezierControlsForKnots);
			Vector3 upwards = Vector3.Lerp(spline.GetKnotTransform(splinePosition.m_knotIndex).Up, spline.GetKnotTransform(splinePosition.m_knotIndex + 1).Up, splinePosition.m_segmentRatio);
			position += spline.transform.rotation * splinePosition.m_offset;
			if (reverse)
			{
				rotation = Quaternion.LookRotation(-tangent, upwards);
			}
			else
			{
				rotation = Quaternion.LookRotation(tangent, upwards);
			}
		}
	}
}
