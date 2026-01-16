using System.Collections.Generic;

public class PTCrossPromotionManager
{
	private PTAds m_ptads;

	private PTAdProvider m_crossPromotionProvider;

	private PTAdProvider m_moreGamesProvider;

	private bool m_autoCacheCrossPromotion;

	private bool m_autoCacheMoreGames;

	private bool m_moreGamesInitialised;

	private bool m_moreGamesCallbacksAdded;

	private bool m_interstitialInitialised;

	private bool m_interstitialCallbacksAdded;

	private bool m_showingAd;

	private static PTCrossPromotionManager s_instance;

	public PTCrossPromotionManager(PTAds ads)
	{
		s_instance = this;
		m_ptads = ads;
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
		if (config.ContainsKey("cross_promotion"))
		{
			text = config["cross_promotion"];
		}
		if (text == "off")
		{
			RemoveCallbacks();
			m_crossPromotionProvider = null;
			m_moreGamesProvider = null;
			m_moreGamesInitialised = false;
			m_interstitialInitialised = false;
			return;
		}
		PTAdsSettings settings = PTAds.Settings;
		if (!m_moreGamesInitialised)
		{
			m_moreGamesProvider = PTAds.GetAdProvider(PTAds.AdType.MoreGames);
			m_autoCacheMoreGames = settings.IsAutoCached(PTAds.AdType.MoreGames);
			AddCallbacks(false);
			if (m_moreGamesProvider != null)
			{
				m_moreGamesProvider.Initialise(userID, config);
			}
		}
		if (!m_interstitialInitialised)
		{
			m_crossPromotionProvider = PTAds.GetAdProvider(PTAds.AdType.CrossPromotion);
			m_autoCacheCrossPromotion = settings.IsAutoCached(PTAds.AdType.CrossPromotion);
			AddCallbacks(true, false);
			if (m_crossPromotionProvider != null)
			{
				m_crossPromotionProvider.Initialise(userID, config);
			}
		}
	}

	public static void LoadCrossPromotion()
	{
		if (!PTAds.IsShowingAdvert() && IsInterstitialInitialised())
		{
			s_instance.m_crossPromotionProvider.LoadCrossPromotion();
		}
	}

	public static void ShowCrossPromotion()
	{
		if (!PTAds.IsShowingAdvert())
		{
			if (IsCrossPromotionAvailable())
			{
				s_instance.m_crossPromotionProvider.ShowCrossPromotion();
			}
			else if (s_instance.m_autoCacheCrossPromotion)
			{
				LoadCrossPromotion();
			}
		}
	}

	public static bool IsCrossPromotionAvailable()
	{
		return IsInterstitialInitialised() && s_instance.m_crossPromotionProvider.IsCrossPromotionAvailable();
	}

	public static void LoadMoreGames()
	{
		if (!PTAds.IsShowingAdvert() && IsMoreGamesInitialised())
		{
			s_instance.m_crossPromotionProvider.LoadMoreGames();
		}
	}

	public static void ShowMoreGames()
	{
		if (!PTAds.IsShowingAdvert())
		{
			if (IsMoreGamesAvailable())
			{
				s_instance.m_crossPromotionProvider.ShowMoreGames();
			}
			else if (s_instance.m_autoCacheMoreGames)
			{
				LoadMoreGames();
			}
		}
	}

	public static bool IsMoreGamesAvailable()
	{
		return IsMoreGamesInitialised() && s_instance.m_crossPromotionProvider.IsMoreGamesAvailable();
	}

	public static bool IsShowingAdvert()
	{
		return s_instance.m_showingAd;
	}

	public static bool IsCrossPromotionInitialised()
	{
		return IsInterstitialInitialised() || IsMoreGamesInitialised();
	}

	private static bool IsInterstitialInitialised()
	{
		return s_instance.m_crossPromotionProvider != null && s_instance.m_crossPromotionProvider.IsAdTypeInitialised(PTAds.AdType.CrossPromotion);
	}

