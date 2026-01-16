using System.Collections.Generic;
using UnityEngine;

public class PTAdProviderIronsource : PTAdProvider
{
	[Header("Non COPPA")]
	[SerializeField]
	private string m_appKeyIOS = string.Empty;

	[SerializeField]
	private string m_appKeyAndroid = string.Empty;

	[Header("COPPA")]
	[SerializeField]
	private string m_appKeyIOS_COPPA = string.Empty;

	[SerializeField]
	private string m_appKeyAndroid_COPPA = string.Empty;

	private bool m_initialised;

	private void Awake()
	{
		GameObject gameObject = new GameObject("IronsourceEvents");
		gameObject.transform.parent = base.transform;
		gameObject.AddComponent(typeof(IronSourceEvents));
	}

	public override void Initialise(string userID = null, Dictionary<string, string> config = null)
	{
		if (!m_initialised)
		{
			string text = "false";
			if (config.ContainsKey("ironsource_use_coppa"))
			{
				text = config["ironsource_use_coppa"];
			}
			bool result = false;
			if (text != null)
			{
				bool.TryParse(text, out result);
			}
			string appKey = m_appKeyAndroid;
			if (result)
			{
				appKey = m_appKeyAndroid_COPPA;
			}
			string[] array = new string[3];
			if (IsAdTypeSupported(PTAds.AdType.Interstitial) || IsAdTypeSupported(PTAds.AdType.InterstitialRestricted))
			{
				array[0] = IronSourceAdUnits.INTERSTITIAL;
			}
			else
			{
				array[0] = " ";
			}
			if (IsAdTypeSupported(PTAds.AdType.RewardedVideo) || IsAdTypeSupported(PTAds.AdType.RewardedVideoRestricted))
			{
				array[1] = IronSourceAdUnits.REWARDED_VIDEO;
			}
			else
			{
				array[1] = " ";
			}
			if (IsAdTypeSupported(PTAds.AdType.Offerwall))
			{
				array[2] = IronSourceAdUnits.OFFERWALL;
			}
			else
			{
				array[2] = " ";
			}
			if (userID != null)
			{
				IronSource.Agent.setUserId(userID);
			}
			IronSource.Agent.init(appKey, array[0], array[1], array[2]);
			m_initialised = true;
			if (IsAdTypeSupported(PTAds.AdType.Interstitial) || IsAdTypeSupported(PTAds.AdType.InterstitialRestricted))
			{
				OnInitSuccess(PTAds.AdType.Interstitial);
			}
			if (IsAdTypeSupported(PTAds.AdType.RewardedVideo) || IsAdTypeSupported(PTAds.AdType.RewardedVideoRestricted))
			{
				OnInitSuccess(PTAds.AdType.RewardedVideo);
			}
			if (IsAdTypeSupported(PTAds.AdType.Offerwall))
			{
				OnInitSuccess(PTAds.AdType.Offerwall);
			}
		}
	}

	public override bool IsInitialised()
	{
		return m_initialised;
	}

	public override void AddCallbacks()
	{
		if (IsAdTypeSupported(PTAds.AdType.RewardedVideo))
		{
			IronSourceEvents.onRewardedVideoAdOpenedEvent += ISOnRewardedVideoOpened;
			IronSourceEvents.onRewardedVideoAdClosedEvent += ISOnRewardedVideoClosed;
			IronSourceEvents.onRewardedVideoAvailabilityChangedEvent += ISOnRewardedVideoAvailabilityChanged;
			IronSourceEvents.onRewardedVideoAdRewardedEvent += ISOnRewardedVideoReceivedReward;
		}
		if (IsAdTypeSupported(PTAds.AdType.Interstitial))
		{
		}
		if (!IsAdTypeSupported(PTAds.AdType.Offerwall))
		{
		}
	}

	public override void RemoveCallbacks()
	{
		if (IsAdTypeSupported(PTAds.AdType.RewardedVideo))
		{
			IronSourceEvents.onRewardedVideoAdOpenedEvent -= ISOnRewardedVideoOpened;
			IronSourceEvents.onRewardedVideoAdClosedEvent -= ISOnRewardedVideoClosed;
			IronSourceEvents.onRewardedVideoAvailabilityChangedEvent -= ISOnRewardedVideoAvailabilityChanged;
			IronSourceEvents.onRewardedVideoAdRewardedEvent -= ISOnRewardedVideoReceivedReward;
		}
		if (IsAdTypeSupported(PTAds.AdType.Interstitial))
		{
		}
		if (!IsAdTypeSupported(PTAds.AdType.Offerwall))
		{
		}
	}

	public override void LoadInterstitial()
	{
		IronSource.Agent.loadInterstitial();
	}

	public override bool ShowInterstitial()
	{
		IronSource.Agent.showInterstitial();
		return true;
	}

	public override bool IsInterstitialAvailable()
	{
		return IronSource.Agent.isInterstitialReady();
	}

	public override void ShowRewardedVideo()
	{
		IronSource.Agent.showRewardedVideo();
	}

	public override bool IsRewardedVideoAvailable()
	{
		return IronSource.Agent.isRewardedVideoAvailable();
	}

	public override void OnApplicationPause(bool isPaused)
	{
		IronSource.Agent.onApplicationPause(isPaused);
	}

	private void ISOnRewardedVideoOpened()
	{
		PTAds.DebugLog("[IronSource] Rewarded video opened.");
		OnRewardedVideoDisplayed();
	}

	private void ISOnRewardedVideoClosed()
	{
		PTAds.DebugLog("[IronSource] Rewarded video closed");
		OnRewardedVideoClosed();
	}

	private void ISOnRewardedVideoAvailabilityChanged(bool available)
	{
		PTAds.DebugLog("[IronSource] Rewarded video changed availability, available = " + available);
	}

	private void ISOnRewardedVideoReceivedReward(IronSourcePlacement placement)
	{
		PTAds.DebugLog("[IronSource] Rewarded video received reward with placement name = " + placement.getPlacementName());
		OnRewardedVideoReceivedReward();
	}
}
