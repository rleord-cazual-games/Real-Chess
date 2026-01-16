using System;
using System.Collections;
using System.Collections.Generic;
using SonicDash.Utils;
using UnityEngine;

[RequireComponent(typeof(AssetBundleManager))]
public class AssetManager : MonoSingleton<AssetManager>
{
	public enum Flags
	{
		UpdateToLatest = 1,
		UnloadAssetBundleOnComplete = 2,
		Async = 4
	}

	public class AssetRef
	{
		public AssetBundleHandle m_assetBundle;

		public string m_assetName;

		public string m_assetPath;

		public Type m_assetType;

		public UnityEngine.Object m_asset;

		public int m_loadedCRC;

		public AssetRef(string assetName, string assetPath, Type type)
		{
			m_assetName = assetName;
			m_assetPath = assetPath;
			m_assetType = type;
			m_loadedCRC = 0;
		}
	}

	private static Dictionary<string, AssetRef> m_contents = new Dictionary<string, AssetRef>();

	public static AssetHandle LoadAsset(string assetName, string assetPath, Type type)
	{
		AssetRef value;
		if (m_contents.TryGetValue(assetName, out value))
		{
			if (value.m_asset == null)
			{
				MonoSingleton<AssetManager>.Instance.StartCoroutine(LoadAsset(value));
			}
			return new AssetHandle(value);
		}
		value = new AssetRef(assetName, assetPath, type);
		m_contents.Add(assetName, value);
		MonoSingleton<AssetManager>.Instance.StartCoroutine(LoadAsset(value));
		return new AssetHandle(value);
	}

	private static IEnumerator LoadAsset(AssetRef assetRef)
	{
		yield break;
	}

	public static IEnumerator Reload(AssetRef assetRef)
	{
		if (!assetRef.m_assetBundle.IsLatest && assetRef.m_assetBundle.IsLatestPending)
		{
			yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(assetRef.m_assetBundle.UpdateToLatest());
		}
		if (assetRef.m_loadedCRC != assetRef.m_assetBundle.CRC)
		{
			assetRef.m_asset = null;
			yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(LoadAsset(assetRef));
		}
	}

	public static IEnumerator Load(AssetRef assetRef)
	{
		if (assetRef.m_asset == null)
		{
			yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(LoadAsset(assetRef));
		}
	}

	public static void UnloadBundle(AssetRef assetRef)
	{
		assetRef.m_asset = null;
		if (assetRef.m_assetBundle != null && assetRef.m_assetBundle.IsLoaded)
		{
			assetRef.m_assetBundle.Unload();
		}
	}

	public static void OnAssetUnloadAll(AssetBundleManager.AssetBundleRef assetBundleRef)
	{
		foreach (KeyValuePair<string, AssetRef> content in m_contents)
		{
			if (content.Value.m_assetBundle != null && content.Value.m_assetBundle.Ref == assetBundleRef)
			{
				content.Value.m_asset = null;
			}
		}
	}

	public static IEnumerator LoadASyncFromAssetBundle<T>(AssetBundleCatalog.AssetBundleData assetBundleData, List<T> assets, BitFlags32 bitFlags, bool[] control, int index) where T : MonoBehaviour
	{
		AssetBundleHandle assetBundle = AssetBundleManager.LoadAssetBundle(assetBundleData.BundleName);
		while (!assetBundle.IsReady)
		{
			yield return null;
		}
		if (bitFlags.isSet(1) && assetBundle.IsLatestPending)
		{
			yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(assetBundle.UpdateToLatest());
		}
		yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(assetBundle.Load());
		IList<string> bundleAssets = assetBundleData.Assets;
		if (bitFlags.isSet(4))
		{
			List<AssetBundleRequest> requests = new List<AssetBundleRequest>(bundleAssets.Count);
			for (int i = 0; i < bundleAssets.Count; i++)
			{
				AssetBundleRequest item = assetBundle.Bundle.LoadAssetAsync(bundleAssets[i], typeof(GameObject));
				requests.Add(item);
			}
			while (requests.Count > 0)
			{
				int requestIndex = requests.Count - 1;
				if (requests[requestIndex].isDone)
				{
					GameObject gameObject = requests[requestIndex].asset as GameObject;
					if (gameObject != null)
					{
						T component = gameObject.GetComponent<T>();
						if (component != null)
						{
							assets.Add(component);
						}
					}
					requests.RemoveAt(requestIndex);
				}
				else
				{
					yield return null;
				}
			}
		}
		else
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			UnityEngine.Object[] array = assetBundle.Bundle.LoadAllAssets(typeof(GameObject));
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			for (int j = 0; j < array.Length; j++)
			{
				GameObject gameObject2 = (GameObject)array[j];
				if (gameObject2 != null)
				{
					T component2 = gameObject2.GetComponent<T>();
					if (component2 != null)
					{
						assets.Add(component2);
					}
				}
			}
		}
		if (bitFlags.isSet(2))
		{
			assetBundle.Unload();
		}
		control[index] = true;
	}

	public static IEnumerator LoadAllAssetsWithComponent<T>(string assetBundleName, string localFolder, List<T> assets, Flags flags) where T : MonoBehaviour
	{
		yield break;
	}

	public static IEnumerator LoadAllAssetsOfType<T>(string assetBundleName, string localFolder, List<T> assets, Flags flags) where T : UnityEngine.Object
	{
		yield break;
	}
}
