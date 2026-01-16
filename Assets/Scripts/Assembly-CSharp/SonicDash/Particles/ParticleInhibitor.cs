using UnityEngine;

namespace SonicDash.Particles
{
	public class ParticleInhibitor : MonoBehaviour
	{
		[SerializeField]
		private SupportedFeatures.FeatureType m_feature = SupportedFeatures.FeatureType.HighEndParticles;

		private void Awake()
		{
			if (!SupportedFeatures.IsFeatureSupported(m_feature))
			{
				ParticleSystem component = base.gameObject.GetComponent<ParticleSystem>();
				Object.Destroy(this);
				if (component != null)
				{
					Object.Destroy(component);
				}
			}
		}
	}
}
