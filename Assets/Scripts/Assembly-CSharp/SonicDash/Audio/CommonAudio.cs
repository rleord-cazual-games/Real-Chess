using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.Audio
{
	public class CommonAudio : MonoSingleton<CommonAudio>
	{
		public enum AudioType
		{
			ButtonPositive = 0,
			ButtonNegative = 1
		}

		[SerializeField]
		private AudioClip[] m_audio;

		private nwPrefabPool m_sourcePool;

		private nwPrefabPool.PoolIdentifier m_sourcePoolId;

		private List<AudioSource> m_activeSources;

		public AudioClip GetClip(AudioType audioType)
		{
			return m_audio[(int)audioType];
		}

		public void PlayClip(AudioType audioType)
		{
			AudioSource component = m_sourcePool.Spawn(m_sourcePoolId).GetComponent<AudioSource>();
			m_activeSources.Add(component);
			component.clip = GetClip(audioType);
			component.volume = MonoSingleton<GlobalSettings>.Instance.SfxVolume;
			component.Play();
		}

		protected void Start()
		{
			m_sourcePool = GetComponent<nwPrefabPool>();
			m_sourcePoolId = m_sourcePool.GetPool("AudioSource");
			m_activeSources = new List<AudioSource>(10);
		}

		protected void Update()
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
