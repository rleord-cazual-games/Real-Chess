using System.Collections;
using System.Collections.Generic;
using SonicDash.Objects;
using SonicDash.Player;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.Gameplay
{
	public class ShadowMineSweepController : MonoSingleton<ShadowMineSweepController>
	{
		private static nwPrefabPool m_effectPool;

		private static nwPrefabPool.PoolIdentifier m_attackEffectPoolId;

		private static nwPrefabPool.PoolIdentifier m_mineEffectPoolId;

		private static nwPrefabPool.PoolIdentifier m_enemyEffectPoolId;

		[SerializeField]
		private float m_mainEffectDistance = 15f;

		[SerializeField]
		private float m_mineExplosionDistance = 15f;

		[SerializeField]
		private float m_mineExplosionTime = 1f;

		public void Start()
		{
			if (m_effectPool == null)
			{
				m_effectPool = GetComponent<nwPrefabPool>();
				m_attackEffectPoolId = m_effectPool.GetPool("ShadowMineSweepAttack");
				m_mineEffectPoolId = m_effectPool.GetPool("WaveMineExplosion_PFX");
				m_enemyEffectPoolId = m_effectPool.GetPool("smash_enemy");
			}
		}

		public void SpawnAttack()
		{
			ShadowAttack component = m_effectPool.Spawn(m_attackEffectPoolId).GetComponent<ShadowAttack>();
			component.Initialize(m_mainEffectDistance);
		}

		public void DestroyAttack(ShadowAttack attack)
		{
			m_effectPool.Despawn(attack.gameObject);
		}

		public void BlastMine(TrackObstacle mine)
		{
			StartCoroutine(ExplodeMine(mine, 0f, m_mineEffectPoolId));
		}

		public void BlastEnemy(Enemy enemy)
		{
			StartCoroutine(KillEnemy(enemy, 0f, m_enemyEffectPoolId));
		}

		private IEnumerator ExplodeMine(TrackObstacle mine, float time, nwPrefabPool.PoolIdentifier poolId)
		{
			yield return new WaitForSeconds(time);
			List<TrackObstacle> mines = new List<TrackObstacle>();
			List<Enemy> enemies = null;
			if (!mine.isActiveAndEnabled)
			{
				yield break;
			}
			GameObject gameObject = m_effectPool.Spawn(poolId);
			gameObject.transform.position = mine.transform.position;
			m_effectPool.Despawn(gameObject, 3f);
			mine.Kill(true);
			float timeMultiplier = m_mineExplosionTime / m_mineExplosionDistance;
			MonoSingleton<Team>.Instance.CurrentCharacter.CurrentTrack.GetObstaclesNear(mine.transform.parent.GetComponent<TrackSegment>(), mine.transform.position, m_mineExplosionDistance, TrackPiece.Lane.Any, true, true, ref mines);
			for (int num = mines.Count - 1; num >= 0; num--)
			{
				if (mines[num].m_type != TrackObstacle.Type.Mine)
				{
					mines.RemoveAt(num);
				}
				else
				{
					float distance = (mines[num].transform.position - mine.transform.position).magnitude;
					float time2 = distance * timeMultiplier;
					StartCoroutine(ExplodeMine(mines[num], time2, m_mineEffectPoolId));
				}
			}
			Enemy.GetEnemyWithinDistance(mine.transform.position, m_mineExplosionDistance, TrackPiece.Lane.Any, out enemies);
			for (int i = 0; i < enemies.Count; i++)
			{
				float distance = (enemies[i].transform.position - mine.transform.position).magnitude;
				float time3 = distance * timeMultiplier;
				StartCoroutine(KillEnemy(enemies[i], time3, m_enemyEffectPoolId));
			}
		}

		private IEnumerator KillEnemy(Enemy enemy, float time, nwPrefabPool.PoolIdentifier poolId)
		{
			yield return new WaitForSeconds(time);
			if (enemy.isActiveAndEnabled)
			{
				GameObject gameObject = m_effectPool.Spawn(poolId);
				gameObject.transform.position = enemy.GetExplosionPoint().transform.position;
				m_effectPool.Despawn(gameObject, 3f);
				enemy.Kill();
			}
		}
	}
}
