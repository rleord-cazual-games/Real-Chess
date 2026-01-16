using System.Collections.Generic;
using UnityEngine;

public class PTAdProviderMopub : PTAdProvider
{
	[SerializeField]
	private string m_interstitialPhoneIOS = string.Empty;

	[SerializeField]
	private string m_interstitialTabletIOS = string.Empty;

	[SerializeField]
	private string m_interstitialPhoneAndroid = string.Empty;

	[SerializeField]
	private string m_InterstitialTabletAndroid = string.Empty;

	[SerializeField]
	private string m_rewardedVideoIOS = string.Empty;

	[SerializeField]
	private string m_rewardedVideoAndroid = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone4AssetsIOS = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet4AssetsIOS = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone4AssetsAndroid = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet4AssetsAndroid = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone5AssetsIOS = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet5AssetsIOS = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone5AssetsAndroid = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet5AssetsAndroid = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallPhoneIOS = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallPhoneAndroid = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallTabletIOS = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallTabletAndroid = string.Empty;

	[SerializeField]
	private string m_bannerAdLargePhoneIOS = string.Empty;

	[SerializeField]
	private string m_bannerAdLargePhoneAndroid = string.Empty;

	[SerializeField]
	private string m_bannerAdLargeTabletIOS = string.Empty;

	[SerializeField]
	private string m_bannerAdLargeTabletAndroid = string.Empty;

	[SerializeField]
	private string m_crossPromotionPhoneIOS = string.Empty;

	[SerializeField]
	private string m_crossPromotionTabletIOS = string.Empty;

	[SerializeField]
	private string m_crossPromotionPhoneAndroid = string.Empty;

	[SerializeField]
	private string m_crossPromotionTabletAndroid = string.Empty;

	[SerializeField]
	private string m_interstitialPhoneIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_interstitialTabletIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_interstitialPhoneAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_InterstitialTabletAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_rewardedVideoIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_rewardedVideoAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone4AssetsIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet4AssetsIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone4AssetsAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet4AssetsAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone5AssetsIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet5AssetsIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdPhone5AssetsAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_nativeAdTablet5AssetsAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallPhoneIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallPhoneAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallTabletIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdSmallTabletAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdLargePhoneIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdLargePhoneAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdLargeTabletIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_bannerAdLargeTabletAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_crossPromotionPhoneIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_crossPromotionTabletIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_crossPromotionPhoneAndroid_COPPA = string.Empty;

	[SerializeField]
	private string m_crossPromotionTabletAndroid_COPPA = string.Empty;

	private bool m_initialisedInterstitials;

	private bool m_initialisingInterstitials;

	private bool m_initialisedRewardedVideos;

	private bool m_initialisingRewardedVideos;

	private bool m_initialisedNativeAds;

	private bool m_initialisingNativeAds;

	private bool m_initialisedBannerAds;

	private bool m_initialisingBannerAds;

	private bool m_initialisedCrossPromotion;

	private bool m_initialisingCrossPromotion;

	private AndroidJavaClass m_interfaceClass;

	private void Awake()
	{
		base.gameObject.name = "PTAdProviderMoPub";
	}

	public override bool IsAdTypeInitialised(PTAds.AdType advertType)
	{
		switch (advertType)
		{
		case PTAds.AdType.BannerAd:
		case PTAds.AdType.BannerAdRestricted:
			return m_initialisedBannerAds;
		case PTAds.AdType.Interstitial:
		case PTAds.AdType.InterstitialRestricted:
			return m_initialisedInterstitials;
		case PTAds.AdType.RewardedVideo:
		case PTAds.AdType.RewardedVideoRestricted:
			return m_initialisedRewardedVideos;
		case PTAds.AdType.NativeAd:
			return m_initialisedNativeAds;
		case PTAds.AdType.CrossPromotion:
			return m_initialisedCrossPromotion;
		default:
			return false;
		}
	}

