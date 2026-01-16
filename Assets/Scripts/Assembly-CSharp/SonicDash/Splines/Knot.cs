using System;
using UnityEngine;

namespace SonicDash.Splines
{
	[Serializable]
	public class Knot : MonoBehaviour
	{
		public const int numDiv = 128;

		[SerializeField]
		private Vector3 m_controlPointNext;

		[SerializeField]
		private Vector3 m_controlPointPrev;

		[SerializeField]
		private float[] m_tLUT;

		[SerializeField]
		private float m_length;

		[SerializeField]
		private bool m_mirrorControlPointOrientation = true;

		[SerializeField]
		private bool m_mirrorControlPointLength = true;

		[SerializeField]
		private Vector3 m_lengthCalculationPosition;

		[SerializeField]
		private Quaternion m_lengthCalculationRotation;

		[SerializeField]
		private bool m_lengthCalculationDirty = true;

		private Vector3 m_debugTriangleHitA;

		private Vector3 m_debugTriangleHitB;

		private Vector3 m_debugTriangleHitC;

		private bool m_debugTriangleHit;

		public Spline Spline
		{
			get
			{
				return (!(base.transform.parent != null)) ? null : base.transform.parent.GetComponent<Spline>();
			}
		}

		public Vector3 ControlPointNext
		{
			get
			{
				return m_controlPointNext;
			}
			set
			{
				m_controlPointNext = value;
			}
		}

		public Vector3 ControlPointNextWorld
		{
			get
			{
				return base.transform.TransformPoint(ControlPointNext);
			}
			set
			{
				ControlPointNext = base.transform.InverseTransformPoint(value);
			}
		}

		public Vector3 ControlPointPrev
		{
			get
			{
				return m_controlPointPrev;
			}
			set
			{
				m_controlPointPrev = value;
			}
		}

		public Vector3 ControlPointPrevWorld
		{
			get
			{
				return base.transform.TransformPoint(ControlPointPrev);
			}
			set
			{
				ControlPointPrev = base.transform.InverseTransformPoint(value);
			}
		}

		public float Length
		{
			get
			{
				return m_length;
			}
		}

		public Vector3 UpVector { get; private set; }

		public Knot()
		{
			ResetControlPoints();
		}

		public void ResetControlPoints()
		{
			m_controlPointNext = Vector3.forward;
			m_controlPointPrev = -Vector3.forward;
		}

		public int GetLUTLength()
		{
			return m_tLUT.Length;
		}

		public float GetLUTValue(int index)
		{
			if (m_tLUT == null)
			{
				return 0f;
			}
			if (index >= m_tLUT.Length)
			{
				return 1f;
			}
			if (index < 0)
			{
				return 0f;
			}
			return m_tLUT[index];
		}

		public Vector3 GetTangentNext()
		{
			return ControlPointNextWorld - base.transform.position;
		}

		public Vector3 GetTangentPrev()
		{
			return ControlPointPrevWorld - base.transform.position;
		}

		public void Awake()
		{
			UpVector = base.transform.up;
		}

		public Vector3 GetPosition()
		{
			return base.transform.position;
		}
	}
}
