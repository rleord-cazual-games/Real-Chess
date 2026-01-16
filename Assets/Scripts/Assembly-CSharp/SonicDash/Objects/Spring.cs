using System.Collections.Generic;
using SonicDash.Templates;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class Spring : MonoBehaviour, Visitable
	{
		public enum Type
		{
			Arcing = 0,
			Directional = 1
		}

		private static nwPrefabPool.PoolIdentifier s_springPool;

		private static List<Spring> s_springList;

		private float m_directionalBounceTime;

		private GameObject m_directionalBounceTarget;

		private Vector3 m_directionalBounceDirection = Vector3.zero;

		private TrackObject m_trackObject;

		[SerializeField]
		private Type m_type = Type.Directional;

		[SerializeField]
		private GameObject m_directionalTarget;

		[SerializeField]
		private SonicDash.Track.Track.Type m_targetLevel;

		[SerializeField]
		private int m_numSegmentsToSpawn = 1;

		[SerializeField]
		private TemplateSection m_sectionToSpawn;

		[SerializeField]
		private AnimationCurve m_travelPattern;

		public int NumSegmentsToSpawn
		{
			get
			{
				return m_numSegmentsToSpawn;
			}
		}

		public TemplateSection SectionToSpawn
		{
			get
			{
				return m_sectionToSpawn;
			}
		}

		public SonicDash.Track.Track.Type TargetLevel
		{
			get
			{
				return m_targetLevel;
			}
		}

		public Type SpringType
		{
			get
			{
				return m_type;
			}
		}

		static Spring()
		{
			s_springList = new List<Spring>(10);
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static Spring Spawn(Spring source, nwPrefabPool prefabPool, Transform parent, TrackSection trackSection)
		{
			if (s_springPool == null)
			{
				s_springPool = prefabPool.GetPool("Spring");
			}
			Spring component = prefabPool.Spawn(s_springPool).GetComponent<Spring>();
			Utilities.DeepCopy_Slow(source, component);
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			component.m_trackObject = component.GetComponent<TrackObject>();
			component.m_trackObject.OnSpawned(source.gameObject, trackSection);
			s_springList.Add(component);
			return component;
		}

		public static void Despawn(Spring spring, nwPrefabPool prefabPool)
		{
			spring.Reset();
			s_springList.Remove(spring);
		}

		public static void FixUp(List<TrackObject> trackObjects)
		{
			for (int i = 0; i < s_springList.Count; i++)
			{
				Spring spring = s_springList[i];
				if (spring.m_trackObject.FixedUp || spring.m_type == Type.Arcing)
				{
					continue;
				}
				for (int j = 0; j < trackObjects.Count; j++)
				{
					if (!(trackObjects[j].Section != spring.m_trackObject.Section) && spring.m_directionalTarget != null && spring.m_directionalTarget.gameObject == trackObjects[j].Source)
					{
						spring.m_directionalTarget = trackObjects[j].gameObject;
						spring.m_trackObject.FixedUp = true;
					}
				}
			}
		}

		public void BounceObject(GameObject bouncedObject)
		{
			if (m_type != Type.Arcing)
			{
				m_directionalBounceTime = 0f;
				m_directionalBounceTarget = bouncedObject;
				m_directionalBounceDirection = (m_directionalTarget.transform.position - bouncedObject.transform.position).normalized;
			}
		}

		public LightweightTransform GetEndOfSpringBounce()
		{
			LightweightTransform result = new LightweightTransform(base.transform);
			Vector3 relativePointToSpawnRails = TracksManager.Instance.GetRelativePointToSpawnRails();
			result.Location = new Vector3(0f, relativePointToSpawnRails.y, result.Location.z + relativePointToSpawnRails.z);
			return result;
		}

		public void Reset()
		{
			m_directionalBounceTarget = null;
		}

		private void Update()
		{
			if (m_type == Type.Directional && !(m_directionalBounceTarget == null))
			{
				m_directionalBounceTime += TimeDelta.Independent;
				float num = m_travelPattern.Evaluate(m_directionalBounceTime);
				float sqrMagnitude = (m_directionalTarget.transform.position - m_directionalBounceTarget.transform.position).sqrMagnitude;
				Vector3 vector = m_directionalBounceTarget.transform.position + m_directionalBounceDirection * (num * TimeDelta.Delta);
				float sqrMagnitude2 = (m_directionalTarget.transform.position - vector).sqrMagnitude;
				if (sqrMagnitude2 < sqrMagnitude)
				{
					m_directionalBounceTarget.transform.position = vector;
					return;
				}
				m_directionalBounceTarget.SendMessage("DirectionalSpringTraversalFinished");
				Reset();
			}
		}

		private void OnDrawGizmos()
		{
			if (m_type == Type.Directional && !(m_directionalTarget == null) && (!Application.isPlaying || m_trackObject.FixedUp))
			{
				Gizmos.color = Color.white;
				Gizmos.DrawLine(base.transform.position, m_directionalTarget.transform.position);
			}
		}
	}
}
