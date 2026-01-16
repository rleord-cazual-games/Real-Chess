using System.Collections.Generic;
using System.Text;
using HLPlugin;
using SonicDash;
using SonicDash.AgeRangeLimit;
using SonicDash.Analytics;
using SonicDash.UI;

namespace Hardlight
{
	public class Ads
	{
		public delegate void OnIncentivisedVideoCallback(bool success, string provider);

		private static OnIncentivisedVideoCallback m_incentivisedVideoCallback = null;

		private static bool m_playerPurchasedMade = false;

		private static bool s_reviveAdvertRequested = false;

		private static bool m_enabled = false;

		private static int m_interstitialViewCount = 0;

		private static int m_incentivisedViewCount = 0;

		private const int MaxNumStatus = 4;

		private static int RewardedStatusCount = 0;

		private static int RewardedStatusIndex = -1;

		private static string[] RewardedStatusList = new string[4];

		private static int InterstitialStatusCount = 0;

		private static int InterstitialStatusIndex = -1;

		private static string[] InterstitialStatusList = new string[4];

		public static bool IsPlayerPurchaseMade
		{
			get
			{
				if (Vendor.HasRealMoneyPurchaseBeenMadeThisSession)
				{
					m_playerPurchasedMade = true;
				}
				return m_playerPurchasedMade;
			}
			set
			{
				m_playerPurchasedMade = value;
			}
		}

		public static bool InterstitialsShowing
		{
			get
			{
				return PTInterstitialsManager.IsShowingAdvert();
			}
		}

