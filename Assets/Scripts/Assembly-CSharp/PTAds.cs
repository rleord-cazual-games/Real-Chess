using System;
using System.Collections.Generic;
using UnityEngine;

public class PTAds : MonoBehaviour
{
	public enum SDKNetwork
	{
		None = 0,
		Applovin = 1,
		Chartboost = 2,
		Ironsource = 3,
		Tapdaq = 4,
		Tapjoy = 5,
		Mopub = 6,
		UnityAds = 7
	}

	public enum AdType
	{
		Interstitial = 0,
		InterstitialRestricted = 1,
		RewardedVideo = 2,
		RewardedVideoRestricted = 3,
		CrossPromotion = 4,
		MoreGames = 5,
		Offerwall = 6,
		NativeAd = 7,
		BannerAd = 8,
		BannerAdRestricted = 9
	}

	private static PTBannerAdManager s_bannerAdManager;

	private static PTInterstitialsManager s_interstitialsManager;

	private static PTRewardedVideosManager s_rewardedVideosManager;

	private static PTCrossPromotionManager s_crossPromotionManager;

	private static PTOfferwallManager s_offerwallManager;

	private static PTNativeAdsManager s_nativeAdsManager;

	private static PTAdsCallbacks s_callbacks;

	private static PTAdsSettings s_settings;

	private static Dictionary<SDKNetwork, PTAdProvider> m_adProviders = new Dictionary<SDKNetwork, PTAdProvider>();

	public static PTAdsSettings Settings
	{
		get
		{
			return s_settings;
		}
	}

	public PTAdsCallbacks Callbacks
	{
		get
		{
			return s_callbacks;
		}
	}

	private void Awake()
	{
		s_bannerAdManager = new PTBannerAdManager(this);
		s_interstitialsManager = new PTInterstitialsManager(this);
		s_rewardedVideosManager = new PTRewardedVideosManager(this);
		s_crossPromotionManager = new PTCrossPromotionManager(this);
		s_offerwallManager = new PTOfferwallManager(this);
		s_nativeAdsManager = new PTNativeAdsManager(this);
		s_callbacks = new PTAdsCallbacks();
		s_settings = GetComponent<PTAdsSettings>();
		InitialiseAdProvidersList();
	}

	private void OnEnable()
	{
		s_bannerAdManager.OnEnable();
		s_interstitialsManager.OnEnable();
		s_rewardedVideosManager.OnEnable();
		s_crossPromotionManager.OnEnable();
		s_offerwallManager.OnEnable();
		s_nativeAdsManager.OnEnable();
		foreach (KeyValuePair<SDKNetwork, PTAdProvider> adProvider in m_adProviders)
		{
			adProvider.Value.AddCallbacks();
		}
	}

	private void OnDisable()
	{
		s_bannerAdManager.OnDisable();
		s_interstitialsManager.OnDisable();
		s_rewardedVideosManager.OnDisable();
		s_crossPromotionManager.OnDisable();
		s_offerwallManager.OnDisable();
		s_nativeAdsManager.OnDisable();
		foreach (KeyValuePair<SDKNetwork, PTAdProvider> adProvider in m_adProviders)
		{
			adProvider.Value.RemoveCallbacks();
		}
	}

	private void OnApplicationPause(bool isPaused)
	{
		foreach (KeyValuePair<SDKNetwork, PTAdProvider> adProvider in m_adProviders)
		{
			adProvider.Value.OnApplicationPause(isPaused);
		}
	}

	public static void Initialise(Dictionary<string, string> config = null)
	{
		if (config == null)
		{
			config = new Dictionary<string, string>();
		}
		AddDefaultConfiguration(config);
		string value = null;
		config.TryGetValue("user_id", out value);
		value = ((!IsUserIDValid(value)) ? null : value);
		s_bannerAdManager.Initialise(config, value);
		s_interstitialsManager.Initialise(config, value);
		s_rewardedVideosManager.Initialise(config, value);
		s_crossPromotionManager.Initialise(config, value);
		s_offerwallManager.Initialise(config, value);
		s_nativeAdsManager.Initialise(config, value);
	}

