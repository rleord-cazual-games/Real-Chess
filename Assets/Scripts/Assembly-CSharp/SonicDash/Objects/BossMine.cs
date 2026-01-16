using SonicDash.Boss;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class BossMine : MonoBehaviour, Visitable
	{
		public enum MineType
		{
			Permanent = 0,
			Interactable = 1
		}

		[SerializeField]
		private MineType m_type;

		private static nwPrefabPool.PoolIdentifier s_bossMinePool;

		public MineType Type
		{
			get
			{
				return m_type;
			}
		}

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		private void OnDisable()
		{
			if (MonoSingleton<BossLoader>.Instance != null && MonoSingleton<BossLoader>.Instance.CurrentBoss != null)
			{
				MonoSingleton<BossLoader>.Instance.CurrentBoss.RemoveMinePosition(this);
			}
		}

		public static BossMine Spawn(BossMine source, nwPrefabPool prefabPool, Transform parent)
		{
			s_bossMinePool = s_bossMinePool ?? prefabPool.GetPool("BossMine");
			BossMine component = prefabPool.Spawn(s_bossMinePool).GetComponent<BossMine>();
			Transform transform = component.transform;
			component.transform.parent = parent.transform;
			transform.localPosition = source.transform.localPosition;
			transform.localRotation = source.transform.localRotation;
			component.m_type = source.Type;
			if (MonoSingleton<BossLoader>.Instance.CurrentBoss != null)
			{
				MonoSingleton<BossLoader>.Instance.CurrentBoss.AddMinePosition(component);
			}
			return component;
		}
	}
}
