using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PTRewardedVideosManager
{
	private const float CHECK_REWARD_WAIT_TIME = 4f;

	private string m_rewardID = string.Empty;

	private bool m_receivedReward;

	private PTAds m_ptads;

	private PTAdProvider m_adProvider;

	private bool m_autoCacheRewardedVideos;

	private bool m_restrictedAds;

	private bool m_firstTimeInit = true;

	private bool m_showingAd;

	private static PTRewardedVideosManager s_instance;

	public PTRewardedVideosManager(PTAds ads)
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

	public void Initialise(Dictionary<string, string> config = null, string userID = null)
	{
		string text = "off";
		if (config.ContainsKey("rewarded_video"))
		{
			text = config["rewarded_video"];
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
			m_autoCacheRewardedVideos = settings.IsAutoCached(PTAds.AdType.RewardedVideo);
			if (!m_firstTimeInit)
			{
				RemoveCallbacks();
			}
			if (!flag)
			{
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.RewardedVideo);
			}
			else
			{
				m_adProvider = PTAds.GetAdProvider(PTAds.AdType.RewardedVideoRestricted);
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

	public static void LoadVideo()
	{
		if (!PTAds.IsShowingAdvert() && IsInitialised())
		{
			s_instance.m_adProvider.LoadRewardedVideo();
		}
	}

	public static void ShowVideo()
	{
		if (!PTAds.IsShowingAdvert())
		{
			if (IsVideoAvailable())
			{
				s_instance.m_adProvider.ShowRewardedVideo();
			}
			else if (s_instance.m_autoCacheRewardedVideos)
			{
				LoadVideo();
			}
		}
	}

	public static bool IsVideoAvailable()
	{
		return IsInitialised() && s_instance.m_adProvider.IsRewardedVideoAvailable();
	}

	public static void SetVideoAdRewardID(string rewardID)
	{
		s_instance.m_rewardID = rewardID;
	}

	public static bool IsShowingAdvert()
	{
		return s_instance.m_showingAd;
	}

	public static bool IsInitialised()
	{
		return s_instance.m_adProvider != null && s_instance.m_adProvider.IsAdTypeInitialised(PTAds.AdType.RewardedVideo);
	}

	private void AddCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent += OnInitSuccess;
			m_adProvider.onRewardedVideoDisplayedEvent += OnVideoDisplayed;
			m_adProvider.onRewardedVideoClosedEvent += OnVideoClosed;
			m_adProvider.onRewardedVideoReceivedRewardEvent += OnReceivedReward;
		}
	}

	private void RemoveCallbacks()
	{
		if (m_adProvider != null)
		{
			m_adProvider.onInitSuccessEvent -= OnInitSuccess;
			m_adProvider.onRewardedVideoDisplayedEvent -= OnVideoDisplayed;
			m_adProvider.onRewardedVideoClosedEvent -= OnVideoClosed;
			m_adProvider.onRewardedVideoReceivedRewardEvent -= OnReceivedReward;
		}
	}

	private IEnumerator WaitForRewardToArrive()
	{
		float timerCount = 0f;
		while (!m_receivedReward && timerCount < 4f)
		{
			timerCount += Time.deltaTime;
			yield return null;
		}
		AwardReward();
	}

	private void AwardReward()
	{
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnRewardedVideoReceivedReward(m_adProvider.GetNetworkSDK(), PTAds.AdType.RewardedVideo, m_receivedReward, m_rewardID);
		}
		else
		{
			m_ptads.Callbacks.OnRewardedVideoReceivedReward(m_adProvider.GetNetworkSDK(), PTAds.AdType.RewardedVideoRestricted, m_receivedReward, m_rewardID);
		}
		m_rewardID = null;
	}

	public void OnInitSuccess(PTAds.AdType advertType)
	{
		if (advertType == PTAds.AdType.RewardedVideo && m_autoCacheRewardedVideos)
		{
			LoadVideo();
		}
	}

	public void OnVideoDisplayed()
	{
		m_showingAd = true;
		m_receivedReward = false;
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.RewardedVideo);
		}
		else
		{
			m_ptads.Callbacks.OnAdDisplayed(m_adProvider.GetNetworkSDK(), PTAds.AdType.RewardedVideoRestricted);
		}
	}

	public void OnVideoClosed()
	{
		m_showingAd = false;
		m_ptads.StartCoroutine(WaitForRewardToArrive());
		if (m_autoCacheRewardedVideos)
		{
			LoadVideo();
		}
		if (!m_restrictedAds)
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.RewardedVideo);
		}
		else
		{
			m_ptads.Callbacks.OnAdClosed(m_adProvider.GetNetworkSDK(), PTAds.AdType.RewardedVideoRestricted);
		}
	}

	public void OnReceivedReward()
	{
		m_receivedReward = true;
	}
}
