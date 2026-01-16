using SonicDash.Objects;
using UnityEngine;

namespace SonicDash.Particles
{
	[RequireComponent(typeof(ParticleActivation))]
	public class ParticleMovementLimiter : MonoBehaviour
	{
		private ParticleSystem[] m_particleSystems;

		private Vector3 m_cachedWorldPosition = Vector3.zero;

		private Vector3 m_cachedLocalPosition = Vector3.zero;

		private bool m_isActive;

		[SerializeField]
		private bool m_lockX;

		[SerializeField]
		private bool m_lockY;

		[SerializeField]
		private bool m_lockZ;

		[SerializeField]
		private bool m_snapToLastAttacked;

		private void Awake()
		{
			m_particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>(true);
			m_cachedLocalPosition = base.transform.localPosition;
			HLEventDispatch.RegisterInterest("OnEnemyAttacked", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Update()
		{
			if (IsParticlePlaying())
			{
				Vector3 position = base.transform.position;
				if (m_lockX)
				{
					position.x = m_cachedWorldPosition.x;
				}
				if (m_lockY)
				{
					position.y = m_cachedWorldPosition.y;
				}
				if (m_lockZ)
				{
					position.z = m_cachedWorldPosition.z;
				}
				base.transform.position = position;
			}
			else if (!m_isActive)
			{
				base.transform.localPosition = m_cachedLocalPosition;
			}
		}

		private bool IsParticlePlaying()
		{
			for (int i = 0; i < m_particleSystems.Length; i++)
			{
				if (m_particleSystems[i] != null && m_particleSystems[i].isPlaying)
				{
					return true;
				}
			}
			return false;
		}

		private void PlayingEffect()
		{
			if (!m_snapToLastAttacked)
			{
				base.transform.localPosition = m_cachedLocalPosition;
			}
			m_cachedWorldPosition = base.transform.position;
			m_isActive = true;
		}

		private void Event_OnEnemyAttacked(Enemy enemy)
		{
			if (m_snapToLastAttacked)
			{
				base.transform.position = enemy.transform.position;
				m_cachedWorldPosition = enemy.transform.position;
			}
		}

		private void OnActivatorDestroyed()
		{
			Object.Destroy(this);
		}
	}
}
