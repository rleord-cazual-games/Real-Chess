using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class Reference : MonoBehaviour, Visitable
	{
		private static nwPrefabPool.PoolIdentifier s_referencePool;

		private TrackObject m_trackObject;

		public TrackObject TrackObject
		{
			get
			{
				return m_trackObject;
			}
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static Reference Spawn(Reference source, nwPrefabPool prefabPool, Transform parent, TrackSection trackSection)
		{
			if (s_referencePool == null)
			{
				s_referencePool = prefabPool.GetPool("Reference");
			}
			Reference component = prefabPool.Spawn(s_referencePool).GetComponent<Reference>();
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			component.m_trackObject = component.GetComponent<TrackObject>();
			component.m_trackObject.OnSpawned(source.gameObject, trackSection);
			return component;
		}
	}
}
