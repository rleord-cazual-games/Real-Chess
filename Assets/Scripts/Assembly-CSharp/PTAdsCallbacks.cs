using System;
using System.Linq;

public class PTAdsCallbacks
{
	private static event Action<PTAds.SDKNetwork, PTAds.AdType> m_onAdDisplayed;

	private static event Action<PTAds.SDKNetwork, PTAds.AdType> m_onAdClosed;

	private static event Action<PTAds.SDKNetwork, PTAds.AdType, bool, string> m_onRewardedVideoReceivedReward;

	private static event Action<PTAds.SDKNetwork, PTAds.AdType, int> m_onOfferwallReceivedReward;

	public static event Action<PTAds.SDKNetwork, PTAds.AdType> onAdDisplayedEvent
	{
		add
		{
			if (PTAdsCallbacks.m_onAdDisplayed == null || !PTAdsCallbacks.m_onAdDisplayed.GetInvocationList().Contains(value))
			{
				m_onAdDisplayed += value;
			}
		}
		remove
		{
			if (PTAdsCallbacks.m_onAdDisplayed.GetInvocationList().Contains(value))
			{
				m_onAdDisplayed -= value;
			}
		}
	}

	public static event Action<PTAds.SDKNetwork, PTAds.AdType> onAdClosedEvent
	{
		add
		{
			if (PTAdsCallbacks.m_onAdClosed == null || !PTAdsCallbacks.m_onAdClosed.GetInvocationList().Contains(value))
			{
				m_onAdClosed += value;
			}
		}
		remove
		{
			if (PTAdsCallbacks.m_onAdClosed.GetInvocationList().Contains(value))
			{
				m_onAdClosed -= value;
			}
		}
	}

	public static event Action<PTAds.SDKNetwork, PTAds.AdType, bool, string> onRewardedVideoReceivedRewardEvent
	{
		add
		{
			if (PTAdsCallbacks.m_onRewardedVideoReceivedReward == null || !PTAdsCallbacks.m_onRewardedVideoReceivedReward.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoReceivedReward += value;
			}
		}
		remove
		{
			if (PTAdsCallbacks.m_onRewardedVideoReceivedReward.GetInvocationList().Contains(value))
			{
				m_onRewardedVideoReceivedReward -= value;
			}
		}
	}

	public static event Action<PTAds.SDKNetwork, PTAds.AdType, int> onOfferwallReceivedRewardEvent
	{
		add
		{
			if (PTAdsCallbacks.m_onOfferwallReceivedReward == null || !PTAdsCallbacks.m_onOfferwallReceivedReward.GetInvocationList().Contains(value))
			{
				m_onOfferwallReceivedReward += value;
			}
		}
		remove
		{
			if (PTAdsCallbacks.m_onOfferwallReceivedReward.GetInvocationList().Contains(value))
			{
				m_onOfferwallReceivedReward -= value;
			}
		}
	}

	public void OnAdDisplayed(PTAds.SDKNetwork network, PTAds.AdType advertType)
	{
		if (PTAdsCallbacks.m_onAdDisplayed != null)
		{
			PTAdsCallbacks.m_onAdDisplayed(network, advertType);
		}
	}

	public void OnAdClosed(PTAds.SDKNetwork network, PTAds.AdType advertType)
	{
		if (PTAdsCallbacks.m_onAdClosed != null)
		{
			PTAdsCallbacks.m_onAdClosed(network, advertType);
		}
	}

	public void OnRewardedVideoReceivedReward(PTAds.SDKNetwork network, PTAds.AdType advertType, bool success, string rewardID = null)
	{
		if (PTAdsCallbacks.m_onRewardedVideoReceivedReward != null)
		{
			PTAdsCallbacks.m_onRewardedVideoReceivedReward(network, advertType, success, rewardID);
		}
	}

	public void OnOfferwallReceivedReward(PTAds.SDKNetwork network, int rewardAmount)
	{
		if (PTAdsCallbacks.m_onOfferwallReceivedReward != null)
		{
			PTAdsCallbacks.m_onOfferwallReceivedReward(network, PTAds.AdType.Offerwall, rewardAmount);
		}
	}
}
