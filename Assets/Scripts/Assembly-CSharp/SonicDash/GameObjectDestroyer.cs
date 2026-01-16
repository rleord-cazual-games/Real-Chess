using UnityEngine;

namespace SonicDash
{
	public class GameObjectDestroyer : MonoBehaviour
	{
		[SerializeField]
		private SupportedFeatures.FeatureType m_requiredFeature;

		private void Awake()
		{
			Evaluate();
		}

		public void Evaluate()
		{
			if (!SupportedFeatures.IsFeatureSupported(m_requiredFeature))
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
