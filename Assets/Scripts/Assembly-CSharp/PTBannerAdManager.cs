using System.Collections.Generic;

public class PTBannerAdManager
{
	private PTAds m_ptads;

	private PTAdProvider m_adProvider;

	private bool m_autoCacheBannerAd;

	private bool m_restrictedAds;

	private bool m_firstTimeInit = true;

	private bool m_showingSmallAd;

	private bool m_showingLargeAd;

	private bool m_smallIsHidden;

	private bool m_largeIsHidden;

	private static PTBannerAdManager s_instance;

	public PTBannerAdManager(PTAds ads)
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
		if (config.ContainsKey("banner_ad"))
		{
			text = config["banner_ad"];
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
			m_autoCacheBannerAd = settings.IsAutoCached(PTAds.AdType.BannerAd);
			if (!m_firstTimeInit)
			{
				RemoveCallbacks();
			}
			if (!flag)
			{
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.BannerAd);
			}
			else
			{
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.BannerAdRestricted);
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

	public static void LoadBannerAd(bool large = false)
	{
		if (!PTAds.IsShowingAdvert() && IsInitialised())
		{
			s_instance.m_adProvider.LoadBannerAd(large);
		}
	}

	public static bool ShowBannerAd(bool large = false, bool isUnhide = false, bool top = true, int posOffsetY = 0)
	{
		if (PTAds.IsShowingAdvert() || (isUnhide && large && !s_instance.m_largeIsHidden) || (isUnhide && !large && !s_instance.m_smallIsHidden))
		{
			return false;
		}
		if (IsBannerAdAvailable(large))
		{
			if (isUnhide && large && s_instance.m_largeIsHidden)
			{
				s_instance.m_largeIsHidden = false;
			}
			else if (isUnhide && !large && s_instance.m_smallIsHidden)
			{
				s_instance.m_smallIsHidden = false;
			}
			return s_instance.m_adProvider.ShowBannerAd(large, top, posOffsetY);
		}
		if (s_instance.m_autoCacheBannerAd)
		{
			LoadBannerAd(large);
		}
		return false;
	}

	public static bool IsBannerAdAvailable(bool large = false)
	{
		return IsInitialised() && s_instance.m_adProvider.IsBannerAdAvailable(large);
	}

	public static void CloseBannerAd(bool large = false, bool isHide = false)
	{
		if (!IsInitialised())
		{
			return;
		}
		if (isHide && IsShowingAdvert())
		{
			if (large && s_instance.m_showingLargeAd)
			{
				s_instance.m_largeIsHidden = true;
			}
			else if (!large && s_instance.m_showingSmallAd)
			{
				s_instance.m_smallIsHidden = true;
			}
		}
		if (!isHide)
		{
			if (large)
			{
				s_instance.m_largeIsHidden = false;
			}
			else
			{
				s_instance.m_smallIsHidden = false;
			}
		}
		s_instance.m_adProvider.CloseBannerAd(large);
	}

	public static bool IsShowingAdvert()
	{
		return s_instance.m_showingSmallAd || s_instance.m_showingLargeAd;
	}

	public static bool IsInitialised()
	{
		return s_instance.m_adProvider != null && s_instance.m_adProvider.IsAdTypeInitialised(PTAds.AdType.BannerAd);
	}

	private void AddCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent += OnInitSuccess;
			m_adProvider.onBannerAdSmallDisplayedEvent += OnBannerAdSmallDisplayed;
			m_adProvider.onBannerAdLargeDisplayedEvent += OnBannerAdLargeDisplayed;
			m_adProvider.onBannerAdSmallClosedEvent += OnBannerAdSmallClosed;
			m_adProvider.onBannerAdLargeClosedEvent += OnBannerAdLargeClosed;
		}
	}

	private void RemoveCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent -= OnInitSuccess;
			m_adProvider.onBannerAdSmallDisplayedEvent -= OnBannerAdSmallDisplayed;
			m_adProvider.onBannerAdLargeDisplayedEvent -= OnBannerAdLargeDisplayed;
			m_adProvider.onBannerAdSmallClosedEvent -= OnBannerAdSmallClosed;
			m_adProvider.onBannerAdLargeClosedEvent -= OnBannerAdLargeClosed;
		}
	}

	private void OnInitSuccess(PTAds.AdType advertType)
	{
		if (advertType == PTAds.AdType.BannerAd && m_autoCacheBannerAd)
		{
			LoadBannerAd();
			LoadBannerAd(true);
		}
	}

	private void OnBannerAdSmallDisplayed()
	{
		m_showingSmallAd = true;
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAd);
		}
		else
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAdRestricted);
		}
	}

	private void OnBannerAdLargeDisplayed()
	{
		m_showingLargeAd = true;
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAd);
		}
		else
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAdRestricted);
		}
	}

	private void OnBannerAdSmallClosed()
	{
		m_showingSmallAd = false;
		if (m_autoCacheBannerAd)
		{
			LoadBannerAd();
		}
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAd);
		}
		else
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAdRestricted);
		}
	}

	private void OnBannerAdLargeClosed()
	{
		m_showingLargeAd = false;
		if (m_autoCacheBannerAd)
		{
			LoadBannerAd(true);
		}
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAd);
		}
		else
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.BannerAdRestricted);
		}
	}
}
