using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class PTAdProvider : MonoBehaviour
{
	[SerializeField]
	protected PTAds.SDKNetwork m_networkSDK;

	protected List<PTAds.AdType> m_supportedAdTypes = new List<PTAds.AdType>();

	private event Action<PTAds.AdType> m_onInitSuccess;

	private event Action m_onBannerAdSmallDisplayed;

	private event Action m_onBannerAdLargeDisplayed;

	private event Action m_onBannerAdSmallClosed;

	private event Action m_onBannerAdLargeClosed;

	private event Action m_onInterstitialDisplayed;

	private event Action m_onInterstitialClosed;

	private event Action m_onRewardedVideoDisplayed;

	private event Action m_onRewardedVideoClosed;

	private event Action m_onRewardedVideoReceivedReward;

	private event Action m_onOfferwallDisplayed;

	private event Action m_onOfferwallClosed;

	private event Action<int> m_onOfferwallReceivedReward;

	private event Action m_onCrossPromotionDisplayed;

	private event Action m_onCrossPromotionClosed;

	private event Action m_onMoreGamesDisplayed;

	private event Action m_onMoreGamesClosed;

	private event Action<string> m_onNativeAdDisplayed;

	private event Action<string> m_onNativeAdClosed;

	public event Action<PTAds.AdType> onInitSuccessEvent
	{
		add
		{
			if (this.m_onInitSuccess == null || !this.m_onInitSuccess.GetInvocationList().Contains(value))
			{
				m_onInitSuccess += value;
			}
		}
		remove
		{
			if (this.m_onInitSuccess.GetInvocationList().Contains(value))
			{
				m_onInitSuccess -= value;
			}
		}
	}

	public event Action onRewardedVideoDisplayedEvent
	{
		add
		{
			if (this.m_onRewardedVideoDisplayed == null || !this.m_onRewardedVideoDisplayed.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onRewardedVideoDisplayed.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoDisplayed -= value;
			}
		}
	}

	public event Action onRewardedVideoClosedEvent
	{
		add
		{
			if (this.m_onRewardedVideoClosed == null || !this.m_onRewardedVideoClosed.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoClosed += value;
			}
		}
		remove
		{
			if (this.m_onRewardedVideoClosed.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoClosed -= value;
			}
		}
	}

	public event Action onRewardedVideoReceivedRewardEvent
	{
		add
		{
			if (this.m_onRewardedVideoReceivedReward == null || !this.m_onRewardedVideoReceivedReward.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoReceivedReward += value;
			}
		}
		remove
		{
			if (this.m_onRewardedVideoReceivedReward.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoReceivedReward -= value;
			}
		}
	}

	public event Action onInterstitialDisplayedEvent
	{
		add
		{
			if (this.m_onInterstitialDisplayed == null || !this.m_onInterstitialDisplayed.GetInvocationList().Contains(value))
			{
				m_onInterstitialDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onInterstitialDisplayed.GetInvocationList().Contains(value))
			{
				m_onInterstitialDisplayed -= value;
			}
		}
	}

	public event Action onInterstitialClosedEvent
	{
		add
		{
			if (this.m_onInterstitialClosed == null || !this.m_onInterstitialClosed.GetInvocationList().Contains(value))
			{
				m_onInterstitialClosed += value;
			}
		}
		remove
		{
			if (this.m_onInterstitialClosed.GetInvocationList().Contains(value))
			{
				m_onInterstitialClosed -= value;
			}
		}
	}

	public event Action onOfferwallDisplayedEvent
	{
		add
		{
			if (this.m_onOfferwallDisplayed == null || !this.m_onOfferwallDisplayed.GetInvocationList().Contains(value))
			{
				m_onOfferwallDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onOfferwallDisplayed.GetInvocationList().Contains(value))
			{
				m_onOfferwallDisplayed -= value;
			}
		}
	}

	public event Action onOfferwallClosedEvent
	{
		add
		{
			if (this.m_onOfferwallClosed == null || !this.m_onOfferwallClosed.GetInvocationList().Contains(value))
			{
				m_onOfferwallClosed += value;
			}
		}
		remove
		{
			if (this.m_onOfferwallClosed.GetInvocationList().Contains(value))
			{
				m_onOfferwallClosed -= value;
			}
		}
	}

	public event Action<int> onOfferwallReceivedRewardEvent
	{
		add
		{
			if (this.m_onOfferwallReceivedReward == null || !this.m_onOfferwallReceivedReward.GetInvocationList().Contains(value))
			{
				m_onOfferwallReceivedReward += value;
			}
		}
		remove
		{
			if (this.m_onOfferwallReceivedReward.GetInvocationList().Contains(value))
			{
				m_onOfferwallReceivedReward -= value;
			}
		}
	}

	public event Action onBannerAdSmallDisplayedEvent
	{
		add
		{
			if (this.m_onBannerAdSmallDisplayed == null || !this.m_onBannerAdSmallDisplayed.GetInvocationList().Contains(value))
			{
				m_onBannerAdSmallDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onBannerAdSmallDisplayed.GetInvocationList().Contains(value))
			{
				m_onBannerAdSmallDisplayed -= value;
			}
		}
	}

	public event Action onBannerAdLargeDisplayedEvent
	{
		add
		{
			if (this.m_onBannerAdLargeDisplayed == null || !this.m_onBannerAdLargeDisplayed.GetInvocationList().Contains(value))
			{
				m_onBannerAdLargeDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onBannerAdLargeDisplayed.GetInvocationList().Contains(value))
			{
				m_onBannerAdLargeDisplayed -= value;
			}
		}
	}

	public event Action onBannerAdSmallClosedEvent
	{
		add
		{
			if (this.m_onBannerAdSmallClosed == null || !this.m_onBannerAdSmallClosed.GetInvocationList().Contains(value))
			{
				m_onBannerAdSmallClosed += value;
			}
		}
		remove
		{
			if (this.m_onBannerAdSmallClosed.GetInvocationList().Contains(value))
			{
				m_onBannerAdSmallClosed -= value;
			}
		}
	}

	public event Action onBannerAdLargeClosedEvent
	{
		add
		{
			if (this.m_onBannerAdLargeClosed == null || !this.m_onBannerAdLargeClosed.GetInvocationList().Contains(value))
			{
				m_onBannerAdLargeClosed += value;
			}
		}
		remove
		{
			if (this.m_onBannerAdLargeClosed.GetInvocationList().Contains(value))
			{
				m_onBannerAdLargeClosed -= value;
			}
		}
	}

	public event Action onCrossPromotionDisplayedEvent
	{
		add
		{
			if (this.m_onCrossPromotionDisplayed == null || !this.m_onCrossPromotionDisplayed.GetInvocationList().Contains(value))
			{
				m_onCrossPromotionDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onCrossPromotionDisplayed.GetInvocationList().Contains(value))
			{
				m_onCrossPromotionDisplayed -= value;
			}
		}
	}

	public event Action onCrossPromotionClosedEvent
	{
		add
		{
			if (this.m_onCrossPromotionClosed == null || !this.m_onCrossPromotionClosed.GetInvocationList().Contains(value))
			{
				m_onCrossPromotionClosed += value;
			}
		}
		remove
		{
			if (this.m_onCrossPromotionClosed.GetInvocationList().Contains(value))
			{
				m_onCrossPromotionClosed -= value;
			}
		}
	}

	public event Action onMoreGamesDisplayedEvent
	{
		add
		{
			if (this.m_onMoreGamesDisplayed == null || !this.m_onMoreGamesDisplayed.GetInvocationList().Contains(value))
			{
				m_onMoreGamesDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onMoreGamesDisplayed.GetInvocationList().Contains(value))
			{
				m_onMoreGamesDisplayed -= value;
			}
		}
	}

	public event Action onMoreGamesClosedEvent
	{
		add
		{
			if (this.m_onMoreGamesClosed == null || !this.m_onMoreGamesClosed.GetInvocationList().Contains(value))
			{
				m_onMoreGamesClosed += value;
			}
		}
		remove
		{
			if (this.m_onMoreGamesClosed.GetInvocationList().Contains(value))
			{
				m_onMoreGamesClosed -= value;
			}
		}
	}

	public event Action<string> onNativeAdDisplayedEvent
	{
		add
		{
			if (this.m_onNativeAdDisplayed == null || !this.m_onNativeAdDisplayed.GetInvocationList().Contains(value))
			{
				m_onNativeAdDisplayed += value;
			}
		}
		remove
		{
			if (this.m_onNativeAdDisplayed.GetInvocationList().Contains(value))
			{
				m_onNativeAdDisplayed -= value;
			}
		}
	}

	public event Action<string> onNativeAdClosedEvent
	{
		add
		{
			if (this.m_onNativeAdClosed == null || !this.m_onNativeAdClosed.GetInvocationList().Contains(value))
			{
				m_onNativeAdClosed += value;
			}
		}
		remove
		{
			if (this.m_onNativeAdClosed.GetInvocationList().Contains(value))
			{
				m_onNativeAdClosed -= value;
			}
		}
	}

	public virtual void Initialise(string userID = null, Dictionary<string, string> config = null)
	{
	}

	public virtual bool IsInitialised()
	{
		return false;
	}

	public virtual bool IsAdTypeInitialised(PTAds.AdType advertType)
	{
		return IsInitialised();
	}

	public virtual void AddCallbacks()
	{
	}

	public virtual void RemoveCallbacks()
	{
	}

	public virtual void LoadBannerAd(bool large = false)
	{
	}

	public virtual bool ShowBannerAd(bool large = false, bool top = true, int posOffsetY = 0)
	{
		return false;
	}

	public virtual bool IsBannerAdAvailable(bool large = false)
	{
		return false;
	}

	public virtual void CloseBannerAd(bool large = false)
	{
	}

	public virtual void LoadInterstitial()
	{
	}

	public virtual bool ShowInterstitial()
	{
		return false;
	}

	public virtual bool IsInterstitialAvailable()
	{
		return false;
	}

	public virtual void LoadRewardedVideo()
	{
	}

	public virtual void ShowRewardedVideo()
	{
	}

	public virtual bool IsRewardedVideoAvailable()
	{
		return false;
	}

	public virtual void LoadCrossPromotion()
	{
	}

	public virtual void ShowCrossPromotion()
	{
	}

	public virtual bool IsCrossPromotionAvailable()
	{
		return false;
	}

	public virtual void LoadMoreGames()
	{
	}

	public virtual void ShowMoreGames()
	{
	}

	public virtual bool IsMoreGamesAvailable()
	{
		return false;
	}

	public virtual void LoadOfferwall()
	{
	}

	public virtual void ShowOfferwall()
	{
	}

	public virtual bool IsOfferwallAvailable()
	{
		return false;
	}

	public virtual void LoadNativeAd(bool load4AssetsAd = false, bool load5AssetsAd = true)
	{
	}

	public virtual void ShowNativeAdWith4Assets(string nativeAdMetaData = null)
	{
	}

	public virtual void ShowNativeAdWith5Assets(string nativeAdMetaData = null)
	{
	}

	public virtual void CloseNativeAdWith4Assets()
	{
	}

	public virtual void CloseNativeAdWith5Assets()
	{
	}

	public virtual void HideNativeAdWith4Assets()
	{
	}

	public virtual void HideNativeAdWith5Assets()
	{
	}

	public virtual void UnhideNativeAdWith4Assets()
	{
	}

	public virtual void UnhideNativeAdWith5Assets()
	{
	}

	public virtual void RefreshNativeAdWith4Assets()
	{
	}

	public virtual void RefreshNativeAdWith5Assets()
	{
	}

	public virtual bool IsNativeAdWith4AssetsAvailable()
	{
		return false;
	}

	public virtual bool IsNativeAdWith5AssetsAvailable()
	{
		return false;
	}

	public PTAds.SDKNetwork GetNetworkSDK()
	{
		return m_networkSDK;
	}

	public void AddSupportedAdType(PTAds.AdType adType)
	{
		m_supportedAdTypes.Add(adType);
	}

	public bool IsAdTypeSupported(PTAds.AdType adType)
	{
		for (int i = 0; i < m_supportedAdTypes.Count; i++)
		{
			if (m_supportedAdTypes[i] == adType)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void OnApplicationPause(bool isPaused)
	{
	}

	protected void OnInitSuccess(PTAds.AdType advertType)
	{
		if (this.m_onInitSuccess != null)
		{
			this.m_onInitSuccess(advertType);
		}
	}

	protected void OnRewardedVideoDisplayed()
	{
		if (this.m_onRewardedVideoDisplayed != null)
		{
			this.m_onRewardedVideoDisplayed();
		}
	}

	protected void OnRewardedVideoClosed()
	{
		if (this.m_onRewardedVideoClosed != null)
		{
			this.m_onRewardedVideoClosed();
		}
	}

	protected void OnRewardedVideoReceivedReward()
	{
		if (this.m_onRewardedVideoReceivedReward != null)
		{
			this.m_onRewardedVideoReceivedReward();
		}
	}

	protected void OnBannerAdSmallDisplayed()
	{
		if (this.m_onBannerAdSmallDisplayed != null)
		{
			this.m_onBannerAdSmallDisplayed();
		}
	}

	protected void OnBannerAdLargeDisplayed()
	{
		if (this.m_onBannerAdLargeDisplayed != null)
		{
			this.m_onBannerAdLargeDisplayed();
		}
	}

	protected void OnBannerAdSmallClosed()
	{
		if (this.m_onBannerAdSmallClosed != null)
		{
			this.m_onBannerAdSmallClosed();
		}
	}

	protected void OnBannerAdLargeClosed()
	{
		if (this.m_onBannerAdLargeClosed != null)
		{
			this.m_onBannerAdLargeClosed();
		}
	}

	protected void OnInterstitialDisplayed()
	{
		if (this.m_onInterstitialDisplayed != null)
		{
			this.m_onInterstitialDisplayed();
		}
	}

	protected void OnInterstitialClosed()
	{
		if (this.m_onInterstitialClosed != null)
		{
			this.m_onInterstitialClosed();
		}
	}

	protected void OnOfferwallDisplayed()
	{
		if (this.m_onOfferwallDisplayed != null)
		{
			this.m_onOfferwallDisplayed();
		}
	}

	protected void OnOfferwallClosed()
	{
		if (this.m_onOfferwallClosed != null)
		{
			this.m_onOfferwallClosed();
		}
	}

	protected void OnOfferwallReceivedReward(int reward)
	{
		if (this.m_onOfferwallReceivedReward != null)
		{
			this.m_onOfferwallReceivedReward(reward);
		}
	}

	protected void OnCrossPromotionDisplayed()
	{
		if (this.m_onCrossPromotionDisplayed != null)
		{
			this.m_onCrossPromotionDisplayed();
		}
	}

	protected void OnCrossPromotionClosed()
	{
		if (this.m_onCrossPromotionClosed != null)
		{
			this.m_onCrossPromotionClosed();
		}
	}

	protected void OnMoreGamesDisplayed()
	{
		if (this.m_onMoreGamesDisplayed != null)
		{
			this.m_onMoreGamesDisplayed();
		}
	}

	protected void OnMoreGamesClosed()
	{
		if (this.m_onMoreGamesClosed != null)
		{
			this.m_onMoreGamesClosed();
		}
	}

	protected void OnNativeAdDisplayed(string nativeAd)
	{
		if (this.m_onNativeAdDisplayed != null)
		{
			this.m_onNativeAdDisplayed(nativeAd);
		}
	}

	protected void OnNativeAdClosed(string nativeAd)
	{
		if (this.m_onNativeAdClosed != null)
		{
			this.m_onNativeAdClosed(nativeAd);
		}
	}
}
