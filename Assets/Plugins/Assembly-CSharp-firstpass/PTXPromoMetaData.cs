public class PTXPromoMetaData
{
	public PTXPromoIconConfig launchButtonMeta;

	public PTXPromoAd[] allAds;

	public bool IsSystemEnabled { get; set; }

	public string PressToPlayString { get; set; }

	public PTXPromoMetaData()
	{
		IsSystemEnabled = false;
		launchButtonMeta = new PTXPromoIconConfig();
		allAds = null;
	}
}
