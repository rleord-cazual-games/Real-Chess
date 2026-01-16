using SonicDash.Objects;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	public class JumpDetectionController : MonoBehaviour
	{
		private class JumpDetectionVisitor : Visitor
		{
			public Collider Collider { get; set; }
		}

		public SphereCollider m_collider;

		private Character m_character;

		private JumpDetectionVisitor m_nearVisitor;

		private float m_radius;

		private void Start()
		{
			m_character = GetComponentInParent<Character>();
			m_nearVisitor = new JumpDetectionVisitor();
			m_nearVisitor.AddVisitor(typeof(Enemy), OnTriggerEnter_JumpEnemy);
			m_nearVisitor.AddVisitor(typeof(ObstacleCollision), OnTriggerEnter_JumpObstacle);
			SphereCollider component = GetComponent<SphereCollider>();
			m_radius = component.radius;
		}

		private void Update()
		{
			base.transform.position = new Vector3(base.transform.position.x, m_character.MainTrackMovementController.TrackRunner.Position.y + m_radius, base.transform.position.z);
		}

		private void OnTriggerExit(Collider collider)
		{
			if (!(MonoSingleton<Team>.Instance.CurrentCharacter == null) && !(m_character != MonoSingleton<Team>.Instance.CurrentCharacter) && m_character.EnableInput && !m_character.IsDebugInvincible())
			{
				Visitable visitable = collider.gameObject.GetComponent(typeof(Visitable)) as Visitable;
				if (visitable != null)
				{
					m_nearVisitor.Collider = collider;
					visitable.Accept(m_nearVisitor);
				}
			}
		}

		private void OnTriggerEnter_JumpEnemy(Visitable element, Visitor visitor)
		{
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.JumpedEnemy, 1L);
		}

		private void OnTriggerEnter_JumpObstacle(Visitable element, Visitor visitor)
		{
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.JumpedObstacle, 1L);
		}
	}
}
