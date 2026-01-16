using System.Collections;
using UnityEngine;

namespace SonicDash.Particles
{
	[RequireComponent(typeof(ParticleSystem))]
	internal class ParticleActivation : MonoBehaviour
	{
		private const string PlayingEffectName = "PlayingEffect";

		[SerializeField]
		private GameObject m_triggerObject;

		[SerializeField]
		private bool m_clearOnDisable;

		[SerializeField]
		private bool m_playNonLoopedPFXToEnd;

		[SerializeField]
		private float m_maxParticles = -1f;

		private ParticleSystem m_particleSystem;

		private bool? m_particleSystemPlaying;

		private float m_deactivateTimer;

		public GameObject TriggerObject
		{
			get
			{
				return m_triggerObject;
			}
		}

		private void Awake()
		{
			if (m_triggerObject == null)
			{
				SendMessage("OnActivatorDestroyed", SendMessageOptions.DontRequireReceiver);
				Object.Destroy(this);
			}
			m_particleSystem = GetComponent<ParticleSystem>();
			StartCoroutine(RegisterParticleSystem());
		}

		private IEnumerator RegisterParticleSystem()
		{
			yield return StartCoroutine(MonoSingleton<ParticleManager>.WaitOnInstance());
			MonoSingleton<ParticleManager>.Instance.RegisterParticleSystem(this);
		}

		private void OnDestroy()
		{
			if (MonoSingleton<ParticleManager>.Instance != null)
			{
				MonoSingleton<ParticleManager>.Instance.UnregisterParticleSystem(this);
			}
		}

		public void Evaluate()
		{
			ParticleSystem.MainModule main = m_particleSystem.main;
			if (!m_triggerObject)
			{
				return;
			}
			if (m_maxParticles >= 0f)
			{
				main.maxParticles = (int)m_maxParticles;
			}
			if (m_triggerObject.activeInHierarchy)
			{
				if ((m_particleSystem.isStopped && !m_particleSystemPlaying.HasValue) || m_particleSystemPlaying == false)
				{
					base.gameObject.SetActive(true);
					m_particleSystem.Play(true);
					SendMessage("PlayingEffect");
					m_particleSystemPlaying = true;
				}
				return;
			}
			if ((m_particleSystem.isPlaying && !m_particleSystemPlaying.HasValue) || m_particleSystemPlaying == true)
			{
				m_particleSystemPlaying = false;
				m_deactivateTimer = 2f;
				if (m_particleSystem.main.loop || !m_playNonLoopedPFXToEnd)
				{
					m_particleSystem.Stop(true);
					if (m_clearOnDisable)
					{
						m_particleSystem.Clear(true);
						base.gameObject.SetActive(false);
					}
				}
			}
			if (base.gameObject.activeInHierarchy && m_particleSystem.particleCount == 0)
			{
				m_deactivateTimer -= Time.deltaTime;
				if (m_deactivateTimer < 0f)
				{
					base.gameObject.SetActive(false);
				}
			}
		}

		private void PlayingEffect()
		{
			m_particleSystemPlaying = false;
		}
	}
}
