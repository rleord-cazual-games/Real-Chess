using System.Collections.Generic;

public class PTOfferwallManager
{
	private PTAds m_ptads;

	private PTAdProvider m_adProvider;

	private bool m_autoCacheOfferwall;

	private bool m_restrictedAds;

	private bool m_firstTimeInit = true;

	private bool m_showingAd;

	private static PTOfferwallManager s_instance;

	public PTOfferwallManager(PTAds ads)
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
		if (config.ContainsKey("offerwall"))
		{
			text = config["offerwall"];
		}
		if (text == "off")
		{
			m_adProvider = null;
			return;
		}
		bool flag = text == "restricted";
		if (m_restrictedAds != flag || m_firstTimeInit)
		{
			if (!flag)
			{
				PTAdsSettings settings = PTAds.Settings;
				m_autoCacheOfferwall = settings.IsAutoCached(PTAds.AdType.Offerwall);
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.Offerwall);
				AddCallbacks();
				if (m_adProvider != null)
				{
					m_adProvider.Initialise(userID, config);
				}
			}
			else
			{
				RemoveCallbacks();
				m_adProvider = null;
			}
			m_firstTimeInit = false;
		}
		m_restrictedAds = flag;
	}

	public static void LoadOfferwall()
	{
		if (!PTAds.IsShowingAdvert() && IsInitialised())
		{
			s_instance.m_adProvider.LoadOfferwall();
		}
	}

	public static void ShowOfferwall()
	{
		if (!PTAds.IsShowingAdvert())
		{
			if (IsOfferwallAvailable())
			{
				s_instance.m_adProvider.ShowOfferwall();
			}
			else if (s_instance.m_autoCacheOfferwall)
			{
				LoadOfferwall();
			}
		}
	}

	public static bool IsOfferwallAvailable()
	{
		return IsInitialised() && s_instance.m_adProvider.IsOfferwallAvailable();
	}

	public static bool IsShowingAdvert()
	{
		return s_instance.m_showingAd;
	}

	public static bool IsInitialised()
	{
		return s_instance.m_adProvider != null && s_instance.m_adProvider.IsAdTypeInitialised(PTAds.AdType.Offerwall);
	}

	private void AddCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent += OnInitSuccess;
			m_adProvider.onOfferwallDisplayedEvent += OnOfferwallDisplayed;
			m_adProvider.onOfferwallClosedEvent += OnOfferwallClosed;
			m_adProvider.onOfferwallReceivedRewardEvent += OnOfferwallReceivedReward;
		}
	}

	private void RemoveCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent -= OnInitSuccess;
			m_adProvider.onOfferwallDisplayedEvent -= OnOfferwallDisplayed;
			m_adProvider.onOfferwallClosedEvent -= OnOfferwallClosed;
			m_adProvider.onOfferwallReceivedRewardEvent -= OnOfferwallReceivedReward;
		}
	}

	private void OnInitSuccess(PTAds.AdType advertType)
	{
		if (advertType == PTAds.AdType.Offerwall && m_autoCacheOfferwall)
		{
			LoadOfferwall();
		}
	}

	private void OnOfferwallDisplayed()
	{
		m_showingAd = true;
		m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.Offerwall);
	}

	private void OnOfferwallClosed()
	{
		m_showingAd = false;
		if (m_autoCacheOfferwall)
		{
			LoadOfferwall();
		}
		m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.Offerwall);
	}

	private void OnOfferwallReceivedReward(int rewardAmount)
	{
		m_ptads.Callbacks.OnOfferwallReceivedReward(m_adProvider.GetNetworkSDK(), rewardAmount);
	}
}
