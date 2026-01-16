using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class Dashpad : MonoBehaviour, Visitable
	{
		private static nwPrefabPool.PoolIdentifier s_dashpadPool;

		private Collider m_collider;

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static Dashpad Spawn(Dashpad source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_dashpadPool == null)
			{
				s_dashpadPool = prefabPool.GetPool("Dashpad");
			}
			Dashpad component = prefabPool.Spawn(s_dashpadPool).GetComponent<Dashpad>();
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			if (component.m_collider != null)
			{
				component.m_collider.enabled = true;
			}
			return component;
		}

		public void DeactivateCollider()
		{
			if (m_collider != null)
			{
				m_collider.enabled = false;
			}
		}

		private void Awake()
		{
			m_collider = base.transform.GetComponent<Collider>();
		}
	}
}
