public class Version
{
	public enum VersionStatus
	{
		Equal = 0,
		Higher = 1,
		Lower = 2
	}

	public enum Components
	{
		None = 0,
		Major = 1,
		Minor = 2,
		Point = 3
	}

	public const string Number = "1.7.14";

	private const string LocalBuildId = "*Local*";

	public const string BundleIdentifier = "com.sega.sonicboomandroid";

	public const string BundleNumber = "1811822973";

	public const int PlayerStateDevelopmentVersion = 1;

	public const int PlayerStateVersionUninitialised = 0;

	public const int PlayerStateVersion = 8;

	public static VersionStatus CheckVersionNumbers(string versionToCheck, string expectedVersion, Components checkDepth)
	{
		string[] array = expectedVersion.Split('.');
		string[] array2 = versionToCheck.Split('.');
		int[] array3 = new int[3]
		{
			int.Parse(array[0]),
			int.Parse(array[1]),
			int.Parse(array[2])
		};
		int[] array4 = new int[3]
		{
			int.Parse(array2[0]),
			int.Parse(array2[1]),
			int.Parse(array2[2])
		};
		for (int i = 0; i < (int)checkDepth; i++)
		{
			if (array4[i] > array3[i])
			{
				return VersionStatus.Higher;
			}
			if (array4[i] < array3[i])
			{
				return VersionStatus.Lower;
			}
		}
		return VersionStatus.Equal;
	}

	public static bool IsVersionAtLeast(string versionToCheck)
	{
		return CheckVersionNumbers("1.7.14", versionToCheck, Components.Point) != VersionStatus.Lower;
	}

	public static Components CheckVersionUpdateType(string versionToCheck, string expectedVersion)
	{
		string[] array = expectedVersion.Split('.');
		string[] array2 = versionToCheck.Split('.');
		int[] array3 = new int[3]
		{
			int.Parse(array[0]),
			int.Parse(array[1]),
			int.Parse(array[2])
		};
		int[] array4 = new int[3]
		{
			int.Parse(array2[0]),
			int.Parse(array2[1]),
			int.Parse(array2[2])
		};
		if (array4[0] <= array3[0])
		{
			return Components.Major;
		}
		if (array4[1] <= array3[1])
		{
			return Components.Minor;
		}
		if (array4[2] <= array3[2])
		{
			return Components.Point;
		}
		return Components.None;
	}

	public static bool IsBuildLocal()
	{
		return "com.sega.sonicboomandroid".CompareTo("*Local*") == 0;
	}
}
