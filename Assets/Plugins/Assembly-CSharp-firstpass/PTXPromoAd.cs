public class PTXPromoAd
{
	public string Name { get; private set; }

	public PTXPromoTexture IconTexture { get; private set; }

	public PTXPromoTexture FullScreenTexture { get; private set; }

	public string StoreURL { get; private set; }

	public PTXPromoAd(string name, PTXPromoTexture icon, PTXPromoTexture fsview, string url)
	{
		Name = name;
		IconTexture = icon;
		FullScreenTexture = fsview;
		StoreURL = url;
	}
}
