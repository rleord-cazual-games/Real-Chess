using System.Collections;
using System.Collections.Generic;
using SonicDash.Constants;
using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class KnucklesSmashController : MonoBehaviour
	{
		private static nwPrefabPool m_effectPool;

		private static nwPrefabPool.PoolIdentifier m_effectPoolId;

		[SerializeField]
		private float m_affectDistance = 15f;

		[SerializeField]
		private float m_affectWaveTime = 1f;

		[SerializeField]
		private GameObject m_effectToSpawn;

		public void Start()
		{
			if (m_effectPool == null)
			{
				m_effectPool = GetComponent<nwPrefabPool>();
				m_effectPoolId = m_effectPool.GetPool("smash_enemy");
			}
			HLEventDispatch.RegisterInterest("OnGroundSlam", this);
		}

		private void Event_OnGroundSlam()
		{
			if (MonoSingleton<Team>.Instance.CurrentCharacterType == CharacterDefines.Type.Knuckles)
			{
				List<Enemy> enemies = null;
				Enemy.GetEnemyWithinDistance(MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition, m_affectDistance, TrackPiece.Lane.Any, out enemies);
				float num = m_affectWaveTime / m_affectDistance;
				for (int i = 0; i < enemies.Count; i++)
				{
					float magnitude = (enemies[i].transform.position - MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPosition).magnitude;
					float time = magnitude * num;
					StartCoroutine(KillEnemy(enemies[i], time, m_effectToSpawn, m_effectPool, m_effectPoolId));
				}
			}
		}

		private IEnumerator KillEnemy(Enemy enemy, float time, GameObject prefab, nwPrefabPool pool, nwPrefabPool.PoolIdentifier poolId)
		{
			yield return new WaitForSeconds(time);
			if (enemy.isActiveAndEnabled)
			{
				GameObject gameObject = pool.Spawn(poolId);
				gameObject.transform.position = enemy.GetExplosionPoint().transform.position;
				m_effectPool.Despawn(gameObject, 3f);
				enemy.Kill();
			}
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterInterest("OnGroundSlam", this);
		}
	}
}
