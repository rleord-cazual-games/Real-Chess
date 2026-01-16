using UnityEngine;

namespace SonicDash.Audio
{
	public class MusicChangeController : MonoBehaviour
	{
		[SerializeField]
		private float targetVolume;

		[SerializeField]
		private float fadeOutTime;

		[SerializeField]
		private float fadeInTime;

		public void TransitionCurrentMusicToMenuMusic()
		{
			MusicManager.Instance.TransitionCurrentMusicToMenuMusic(targetVolume, fadeOutTime, fadeInTime);
		}

		public void TransitionCurrentMusicToZoneMusic()
		{
			MusicManager.Instance.TransitionCurrentMusicToZoneMusic(targetVolume, fadeOutTime, fadeInTime);
		}

		public void TransitionCurrentMusicToJunctionMusic()
		{
			MusicManager.Instance.TransitionCurrentMusicToJunctionMusic(targetVolume, fadeOutTime, fadeInTime);
		}
	}
}
