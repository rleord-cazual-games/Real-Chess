using SonicDash.Boss;
using SonicDash.Gameplay;
using SonicDash.Objects;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	public class NearMissController : MonoBehaviour
	{
		private class NearMissVisitor : Visitor
		{
			public Collider Collider { get; set; }
		}

		[SerializeField]
		private Vector3 m_sizeRunning = new Vector3(0f, 0f, 0f);

		[SerializeField]
		private Vector3 m_sizeRolling = new Vector3(0f, 0f, 0f);

		[SerializeField]
		private BoxCollider m_collider;

		private Character m_character;

		private Vector3 m_center = default(Vector3);

		private NearMissVisitor m_nearVisitor;

		private float m_timer;

		public void SetShapeRunning()
		{
			ShapeColliderAs(m_sizeRunning);
		}

		public void SetShapeRolling()
		{
			ShapeColliderAs(m_sizeRolling);
		}

		private void Start()
		{
			m_character = GetComponentInParent<Character>();
			SetShapeRunning();
			m_nearVisitor = new NearMissVisitor();
			m_nearVisitor.AddVisitor(typeof(Enemy), OnTriggerEnter_IsMiss);
			m_nearVisitor.AddVisitor(typeof(ObstacleCollision), OnTriggerEnter_IsMiss);
			m_nearVisitor.AddVisitor(typeof(EnemyAttack), OnTriggerEnter_IsMiss);
			m_nearVisitor.AddVisitor(typeof(BossInteractableMineController), OnTriggerEnter_IsMiss);
			m_nearVisitor.AddVisitor(typeof(BossPermanentMineController), OnTriggerEnter_IsMiss);
		}

		private void Update()
		{
			if (m_timer > 0f)
			{
				m_timer -= Time.deltaTime;
			}
			if (m_timer < 0f)
			{
				m_timer = 0f;
			}
		}

		private void OnTriggerExit(Collider collider)
		{
			if (!(MonoSingleton<Team>.Instance.CurrentCharacter == null) && !(m_character != MonoSingleton<Team>.Instance.CurrentCharacter) && m_character.EnableInput && !m_character.IsDebugInvincible() && !m_character.MainTrackMovementController.IsJumping && !m_character.Invincibility.Invincible && !m_character.MainTrackMovementController.IsDeadState && collider.gameObject.activeSelf && !(m_timer > 0f))
			{
				Visitable visitable = collider.gameObject.GetComponent(typeof(Visitable)) as Visitable;
				if (visitable != null)
				{
					m_nearVisitor.Collider = collider;
					visitable.Accept(m_nearVisitor);
				}
			}
		}

		private void ShapeColliderAs(Vector3 size)
		{
			m_collider.size = size;
			m_center.y = size.y * 0.5f;
			m_center.z = size.z * 0.5f;
			m_collider.center = m_center;
		}

		private void OnTriggerEnter_IsMiss(Visitable element, Visitor visitor)
		{
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.NearMiss, 1f);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.NearMiss, 1L);
			m_timer = MonoSingleton<Team>.Instance.CurrentCharacter.CooldownTimeBetweenNearMisses;
		}
	}
}
