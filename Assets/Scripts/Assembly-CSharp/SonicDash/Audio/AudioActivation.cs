using UnityEngine;

namespace SonicDash.Audio
{
	[RequireComponent(typeof(AudioSource))]
	internal class AudioActivation : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_triggerObject;

		[SerializeField]
		private bool m_stopOnDisable;

		[SerializeField]
		private bool m_reactToPause;

		private AudioSource m_audioSource;

		private bool? m_audioPlaying;

		private bool m_audioPaused;

		private void Awake()
		{
			m_audioSource = GetComponent<AudioSource>();
			HLEventDispatch.RegisterInterest("EndRunning", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Update()
		{
			if (m_reactToPause && MonoSingleton<PauseSystem>.Instance != null && MonoSingleton<PauseSystem>.Instance.IsPaused)
			{
				if (m_audioSource.isPlaying)
				{
					m_audioSource.Pause();
					m_audioPaused = true;
				}
			}
			else if (m_audioPaused)
			{
				m_audioSource.Play();
				m_audioPaused = false;
			}
			if (!m_triggerObject)
			{
				return;
			}
			if (m_triggerObject.activeInHierarchy)
			{
				if ((!m_audioSource.isPlaying && !m_audioPlaying.HasValue) || m_audioPlaying == false)
				{
					m_audioSource.volume = MonoSingleton<GlobalSettings>.Instance.SfxVolume;
					m_audioSource.Play();
					SendMessage("PlayingAudio");
					m_audioPlaying = true;
				}
			}
			else if ((m_audioSource.isPlaying && !m_audioPlaying.HasValue) || m_audioPlaying == true)
			{
				m_audioPlaying = false;
				if (m_audioSource.loop || m_stopOnDisable)
				{
					m_audioSource.Stop();
				}
			}
		}

		private void PlayingAudio()
		{
			m_audioPlaying = false;
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			if (m_reactToPause && m_audioPaused)
			{
				m_audioSource.Stop();
				m_audioPlaying = false;
				m_audioPaused = false;
			}
		}
	}
}
