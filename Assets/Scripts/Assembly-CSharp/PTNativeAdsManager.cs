using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PTNativeAdsManager
{
	private enum NativeAdStatus
	{
		Closed = 0,
		Showing = 1,
		Hidden = 2
	}

	private PTAds m_ptads;

	private PTAdProvider m_adProvider;

	private bool m_initialised;

	private bool m_autoCacheNativeAds;

	private float m_refreshRate;

	private NativeAdStatus m_nativeAd4AssetsStatus;

	private NativeAdStatus m_nativeAd5AssetsStatus;

	private IEnumerator m_coroutineRefreshNativeAd;

	private static PTNativeAdsManager s_instance;

	public PTNativeAdsManager(PTAds ads)
	{
		m_ptads = ads;
		s_instance = this;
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
		if (config.ContainsKey("native_ads"))
		{
			text = config["native_ads"];
		}
		if (text == "off")
		{
			RemoveCallbacks();
			m_adProvider = null;
			m_initialised = false;
		}
		else if (!m_initialised)
		{
			m_adProvider = PTAds.GetAdProvider(PTAds.AdType.NativeAd);
			if (m_adProvider != null)
			{
				PTAdsSettings settings = PTAds.Settings;
				m_autoCacheNativeAds = settings.IsAutoCached(PTAds.AdType.NativeAd);
				m_refreshRate = settings.GetNativeAdRefreshRate();
				AddCallbacks();
				m_adProvider.Initialise(userID, config);
			}
		}
	}

	public static void LoadNativeAds()
	{
		LoadNativeAd(true, true);
	}

	public static void LoadNativeAdWith4Assets()
	{
		LoadNativeAd(true, false);
	}

	public static void LoadNativeAdWith5Assets()
	{
		LoadNativeAd(false, true);
	}

	private static void LoadNativeAd(bool load4AssetsAd, bool load5AssetsAd)
	{
		if (!PTAds.IsShowingAdvert() && IsInitialised())
		{
			s_instance.m_adProvider.LoadNativeAd(load4AssetsAd, load5AssetsAd);
		}
	}

	public static void ShowAdWith4Assets(string nativeAdMetaData)
	{
		if (s_instance.m_nativeAd4AssetsStatus == NativeAdStatus.Showing)
		{
			PTAds.DebugLog("[PTNativeAdsManager] You must close currently shown native ad before showing another one.");
		}
		else if (IsInitialised())
		{
			s_instance.m_adProvider.ShowNativeAdWith4Assets(nativeAdMetaData);
			s_instance.m_nativeAd4AssetsStatus = NativeAdStatus.Showing;
		}
	}

	public static void ShowAdWith5Assets(string nativeAdMetaData)
	{
		if (s_instance.m_nativeAd5AssetsStatus == NativeAdStatus.Showing)
		{
			PTAds.DebugLog("[PTNativeAdsManager] You must close currently shown native ad before showing another one.");
		}
		else if (IsInitialised())
		{
			s_instance.m_adProvider.ShowNativeAdWith5Assets(nativeAdMetaData);
			s_instance.m_nativeAd5AssetsStatus = NativeAdStatus.Showing;
		}
	}

	public static void CloseAdWith4Assets()
	{
		if (IsInitialised())
		{
			s_instance.m_adProvider.CloseNativeAdWith4Assets();
		}
	}

	public static void CloseAdWith5Assets()
	{
		if (IsInitialised())
		{
			s_instance.m_adProvider.CloseNativeAdWith5Assets();
		}
	}

	public static void HideNativeAd()
	{
		if (IsInitialised())
		{
			if (s_instance.m_nativeAd4AssetsStatus == NativeAdStatus.Showing)
			{
				s_instance.m_adProvider.HideNativeAdWith4Assets();
				s_instance.m_nativeAd4AssetsStatus = NativeAdStatus.Hidden;
			}
			else if (s_instance.m_nativeAd5AssetsStatus == NativeAdStatus.Showing)
			{
				s_instance.m_adProvider.HideNativeAdWith5Assets();
				s_instance.m_nativeAd5AssetsStatus = NativeAdStatus.Hidden;
			}
		}
	}

	public static void UnhideNativeAd()
	{
		if (IsInitialised())
		{
			if (s_instance.m_nativeAd4AssetsStatus == NativeAdStatus.Hidden)
			{
				s_instance.m_adProvider.UnhideNativeAdWith4Assets();
				s_instance.m_nativeAd4AssetsStatus = NativeAdStatus.Showing;
			}
			else if (s_instance.m_nativeAd5AssetsStatus == NativeAdStatus.Hidden)
			{
				s_instance.m_adProvider.UnhideNativeAdWith5Assets();
				s_instance.m_nativeAd5AssetsStatus = NativeAdStatus.Showing;
			}
		}
	}

	public static bool IsAdWith4AssetsAvailable()
	{
		return IsInitialised() && s_instance.m_adProvider.IsNativeAdWith4AssetsAvailable();
	}

	public static bool IsAdWith5AssetsAvailable()
	{
		return IsInitialised() && s_instance.m_adProvider.IsNativeAdWith5AssetsAvailable();
	}

	public static bool IsInitialised()
	{
		return s_instance.m_adProvider != null && s_instance.m_adProvider.IsAdTypeInitialised(PTAds.AdType.NativeAd);
	}

	public static bool IsNativeAdClosed()
	{
		return s_instance.m_nativeAd4AssetsStatus == NativeAdStatus.Closed && s_instance.m_nativeAd5AssetsStatus == NativeAdStatus.Closed;
	}

	private void AddCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent += OnInitSuccess;
			m_adProvider.onNativeAdDisplayedEvent += OnNativeAdDisplayed;
			m_adProvider.onNativeAdClosedEvent += OnNativeAdClosed;
		}
	}

	private void RemoveCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent -= OnInitSuccess;
			m_adProvider.onNativeAdDisplayedEvent -= OnNativeAdDisplayed;
			m_adProvider.onNativeAdClosedEvent -= OnNativeAdClosed;
		}
	}

	private IEnumerator RefreshNativeAdWith4Assets()
	{
		yield return new WaitForSeconds(m_refreshRate);
		while (m_nativeAd4AssetsStatus == NativeAdStatus.Hidden)
		{
			yield return null;
		}
		if (m_nativeAd4AssetsStatus != NativeAdStatus.Closed)
		{
			m_adProvider.RefreshNativeAdWith4Assets();
		}
	}

	private IEnumerator RefreshNativeAdWith5Assets()
	{
		yield return new WaitForSeconds(m_refreshRate);
		while (m_nativeAd5AssetsStatus == NativeAdStatus.Hidden)
		{
			yield return null;
		}
		if (m_nativeAd5AssetsStatus != NativeAdStatus.Closed)
		{
			m_adProvider.RefreshNativeAdWith5Assets();
		}
	}

	private void OnInitSuccess(PTAds.AdType advertType)
	{
		m_initialised = true;
		if (advertType == PTAds.AdType.NativeAd && m_autoCacheNativeAds)
		{
			LoadNativeAds();
		}
	}

	private void OnNativeAdDisplayed(string nativeAd)
	{
		if (m_coroutineRefreshNativeAd != null)
		{
			m_ptads.StopCoroutine(m_coroutineRefreshNativeAd);
		}
		if (nativeAd == "4assets")
		{
			m_coroutineRefreshNativeAd = RefreshNativeAdWith4Assets();
		}
		else if (nativeAd == "5assets")
		{
			m_coroutineRefreshNativeAd = RefreshNativeAdWith5Assets();
		}
		m_ptads.StartCoroutine(m_coroutineRefreshNativeAd);
		m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.NativeAd);
	}

	private void OnNativeAdClosed(string nativeAd)
	{
		if (m_coroutineRefreshNativeAd != null)
		{
			m_ptads.StopCoroutine(m_coroutineRefreshNativeAd);
		}
		if (nativeAd == "4assets")
		{
			if (m_autoCacheNativeAds)
			{
				LoadNativeAdWith4Assets();
			}
			m_nativeAd4AssetsStatus = NativeAdStatus.Closed;
		}
		else if (nativeAd == "5assets")
		{
			if (m_autoCacheNativeAds)
			{
				LoadNativeAdWith5Assets();
			}
			m_nativeAd5AssetsStatus = NativeAdStatus.Closed;
		}
		m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.NativeAd);
	}
}