	public void MPOnInterstitialInitSuccess()
	{
		PTAds.DebugLog("[Mopub] Interstitial initialised.");
		m_initialisedInterstitials = true;
		m_initialisingInterstitials = false;
		OnInitSuccess(PTAds.AdType.Interstitial);
	}

	public void MPOnInterstitialLoaded()
	{
		PTAds.DebugLog("[Mopub] Interstitial loaded.");
	}

	public void MPOnInterstitialFailedToLoad(string error)
	{
		PTAds.DebugLog("[Mopub] Interstitial failed to load with error = " + error);
	}

	public void MPOnInterstitialDisplayed()
	{
		PTAds.DebugLog("[Mopub] Interstitial displayed.");
		OnInterstitialDisplayed();
	}

	public void MPOnInterstitialClosed()
	{
		PTAds.DebugLog("[Mopub] Interstitial closed.");
		OnInterstitialClosed();
	}

	public void MPOnBannerAdInitSuccess()
	{
		PTAds.DebugLog("[Mopub] Banner Ad initialised.");
		m_initialisedBannerAds = true;
		m_initialisingBannerAds = false;
		OnInitSuccess(PTAds.AdType.BannerAd);
	}

	public void MPOnBannerAdSmallDisplayed()
	{
		PTAds.DebugLog("[Mopub] Banner Ad Small displayed.");
		OnBannerAdSmallDisplayed();
	}

	public void MPOnBannerAdLargeDisplayed()
	{
		PTAds.DebugLog("[Mopub] Banner Ad Large displayed.");
		OnBannerAdLargeDisplayed();
	}

	public void MPOnBannerAdSmallClosed()
	{
		PTAds.DebugLog("[Mopub] Banner Ad Small closed.");
		OnBannerAdSmallClosed();
	}

	public void MPOnBannerAdLargeClosed()
	{
		PTAds.DebugLog("[Mopub] Banner Ad Large closed.");
		OnBannerAdLargeClosed();
	}

	public void MPOnNativeAdInitSuccess()
	{
		PTAds.DebugLog("[Mopub] Native Ads initialised.");
		m_initialisedNativeAds = true;
		m_initialisingNativeAds = false;
		OnInitSuccess(PTAds.AdType.NativeAd);
	}

	public void MPOnNativeAdDisplayed(string nativeAd)
	{
		PTAds.DebugLog("[Mopub] Native Ad displayed.");
		OnNativeAdDisplayed(nativeAd);
	}

	public void MPOnNativeAdClosed(string nativeAd)
	{
		PTAds.DebugLog("[Mopub] Native Ad closed.");
		OnNativeAdClosed(nativeAd);
	}

	public void MPOnCrossPromotionInitSuccess()
	{
		PTAds.DebugLog("[Mopub] Cross Promotion initialised.");
		m_initialisedCrossPromotion = true;
		m_initialisingCrossPromotion = false;
		OnInitSuccess(PTAds.AdType.CrossPromotion);
	}

	public void MPOnCrossPromotionLoaded()
	{
		PTAds.DebugLog("[Mopub] Cross Promotion loaded.");
	}

	public void MPOnCrossPromotionFailedToLoad(string error)
	{
		PTAds.DebugLog("[Mopub] Cross Promotion failed to load with error = " + error);
	}

	public void MPOnCrossPromotionDisplayed()
	{
		PTAds.DebugLog("[Mopub] Cross Promotion displayed.");
		OnCrossPromotionDisplayed();
	}

	public void MPOnCrossPromotionClosed()
	{
		PTAds.DebugLog("[Mopub] Cross Promotion closed.");
		OnCrossPromotionClosed();
	}

