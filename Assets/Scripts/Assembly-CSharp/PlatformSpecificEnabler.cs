using UnityEngine;

public class PlatformSpecificEnabler : MonoBehaviour
{
	public enum Platform
	{
		Android = 1,
		iOS = 2,
		AmazonUnderground = 4
	}

	[SerializeField]
	[BitMask(typeof(Platform))]
	private Platform m_platform = Platform.Android;

	[SerializeField]
	private bool m_enabled = true;

	private void Awake()
	{
		Platform platform = Platform.Android;
		if ((m_platform & platform) == platform)
		{
			base.gameObject.SetActive(m_enabled);
		}
		else
		{
			base.gameObject.SetActive(!m_enabled);
		}
	}
}
