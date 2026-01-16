using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.Particles
{
	internal class ParticleManager : MonoSingleton<ParticleManager>
	{
		private List<ParticleActivation> m_particleActivationList = new List<ParticleActivation>();

		private List<ParticleSystem> m_particlesToDestroyList = new List<ParticleSystem>();

		public void RegisterParticleSystem(ParticleActivation activation)
		{
			if (!m_particleActivationList.Exists((ParticleActivation e) => e == activation))
			{
				m_particleActivationList.Add(activation);
			}
		}

		public void UnregisterParticleSystem(ParticleActivation activation)
		{
			m_particleActivationList.Remove(activation);
		}

		public void RegisterParticlesToDestroy(ParticleSystem systemToDestroy)
		{
			m_particlesToDestroyList.Add(systemToDestroy);
		}

		private void Update()
		{
			for (int i = 0; i < m_particleActivationList.Count; i++)
			{
				m_particleActivationList[i].Evaluate();
			}
			for (int num = m_particlesToDestroyList.Count - 1; num >= 0; num--)
			{
				if (m_particlesToDestroyList[num] == null)
				{
					m_particlesToDestroyList.RemoveAt(num);
				}
				else if (!m_particlesToDestroyList[num].IsAlive())
				{
					if (m_particlesToDestroyList[num].gameObject != null)
					{
						Object.Destroy(m_particlesToDestroyList[num].gameObject);
					}
					m_particlesToDestroyList.RemoveAt(num);
				}
			}
		}
	}
}
