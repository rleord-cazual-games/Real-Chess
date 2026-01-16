using System.Collections;
using UnityEngine;

namespace SonicDash.Audio
{
	public class MusicVolumeController : MonoBehaviour
	{
		public static MusicVolumeController LastActivatedMusicVolumeController;

		[SerializeField]
		private float targetVolume;

		[SerializeField]
		private float fadeTime;

		[SerializeField]
		private float changeDuration;

		[SerializeField]
		private float fadeTimeAfterDuration;

		public void ChangeVolumeOfMusic()
		{
			LastActivatedMusicVolumeController = this;
			MusicManager.Instance.ChangeVolumeOfCurrentMusic(targetVolume, fadeTime, changeDuration, fadeTimeAfterDuration);
		}

		public IEnumerator ChangeVolumeOfMusicInstantly()
		{
			LastActivatedMusicVolumeController = this;
			return MusicManager.Instance.ChangeVolumeOfCurrentMusic(targetVolume, 0f, 0f, 0f);
		}
	}
}
