using SonicDash.Analytics;
using SonicDash.FTUE;

namespace SonicDash.UI
{
	public class TargettedOfferInterstitialTriggerController : InterstitialTriggerController
	{
		protected override bool TryToDisplay_Derived()
		{
			if (!MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_Run_With_Second_Character))
			{
				return false;
			}
			TargettedOfferManager.Offer offer = MonoSingleton<TargettedOfferManager>.Instance.DetermineCurrentOffer();
			if (offer == null)
			{
				return false;
			}
			Telemetry.A28_TargettedOfferAction("Offer Shown", offer.ProductId, offer.isBlank);
			return !offer.isBlank;
		}

		protected override void Event_MenuSystemPageClosing(MenuPage thePage)
		{
			base.Event_MenuSystemPageClosing(thePage);
		}

		protected override void Event_MenuSystemPageOpened(MenuPage thePage)
		{
			base.Event_MenuSystemPageOpened(thePage);
		}
	}
}
