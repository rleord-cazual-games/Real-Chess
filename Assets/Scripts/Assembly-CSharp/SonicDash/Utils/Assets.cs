using UnityEngine;

namespace SonicDash.Utils
{
	public class Assets
	{
		private static string AssetResourcePath = "Assets";

		public static T Load<T>() where T : ScriptableObject
		{
			T result = (T)null;
			if (Application.isPlaying)
			{
				string resourcePath = GetResourcePath<T>();
				result = Resources.Load(resourcePath, typeof(ScriptableObject)) as T;
			}
			return result;
		}

		public static string GetResourcePath<T>() where T : ScriptableObject
		{
			return string.Format("{0}/{1}", AssetResourcePath, typeof(T).ToString());
		}
	}
}
