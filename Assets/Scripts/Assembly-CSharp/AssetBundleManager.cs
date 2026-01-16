using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class AssetBundleManager : MonoSingleton<AssetBundleManager>
{
	public class AssetBundleRef
	{
		public enum LoadSource
		{
			Unknown = 0,
			Package = 1,
			Cache = 2
		}

		public AssetBundle m_assetBundle;

		public int m_version;

		public int m_crc;

		public string m_url;

		public string m_assetBundleName;

		public bool m_isLatest;

		public bool m_loadInProgress = true;

		public bool m_errorOccurred;

		public bool m_isCommon;

		public WWW m_www;

		public LoadSource m_loadSource;

		public AssetBundleRef m_requiredBundleRef;

		public int m_requiredBundleLoadedCRC;

		public string ResourcePath
		{
			get
			{
				string arg = string.Format("{0}{1}", m_assetBundleName, m_crc.ToString("X"));
				return string.Format("{0}/{1}.unity3d", Application.streamingAssetsPath + AssetBundleResourcePath, arg);
			}
		}

		public string CachePath
		{
			get
			{
				return string.Format("{0}/{1}", Application.persistentDataPath, CacheFileName);
			}
		}

		public string CacheFileName
		{
			get
			{
				return string.Format("{0}{1}.unity3d", m_assetBundleName, m_crc.ToString("X"));
			}
		}

		public bool IsRequiredBundleReady
		{
			get
			{
				return m_requiredBundleRef == null || m_requiredBundleRef.IsReady;
			}
		}

		public bool IsReady
		{
			get
			{
				return m_loadSource != LoadSource.Unknown && !m_errorOccurred && IsRequiredBundleReady;
			}
		}

		public bool IsLatest
		{
			get
			{
				if (RequiresReload)
				{
					return false;
				}
				if (m_isLatest)
				{
					if (m_requiredBundleRef != null)
					{
						return m_requiredBundleRef.IsLatest;
					}
					return true;
				}
				return false;
			}
		}

		public bool IsLatestPending
		{
			get
			{
				if (!IsLatest && (m_isLatest || m_assetBundleUpgrades.ContainsKey(m_assetBundleName) || RequiresReload))
				{
					if (m_requiredBundleRef != null)
					{
						return m_requiredBundleRef.IsLatest || m_requiredBundleRef.IsLatestPending;
					}
					return true;
				}
				return false;
			}
		}

		public bool IsLoaded
		{
			get
			{
				return m_assetBundle != null;
			}
		}

		public bool RequiresReload
		{
			get
			{
				return IsLoaded && m_requiredBundleRef != null && m_requiredBundleRef.m_crc != m_requiredBundleLoadedCRC;
			}
		}

		public AssetBundleRef(string assetName)
		{
			m_assetBundleName = assetName;
			m_version = 1;
			m_crc = 0;
			m_isLatest = true;
			m_loadInProgress = false;
			m_errorOccurred = false;
			m_loadSource = LoadSource.Unknown;
			m_www = null;
		}

		public void Copy(AssetBundleRef assetBundleRef)
		{
			m_assetBundle = assetBundleRef.m_assetBundle;
			m_assetBundleName = assetBundleRef.m_assetBundleName;
			m_version = assetBundleRef.m_version;
			m_crc = assetBundleRef.m_crc;
			m_isLatest = assetBundleRef.m_isLatest;
			m_loadInProgress = assetBundleRef.m_loadInProgress;
			m_errorOccurred = assetBundleRef.m_errorOccurred;
			m_requiredBundleLoadedCRC = assetBundleRef.m_requiredBundleLoadedCRC;
			m_loadSource = assetBundleRef.m_loadSource;
			m_www = assetBundleRef.m_www;
		}
	}

	private static readonly string AssetBundleStatusFileName = "AssetBundles.xml";

	private static readonly string AssetBundleResourcePath = "/AssetBundles";

	private static Dictionary<string, AssetBundleRef> m_assetBundleContents = new Dictionary<string, AssetBundleRef>();

	private static Dictionary<string, AssetBundleRef> m_assetBundleUpgrades = new Dictionary<string, AssetBundleRef>();

	private static AssetBundleDownloadStatus m_assetBundlesDownloadStatus = null;

	private static AssetBundleCatalog m_localCatalog = null;

	private static AssetBundleCatalog m_overrideCatalog = null;

	private static bool m_isReady = false;

	[SerializeField]
	private string m_androidChecksum = string.Empty;

	[SerializeField]
	private string m_iosChecksum = string.Empty;

	private static ResourceList m_embeddedBundles = null;

	public static Dictionary<string, AssetBundleRef> Contents
	{
		get
		{
			return m_assetBundleContents;
		}
	}

	public static bool IsReady
	{
		get
		{
			return MonoSingleton<AssetBundleManager>.Instance != null && m_isReady;
		}
	}

	[Conditional("DEBUG_BUNDLES")]
	public static void Log(object message)
	{
	}

	private void Start()
	{
		if (!Load())
		{
			m_assetBundlesDownloadStatus = new AssetBundleDownloadStatus();
			Save();
		}
		StartCoroutine(ManageCatalog());
	}

	private static bool Load()
	{
		m_embeddedBundles = Resources.Load<ResourceList>("AssetBundles/resourcelist");
		string path = Path.Combine(Application.persistentDataPath, AssetBundleStatusFileName);
		if (File.Exists(path))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(AssetBundleDownloadStatus));
			FileStream fileStream = new FileStream(path, FileMode.Open);
			m_assetBundlesDownloadStatus = xmlSerializer.Deserialize(fileStream) as AssetBundleDownloadStatus;
			fileStream.Close();
			return true;
		}
		return false;
	}

	private static void Save()
	{
		string path = Path.Combine(Application.persistentDataPath, AssetBundleStatusFileName);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(AssetBundleDownloadStatus));
		FileStream fileStream = new FileStream(path, FileMode.Create);
		xmlSerializer.Serialize(fileStream, m_assetBundlesDownloadStatus);
		fileStream.Close();
	}

	private IEnumerator ManageCatalog()
	{
		int requiredCRCVersion = m_assetBundlesDownloadStatus.GetCRCForBundle("catalog");
		int loadedVersion = -1;
		yield return StartCoroutine(LoadLocalCatalog());
		if (requiredCRCVersion == 0)
		{
			loadedVersion = 0;
		}
		else
		{
			AssetBundleRef assetBundleRef = new AssetBundleRef("catalog");
			yield return StartCoroutine(PrepareBundle(assetBundleRef, requiredCRCVersion, true));
			if (assetBundleRef.IsReady)
			{
				yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(Load(assetBundleRef));
				SetOverrideCatalog(assetBundleRef.m_assetBundle.mainAsset as AssetBundleCatalog);
				loadedVersion = requiredCRCVersion;
				Unload(assetBundleRef, false);
			}
		}
		m_isReady = true;
		MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(LoadCommonBundles());
		while (true)
		{
			if (loadedVersion != requiredCRCVersion)
			{
				if (requiredCRCVersion != 0)
				{
					AssetBundleRef assetBundleRef2 = new AssetBundleRef("catalog");
					yield return StartCoroutine(PrepareBundle(assetBundleRef2, requiredCRCVersion, false));
					if (assetBundleRef2.IsReady)
					{
						yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(Load(assetBundleRef2));
						SetOverrideCatalog(assetBundleRef2.m_assetBundle.mainAsset as AssetBundleCatalog);
						loadedVersion = requiredCRCVersion;
						Unload(assetBundleRef2, false);
					}
				}
				else
				{
					m_overrideCatalog = null;
					m_assetBundlesDownloadStatus.SetDownloadedBundleCRC("catalog", 0);
					Save();
				}
			}
			yield return new WaitForSeconds(5f);
			string checksum = m_androidChecksum;
			if (checksum != null && checksum != string.Empty)
			{
				requiredCRCVersion = int.Parse(checksum, NumberStyles.HexNumber);
			}
		}
	}

	private IEnumerator LoadLocalCatalog()
	{
		string path = Application.streamingAssetsPath + AssetBundleResourcePath + "/catalog.unity3d";
		WWW www = WWW.LoadFromCacheOrDownload(path, m_assetBundlesDownloadStatus.m_catalogVersion);
		yield return www;
		m_assetBundlesDownloadStatus.IncrementCatalogVersion();
		AssetBundle catalogBundle = www.assetBundle;
		m_localCatalog = catalogBundle.mainAsset as AssetBundleCatalog;
		catalogBundle.Unload(false);
		www.Dispose();
		yield return null;
	}

	private static void SetOverrideCatalog(AssetBundleCatalog catalog)
	{
		m_overrideCatalog = catalog;
		foreach (KeyValuePair<string, AssetBundleRef> assetBundleContent in m_assetBundleContents)
		{
			AssetBundleCatalog.AssetBundleData assetBundleDataForBundleName = m_overrideCatalog.GetAssetBundleDataForBundleName(assetBundleContent.Value.m_assetBundleName);
			if (assetBundleDataForBundleName == null || assetBundleDataForBundleName.CRC != assetBundleContent.Value.m_crc)
			{
				assetBundleContent.Value.m_isLatest = false;
			}
		}
	}

	private static AssetBundleCatalog GetCurrentCatalog()
	{
		return m_overrideCatalog ?? m_localCatalog;
	}

	private static IEnumerator LoadCommonBundles()
	{
		AssetBundleCatalog catalog = GetCurrentCatalog();
		List<AssetBundleHandle> commonBundles = new List<AssetBundleHandle>();
		for (int i = 0; i < catalog.Bundles.Count; i++)
		{
			if (catalog.Bundles[i].IsCommon)
			{
				AssetBundleHandle assetBundleHandle = LoadAssetBundle(GetCurrentCatalog().Bundles[i]);
				assetBundleHandle.Ref.m_isCommon = true;
				commonBundles.Add(assetBundleHandle);
			}
		}
		while (commonBundles.Count != 0)
		{
			while (!commonBundles[0].IsReady)
			{
				yield return null;
			}
			yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(commonBundles[0].Load());
			commonBundles.RemoveAt(0);
		}
		MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(ManageAssetBundles());
	}

	public static IEnumerator ManageAssetBundles()
	{
		while (true)
		{
			AssetBundleCatalog catalog = GetCurrentCatalog();
			for (int ii = 0; ii < catalog.Bundles.Count; ii++)
			{
				AssetBundleCatalog.AssetBundleData catalogData = catalog.Bundles[ii];
				int previousCRC = m_assetBundlesDownloadStatus.GetCRCForBundle(catalogData.BundleName);
				if (catalogData.CRC != previousCRC)
				{
					AssetBundleRef previousRef = null;
					if (m_assetBundleContents.TryGetValue(catalogData.BundleName, out previousRef) && (previousRef.m_crc == catalogData.CRC || previousRef.m_loadInProgress || m_assetBundleUpgrades.ContainsKey(catalogData.BundleName)))
					{
						continue;
					}
					AssetBundleRef newRef = new AssetBundleRef(catalogData.BundleName);
					yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(PrepareBundleAndDependancies(newRef, catalogData, true));
					if (!newRef.m_errorOccurred && newRef.m_isLatest && previousRef != null && !m_assetBundleUpgrades.ContainsKey(catalogData.BundleName))
					{
						m_assetBundleUpgrades.Add(catalogData.BundleName, newRef);
					}
				}
				yield return null;
			}
			yield return new WaitForSeconds(10f);
		}
	}

	public static AssetBundleHandle LoadAssetBundleForAsset(string assetName)
	{
		AssetBundleCatalog.AssetBundleData assetBundleDataForAssetName = GetCurrentCatalog().GetAssetBundleDataForAssetName(assetName);
		if (assetBundleDataForAssetName != null)
		{
			return LoadAssetBundle(assetBundleDataForAssetName);
		}
		return null;
	}

	public static AssetBundleHandle LoadAssetBundle(string assetBundleName)
	{
		AssetBundleRef value;
		if (m_assetBundleContents.TryGetValue(assetBundleName, out value))
		{
			return new AssetBundleHandle(value);
		}
		AssetBundleCatalog.AssetBundleData assetBundleDataForBundleName = GetCurrentCatalog().GetAssetBundleDataForBundleName(assetBundleName);
		return LoadAssetBundle(assetBundleDataForBundleName);
	}

	public static AssetBundleHandle LoadAssetBundle(AssetBundleCatalog.AssetBundleData bundleData)
	{
		AssetBundleRef value;
		if (m_assetBundleContents.TryGetValue(bundleData.BundleName, out value))
		{
			return new AssetBundleHandle(value);
		}
		AssetBundleRef assetBundleRef = new AssetBundleRef(bundleData.BundleName);
		m_assetBundleContents.Add(bundleData.BundleName, assetBundleRef);
		MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(PrepareBundleAndDependancies(assetBundleRef, bundleData, false));
		return new AssetBundleHandle(assetBundleRef);
	}

	private static IEnumerator PrepareBundleAndDependancies(AssetBundleRef assetBundleRef, AssetBundleCatalog.AssetBundleData bundleData, bool mustBeLatest)
	{
		if (bundleData.RequiredBundle != null)
		{
			AssetBundleCatalog.AssetBundleData requiredBundleData = GetCurrentCatalog().GetAssetBundleDataForBundleName(bundleData.RequiredBundle);
			if (requiredBundleData != null)
			{
				AssetBundleHandle requiredBundleDataHandle = LoadAssetBundle(requiredBundleData);
				assetBundleRef.m_requiredBundleRef = requiredBundleDataHandle.Ref;
				while (!requiredBundleDataHandle.IsReady)
				{
					yield return null;
				}
			}
		}
		int crcToLoad = m_assetBundlesDownloadStatus.GetCRCForBundle(assetBundleRef.m_assetBundleName);
		if (crcToLoad != bundleData.CRC)
		{
			if (mustBeLatest || crcToLoad == 0 || bundleData.CriticalDownload)
			{
				crcToLoad = bundleData.CRC;
			}
			else if (!m_assetBundleUpgrades.ContainsKey(assetBundleRef.m_assetBundleName))
			{
				AssetBundleRef upgradeRef = new AssetBundleRef(assetBundleRef.m_assetBundleName);
				yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(PrepareBundle(upgradeRef, bundleData.CRC, true));
				if (upgradeRef.IsReady)
				{
					m_assetBundleUpgrades.Add(assetBundleRef.m_assetBundleName, upgradeRef);
				}
			}
		}
		if (!mustBeLatest && !bundleData.CriticalDownload)
		{
			yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(PrepareBundle(assetBundleRef, crcToLoad, true));
			if (assetBundleRef.m_errorOccurred)
			{
				AssetBundleCatalog.AssetBundleData assetBundleDataForBundleName = m_localCatalog.GetAssetBundleDataForBundleName(assetBundleRef.m_assetBundleName);
				if (assetBundleDataForBundleName != null)
				{
					assetBundleRef.m_isLatest = assetBundleDataForBundleName.CRC == bundleData.CRC;
					MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(PrepareBundle(assetBundleRef, assetBundleDataForBundleName.CRC, false));
					yield break;
				}
			}
		}
		assetBundleRef.m_isLatest = crcToLoad == bundleData.CRC;
		MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(PrepareBundle(assetBundleRef, crcToLoad, false));
	}

	private static IEnumerator PrepareBundle(AssetBundleRef assetBundleRef, int crc, bool localCheckOnly)
	{
		assetBundleRef.m_crc = crc;
		assetBundleRef.m_url = string.Format("{0}{1}", "http://dashboomassets-dev.s3.amazonaws.com/android/", assetBundleRef.CacheFileName);
		if (m_embeddedBundles.Exists(assetBundleRef.CacheFileName))
		{
			assetBundleRef.m_loadSource = AssetBundleRef.LoadSource.Package;
			assetBundleRef.m_loadInProgress = false;
			assetBundleRef.m_errorOccurred = false;
			yield break;
		}
		if (Caching.IsVersionCached(assetBundleRef.m_url, 1))
		{
			assetBundleRef.m_loadSource = AssetBundleRef.LoadSource.Cache;
			assetBundleRef.m_loadInProgress = false;
			assetBundleRef.m_errorOccurred = false;
			yield break;
		}
		if (localCheckOnly)
		{
			assetBundleRef.m_errorOccurred = true;
			assetBundleRef.m_loadInProgress = false;
			yield break;
		}
		yield return null;
		using (WWW download = WWW.LoadFromCacheOrDownload(assetBundleRef.m_url, 1))
		{
			download.threadPriority = ThreadPriority.Low;
			while (!download.isDone)
			{
				yield return null;
			}
			if (download.error != null)
			{
				download.Dispose();
				assetBundleRef.m_errorOccurred = true;
				assetBundleRef.m_loadInProgress = false;
				yield break;
			}
		}
		assetBundleRef.m_loadSource = AssetBundleRef.LoadSource.Cache;
		assetBundleRef.m_loadInProgress = false;
	}

	public static IEnumerator Load(AssetBundleRef assetBundleRef)
	{
		yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(TryLoad(assetBundleRef));
		if (assetBundleRef.IsReady)
		{
			SnapshotVersion(assetBundleRef);
			Save();
		}
	}

	private static IEnumerator TryLoad(AssetBundleRef assetBundleRef)
	{
		if (assetBundleRef == null || !assetBundleRef.IsReady)
		{
			yield break;
		}
		yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(TryLoad(assetBundleRef.m_requiredBundleRef));
		if (assetBundleRef.IsLoaded)
		{
			yield break;
		}
		if (assetBundleRef.m_loadSource == AssetBundleRef.LoadSource.Cache)
		{
			if (assetBundleRef.m_www != null)
			{
				while (assetBundleRef.m_www != null)
				{
					yield return null;
				}
			}
			else
			{
				float startTime = Time.realtimeSinceStartup;
				assetBundleRef.m_www = WWW.LoadFromCacheOrDownload(assetBundleRef.m_url, 1);
				assetBundleRef.m_www.threadPriority = ThreadPriority.High;
				yield return assetBundleRef.m_www;
				if (!string.IsNullOrEmpty(assetBundleRef.m_www.error))
				{
				}
				assetBundleRef.m_assetBundle = assetBundleRef.m_www.assetBundle;
				assetBundleRef.m_www.Dispose();
				assetBundleRef.m_www = null;
				float endTime = Time.realtimeSinceStartup;
			}
		}
		else if (assetBundleRef.m_loadSource == AssetBundleRef.LoadSource.Package)
		{
			if (assetBundleRef.m_www != null)
			{
				while (assetBundleRef.m_www != null)
				{
					yield return null;
				}
			}
			else
			{
				float startTime2 = Time.realtimeSinceStartup;
				assetBundleRef.m_www = WWW.LoadFromCacheOrDownload(assetBundleRef.ResourcePath, "1811822973".GetHashCode());
				assetBundleRef.m_www.threadPriority = ThreadPriority.High;
				yield return assetBundleRef.m_www;
				if (!string.IsNullOrEmpty(assetBundleRef.m_www.error))
				{
				}
				assetBundleRef.m_assetBundle = assetBundleRef.m_www.assetBundle;
				assetBundleRef.m_www.Dispose();
				assetBundleRef.m_www = null;
				float endTime2 = Time.realtimeSinceStartup;
			}
		}
		assetBundleRef.m_requiredBundleLoadedCRC = ((assetBundleRef.m_requiredBundleRef != null) ? assetBundleRef.m_requiredBundleRef.m_crc : 0);
	}

	private static void SnapshotVersion(AssetBundleRef assetBundleRef)
	{
		if (assetBundleRef != null)
		{
			int crc = ((assetBundleRef.m_loadSource != AssetBundleRef.LoadSource.Package) ? assetBundleRef.m_crc : 0);
			m_assetBundlesDownloadStatus.SetDownloadedBundleCRC(assetBundleRef.m_assetBundleName, crc);
			SnapshotVersion(assetBundleRef.m_requiredBundleRef);
		}
	}

	public static void Unload(AssetBundleRef assetBundleRef, bool unloadRequiredBundles, bool updating = false)
	{
		if (assetBundleRef != null && (!updating || assetBundleRef.IsLatestPending))
		{
			if (assetBundleRef.IsLoaded)
			{
				assetBundleRef.m_assetBundle.Unload(false);
				assetBundleRef.m_assetBundle = null;
				assetBundleRef.m_requiredBundleLoadedCRC = 0;
			}
			if (unloadRequiredBundles)
			{
				Unload(assetBundleRef.m_requiredBundleRef, unloadRequiredBundles, updating);
			}
		}
	}

	public static void UnloadAll(AssetBundleRef assetBundleRef, bool unloadRequiredBundles)
	{
		if (assetBundleRef != null)
		{
			if (assetBundleRef.IsLoaded)
			{
				assetBundleRef.m_assetBundle.Unload(true);
				assetBundleRef.m_assetBundle = null;
				assetBundleRef.m_requiredBundleLoadedCRC = 0;
				AssetManager.OnAssetUnloadAll(assetBundleRef);
			}
			if (unloadRequiredBundles)
			{
				UnloadAll(assetBundleRef.m_requiredBundleRef, unloadRequiredBundles);
			}
		}
	}

	public IEnumerator UpdateToLatest(AssetBundleRef assetBundleRef)
	{
		if (assetBundleRef.IsLatestPending)
		{
			Unload(assetBundleRef, true, true);
			TryUpdatetoLatest(assetBundleRef);
			yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(Load(assetBundleRef));
		}
	}

	private static void TryUpdatetoLatest(AssetBundleRef assetBundleRef)
	{
		if (assetBundleRef != null)
		{
			TryUpdatetoLatest(assetBundleRef.m_requiredBundleRef);
			AssetBundleRef value;
			if (m_assetBundleUpgrades.TryGetValue(assetBundleRef.m_assetBundleName, out value))
			{
				assetBundleRef.Copy(value);
				m_assetBundleUpgrades.Remove(assetBundleRef.m_assetBundleName);
			}
		}
	}

	public static int GetAssetBundlesForBaseName(string baseName, out List<AssetBundleCatalog.AssetBundleData> bundles)
	{
		return GetCurrentCatalog().GetAssetBundlesForBaseName(baseName, out bundles);
	}
}
