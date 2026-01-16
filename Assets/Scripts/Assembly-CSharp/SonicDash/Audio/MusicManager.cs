using System.Collections;
using UnityEngine;

namespace SonicDash.Audio
{
	public class MusicManager : MonoBehaviour
	{
		[SerializeField]
		private AudioSource m_audioPlayer;

		[SerializeField]
		private AudioClip m_menuClip;

		[SerializeField]
		private AudioClip m_junctionClip;

		private AudioClip m_currentZoneClip;

		public static MusicManager Instance { get; private set; }

		public void SetZoneClip(AudioClip zoneClip)
		{
			m_currentZoneClip = zoneClip;
		}

		private void UnSetZoneClips()
		{
			m_currentZoneClip = null;
		}

		public void TransitionCurrentMusicToMenuMusic(float targetVolume, float outTime, float inTime)
		{
			StartCoroutine(FadeOutInTo(m_menuClip, targetVolume, outTime, inTime));
		}

		public void TransitionCurrentMusicToZoneMusic(float targetVolume, float outTime, float inTime)
		{
			StartCoroutine(FadeOutInTo(m_currentZoneClip, targetVolume, outTime, inTime));
		}

		public void TransitionCurrentMusicToJunctionMusic(float targetVolume, float outTime, float inTime)
		{
			StartCoroutine(FadeOutInTo(m_junctionClip, targetVolume, outTime, inTime));
		}

		public bool IsMusic(AudioSource source)
		{
			if (m_audioPlayer == source)
			{
				return true;
			}
			return false;
		}

		public IEnumerator ChangeVolumeOfCurrentMusic(float targetVolume, float fadeTime, float changeDuration, float fadeTimeAfterDuration)
		{
			float originalVolume = m_audioPlayer.volume;
			targetVolume *= MonoSingleton<GlobalSettings>.Instance.MusicVolume;
			if (fadeTime <= 0f)
			{
				m_audioPlayer.volume = targetVolume;
				yield break;
			}
			float volumeDif = targetVolume - m_audioPlayer.volume;
			float direction = 1f;
			if (volumeDif < 0f)
			{
				direction = -1f;
			}
			volumeDif = Mathf.Abs(volumeDif);
			while (volumeDif > 0f)
			{
				float volChange = Time.deltaTime / fadeTime;
				m_audioPlayer.volume += volChange * direction;
				volumeDif -= volChange;
				yield return null;
			}
			m_audioPlayer.volume = Mathf.Clamp01(m_audioPlayer.volume);
			if (!(changeDuration <= 0f))
			{
				float duration = 0f;
				while (duration < changeDuration)
				{
					duration += Time.deltaTime;
					yield return null;
				}
				yield return StartCoroutine(ChangeVolumeOfCurrentMusic(originalVolume, fadeTimeAfterDuration, 0f, 0f));
			}
		}

		private void Start()
		{
			Instance = this;
			HLEventDispatch.RegisterInterest("InitialGameLoadComplete", this);
			m_audioPlayer.loop = true;
		}

		private void Event_InitialGameLoadComplete()
		{
			TransitionCurrentMusicToMenuMusic(1f, 0f, 0f);
		}

		private IEnumerator FadeOutInTo(AudioClip clip, float targetVolume, float outTime, float inTime)
		{
			yield return StartCoroutine(ChangeVolumeOfCurrentMusic(0f, outTime, 0f, 0f));
			m_audioPlayer.Stop();
			m_audioPlayer.clip = clip;
			m_audioPlayer.Play();
			yield return StartCoroutine(ChangeVolumeOfCurrentMusic(targetVolume, inTime, 0f, 0f));
		}
	}
}