	public static PTAdProvider GetAdProvider(AdType advertType)
	{
		foreach (KeyValuePair<SDKNetwork, PTAdProvider> adProvider in m_adProviders)
		{
			PTAdProvider value = adProvider.Value;
			if (value.IsAdTypeSupported(advertType))
			{
				return value;
			}
		}
		return null;
	}

	public static bool IsShowingAdvert()
	{
		return PTRewardedVideosManager.IsShowingAdvert() || PTInterstitialsManager.IsShowingAdvert() || PTCrossPromotionManager.IsShowingAdvert() || PTOfferwallManager.IsShowingAdvert();
	}

	private void InitialiseAdProvidersList()
	{
		PTAdProvider[] componentsInChildren = GetComponentsInChildren<PTAdProvider>();
		foreach (AdType value in Enum.GetValues(typeof(AdType)))
		{
			SDKNetwork networkSDK = s_settings.GetNetworkSDK(value);
			if (networkSDK == SDKNetwork.None)
			{
				continue;
			}
			foreach (PTAdProvider pTAdProvider in componentsInChildren)
			{
				if (pTAdProvider.GetNetworkSDK() == networkSDK)
				{
					pTAdProvider.AddSupportedAdType(value);
					if (!m_adProviders.ContainsKey(networkSDK))
					{
						m_adProviders.Add(networkSDK, pTAdProvider);
					}
				}
			}
		}
	}

	private static void AddDefaultConfiguration(Dictionary<string, string> config)
	{
		if (!config.ContainsKey("banner_ad"))
		{
			if (s_settings.GetNetworkSDK(AdType.BannerAd) != SDKNetwork.None)
			{
				config.Add("banner_ad", "not_restricted");
			}
			else
			{
				config.Add("banner_ad", "off");
			}
		}
		if (!config.ContainsKey("interstitial"))
		{
			if (s_settings.GetNetworkSDK(AdType.Interstitial) != SDKNetwork.None)
			{
				config.Add("interstitial", "not_restricted");
			}
			else
			{
				config.Add("interstitial", "off");
			}
		}
		if (!config.ContainsKey("rewarded_video"))
		{
			if (s_settings.GetNetworkSDK(AdType.RewardedVideo) != SDKNetwork.None)
			{
				config.Add("rewarded_video", "not_restricted");
			}
			else
			{
				config.Add("rewarded_video", "off");
			}
		}
		if (!config.ContainsKey("cross_promotion"))
		{
			if (s_settings.GetNetworkSDK(AdType.CrossPromotion) != SDKNetwork.None)
			{
				config.Add("cross_promotion", "not_restricted");
			}
			else
			{
				config.Add("cross_promotion", "off");
			}
		}
		if (!config.ContainsKey("offerwall"))
		{
			if (s_settings.GetNetworkSDK(AdType.Offerwall) != SDKNetwork.None)
			{
				config.Add("offerwall", "not_restricted");
			}
			else
			{
				config.Add("offerwall", "off");
			}
		}
		if (!config.ContainsKey("native_ads"))
		{
			if (s_settings.GetNetworkSDK(AdType.NativeAd) != SDKNetwork.None)
			{
				config.Add("native_ads", "not_restricted");
			}
			else
			{
				config.Add("native_ads", "off");
			}
		}
		if (!config.ContainsKey("ironsource_use_coppa"))
		{
			config.Add("ironsource_use_coppa", "false");
		}
		if (!config.ContainsKey("mopub_use_coppa"))
		{
			config.Add("mopub_use_coppa", "false");
		}
	}

	private static bool IsUserIDValid(string userID)
	{
		if (string.IsNullOrEmpty(userID))
		{
			return false;
		}
		if (userID.Contains("id_not_received"))
		{
			return false;
		}
		return true;
	}

	public static void DebugLog(string message)
	{
	}

	public static bool IsDebug()
	{
		return false;
	}
}