	public override void Initialise(string userID = null, Dictionary<string, string> config = null)
	{
		if (m_initialisingInterstitials && m_initialisingRewardedVideos && m_initialisingNativeAds && m_initialisingBannerAds)
		{
			return;
		}
		string text = "false";
		if (config.ContainsKey("mopub_use_coppa"))
		{
			text = config["mopub_use_coppa"];
		}
		bool result = false;
		if (text != null)
		{
			bool.TryParse(text, out result);
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		if (m_interfaceClass == null)
		{
			m_interfaceClass = new AndroidJavaClass("com.ptads.adproviders.mopub.PTAdProviderMopubNative");
		}
		if ((IsAdTypeSupported(PTAds.AdType.Interstitial) || IsAdTypeSupported(PTAds.AdType.InterstitialRestricted)) && !m_initialisedInterstitials && !m_initialisingInterstitials)
		{
			m_initialisingInterstitials = true;
			if (m_interfaceClass != null)
			{
				if (result)
				{
					m_interfaceClass.CallStatic("InitInterstitials", androidJavaObject, m_interstitialPhoneAndroid_COPPA, m_InterstitialTabletAndroid_COPPA);
				}
				else
				{
					m_interfaceClass.CallStatic("InitInterstitials", androidJavaObject, m_interstitialPhoneAndroid, m_InterstitialTabletAndroid);
				}
			}
		}
		if ((IsAdTypeSupported(PTAds.AdType.RewardedVideo) || IsAdTypeSupported(PTAds.AdType.RewardedVideoRestricted)) && !m_initialisedRewardedVideos && !m_initialisingRewardedVideos)
		{
			m_initialisingRewardedVideos = true;
			if (m_interfaceClass != null)
			{
				if (result)
				{
					m_interfaceClass.CallStatic("InitRewardedVideos", androidJavaObject, m_rewardedVideoAndroid_COPPA);
				}
				else
				{
					m_interfaceClass.CallStatic("InitRewardedVideos", androidJavaObject, m_rewardedVideoAndroid);
				}
			}
		}
		if (IsAdTypeSupported(PTAds.AdType.NativeAd) && !m_initialisedNativeAds && !m_initialisingNativeAds)
		{
			m_initialisingNativeAds = true;
			if (m_interfaceClass != null)
			{
				if (result)
				{
					m_interfaceClass.CallStatic("InitNativeAds", androidJavaObject, m_nativeAdPhone4AssetsAndroid_COPPA, m_nativeAdTablet4AssetsAndroid_COPPA, m_nativeAdPhone5AssetsAndroid_COPPA, m_nativeAdTablet5AssetsAndroid_COPPA);
				}
				else
				{
					m_interfaceClass.CallStatic("InitNativeAds", androidJavaObject, m_nativeAdPhone4AssetsAndroid, m_nativeAdTablet4AssetsAndroid, m_nativeAdPhone5AssetsAndroid, m_nativeAdTablet5AssetsAndroid);
				}
			}
		}
		if ((IsAdTypeSupported(PTAds.AdType.BannerAd) || IsAdTypeSupported(PTAds.AdType.BannerAdRestricted)) && !m_initialisedBannerAds && !m_initialisingBannerAds)
		{
			m_initialisingBannerAds = true;
			if (m_interfaceClass != null)
			{
				if (result)
				{
					m_interfaceClass.CallStatic("InitBannerAd", androidJavaObject, m_bannerAdSmallPhoneAndroid_COPPA, m_bannerAdSmallTabletAndroid_COPPA, m_bannerAdLargePhoneAndroid_COPPA, m_bannerAdLargeTabletAndroid_COPPA);
				}
				else
				{
					m_interfaceClass.CallStatic("InitBannerAd", androidJavaObject, m_bannerAdSmallPhoneAndroid, m_bannerAdSmallTabletAndroid, m_bannerAdLargePhoneAndroid, m_bannerAdLargeTabletAndroid);
				}
			}
		}
		if (!IsAdTypeSupported(PTAds.AdType.CrossPromotion) || m_initialisedCrossPromotion || m_initialisingCrossPromotion)
		{
			return;
		}
		m_initialisingCrossPromotion = true;
		if (m_interfaceClass != null)
		{
			if (result)
			{
				m_interfaceClass.CallStatic("InitCrossPromotion", androidJavaObject, m_crossPromotionPhoneAndroid_COPPA, m_crossPromotionTabletAndroid_COPPA);
			}
			else
			{
				m_interfaceClass.CallStatic("InitCrossPromotion", androidJavaObject, m_crossPromotionPhoneAndroid, m_crossPromotionTabletAndroid);
			}
		}
	}

	public override void LoadInterstitial()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("LoadInterstitial");
		}
	}

	public override bool ShowInterstitial()
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("ShowInterstitial", new object[0]);
		}
		return false;
	}

	public override bool IsInterstitialAvailable()
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("IsInterstitialAvailable", new object[0]);
		}
		return false;
	}

	public override void LoadRewardedVideo()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("LoadRewardedVideo");
		}
	}

	public override void ShowRewardedVideo()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("ShowRewardedVideo");
		}
	}

	public override bool IsRewardedVideoAvailable()
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("IsRewardedVideoAvailable", new object[0]);
		}
		return false;
	}

	public override void LoadNativeAd(bool load4AssetsAd = false, bool load5AssetsAd = true)
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("LoadNativeAd", load4AssetsAd, load5AssetsAd);
		}
	}

	public override void ShowNativeAdWith4Assets(string nativeAdMetaData = null)
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("ShowNativeAdWith4Assets", nativeAdMetaData);
		}
	}

	public override void ShowNativeAdWith5Assets(string nativeAdMetaData = null)
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("ShowNativeAdWith5Assets", nativeAdMetaData);
		}
	}

	public override void CloseNativeAdWith4Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("CloseNativeAdWith4Assets");
		}
	}

	public override void CloseNativeAdWith5Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("CloseNativeAdWith5Assets");
		}
	}

	public override void HideNativeAdWith4Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("HideNativeAdWith4Assets");
		}
	}

	public override void HideNativeAdWith5Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("HideNativeAdWith5Assets");
		}
	}

	public override void UnhideNativeAdWith4Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("UnhideNativeAdWith4Assets");
		}
	}

	public override void UnhideNativeAdWith5Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("UnhideNativeAdWith5Assets");
		}
	}

	public override void RefreshNativeAdWith4Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("RefreshNativeAdWith4Assets");
		}
	}

	public override void RefreshNativeAdWith5Assets()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("RefreshNativeAdWith5Assets");
		}
	}

	public override bool IsNativeAdWith4AssetsAvailable()
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("IsNativeAdWith4AssetsAvailable", new object[0]);
		}
		return false;
	}

	public override bool IsNativeAdWith5AssetsAvailable()
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("IsNativeAdWith5AssetsAvailable", new object[0]);
		}
		return false;
	}

	public override void LoadBannerAd(bool large = false)
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("LoadBannerAd", large);
		}
	}

	public override bool ShowBannerAd(bool large = false, bool top = true, int posOffsetY = 0)
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("ShowBannerAd", new object[3] { large, top, posOffsetY });
		}
		return false;
	}

	public override bool IsBannerAdAvailable(bool large = false)
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("IsBannerAdAvailable", new object[1] { large });
		}
		return false;
	}

	public override void CloseBannerAd(bool large = false)
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("CloseBannerAd", large);
		}
	}

	public override void LoadCrossPromotion()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("LoadCrossPromotion");
		}
	}

	public override void ShowCrossPromotion()
	{
		if (m_interfaceClass != null)
		{
			m_interfaceClass.CallStatic("ShowCrossPromotion");
		}
	}

	public override bool IsCrossPromotionAvailable()
	{
		if (m_interfaceClass != null)
		{
			return m_interfaceClass.CallStatic<bool>("IsCrossPromotionAvailable", new object[0]);
		}
		return false;
	}
}
