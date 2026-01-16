using UnityEngine;

public class PTAdsSettings : MonoBehaviour
{
	[SerializeField]
	private PTAds.SDKNetwork m_bannerAdNetwork;

	[SerializeField]
	private PTAds.SDKNetwork m_bannerAdRestrictedNetwork;

	[SerializeField]
	private bool m_bannerAdAutoCache;

	[SerializeField]
	private PTAds.SDKNetwork m_interstitialNetwork;

	[SerializeField]
	private PTAds.SDKNetwork m_interstitialRestrictedNetwork;

	[SerializeField]
	private bool m_interstitialAutoCache;

	[SerializeField]
	private PTAds.SDKNetwork m_rewardedVideosNetwork;

	[SerializeField]
	private PTAds.SDKNetwork m_rewardedVideosRestrictedNetwork;

	[SerializeField]
	private bool m_rewardedVideosAutoCache;

	[SerializeField]
	private PTAds.SDKNetwork m_crossPromotionNetwork;

	[SerializeField]
	private bool m_crossPromotionAutoCache;

	[SerializeField]
	private PTAds.SDKNetwork m_moreGamesNetwork;

	[SerializeField]
	private bool m_moreGamesAutoCache;

	[SerializeField]
	private PTAds.SDKNetwork m_offerwallNetwork;

	[SerializeField]
	private bool m_offerwallAutoCache;

	[SerializeField]
	private PTAds.SDKNetwork m_nativeAdsNetwork;

	[SerializeField]
	private bool m_nativeAdsAutoCache;

	[SerializeField]
	private float m_nativeAdsRefreshRate = 30f;

	public bool IsAutoCached(PTAds.AdType advertType)
	{
		switch (advertType)
		{
		case PTAds.AdType.BannerAd:
		case PTAds.AdType.BannerAdRestricted:
			return m_bannerAdAutoCache;
		case PTAds.AdType.Interstitial:
		case PTAds.AdType.InterstitialRestricted:
			return m_interstitialAutoCache;
		case PTAds.AdType.RewardedVideo:
		case PTAds.AdType.RewardedVideoRestricted:
			return m_rewardedVideosAutoCache;
		case PTAds.AdType.CrossPromotion:
			return m_crossPromotionAutoCache;
		case PTAds.AdType.MoreGames:
			return m_moreGamesAutoCache;
		case PTAds.AdType.Offerwall:
			return m_offerwallAutoCache;
		case PTAds.AdType.NativeAd:
			return m_nativeAdsAutoCache;
		default:
			return false;
		}
	}

	public float GetNativeAdRefreshRate()
	{
		return m_nativeAdsRefreshRate;
	}

	public PTAds.SDKNetwork GetNetworkSDK(PTAds.AdType advertType)
	{
		switch (advertType)
		{
		case PTAds.AdType.BannerAd:
			return m_bannerAdNetwork;
		case PTAds.AdType.BannerAdRestricted:
			return m_bannerAdRestrictedNetwork;
		case PTAds.AdType.Interstitial:
			return m_interstitialNetwork;
		case PTAds.AdType.InterstitialRestricted:
			return m_interstitialRestrictedNetwork;
		case PTAds.AdType.RewardedVideo:
			return m_rewardedVideosNetwork;
		case PTAds.AdType.RewardedVideoRestricted:
			return m_rewardedVideosRestrictedNetwork;
		case PTAds.AdType.CrossPromotion:
			return m_crossPromotionNetwork;
		case PTAds.AdType.MoreGames:
			return m_moreGamesNetwork;
		case PTAds.AdType.Offerwall:
			return m_offerwallNetwork;
		case PTAds.AdType.NativeAd:
			return m_nativeAdsNetwork;
		default:
			return PTAds.SDKNetwork.None;
		}
	}
}
