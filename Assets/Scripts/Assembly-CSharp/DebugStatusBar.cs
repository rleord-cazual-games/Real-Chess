using Hardlight;
using SonicDash;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

public class DebugStatusBar : MonoBehaviour
{
	public static GameplayHud s_gameplayHUD;

	[SerializeField]
	private Text m_versionText;

	[SerializeField]
	private Text m_bundleText;

	[SerializeField]
	private Text m_serverText;

	[SerializeField]
	private Text m_gameplaySectionText;

	[SerializeField]
	private Text m_adRewardedText;

	[SerializeField]
	private Text m_adInterstitialText;

	private void Start()
	{
		if (m_versionText != null)
		{
			m_versionText.text = string.Format("Version: {0} - {1} {2}", "1.7.14", SupportedDevices.getCurrentDeviceType().ToString(), (!SupportedFeatures.IsBatchingAndCombiningSupported()) ? SystemInfo.systemMemorySize.ToString() : "Batched");
		}
		if (m_bundleText != null)
		{
			m_bundleText.text = string.Format("{0} - {1} [{2}]", "com.sega.sonicboomandroid", "1811822973", ServerURLs.MainServer);
		}
	}

	private void Update()
	{
		if (m_serverText != null && m_serverText.isActiveAndEnabled)
		{
			string debugStatusString = ServerDispatch.GetDebugStatusString();
			if (m_serverText.text != debugStatusString)
			{
				m_serverText.text = debugStatusString;
			}
		}
		if (m_gameplaySectionText != null && s_gameplayHUD != null && m_gameplaySectionText.isActiveAndEnabled)
		{
			m_gameplaySectionText.text = s_gameplayHUD.Section;
		}
		if (m_adRewardedText != null)
		{
			m_adRewardedText.text = Ads.RewardedStatus;
		}
		if (m_adInterstitialText != null)
		{
			m_adInterstitialText.text = Ads.InterstitialStatus;
		}
	}
}
