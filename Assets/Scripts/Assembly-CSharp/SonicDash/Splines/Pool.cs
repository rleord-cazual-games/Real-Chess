using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.Splines
{
	public class Pool : MonoBehaviour
	{
		private class Pair
		{
			public GameObject m_object;

			public Spline m_spline;

			public AnimationCurve m_curve;

			public float m_time;

			public float m_endTime;
		}

		private static Pool s_poolObject;

		private static List<Pair> s_splinePool;

		private Pool()
		{
			s_poolObject = this;
			s_splinePool = new List<Pair>(10);
			for (int i = 0; i < s_splinePool.Capacity; i++)
			{
				s_splinePool.Add(new Pair());
			}
		}

		public static void Add(GameObject poolObject, Spline spline, AnimationCurve curve)
		{
			if (s_splinePool == null)
			{
				InitialisePool();
			}
			Pair pair = FindFreePair();
			pair.m_object = poolObject;
			pair.m_spline = spline;
			pair.m_curve = curve;
			pair.m_time = 0f;
			pair.m_endTime = pair.m_curve[pair.m_curve.length - 1].time;
		}

		public static void Remove(GameObject poolObject)
		{
			if (s_splinePool == null)
			{
				InitialisePool();
			}
			Pair pair = s_splinePool.Find((Pair x) => x.m_object == poolObject);
			if (pair != null)
			{
				pair.m_object = null;
			}
		}

		private static void InitialisePool()
		{
			GameObject gameObject = new GameObject("Spline Pool");
			gameObject.AddComponent<Pool>();
		}

		private static void UpdatePair(Pair pair)
		{
			pair.m_time += Time.deltaTime;
			float t = pair.m_curve.Evaluate(pair.m_time);
			Vector3 position = pair.m_spline.PointOnSpline(t);
			pair.m_object.transform.position = position;
			if (pair.m_time >= pair.m_endTime)
			{
				pair.m_object.SendMessage("SplinePoolTraversalFinished");
				pair.m_object = null;
			}
		}

		private static Pair FindFreePair()
		{
			for (int i = 0; i < s_splinePool.Capacity; i++)
			{
				if (s_splinePool[i].m_object == null)
				{
					return s_splinePool[i];
				}
			}
			s_splinePool.Add(new Pair());
			return s_splinePool[s_splinePool.Count - 1];
		}

		private void Update()
		{
			for (int i = 0; i < s_splinePool.Count; i++)
			{
				if (s_splinePool[i].m_object != null)
				{
					UpdatePair(s_splinePool[i]);
				}
			}
		}
	}
}
