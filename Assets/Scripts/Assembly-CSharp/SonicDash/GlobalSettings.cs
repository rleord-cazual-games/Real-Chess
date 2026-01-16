using System.Collections;
using SonicDash.Audio;
using UnityEngine;
using UnityEngine.Audio;

namespace SonicDash
{
	public class GlobalSettings : MonoSingleton<GlobalSettings>
	{
		private float m_musicVolume = 1f;

		private float m_sfxVolume = 1f;

		[SerializeField]
		private AudioMixer m_masterMixer;

		[SerializeField]
		private float m_maxVolumeValue;

		[SerializeField]
		private float m_minVolumeValue = -80f;

		public float MusicVolume
		{
			get
			{
				return m_musicVolume;
			}
		}

		public float SfxVolume
		{
			get
			{
				return m_sfxVolume;
			}
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetPlayersAge(-1);
			writer.PlayerState.SetPlayersAgeRange(-1, -1);
			ChangeMusicVolume(1f, writer);
			ChangeSfxVolume(1f, writer);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			m_sfxVolume = state.SFXVolume;
			m_musicVolume = state.MusicVolume;
			StartCoroutine(ApplySettings());
		}

		public IEnumerator ApplySettings()
		{
			while (MusicManager.Instance == null)
			{
				yield return null;
			}
			ApplySettings_sfxVolume();
			ApplySettings_MusicVolume();
		}

		public void ApplySettings_sfxVolume()
		{
			m_masterMixer.SetFloat("sfxVolume", Mathf.Lerp(m_minVolumeValue, m_maxVolumeValue, m_sfxVolume));
		}

		public void ApplySettings_MusicVolume()
		{
			m_masterMixer.SetFloat("musicVolume", Mathf.Lerp(m_minVolumeValue, m_maxVolumeValue, m_musicVolume));
		}

		public void ChangeMusicVolume(float volume)
		{
			using (NonCriticalPlayerStateWriter writer = new NonCriticalPlayerStateWriter())
			{
				ChangeMusicVolume(volume, writer);
			}
		}

		public void ChangeMusicVolume(float volume, PlayerStateWriter writer)
		{
			m_musicVolume = volume;
			writer.PlayerState.SetMusicVolume(volume);
			ApplySettings_MusicVolume();
		}

		public void ChangeMusicVolume(float volume, NonCriticalPlayerStateWriter writer)
		{
			m_musicVolume = volume;
			writer.PlayerState.SetMusicVolume(volume);
			ApplySettings_MusicVolume();
		}

		public void ChangeSfxVolume(float volume)
		{
			using (NonCriticalPlayerStateWriter writer = new NonCriticalPlayerStateWriter())
			{
				ChangeSfxVolume(volume, writer);
			}
		}

		public void ChangeSfxVolume(float volume, PlayerStateWriter writer)
		{
			m_sfxVolume = volume;
			writer.PlayerState.SetSFXVolume(volume);
			ApplySettings_sfxVolume();
		}

		public void ChangeSfxVolume(float volume, NonCriticalPlayerStateWriter writer)
		{
			m_sfxVolume = volume;
			writer.PlayerState.SetSFXVolume(volume);
			ApplySettings_sfxVolume();
		}

		public void TemporarilyMuteAudio()
		{
			float sfxVolume = m_sfxVolume;
			m_sfxVolume = 0f;
			ApplySettings_sfxVolume();
			m_sfxVolume = sfxVolume;
			float musicVolume = m_musicVolume;
			m_musicVolume = 0f;
			ApplySettings_MusicVolume();
			m_musicVolume = musicVolume;
		}

		public void RestoreMutedAudio()
		{
			ApplySettings_sfxVolume();
			StartCoroutine(FadeUpMusic());
		}

		private IEnumerator FadeUpMusic()
		{
			float timeLength = 1f;
			float timeMultiplier = 1f / timeLength;
			float progress = 0f;
			while (progress < 1f)
			{
				progress += Time.deltaTime * timeMultiplier;
				m_masterMixer.SetFloat("musicVolume", Mathf.Lerp(m_minVolumeValue, m_maxVolumeValue, Mathf.Clamp01(progress) * m_musicVolume));
				yield return true;
			}
		}

		public void CancelChanges()
		{
			ChangeMusicVolume(m_musicVolume);
			ChangeSfxVolume(m_sfxVolume);
		}
	}
}
