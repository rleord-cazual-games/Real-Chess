using UnityEngine;

namespace SonicDash.Particles
{
	public class ParticleOneShot : MonoBehaviour
	{
		[SerializeField]
		private bool m_triggerOnAwake = true;

		[SerializeField]
		private GameObject m_particleSystemPrefab;

		private void Awake()
		{
			if (m_triggerOnAwake)
			{
				TriggerEffect();
			}
		}

		public void TriggerEffect()
		{
			GameObject gameObject = Object.Instantiate(m_particleSystemPrefab, base.transform.position, Quaternion.identity);
			gameObject.transform.SetParent(base.gameObject.transform, false);
			gameObject.SetActive(true);
			ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
			object.Equals(component != null, "Error - OneShot is not a particle system");
			component.Play();
			MonoSingleton<ParticleManager>.Instance.RegisterParticlesToDestroy(component);
		}
	}
}
