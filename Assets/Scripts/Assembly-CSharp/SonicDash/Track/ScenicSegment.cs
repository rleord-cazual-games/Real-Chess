using System.Collections;
using UnityEngine;

namespace SonicDash.Track
{
	public class ScenicSegment : MonoBehaviour
	{
		public enum Type
		{
			Straight = 0,
			TurnLeft = 1,
			TurnRight = 2,
			Fork = 3,
			Start = 4
		}

		public const int NumSegmentsStraightScenicCovers = 4;

		public const int NumSegmentsForkScenicCovers = 4;

		public const int NumSegmentsStartScenicCovers = 6;

		public Type m_type;

		private Renderer[] m_renderers;

		private Projector[] m_projectors;

		private ParticleSystem[] m_particles;

		private void Awake()
		{
			if ((SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.HighEndScenics) || SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.LowEndScenics)) && SupportedFeatures.IsBatchingAndCombiningSupported())
			{
				StaticBatchingUtility.Combine(base.gameObject);
			}
		}

		private void Start()
		{
			StartCoroutine(CacheChildObjects());
		}

		private IEnumerator CacheChildObjects()
		{
			yield return null;
			m_renderers = GetComponentsInChildren<Renderer>(true);
			m_projectors = GetComponentsInChildren<Projector>(true);
			m_particles = GetComponentsInChildren<ParticleSystem>(true);
			DeactivateScenic();
		}

		public void ActivateScenic()
		{
			for (int i = 0; i < m_renderers.Length; i++)
			{
				m_renderers[i].enabled = true;
			}
			for (int j = 0; j < m_projectors.Length; j++)
			{
				m_projectors[j].enabled = true;
			}
			for (int k = 0; k < m_particles.Length; k++)
			{
				m_particles[k].Play();
			}
		}

		public void DeactivateScenic()
		{
			for (int i = 0; i < m_renderers.Length; i++)
			{
				m_renderers[i].enabled = false;
			}
			for (int j = 0; j < m_projectors.Length; j++)
			{
				m_projectors[j].enabled = false;
			}
			for (int k = 0; k < m_particles.Length; k++)
			{
				m_particles[k].Stop();
			}
		}
	}
}
