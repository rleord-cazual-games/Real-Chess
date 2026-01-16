using SonicDash.Rings;
using UnityEngine;

namespace SonicDash
{
	public class GlobalSettingsHelper : MonoBehaviour
	{
		public void ApplySettings()
		{
			if (MonoSingleton<GlobalSettings>.Instance != null)
			{
				MonoSingleton<GlobalSettings>.Instance.ApplySettings();
			}
		}

		public void ChangeMusicVolume(float volume)
		{
			if (MonoSingleton<GlobalSettings>.Instance != null)
			{
				MonoSingleton<GlobalSettings>.Instance.ChangeMusicVolume(volume);
			}
		}

		public void ChangeSfxVolume(float volume)
		{
			if (MonoSingleton<GlobalSettings>.Instance != null)
			{
				MonoSingleton<GlobalSettings>.Instance.ChangeSfxVolume(volume);
				SonicDash.Rings.Audio.RingCollected();
			}
		}

		public void CancelChanges()
		{
			if (MonoSingleton<GlobalSettings>.Instance != null)
			{
				MonoSingleton<GlobalSettings>.Instance.CancelChanges();
			}
		}
	}
}
