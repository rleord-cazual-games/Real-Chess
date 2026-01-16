using Hardlight;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugShowAdHandler : MonoBehaviour
	{
		public enum AdType
		{
			Interstitial = 0,
			Rewarded = 1
		}

		public AdType m_adType;

		public void Click()
		{
			if (m_adType == AdType.Interstitial)
			{
				Ads.ShowInterstitial();
				return;
			}
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("RedStarRing");
			purchaseContext.PromptWhenShortOfFunds = true;
			purchaseContext.PurchaseIndex = 0;
			purchaseContext.Quantity = 100;
			purchaseContext.PayWithIncentivisedAd = true;
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, null);
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
