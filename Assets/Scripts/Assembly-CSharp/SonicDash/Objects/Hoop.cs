using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class Hoop : MonoBehaviour, Visitable
	{
		private static nwPrefabPool.PoolIdentifier s_hoopPool;

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static Hoop Spawn(Hoop source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_hoopPool == null)
			{
				s_hoopPool = prefabPool.GetPool("ObjectHoop");
			}
			Hoop component = prefabPool.Spawn(s_hoopPool).GetComponent<Hoop>();
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			return component;
		}
	}
}
