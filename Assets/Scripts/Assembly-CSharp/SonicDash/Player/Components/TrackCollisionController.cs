using System;
using System.Reflection;
using SonicDash.Analytics;
using SonicDash.Boss;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Objects;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class TrackCollisionController
	{
		public enum Result
		{
			None = 0,
			Hard = 1,
			Soft = 2,
			Bounce = 3
		}

		public struct CollisionData
		{
			public Result m_result;

			public Collider m_collider;
		}

		public struct EnemyCollisionData
		{
			public Enemy m_enemy;

			public Collider m_collider;
		}

		public enum Control
		{
			None = 0,
			Player = 1
		}

		private class TriggerEnterVisitor : Visitor
		{
			public Collider Collider { get; set; }
		}

		private Spring m_lastSpring;

		private Character m_character;

		private Collider m_stardardCollider;

		private Collider m_rollingCollider;

		private TriggerEnterVisitor m_collisionVisitor;

		public void Initialise(Character character)
		{
			m_character = character;
			if (!(character.NearMissDetector == null))
			{
				CopyColliders();
				EnableStandardCollider();
			}
			m_collisionVisitor = new TriggerEnterVisitor();
			m_collisionVisitor.AddVisitor(typeof(Spring), OnTriggerEnter_Spring);
			m_collisionVisitor.AddVisitor(typeof(PowerUp), OnTriggerEnter_Powerup);
			m_collisionVisitor.AddVisitor(typeof(Dashpad), OnTriggerEnter_Dashpad);
			m_collisionVisitor.AddVisitor(typeof(Hoop), OnTriggerEnter_Hoop);
			m_collisionVisitor.AddVisitor(typeof(Enemy), OnTriggerEnter_Enemy);
			m_collisionVisitor.AddVisitor(typeof(OverlayTrigger), OnTriggerEnter_Overlay);
			m_collisionVisitor.AddVisitor(typeof(RewindCheckpoint), OnTriggerEnter_RewindCheckPoint);
			m_collisionVisitor.AddVisitor(typeof(SlowdownCheckpoint), OnTriggerEnter_SlowdownCheckpoint);
			m_collisionVisitor.AddVisitor(typeof(EnemyAttack), OnTriggerEnter_EnemyAttack);
			m_collisionVisitor.AddVisitor(typeof(Splitter), OnTriggerEnter_Splitter);
			m_collisionVisitor.AddVisitor(typeof(ObstacleCollision), OnTriggerEnter_Obstacle);
			m_collisionVisitor.AddVisitor(typeof(BossInteractableMineController), OnTriggerEnter_InteractableBossMine);
			m_collisionVisitor.AddVisitor(typeof(BossPermanentMineController), OnTriggerEnter_PermanentBossMine);
		}

		public void Reset()
		{
			EnableStandardCollider();
		}

		private void CopyColliders()
		{
			if ((null == m_stardardCollider || null == m_rollingCollider) && MonoSingleton<CharacterDefaultParameters>.Instance.m_characterCollidables != null)
			{
				CapsuleCollider component = MonoSingleton<CharacterDefaultParameters>.Instance.m_characterCollidables.GetComponent<CapsuleCollider>();
				if (component != null)
				{
					m_stardardCollider = CopyComponent(component, m_character.gameObject);
				}
				SphereCollider component2 = MonoSingleton<CharacterDefaultParameters>.Instance.m_characterCollidables.GetComponent<SphereCollider>();
				if (component2 != null)
				{
					m_rollingCollider = CopyComponent(component2, m_character.gameObject);
				}
			}
		}

		private T CopyComponent<T>(T original, GameObject destination) where T : Component
		{
			Type type = original.GetType();
			Component component = destination.AddComponent(type);
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			PropertyInfo[] properties = type.GetProperties(bindingAttr);
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				if (propertyInfo.CanWrite)
				{
					try
					{
						propertyInfo.SetValue(component, propertyInfo.GetValue(original, null), null);
					}
					catch
					{
					}
				}
			}
			FieldInfo[] fields = type.GetFields(bindingAttr);
			FieldInfo[] array2 = fields;
			foreach (FieldInfo fieldInfo in array2)
			{
				fieldInfo.SetValue(component, fieldInfo.GetValue(original));
			}
			return component as T;
		}

		public void EnableStandardCollider()
		{
			if ((bool)m_stardardCollider)
			{
				m_stardardCollider.enabled = true;
			}
			if ((bool)m_rollingCollider)
			{
				m_rollingCollider.enabled = false;
			}
			if (m_character.NearMissDetector != null)
			{
				m_character.NearMissDetector.SetShapeRunning();
			}
		}

		public void EnableRollingCollider()
		{
			if ((bool)m_stardardCollider)
			{
				m_stardardCollider.enabled = false;
			}
			if ((bool)m_rollingCollider)
			{
				m_rollingCollider.enabled = true;
			}
			if (m_character.NearMissDetector != null)
			{
				m_character.NearMissDetector.SetShapeRolling();
			}
		}

		public void DisableAllColliders()
		{
			if ((bool)m_stardardCollider)
			{
				m_stardardCollider.enabled = false;
			}
			if ((bool)m_rollingCollider)
			{
				m_rollingCollider.enabled = false;
			}
		}

		public void OnTriggerEnter(Collider collider)
		{
			if (!m_character.MainTrackMovementController.IsDeadState)
			{
				Visitable visitable = collider.gameObject.GetComponent(typeof(Visitable)) as Visitable;
				if (visitable != null)
				{
					m_collisionVisitor.Collider = collider;
					visitable.Accept(m_collisionVisitor);
				}
			}
		}

		private void OnTriggerEnter_Spring(Visitable element, Visitor visitor)
		{
			Spring spring = (Spring)element;
			if (m_lastSpring != null)
			{
				m_lastSpring.Reset();
			}
			SonicDash.Track.Track.Type targetLevel = spring.TargetLevel;
			m_lastSpring = spring;
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.SpringHit, 1f);
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedSpring, 1L);
			switch (targetLevel)
			{
			case SonicDash.Track.Track.Type.Rails:
				m_character.MainTrackMovementController.TriggerJumpToRails();
				break;
			case SonicDash.Track.Track.Type.Main:
				m_character.MainTrackMovementController.TriggerSpringJump();
				break;
			}
			SonicDash.Track.Track track = TracksManager.Instance.GetTrack(targetLevel);
			m_character.TrackRunner.RecalculatePosition(track, m_character.transform.position, TrackPiece.Lane.Any);
		}

		private void OnTriggerEnter_Powerup(Visitable element, Visitor visitor)
		{
			PowerUp powerUp = (PowerUp)element;
			bool flag = false;
			if (powerUp.PowerUpType == PowerUp.Type.Enerbeam)
			{
				m_character.MainTrackMovementController.TriggerJumpToEnerbeam();
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedEnerbeam, 1L);
				flag = true;
			}
			else if (powerUp.PowerUpType == PowerUp.Type.Magnet)
			{
				m_character.SetMagnetMode(true, Magnetizer.MagneticObject.Rings);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CollectedMagnet, 1L);
				flag = true;
			}
			else if (powerUp.PowerUpType == PowerUp.Type.RingsSmall)
			{
				m_character.AnimationController.SmallRingsCollect();
				MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.RingsCollected, 10f);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RingsBundleSmallCollected, 1L);
			}
			else if (powerUp.PowerUpType == PowerUp.Type.RingsLarge)
			{
				m_character.AnimationController.LargeRingsCollect();
				MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.RingsCollected, 20f);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RingsBundleBigCollected, 1L);
			}
			else if (powerUp.PowerUpType == PowerUp.Type.Shield)
			{
				m_character.SetShieldMode(true);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CollectedShield, 1L);
				flag = true;
			}
			else if (powerUp.PowerUpType == PowerUp.Type.RedStarRing)
			{
				m_character.AnimationController.RSRCollect();
				MonoSingleton<PowerUpManager>.Instance.RSRCollected();
			}
			else if (powerUp.PowerUpType == PowerUp.Type.ScoreDoubler)
			{
				m_character.SetScoreDoublerMode(true);
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CollectedScoreDoubler, 1L);
				flag = true;
			}
			if (flag)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CollectedPowerup, 1L);
			}
			powerUp.Collect();
		}

		private void OnTriggerEnter_Dashpad(Visitable element, Visitor visitor)
		{
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.DashPadHit, 1f);
			m_character.MainTrackMovementController.TriggerDashpadding();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.UsedDashpad, 1L);
			((Dashpad)element).DeactivateCollider();
		}

		private void OnTriggerEnter_Hoop(Visitable element, Visitor visitor)
		{
			MonoSingleton<Scoring>.Instance.AddScore(Scoring.ScoreCriteria.Hoop, 1f);
			m_character.AnimationController.Hooped();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.EnteredHoop, 1L);
		}

		private void OnTriggerEnter_Enemy(Visitable element, Visitor visitor)
		{
			Enemy enemy = (Enemy)element;
			if (m_character.MainTrackMovementController.IsResurrecting())
			{
				return;
			}
			Telemetry.SetLastCollidedHazard(enemy.m_kind.ToString());
			if (m_character.IsInSmashMode())
			{
				HLEventDispatch.GenerateEvent("OnEnemyAttacked", enemy);
				enemy.Kill();
				TriggerKillPFXOfRightEnemy(enemy);
				m_character.AnimationController.TriggerSmashModeKill();
			}
			else if (MonoSingleton<Dashing>.Instance.IsDashing || m_character.IsInShieldMode())
			{
				HLEventDispatch.GenerateEvent("OnEnemyAttacked", enemy);
				enemy.Kill();
				TriggerKillPFXOfRightEnemy(enemy);
				if (!m_character.IsInShieldMode())
				{
					m_character.AnimationController.TriggerSmashModeKill();
				}
				if (m_character.MainTrackMovementController.isVulnerabletoEnemies() && !m_character.ProtectedAgainst(enemy))
				{
					m_character.BreakShield();
				}
			}
			else if (!m_character.IsDebugInvincible() && !m_character.Invincibility.Invincible)
			{
				if (m_character.MainTrackMovementController.isVulnerabletoEnemies() && !m_character.ProtectedAgainst(enemy))
				{
					m_character.TakeSoftHit(false);
					return;
				}
				HLEventDispatch.GenerateEvent("OnEnemyAttacked", enemy);
				enemy.Kill();
				TriggerKillPFXOfRightEnemy(enemy);
			}
		}

		private void OnTriggerEnter_Overlay(Visitable element, Visitor visitor)
		{
			OverlayTrigger overlayTrigger = (OverlayTrigger)element;
			overlayTrigger.Trigger();
		}

		private void OnTriggerEnter_RewindCheckPoint(Visitable element, Visitor visitor)
		{
			RewindCheckpoint rewindCheckpoint = (RewindCheckpoint)element;
			rewindCheckpoint.OnPlayerEnter();
		}

		private void OnTriggerEnter_SlowdownCheckpoint(Visitable element, Visitor visitor)
		{
			SlowdownCheckpoint slowdownCheckpoint = (SlowdownCheckpoint)element;
			slowdownCheckpoint.OnPlayerEnter();
		}

		private void OnTriggerEnter_Splitter(Visitable element, Visitor visitor)
		{
			Splitter splitter = (Splitter)element;
			m_character.TrackRunner.CancelSwitch();
			m_character.TrackRunner.ForceMoveToLane(splitter.LaneToGo);
		}

		private void OnTriggerEnter_Obstacle(Visitable element, Visitor visitor)
		{
			ObstacleCollision obstacleCollision = (ObstacleCollision)element;
			Telemetry.SetLastCollidedHazard(obstacleCollision.transform.parent.name);
			if (!m_character.EnableInput || m_character.Invincibility.Invincible || m_character.IsDebugInvincible() || MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress)
			{
				return;
			}
			if (MonoSingleton<Dashing>.Instance.IsDashing || m_character.IsInShieldMode())
			{
				TrackObstacle componentInParent = obstacleCollision.gameObject.GetComponentInParent<TrackObstacle>();
				if (!m_character.IsInShieldMode())
				{
					m_character.AnimationController.TriggerSmashModeKill();
				}
				else if (componentInParent == null || !m_character.ProtectedAgainst(componentInParent.m_type))
				{
					m_character.BreakShield();
				}
				if (componentInParent != null)
				{
					componentInParent.Kill(true);
					if (componentInParent.m_type == TrackObstacle.Type.Mine)
					{
						m_character.AnimationController.TriggerKillMine();
					}
				}
			}
			else if (obstacleCollision.Type == ObstacleCollision.Density.Hard)
			{
				if (m_character.IsAlive)
				{
					CollisionData collisionData = default(CollisionData);
					collisionData.m_result = Result.Hard;
					collisionData.m_collider = m_collisionVisitor.Collider;
					m_character.MainTrackMovementController.OnCollisionEnter(collisionData);
				}
			}
			else if (obstacleCollision.Type == ObstacleCollision.Density.Soft)
			{
				TrackObstacle componentInParent2 = obstacleCollision.gameObject.GetComponentInParent<TrackObstacle>();
				if (!m_character.ProtectedAgainst(componentInParent2.m_type))
				{
					m_character.TakeSoftHit(false);
				}
				if (componentInParent2 != null && componentInParent2.m_type == TrackObstacle.Type.Mine)
				{
					componentInParent2.Kill(false);
					m_character.AnimationController.TriggerKillMine();
				}
			}
		}

		private void OnTriggerEnter_InteractableBossMine(Visitable element, Visitor visitor)
		{
			BossInteractableMineController bossInteractableMineController = (BossInteractableMineController)element;
			if (m_character.MainTrackMovementController.isVulnerabletoEnemies())
			{
				if (CanTakeSoftDamage())
				{
					m_character.TakeSoftHit(false);
					m_character.AnimationController.TriggerKillMine();
					bossInteractableMineController.OnHitCharacter();
				}
			}
			else
			{
				bossInteractableMineController.OnAttackedByCharacter();
			}
		}

		private void OnTriggerEnter_PermanentBossMine(Visitable element, Visitor visitor)
		{
			BossPermanentMineController bossPermanentMineController = (BossPermanentMineController)element;
			if (CanTakeSoftDamage())
			{
				m_character.TakeSoftHit(false);
				m_character.AnimationController.TriggerKillMine();
				bossPermanentMineController.OnHitCharacter();
			}
		}

		private bool CanTakeSoftDamage()
		{
			if (!m_character.EnableInput)
			{
				return false;
			}
			if (m_character.Invincibility.Invincible || m_character.IsDebugInvincible())
			{
				return false;
			}
			if (MonoSingleton<FTUEManager>.Instance.GameplayTutorialInProgress)
			{
				return false;
			}
			if (MonoSingleton<Dashing>.Instance.IsDashing)
			{
				return false;
			}
			if (m_character.IsInShieldMode())
			{
				return false;
			}
			if (m_character.MainTrackMovementController.IsResurrecting())
			{
				return false;
			}
			return true;
		}

		private void TriggerKillPFXOfRightEnemy(Enemy enemy)
		{
			switch (enemy.m_kind)
			{
			case Enemy.Kind.MotoBug:
				m_character.AnimationController.TriggerKillMotoBug();
				break;
			case Enemy.Kind.Crab:
				m_character.AnimationController.TriggerKillCrab();
				break;
			case Enemy.Kind.Bee:
			case Enemy.Kind.BeeWithAttack:
				m_character.AnimationController.TriggerKillBee();
				break;
			}
		}

		private void OnTriggerEnter_EnemyAttack(Visitable element, Visitor visitor)
		{
			EnemyAttack enemyAttack = (EnemyAttack)element;
			Telemetry.SetLastCollidedHazard("EnemyAttack");
			if (!m_character.MainTrackMovementController.IsResurrecting())
			{
				enemyAttack.Kill();
				m_character.AnimationController.TriggerKillBeeAttack();
				if (!m_character.IsDebugInvincible() && !m_character.Invincibility.Invincible && !m_character.IsInSmashMode() && !MonoSingleton<Dashing>.Instance.IsDashing && !m_character.ProtectedAgainst(ProtectionAbility.ThreatType.BuzzBomber))
				{
					m_character.TakeSoftHit(false);
				}
			}
		}
	}
}
