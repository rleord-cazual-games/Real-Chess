using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.Rings
{
	public class Audio : MonoBehaviour
	{
		private static Audio s_audio;

		private nwPrefabPool m_sourcePool;

		private nwPrefabPool.PoolIdentifier m_sourcePoolId;

		private List<AudioSource> m_activeSources;

		[SerializeField]
		private AudioClip m_ringClip;

		[SerializeField]
		private AudioClip m_orbClip;

		public static void RingCollected()
		{
			AudioSource component = s_audio.m_sourcePool.Spawn(s_audio.m_sourcePoolId).GetComponent<AudioSource>();
			s_audio.m_activeSources.Add(component);
			component.clip = s_audio.m_ringClip;
			component.volume = MonoSingleton<GlobalSettings>.Instance.SfxVolume;
			component.Play();
		}

		public static void OrbCollected()
		{
			AudioSource component = s_audio.m_sourcePool.Spawn(s_audio.m_sourcePoolId).GetComponent<AudioSource>();
			s_audio.m_activeSources.Add(component);
			component.clip = s_audio.m_orbClip;
			component.volume = MonoSingleton<GlobalSettings>.Instance.SfxVolume;
			component.Play();
		}

		private void Start()
		{
			s_audio = this;
			m_sourcePool = GetComponent<nwPrefabPool>();
			m_sourcePoolId = m_sourcePool.GetPool("AudioSource");
			m_activeSources = new List<AudioSource>(10);
		}

		private void Update()
		{
			for (int num = m_activeSources.Count - 1; num >= 0; num--)
			{
				AudioSource audioSource = m_activeSources[num];
				if (!audioSource.isPlaying)
				{
					m_activeSources.RemoveAt(num);
					m_sourcePool.Despawn(audioSource.gameObject);
				}
			}
		}
	}
}
