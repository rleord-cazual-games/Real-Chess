public class PTAdsPaths
{
	public const string UNITY_ASSET_PATH = "Assets/PTAds";

	public const string SCRIPTS_PATH = "Assets/PTAds/Scripts";

	public static string GetAdProviderPath(PTAds.SDKNetwork providerNetwork)
	{
		return string.Format("{0}/AdProviders/{1}/PTAdProvider{2}.cs", "Assets/PTAds/Scripts", providerNetwork.ToString(), providerNetwork.ToString());
	}

	public static string GetAdProviderIOSPath(PTAds.SDKNetwork providerNetwork)
	{
		return string.Format("{0}/AdProviders/{1}/PTAdProvider{2}_iOS.cs", "Assets/PTAds/Scripts", providerNetwork.ToString(), providerNetwork.ToString());
	}

	public static string GetAdProviderAndroidPath(PTAds.SDKNetwork providerNetwork)
	{
		return string.Format("{0}/AdProviders/{1}/PTAdProvider{2}_Android.cs", "Assets/PTAds/Scripts", providerNetwork.ToString(), providerNetwork.ToString());
	}
}
