public class HLBuildConfiguration
{
	public enum Build
	{
		Development = 1,
		QA = 2,
		Distribution = 4,
		Review = 8
	}

	public enum Android
	{
		Google = 1,
		AmazonKindle = 2,
		AmazonPhone = 4,
		AmazonUnderground = 8
	}

	public enum PlatformType
	{
		Mobile = 1,
		TV = 2
	}

	public static Build DefaultBuild = Build.Development;

	public static Android DefaultAndroidPlatform = Android.Google;

	public static PlatformType DefaultPlatformType = PlatformType.Mobile;

	public static Build Current
	{
		get
		{
			return Build.Distribution;
		}
	}

	public static Android AndroidPlatform
	{
		get
		{
			return Android.Google;
		}
	}

	public static PlatformType GetPlatformType
	{
		get
		{
			return PlatformType.Mobile;
		}
	}
}
