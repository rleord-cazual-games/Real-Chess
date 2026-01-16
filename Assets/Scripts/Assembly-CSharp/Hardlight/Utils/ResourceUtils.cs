using UnityEngine;

namespace Hardlight.Utils
{
	public class ResourceUtils
	{
		public static string GetPlatformIdentifier()
		{
			return GetPlatformIdentifier(Application.platform);
		}

		public static string GetPlatformIdentifier(RuntimePlatform platform)
		{
			return platform.ToString().Replace("Player", string.Empty).Replace("Editor", string.Empty)
				.ToLower();
		}

		public static string GetResourceLeafName(string resourcePath)
		{
			string[] array = resourcePath.Split('/');
			return array[array.Length - 1];
		}

		public static void SplitPathAndName(string fullPath, out string path, out string name)
		{
			int num = fullPath.LastIndexOf('/');
			if (num > 0)
			{
				path = fullPath.Substring(0, num);
				name = fullPath.Substring(num + 1, fullPath.Length - (num + 1));
			}
			else
			{
				path = string.Empty;
				name = fullPath;
			}
		}
	}
}
