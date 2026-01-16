using System;
using UnityEngine;

public static class PTXPromo
{
	public class Configuration
	{
		public IPTXPromoHandler AppHandler { get; set; }

		public string PersistentDataPath { get; set; }

		public string LanguageId { get; set; }

		public Version AppVersion { get; set; }

		public string RouterPropertyName { get; set; }

		public bool DevelopmentMode { get; set; }

		public bool DebugOutput { get; set; }
	}

	private static GameObject m_auxObject;

	private static MonoBehaviour m_auxBehaviour;

	private static PTXPResourceManager m_resourceManager;

	private static PTXPDownloadManager m_downloadManager;

	private static PTXPromoUI_LaunchButton m_launchButton;

	private static int m_adOnLaunchButtonWhenClicked = -1;

	private static PTXPromoUI_FullScreenPlacement m_fullScreenPlacement;

	private static string m_metadataURL;

	private static PTXPromoMetaData m_metaData;

	private static bool m_syncInProgress;

	public static Configuration Config { get; private set; }

	public static void Initialise(Configuration config)
	{
		if (!(m_auxObject != null))
		{
			Config = config;
			if (Config.DevelopmentMode)
			{
				m_metadataURL = "http://grid.hardlightdev.com:8080/info";
			}
			else
			{
				m_metadataURL = "https://grid.hardlightgames.com/info";
			}
			m_auxObject = new GameObject();
			m_auxObject.name = "Aux Object For PT Cross Promo";
			m_auxObject.hideFlags = HideFlags.HideAndDontSave;
			m_auxBehaviour = m_auxObject.AddComponent<PTXDummyMonoBehaviour>();
			m_downloadManager = new PTXPDownloadManager();
			m_downloadManager.Initialise(m_auxBehaviour);
			m_resourceManager = new PTXPResourceManager();
			m_resourceManager.Initialise(m_downloadManager, 8, 3);
			ServerSync();
		}
	}

	public static void ServerSync()
	{
		if ((!(m_launchButton != null) || !m_launchButton.IsShowing) && (!(m_fullScreenPlacement != null) || !m_fullScreenPlacement.IsShowing) && !m_syncInProgress)
		{
			m_syncInProgress = true;
			m_resourceManager.DownloadMetaData(m_metadataURL, MetaDataDownloadCallback);
		}
	}

	private static void MetaDataDownloadCallback(bool success)
	{
		DebugLog("PTXPromo : MetaDataDownloadCallback: " + success);
		if (m_launchButton != null && m_launchButton.IsShowing)
		{
			DebugLog("PTXPromo : Launch button became active during metadata download");
			m_syncInProgress = false;
			return;
		}
		if (m_fullScreenPlacement != null && m_fullScreenPlacement.IsShowing)
		{
			DebugLog("PTXPromo : Full screen view became active during metadata download");
			m_syncInProgress = false;
			return;
		}
		string text = m_resourceManager.RequestMetaData();
		if (string.IsNullOrEmpty(text))
		{
			DebugLog("PTXPromo : Metadata is null or empty");
			m_syncInProgress = false;
			return;
		}
		m_metaData = PTXPromoDataParser.ParseMetadata(text);
		if (m_metaData == null)
		{
			m_syncInProgress = false;
		}
		else if (!m_metaData.IsSystemEnabled)
		{
			DebugLog("PTXPromo : System is disabled!");
			m_syncInProgress = false;
		}
		else
		{
			m_resourceManager.VerifyAdResources(m_metaData.allAds);
		}
	}

	public static void PTXPDownloadCompleteCallback(bool success)
	{
		DebugLog("PTXPromo : PTXPDownloadCompleteCallback success: " + success);
		if (!m_downloadManager.HasPendingDownloads)
		{
			m_syncInProgress = false;
			TryActivateLaunchButton();
		}
	}

	public static void DebugLog(object message)
	{
		if (Config.DebugOutput)
		{
			Debug.Log(message);
		}
	}

	public static void LaunchButtonPlacementActive(PTXPromoUI_LaunchButton launchButton)
	{
		m_launchButton = launchButton;
		TryActivateLaunchButton();
	}

	private static void TryActivateLaunchButton()
	{
		if (m_metaData == null || !m_metaData.IsSystemEnabled)
		{
			return;
		}
		if (m_syncInProgress)
		{
			if (m_downloadManager.HasPendingDownloads)
			{
				return;
			}
			m_syncInProgress = false;
		}
		if (!(m_launchButton == null) && !m_launchButton.IsShowing && Config.AppHandler.CanShowLaunchButton())
		{
			m_launchButton.TryActivateLaunchButton(m_metaData.launchButtonMeta, m_metaData.allAds);
		}
	}

	public static void LaunchButtonPlacementInactive(PTXPromoUI_LaunchButton launchButton)
	{
		m_launchButton = null;
	}

	public static void OnShowLaunchButton(PTXPromoAd ad, int impressionNumber)
	{
		Config.AppHandler.OnShowLaunchButton(ad, impressionNumber);
	}

	public static Sprite RequestIconTexture(PTXPromoTexture texMeta)
	{
		return m_resourceManager.RequestIconTexture(texMeta);
	}

	public static void ReleaseIconTexture(Sprite texture)
	{
		m_resourceManager.ReleaseIconTexture(texture);
	}

	public static void FullScreenViewRequestedFromLaunchButton(int adClicked)
	{
		m_adOnLaunchButtonWhenClicked = adClicked;
		if (Config.AppHandler.OnFullScreenViewRequestedFromLaunchButton(m_metaData.allAds[m_adOnLaunchButtonWhenClicked]))
		{
			RequestFullScreenView(m_adOnLaunchButtonWhenClicked);
		}
	}

	public static void RegisterFullScreenView(PTXPromoUI_FullScreenPlacement fullScreenView)
	{
		m_fullScreenPlacement = fullScreenView;
	}

	public static void UnregisterFullScreenView(PTXPromoUI_FullScreenPlacement fullScreenView)
	{
		m_fullScreenPlacement = null;
	}

	public static void RequestFullScreenView(int firstAd = -1)
	{
		int num = m_adOnLaunchButtonWhenClicked;
		if (firstAd >= 0)
		{
			num = firstAd;
		}
		if (num >= m_metaData.allAds.Length)
		{
			num = 0;
		}
		m_fullScreenPlacement.Show(m_metaData.allAds, num, m_metaData.PressToPlayString);
	}

	public static Sprite RequestFullScreenTexture(PTXPromoTexture texMeta)
	{
		return m_resourceManager.RequestFullScreenTexture(texMeta);
	}

	public static void ReleaseFullScreenTexture(Sprite texture)
	{
		m_resourceManager.ReleaseFullScreenTexture(texture);
	}

	public static void OnShowFullScreenView(PTXPromoAd ad)
	{
		Config.AppHandler.OnShowFullScreenView(ad);
	}

	public static void PlayForFreeButtonClicked(PTXPromoAd ad)
	{
		Config.AppHandler.OpenStorePage(ad);
	}

	public static void CloseFullScreenViewClicked()
	{
		Config.AppHandler.OnCloseFullScreenView();
	}
}
