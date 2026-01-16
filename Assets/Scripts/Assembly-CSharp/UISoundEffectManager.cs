using UnityEngine;

public class UISoundEffectManager : MonoSingleton<UISoundEffectManager>
{
	[SerializeField]
	private AudioSource m_audioSource;

	public void PlayAudioClip(AudioClip clip)
	{
		if (m_audioSource != null)
		{
			m_audioSource.PlayOneShot(clip);
		}
	}
}
