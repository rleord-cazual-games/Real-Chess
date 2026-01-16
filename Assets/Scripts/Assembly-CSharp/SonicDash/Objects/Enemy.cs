using System.Collections.Generic;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class Enemy : MonoBehaviour, Visitable
	{
		public enum Kind
		{
			Bee = 0,
			Crab = 1,
			MotoBug = 2,
			BeeWithAttack = 3
		}

		public Kind m_kind;

		private static nwPrefabPool.PoolIdentifier s_beePool;

		private static nwPrefabPool.PoolIdentifier s_motoBugPool;

		private static nwPrefabPool.PoolIdentifier s_crabPool;

		private static nwPrefabPool.PoolIdentifier s_beeWithAttackPool;

		private static List<Enemy> s_enemyList;

		private TrackMovable m_movable;

		private bool m_previousMovableWasMovingAwayFromCharater;

		private TrackObject m_trackObject;

		private Animator m_animator;

		private bool m_animatorStarted;

		private EnemyAttack m_eAttack;

		[SerializeField]
		private GameObject m_smashExplosionPoint;

		public void Accept(Visitor vistior)
		{
			vistior.Visit(this);
		}

		public GameObject GetExplosionPoint()
		{
			if (m_smashExplosionPoint != null)
			{
				return m_smashExplosionPoint;
			}
			if (m_animator != null)
			{
				return m_animator.gameObject;
			}
			return null;
		}

		private void Awake()
		{
			if (s_enemyList == null)
			{
				s_enemyList = new List<Enemy>(32);
			}
			m_trackObject = GetComponent<TrackObject>();
		}

		public static Enemy Spawn(Enemy source, nwPrefabPool prefabPool, Transform parent)
		{
			if (s_beePool == null)
			{
				s_beePool = prefabPool.GetPool("EnemyBee");
			}
			if (s_crabPool == null)
			{
				s_crabPool = prefabPool.GetPool("EnemyCrab");
			}
			if (s_motoBugPool == null)
			{
				s_motoBugPool = prefabPool.GetPool("EnemyMotoBug");
			}
			if (s_beeWithAttackPool == null)
			{
				s_beeWithAttackPool = prefabPool.GetPool("EnemyBeeWithAttack");
			}
			nwPrefabPool.PoolIdentifier poolIdentifier = null;
			switch (source.m_kind)
			{
			case Kind.Bee:
				poolIdentifier = s_beePool;
				break;
			case Kind.Crab:
				poolIdentifier = s_crabPool;
				break;
			case Kind.MotoBug:
				poolIdentifier = s_motoBugPool;
				break;
			case Kind.BeeWithAttack:
				poolIdentifier = s_beeWithAttackPool;
				break;
			}
			Enemy component = prefabPool.Spawn(poolIdentifier).GetComponent<Enemy>();
			component.transform.parent = parent.transform;
			component.transform.localPosition = Vector3.zero;
			component.transform.localRotation = Quaternion.identity;
			if (source.m_kind == Kind.BeeWithAttack)
			{
				EnemyAttack[] componentsInChildren = component.GetComponentsInChildren<EnemyAttack>(true);
				if (componentsInChildren.Length > 0)
				{
					component.m_eAttack = componentsInChildren[0];
					component.m_eAttack.gameObject.SetActive(false);
				}
			}
			s_enemyList.Add(component);
			component.m_movable = component.GetComponent<TrackMovable>();
			component.m_animator = component.GetComponentInChildren<Animator>();
			component.m_animatorStarted = false;
			return component;
		}

		public void Kill()
		{
			s_enemyList.Remove(this);
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.EnemiesDestroyed, 1f);
			base.gameObject.SetActive(false);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.EnemiesDestroyed, 1L);
			switch (m_kind)
			{
			case Kind.Bee:
			case Kind.BeeWithAttack:
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.BeeDestroyed, 1L);
				break;
			case Kind.Crab:
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CrabDestroyed, 1L);
				break;
			case Kind.MotoBug:
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.MotoBugDestroyed, 1L);
				break;
			}
		}

		public static int KillOverDistance(Vector3 charPosition, float distance)
		{
			float num = distance * distance;
			List<Enemy> list = new List<Enemy>(32);
			for (int i = 0; i < s_enemyList.Count; i++)
			{
				if ((charPosition - s_enemyList[i].transform.position).sqrMagnitude < num)
				{
					list.Add(s_enemyList[i]);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j].Kill();
			}
			return list.Count;
		}

		public static void GetEnemyWithinDistance(Vector3 charPosition, float distance, TrackPiece.Lane lane, out List<Enemy> enemies)
		{
			float num = distance * distance;
			enemies = new List<Enemy>(32);
			for (int i = 0; i < s_enemyList.Count; i++)
			{
				if ((charPosition - s_enemyList[i].transform.position).sqrMagnitude < num && (lane == TrackPiece.Lane.Any || s_enemyList[i].m_trackObject.m_lane == lane))
				{
					enemies.Add(s_enemyList[i]);
				}
			}
		}

		public static Enemy GetClosestEnemyOfType(Vector3 charPosition, float distance, Kind enemyKind, TrackPiece.Lane lane, out float closestDistance)
		{
			return GetClosestEnemyOfTypeInArc(charPosition, Vector3.zero, 0f, distance, enemyKind, lane, out closestDistance);
		}

		public static Enemy GetClosestEnemyOfTypeInArc(Vector3 charPosition, Vector3 arcDir, float arcAngle, float distance, Kind enemyKind, TrackPiece.Lane lane, out float closestDistance)
		{
			float num = distance * distance;
			closestDistance = float.MaxValue;
			Enemy result = null;
			for (int i = 0; i < s_enemyList.Count; i++)
			{
				if (s_enemyList[i].m_kind != enemyKind || s_enemyList[i].m_trackObject.m_laneValid || (s_enemyList[i].m_trackObject.m_lane != lane && lane != TrackPiece.Lane.Any))
				{
					continue;
				}
				Vector3 vector = charPosition - s_enemyList[i].transform.position;
				if (!(vector.sqrMagnitude <= num) || !(vector.sqrMagnitude < closestDistance))
				{
					continue;
				}
				if (arcDir != Vector3.zero)
				{
					Vector3 vector2 = s_enemyList[i].transform.position - charPosition;
					float num2 = Vector3.Angle(vector2, arcDir);
					if (num2 > arcAngle)
					{
						continue;
					}
				}
				closestDistance = vector.sqrMagnitude;
				result = s_enemyList[i];
			}
			closestDistance = Mathf.Sqrt(closestDistance);
			return result;
		}

		public void Clear()
		{
			s_enemyList.Remove(this);
			if (m_kind == Kind.BeeWithAttack && m_eAttack != null)
			{
				m_eAttack.Kill();
			}
		}

		public void DistanceActivated()
		{
			if (!m_animatorStarted)
			{
				m_animator.SetTrigger(Animator.StringToHash("On_Activate_Distance"));
				m_animatorStarted = true;
			}
		}

		private void Update()
		{
			if (m_movable != null && !m_previousMovableWasMovingAwayFromCharater && m_movable.IsMovingAwayFromCharacter && m_kind == Kind.MotoBug)
			{
				MonoSingleton<Team>.Instance.CurrentCharacter.AnimationController.PassedMotoBug();
			}
			if (!(m_eAttack != null) || m_eAttack.gameObject.activeInHierarchy || !(MonoSingleton<Team>.Instance != null) || MonoSingleton<Team>.Instance == null || MonoSingleton<Team>.Instance.CurrentCharacter == null)
			{
				return;
			}
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (!(currentCharacter == null))
			{
				Vector3 vector = base.transform.position - currentCharacter.CurrentPosition;
				float num = Mathf.Pow(m_eAttack.PreLoadTime * currentCharacter.CurrentBaseSpeed, 2f);
				if (vector.sqrMagnitude <= num)
				{
					m_eAttack.gameObject.SetActive(true);
					m_eAttack.Spawn();
				}
			}
		}
	}
}
