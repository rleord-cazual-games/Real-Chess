using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class RewindCheckpoint : MonoBehaviour, Visitable
	{
		private static nwPrefabPool.PoolIdentifier s_checkpointPool;

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public static RewindCheckpoint Spawn(RewindCheckpoint source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_checkpointPool == null)
			{
				s_checkpointPool = prefabPool.GetPool("RewindCheckpoint");
			}
			RewindCheckpoint component = prefabPool.Spawn(s_checkpointPool).GetComponent<RewindCheckpoint>();
			component.transform.SetParent(parent);
			return component;
		}

		public void OnPlayerEnter()
		{
		}
	}
}