		public static string RewardedStatus
		{
			get
			{
				if (RewardedStatusIndex >= 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Rewarded Ads [" + ((!IsRewardedReady()) ? "Not ready" : "Ready") + "]");
					for (int num = (RewardedStatusIndex + 1) % 4; num != RewardedStatusIndex; num = (num + 1) % 4)
					{
						if (RewardedStatusList[num] != null)
						{
							stringBuilder.AppendLine(RewardedStatusList[num]);
						}
					}
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		public static string InterstitialStatus
		{
			get
			{
				if (InterstitialStatusIndex >= 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Interstitial Ads");
					for (int num = (InterstitialStatusIndex + 1) % 4; num != InterstitialStatusIndex; num = (num + 1) % 4)
					{
						if (InterstitialStatusList[num] != null)
						{
							stringBuilder.AppendLine(InterstitialStatusList[num]);
						}
					}
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		public static void Initialise()
		{
			if (!m_enabled)
			{
				AddRewardedStatus("Ad Rewarded: Clear");
				AddInterstitialStatus("Ad Interstitial: Clear");
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.InterstitialAdverts))
				{
					dictionary.Add("banner_ad", "restricted");
					dictionary.Add("interstitial", "restricted");
					dictionary.Add("cross_promotion", "restricted");
					dictionary.Add("mopub_use_coppa", "true");
				}
				else
				{
					dictionary.Add("banner_ad", "not_restricted");
					dictionary.Add("interstitial", "not_restricted");
					dictionary.Add("cross_promotion", "not_restricted");
					dictionary.Add("mopub_use_coppa", "false");
				}
				if (MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.RewardedAdverts))
				{
					dictionary.Add("rewarded_video", "restricted");
					dictionary.Add("ironsource_use_coppa", "true");
				}
				else
				{
					dictionary.Add("rewarded_video", "not_restricted");
					dictionary.Add("ironsource_use_coppa", "false");
				}
				string deviceAdId = HLPlugin.Utils.GetDeviceAdId();
				dictionary.Add("user_id", deviceAdId);
				if (IsPlayerPurchaseMade)
				{
					dictionary["interstitial"] = "off";
					dictionary["banner_ad"] = "off";
				}
				PTAdsCallbacks.onRewardedVideoReceivedRewardEvent += OnRewardedVideoReceivedReward;
				PTAdsCallbacks.onAdDisplayedEvent += OnAdDisplayed;
				PTAdsCallbacks.onAdClosedEvent += OnAdClosed;
				PTAds.Initialise(dictionary);
				m_enabled = true;
			}
		}

		public static void ShowInterstitial()
		{
			if (!IsPlayerPurchaseMade)
			{
				PTInterstitialsManager.ShowInterstitial();
			}
		}

		public static void LoadInterstitial()
		{
			if (SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.Ads) && !IsPlayerPurchaseMade)
			{
				PTInterstitialsManager.LoadInterstitial();
			}
		}

		public static void ShowRewarded(OnIncentivisedVideoCallback callback)
		{
			m_incentivisedVideoCallback = callback;
			PTRewardedVideosManager.ShowVideo();
		}

		public static void RequestRewardedVideo()
		{
			PTRewardedVideosManager.LoadVideo();
		}

		public static bool IsRewardedReady()
		{
			return PTRewardedVideosManager.IsVideoAvailable();
		}

		public static void DisplayBanner(bool top, bool isLarge)
		{
			if (!IsPlayerPurchaseMade)
			{
				PTBannerAdManager.ShowBannerAd(isLarge, false, top);
			}
		}

		public static void CloseBanner(bool isLarge)
		{
			if (!IsPlayerPurchaseMade)
			{
				PTBannerAdManager.CloseBannerAd(isLarge);
			}
		}

		public static void ShowCrossPromotion()
		{
			PTCrossPromotionManager.ShowCrossPromotion();
		}

		public static void SetReviveAdRequested(bool isReviveAdvertUsed)
		{
			s_reviveAdvertRequested = isReviveAdvertUsed;
		}

		private static void OnAdDisplayed(PTAds.SDKNetwork network, PTAds.AdType advertType)
		{
			string text = network.ToString();
			switch (advertType)
			{
			case PTAds.AdType.RewardedVideo:
			case PTAds.AdType.RewardedVideoRestricted:
			{
				AddRewardedStatus(text + " - active");
				string text2 = ((!s_reviveAdvertRequested) ? ((MenuPageIdentifier)MenuSystem.Instance.CurrentPageID/*cast due to .constrained prefix*/).ToString() : "revive");
				TrackingEvent.Send("af_content_view", new Dictionary<string, string>
				{
					{
						"adProvider",
						text.ToLowerInvariant()
					},
					{ "adType", "incent" },
					{
						"adLocation",
						text2.ToLowerInvariant()
					},
					{
						"sessionViewCount",
						m_incentivisedViewCount.ToString()
					},
					{ "adInitialize", "true" }
				});
				break;
			}
			case PTAds.AdType.Interstitial:
			case PTAds.AdType.InterstitialRestricted:
				AddInterstitialStatus(text + " - active");
				TrackingEvent.Send("af_content_view", new Dictionary<string, string>
				{
					{
						"adProvider",
						text.ToLowerInvariant()
					},
					{ "adType", "interstitial" },
					{
						"adLocation",
						((MenuPageIdentifier)MenuSystem.Instance.CurrentPageID/*cast due to .constrained prefix*/).ToString().ToLowerInvariant()
					},
					{
						"sessionViewCount",
						m_interstitialViewCount.ToString()
					},
					{ "adInitialize", "true" }
				});
				s_reviveAdvertRequested = false;
				break;
			}
		}

		public static void OnAdClosed(PTAds.SDKNetwork network, PTAds.AdType advertType)
		{
			string text = network.ToString();
			if (advertType == PTAds.AdType.Interstitial || advertType == PTAds.AdType.InterstitialRestricted)
			{
				AddInterstitialStatus(text + " - Inactive");
				m_interstitialViewCount++;
				TrackingEvent.Send("af_content_view", new Dictionary<string, string>
				{
					{
						"adProvider",
						text.ToLowerInvariant()
					},
					{ "adType", "interstitial" },
					{
						"adLocation",
						((MenuPageIdentifier)MenuSystem.Instance.CurrentPageID/*cast due to .constrained prefix*/).ToString().ToLowerInvariant()
					},
					{
						"sessionViewCount",
						m_interstitialViewCount.ToString()
					},
					{ "af_success", "true" }
				});
				Telemetry.A21_AdShown(text.ToLowerInvariant(), false, false);
				s_reviveAdvertRequested = false;
			}
		}

		public static void OnRewardedVideoReceivedReward(PTAds.SDKNetwork network, PTAds.AdType advertType, bool success, string rewardID = null)
		{
			string text = network.ToString();
			if (m_incentivisedVideoCallback != null)
			{
				m_incentivisedVideoCallback(success, text);
				m_incentivisedVideoCallback = null;
				AddRewardedStatus(text + " - Inactive");
				m_incentivisedViewCount++;
				string text2 = ((!s_reviveAdvertRequested) ? ((MenuPageIdentifier)MenuSystem.Instance.CurrentPageID/*cast due to .constrained prefix*/).ToString() : "revive");
				TrackingEvent.Send("af_content_view", new Dictionary<string, string>
				{
					{
						"adProvider",
						text.ToLowerInvariant()
					},
					{ "adType", "incent" },
					{
						"adLocation",
						text2.ToLowerInvariant()
					},
					{
						"sessionViewCount",
						m_incentivisedViewCount.ToString()
					},
					{
						"af_success",
						(!success) ? "false" : "true"
					}
				});
				Telemetry.A21_AdShown(text.ToLowerInvariant(), true, !success);
			}
			s_reviveAdvertRequested = false;
		}

		private static void AddRewardedStatus(string status)
		{
			RewardedStatusCount++;
			RewardedStatusIndex = (RewardedStatusIndex + 1) % 4;
			RewardedStatusList[RewardedStatusIndex] = string.Format("{0} - {1}", RewardedStatusCount, status);
		}

		private static void AddInterstitialStatus(string status)
		{
			InterstitialStatusCount++;
			InterstitialStatusIndex = (InterstitialStatusIndex + 1) % 4;
			InterstitialStatusList[InterstitialStatusIndex] = string.Format("{0} - {1}", InterstitialStatusCount, status);
		}
	}
}
