using System.Collections;
using SonicDash.Boss;
using SonicDash.Gameplay;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Objects
{
	public class ShadowAttack : TrackPlaceable
	{
		private class TriggerEnterVisitor : Visitor
		{
			public Collider Collider { get; set; }
		}

		private TriggerEnterVisitor m_collisionVisitor;

		private TrackMovable m_attackMovable;

		private float m_maxDistance;

		private float m_currentDistance;

		[SerializeField]
		private GameObject m_attack;

		[SerializeField]
		private GameObject m_attackFade;

		[SerializeField]
		private float m_attackFadeDuration;

		[SerializeField]
		private GameObject m_attackExplosion;

		[SerializeField]
		private float m_attackExplosionDuration;

		public void Initialize(float distance)
		{
			m_collisionVisitor = new TriggerEnterVisitor();
			m_collisionVisitor.AddVisitor(typeof(Enemy), OnTriggerEnter_Enemy);
			m_collisionVisitor.AddVisitor(typeof(Splitter), OnTriggerEnter_Splitter);
			m_collisionVisitor.AddVisitor(typeof(ObstacleCollision), OnTriggerEnter_Obstacle);
			m_collisionVisitor.AddVisitor(typeof(BossInteractableMineController), OnTriggerEnter_InteractableBossMine);
			m_collisionVisitor.AddVisitor(typeof(BossPermanentMineController), OnTriggerEnter_PermanentBossMine);
			if (MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.ChangingLaneProgress < 0.4f && MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.ChangingLaneProgress >= 1f)
			{
				m_lane = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentLane.GetValueOrDefault();
				m_spline = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentPiece.Spline;
			}
			else
			{
				m_lane = MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.GetTargetLane();
				m_spline = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegment.GetPiece(m_lane).Spline;
			}
			m_laneValid = true;
			m_maxDistance = distance;
			m_currentDistance = 0f;
			base.transform.parent = MonoSingleton<Team>.Instance.CurrentCharacter.CurrentSegment.transform;
			base.transform.position = MonoSingleton<Team>.Instance.CurrentCharacter.transform.position;
			base.transform.rotation = Quaternion.identity;
			m_attackMovable = GetComponent<TrackMovable>();
			m_attackMovable.Initialize(m_lane);
			m_attackMovable.ForceActivate();
			m_attack.SetActive(true);
			m_attackFade.SetActive(false);
			m_attackExplosion.SetActive(false);
		}

		private void Update()
		{
			m_currentDistance += GetComponent<SpeedDescriptor>().GetSpeed() * Time.deltaTime;
			if (m_currentDistance >= m_maxDistance)
			{
				StartCoroutine(DestroyAttack(false, true));
			}
		}

		private IEnumerator DestroyAttack(bool explode, bool fade)
		{
			m_attackMovable.ForceStop();
			m_attack.SetActive(false);
			if (explode)
			{
				m_attackExplosion.SetActive(true);
				yield return new WaitForSeconds(m_attackExplosionDuration);
			}
			else if (fade)
			{
				m_attackFade.SetActive(true);
				yield return new WaitForSeconds(m_attackFadeDuration);
			}
			m_attackFade.SetActive(false);
			m_attackExplosion.SetActive(false);
			m_attackMovable.Clear();
			MonoSingleton<ShadowMineSweepController>.Instance.DestroyAttack(this);
		}

		private void OnTriggerEnter(Collider collider)
		{
			Visitable visitable = collider.gameObject.GetComponent(typeof(Visitable)) as Visitable;
			if (visitable != null)
			{
				m_collisionVisitor.Collider = collider;
				visitable.Accept(m_collisionVisitor);
			}
		}

		private void OnTriggerEnter_Enemy(Visitable element, Visitor visitor)
		{
			Enemy enemy = (Enemy)element;
			MonoSingleton<ShadowMineSweepController>.Instance.BlastEnemy(enemy);
			StartCoroutine(DestroyAttack(false, false));
		}

		private void OnTriggerEnter_Splitter(Visitable element, Visitor visitor)
		{
			StartCoroutine(DestroyAttack(true, false));
		}

		private void OnTriggerEnter_Obstacle(Visitable element, Visitor visitor)
		{
			ObstacleCollision obstacleCollision = (ObstacleCollision)element;
			TrackObstacle componentInParent = obstacleCollision.gameObject.GetComponentInParent<TrackObstacle>();
			if (componentInParent != null)
			{
				if (componentInParent.m_type == TrackObstacle.Type.Mine)
				{
					MonoSingleton<ShadowMineSweepController>.Instance.BlastMine(componentInParent);
					StartCoroutine(DestroyAttack(false, false));
				}
				else
				{
					StartCoroutine(DestroyAttack(true, false));
				}
			}
		}

		private void OnTriggerEnter_InteractableBossMine(Visitable element, Visitor visitor)
		{
			StartCoroutine(DestroyAttack(true, false));
		}

		private void OnTriggerEnter_PermanentBossMine(Visitable element, Visitor visitor)
		{
			StartCoroutine(DestroyAttack(true, false));
		}
	}
}
