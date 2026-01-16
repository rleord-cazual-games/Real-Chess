using System.Collections.Generic;

public class PTInterstitialsManager
{
	private PTAds m_ptads;

	private PTAdProvider m_adProvider;

	private bool m_autoCacheInterstitial;

	private bool m_restrictedAds;

	private bool m_firstTimeInit = true;

	private bool m_showingAd;

	private static PTInterstitialsManager s_instance;

	public PTInterstitialsManager(PTAds ads)
	{
		s_instance = this;
		m_ptads = ads;
		m_firstTimeInit = true;
		m_restrictedAds = false;
	}

	public void OnEnable()
	{
		AddCallbacks();
	}

	public void OnDisable()
	{
		RemoveCallbacks();
	}

	public void Initialise(Dictionary<string, string> config, string userID = null)
	{
		string text = "off";
		if (config.ContainsKey("interstitial"))
		{
			text = config["interstitial"];
		}
		if (text == "off")
		{
			m_adProvider = null;
			return;
		}
		bool flag = text == "restricted";
		if (m_restrictedAds != flag || m_firstTimeInit)
		{
			PTAdsSettings settings = PTAds.Settings;
			m_autoCacheInterstitial = settings.IsAutoCached(PTAds.AdType.Interstitial);
			if (!m_firstTimeInit)
			{
				RemoveCallbacks();
			}
			if (!flag)
			{
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.Interstitial);
			}
			else
			{
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.InterstitialRestricted);
			}
			AddCallbacks();
			m_firstTimeInit = false;
		}
		if (m_adProvider != null)
		{
			m_adProvider.Initialise(userID, config);
		}
		m_restrictedAds = flag;
	}

	public static void LoadInterstitial()
	{
		if (!PTAds.IsShowingAdvert() && IsInitialised())
		{
			s_instance.m_adProvider.LoadInterstitial();
		}
	}

	public static bool ShowInterstitial()
	{
		if (PTAds.IsShowingAdvert())
		{
			return false;
		}
		if (IsInterstitialAvailable())
		{
			return s_instance.m_adProvider.ShowInterstitial();
		}
		if (s_instance.m_autoCacheInterstitial)
		{
			LoadInterstitial();
		}
		return false;
	}

	public static bool IsInterstitialAvailable()
	{
		return IsInitialised() && s_instance.m_adProvider.IsInterstitialAvailable();
	}

	public static bool IsShowingAdvert()
	{
		return s_instance.m_showingAd;
	}

	public static bool IsInitialised()
	{
		return s_instance.m_adProvider != null && s_instance.m_adProvider.IsAdTypeInitialised(PTAds.AdType.Interstitial);
	}

	private void AddCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent += OnInitSuccess;
			m_adProvider.onInterstitialDisplayedEvent += OnInterstitialDisplayed;
			m_adProvider.onInterstitialClosedEvent += OnInterstitialClosed;
		}
	}

	private void RemoveCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent -= OnInitSuccess;
			m_adProvider.onInterstitialDisplayedEvent -= OnInterstitialDisplayed;
			m_adProvider.onInterstitialClosedEvent -= OnInterstitialClosed;
		}
	}

	private void OnInitSuccess(PTAds.AdType advertType)
	{
		if (advertType == PTAds.AdType.Interstitial && m_autoCacheInterstitial)
		{
			LoadInterstitial();
		}
	}

	private void OnInterstitialDisplayed()
	{
		m_showingAd = true;
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.Interstitial);
		}
		else
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.InterstitialRestricted);
		}
	}

	private void OnInterstitialClosed()
	{
		m_showingAd = false;
		if (m_autoCacheInterstitial)
		{
			LoadInterstitial();
		}
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.Interstitial);
		}
		else
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.InterstitialRestricted);
		}
	}
}