	private static bool IsMoreGamesInitialised()
	{
		return s_instance.m_moreGamesProvider != null && s_instance.m_moreGamesProvider.IsAdTypeInitialised(PTAds.AdType.MoreGames);
	}

	private void AddCallbacks(bool interstitial = true, bool moreGames = true)
	{
		if (interstitial && !m_interstitialCallbacksAdded && m_crossPromotionProvider != null)
		{
			m_crossPromotionProvider.onInitSuccessEvent += OnCrossPromotionInitSuccess;
			m_crossPromotionProvider.onCrossPromotionDisplayedEvent += OnCrossPromotionDisplayed;
			m_crossPromotionProvider.onCrossPromotionClosedEvent += OnCrossPromotionClosed;
			m_interstitialCallbacksAdded = true;
		}
		if (moreGames && !m_moreGamesCallbacksAdded && m_moreGamesProvider != null)
		{
			m_moreGamesProvider.onInitSuccessEvent += OnMoreGamesInitSuccess;
			m_moreGamesProvider.onMoreGamesDisplayedEvent += OnMoreGamesDisplayed;
			m_moreGamesProvider.onMoreGamesClosedEvent += OnMoreGamesClosed;
			m_moreGamesCallbacksAdded = true;
		}
	}

	private void RemoveCallbacks()
	{
		if (m_crossPromotionProvider != null)
		{
			m_crossPromotionProvider.onInitSuccessEvent -= OnCrossPromotionInitSuccess;
			m_crossPromotionProvider.onCrossPromotionDisplayedEvent -= OnCrossPromotionDisplayed;
			m_crossPromotionProvider.onCrossPromotionClosedEvent -= OnCrossPromotionClosed;
		}
		if (m_moreGamesProvider != null)
		{
			m_moreGamesProvider.onInitSuccessEvent -= OnMoreGamesInitSuccess;
			m_moreGamesProvider.onMoreGamesDisplayedEvent -= OnMoreGamesDisplayed;
			m_moreGamesProvider.onMoreGamesClosedEvent -= OnMoreGamesClosed;
		}
		m_moreGamesCallbacksAdded = false;
		m_interstitialCallbacksAdded = false;
	}

	private void OnCrossPromotionInitSuccess(PTAds.AdType advertType)
	{
		m_interstitialInitialised = true;
		if (advertType == PTAds.AdType.CrossPromotion && m_autoCacheCrossPromotion)
		{
			LoadCrossPromotion();
		}
	}

	private void OnMoreGamesInitSuccess(PTAds.AdType advertType)
	{
		m_moreGamesInitialised = true;
		if (advertType == PTAds.AdType.MoreGames && m_autoCacheMoreGames)
		{
			LoadMoreGames();
		}
	}

	public void OnCrossPromotionDisplayed()
	{
		m_showingAd = true;
		m_ptads.Callbacks.OnAdDisplayed(s_instance.m_crossPromotionProvider.GetNetworkSDK(), PTAds.AdType.CrossPromotion);
	}

	public void OnCrossPromotionClosed()
	{
		m_showingAd = false;
		if (m_autoCacheCrossPromotion)
		{
			LoadCrossPromotion();
		}
		m_ptads.Callbacks.OnAdClosed(s_instance.m_crossPromotionProvider.GetNetworkSDK(), PTAds.AdType.CrossPromotion);
	}

	public void OnMoreGamesDisplayed()
	{
		m_showingAd = true;
		m_ptads.Callbacks.OnAdDisplayed(s_instance.m_crossPromotionProvider.GetNetworkSDK(), PTAds.AdType.MoreGames);
	}

	public void OnMoreGamesClosed()
	{
		m_showingAd = false;
		if (m_autoCacheMoreGames)
		{
			LoadMoreGames();
		}
		m_ptads.Callbacks.OnAdClosed(s_instance.m_crossPromotionProvider.GetNetworkSDK(), PTAds.AdType.MoreGames);
	}
}
