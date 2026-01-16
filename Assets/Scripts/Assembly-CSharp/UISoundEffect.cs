using UnityEngine;

public class UISoundEffect : MonoBehaviour
{
	[SerializeField]
	private AudioClip m_audioClip;

	[SerializeField]
	private bool m_playOnAwake;

	[SerializeField]
	private bool m_playOnlyWhenActive;

	private void OnEnable()
	{
		if (m_playOnAwake)
		{
			Play();
		}
	}

	public void Play()
	{
		if (m_audioClip != null && (!m_playOnlyWhenActive || base.isActiveAndEnabled))
		{
			MonoSingleton<UISoundEffectManager>.Instance.PlayAudioClip(m_audioClip);
		}
	}
}
