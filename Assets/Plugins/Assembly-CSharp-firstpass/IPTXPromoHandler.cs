public interface IPTXPromoHandler
{
	bool CanShowLaunchButton();

	void OnShowLaunchButton(PTXPromoAd ad, int impressionNumber);

	bool OnFullScreenViewRequestedFromLaunchButton(PTXPromoAd ad);

	void OnShowFullScreenView(PTXPromoAd ad);

	void OpenStorePage(PTXPromoAd ad);

	void OnCloseFullScreenView();
}
