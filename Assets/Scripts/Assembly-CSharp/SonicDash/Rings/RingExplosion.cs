using System.Collections.Generic;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.SpriteBehaviour;
using SonicDash.Sprites;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Rings
{
	public class RingExplosion : MonoSingleton<RingExplosion>
	{
		private class RingProxy
		{
			public Vector3 m_velocity;

			public Ring m_ring;
		}

		private class Explosion
		{
			public bool m_active;

			public GameObject m_explosionRoot;

			public List<RingProxy> m_ringList;

			public float m_lifeTime;

			public BitFlags32 m_state;
		}

		private Explosion[] m_explosions;

		[SerializeField]
		private string m_ringExplosionSource;

		[SerializeField]
		private int m_explosionRingCount = 20;

		[SerializeField]
		private int m_explosionPoolCount = 3;

		[SerializeField]
		private float m_resetTimeOut = 3f;

		[SerializeField]
		private Vector3 m_minimumEjectionImpulse = Vector3.zero;

		[SerializeField]
		private Vector3 m_maximumEjectionImpulse = Vector3.zero;

		[SerializeField]
		private float m_forwardImpulseMultiplier = 1f;

		private void Start()
		{
			InitialiseExplosionPool();
		}

		private void Update()
		{
			for (int i = 0; i < m_explosions.Length; i++)
			{
				Explosion explosion = m_explosions[i];
				if (explosion.m_active)
				{
					explosion.m_lifeTime += Time.deltaTime;
					UpdateRingPositions(explosion);
					UpdateReset(explosion);
					UpdateRendering(explosion);
				}
			}
		}

		public void TriggerRingLoss(int ringCount)
		{
			Explosion thisExplosion = FindFreeExplosion();
			TriggerExplosion(thisExplosion, ringCount);
		}

		private void TriggerExplosion(Explosion thisExplosion, int ringCount)
		{
			thisExplosion.m_lifeTime = 0f;
			thisExplosion.m_ringList.Clear();
			thisExplosion.m_active = true;
			Transform ringExplosionPosition = MonoSingleton<Team>.Instance.CurrentCharacter.GetRingExplosionPosition();
			ringCount = Mathf.Min(ringCount, m_explosionRingCount);
			for (int i = 0; i < ringCount; i++)
			{
				RingProxy ringProxy = new RingProxy();
				ringProxy.m_ring = new Ring(Ring.Type.Gold, ringExplosionPosition.position, Vector3.up, Vector3.zero);
				ringProxy.m_velocity = GenerateVelocity();
				thisExplosion.m_ringList.Add(ringProxy);
			}
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.DroppedRings, 1L);
		}

		private Vector3 GenerateVelocity()
		{
			float num = Random.Range(m_minimumEjectionImpulse.x, m_maximumEjectionImpulse.x);
			float y = Random.Range(m_minimumEjectionImpulse.y, m_maximumEjectionImpulse.y);
			float num2 = Random.Range(m_minimumEjectionImpulse.z, m_maximumEjectionImpulse.z);
			num *= ((!(Random.value <= 0.5f)) ? 1f : (-1f));
			num2 *= ((!(Random.value <= 0.5f)) ? 1f : (-1f));
			Vector3 vector = new Vector3(num, y, num2);
			Vector3 vector2 = CalculateForwardImpulse();
			return vector + vector2;
		}

		private void ShutdownExplosion(Explosion thisExplosion)
		{
			thisExplosion.m_ringList.Clear();
			thisExplosion.m_active = false;
			SpriteInstance instance;
			BankDroppedRingsBehaviour equippedBehaviour = MonoSingleton<SpriteInventory>.Instance.GetEquippedBehaviour<BankDroppedRingsBehaviour>(out instance);
			if (equippedBehaviour != null && instance != null)
			{
				instance.SetEffectActive(false);
			}
		}

		private void InitialiseExplosionPool()
		{
			m_explosions = new Explosion[m_explosionPoolCount];
			for (int i = 0; i < m_explosionPoolCount; i++)
			{
				m_explosions[i] = new Explosion();
			}
			Explosion[] explosions = m_explosions;
			foreach (Explosion explosion in explosions)
			{
				explosion.m_ringList = new List<RingProxy>(m_explosionRingCount);
				explosion.m_state.clear();
			}
		}

		private Vector3 CalculateForwardImpulse()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			return currentCharacter.TrackRunner.Forward * currentCharacter.TrackRunner.CurrentSpeed * m_forwardImpulseMultiplier;
		}

		private void UpdateRingPositions(Explosion thisExplosion)
		{
			for (int i = 0; i < thisExplosion.m_ringList.Count; i++)
			{
				thisExplosion.m_ringList[i].m_velocity += Vector3.down * 9.8f * Time.deltaTime;
				thisExplosion.m_ringList[i].m_ring.Position += thisExplosion.m_ringList[i].m_velocity * Time.deltaTime;
			}
		}

		private void UpdateReset(Explosion thisExplosion)
		{
			if (thisExplosion.m_lifeTime > m_resetTimeOut)
			{
				ShutdownExplosion(thisExplosion);
			}
		}

		private void UpdateRendering(Explosion thisExplosion)
		{
			for (int i = 0; i < thisExplosion.m_ringList.Count; i++)
			{
				Render.AddRing(thisExplosion.m_ringList[i].m_ring);
			}
		}

		private Explosion FindFreeExplosion()
		{
			Explosion explosion = null;
			Explosion[] explosions = m_explosions;
			foreach (Explosion explosion2 in explosions)
			{
				if (!explosion2.m_active)
				{
					return explosion2;
				}
				if (explosion == null || explosion2.m_lifeTime > explosion.m_lifeTime)
				{
					explosion = explosion2;
				}
			}
			return explosion;
		}

		private void Event_OnNewGameStarted()
		{
		}
	}
}
