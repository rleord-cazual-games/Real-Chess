using System.Collections.Generic;
using SonicDash.Objects;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackSection : MonoBehaviour
	{
		private List<TrackSegment> m_segments;

		private List<TrackObject> m_objects;

		public List<TrackSegment> Segments
		{
			get
			{
				return m_segments;
			}
		}

		public List<TrackObject> Objects
		{
			get
			{
				return m_objects;
			}
		}

		public void OnSpawn()
		{
			if (m_segments == null)
			{
				m_segments = new List<TrackSegment>(20);
			}
		}

		public void OnDespawn()
		{
			if (m_segments != null)
			{
				m_segments.Clear();
			}
			if (m_objects == null)
			{
				return;
			}
			for (int i = 0; i < m_objects.Count; i++)
			{
				LightWeightRingStreak component = m_objects[i].GetComponent<LightWeightRingStreak>();
				if ((bool)component)
				{
					MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RingsMissedAprox, component.GetNumOfActiveRings());
					LightWeightRingStreak.Despawn(component, TrackResourcesManager.ObjectPools);
				}
				TrackResourcesManager.ObjectPools.Despawn(m_objects[i].gameObject);
			}
			m_objects.Clear();
		}

		public void OnSegmentsMoved()
		{
			if (m_segments.Count != 0)
			{
				LightWeightRingStreak.UpdateRingPositions(this);
			}
		}

		public void AddObject(TrackObject trackObject, bool takeOwnership)
		{
			if (m_objects == null)
			{
				m_objects = new List<TrackObject>(10);
			}
			if (!m_objects.Contains(trackObject))
			{
				m_objects.Add(trackObject);
			}
			if (takeOwnership)
			{
				trackObject.transform.parent = base.transform;
			}
		}
	}
}
