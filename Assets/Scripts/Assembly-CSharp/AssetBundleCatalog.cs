using System;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleCatalog : ScriptableObject
{
	[Serializable]
	public class AssetBundleData
	{
		[SerializeField]
		private string m_bundleName;

		[SerializeField]
		private int m_bundleIndex;

		[SerializeField]
		private int m_bundleCRC;

		[SerializeField]
		private bool m_criticalDownload;

		[SerializeField]
		private string m_requiredKey;

		[SerializeField]
		private string m_tag;

		[SerializeField]
		private List<string> m_bundleAssets = new List<string>();

		[SerializeField]
		private string m_requiredBundle;

		[SerializeField]
		private string m_hiResBundle;

		[SerializeField]
		private bool m_isCommon;

		public string BundleName
		{
			get
			{
				return (BundleIndex != -1) ? string.Format("{0}_{1}_", m_bundleName, m_bundleIndex.ToString()) : m_bundleName;
			}
		}

		public string BundleBaseName
		{
			get
			{
				return m_bundleName;
			}
		}

		public int BundleIndex
		{
			get
			{
				return m_bundleIndex;
			}
		}

		public int CRC
		{
			get
			{
				return m_bundleCRC;
			}
		}

		public bool CriticalDownload
		{
			get
			{
				return m_criticalDownload;
			}
		}

		public string Key
		{
			get
			{
				return m_requiredKey;
			}
		}

		public string Tag
		{
			get
			{
				return m_tag;
			}
		}

		public List<string> Assets
		{
			get
			{
				return m_bundleAssets;
			}
		}

		public string RequiredBundle
		{
			get
			{
				return m_requiredBundle;
			}
		}

		public string HiResBundle
		{
			get
			{
				return m_hiResBundle;
			}
		}

		public bool IsCommon
		{
			get
			{
				return m_isCommon;
			}
		}

		public AssetBundleData(string name, int bundleIndex, int crc, bool criticalDownload, string key, string tag, string requiredBundle, bool isCommon)
		{
			m_bundleName = name;
			m_bundleIndex = bundleIndex;
			m_bundleCRC = crc;
			m_criticalDownload = criticalDownload;
			m_requiredKey = key;
			m_tag = tag;
			m_requiredBundle = requiredBundle;
			m_isCommon = isCommon;
			m_hiResBundle = string.Empty;
		}
	}

	[SerializeField]
	private List<AssetBundleData> m_bundles = new List<AssetBundleData>();

	private Dictionary<string, AssetBundleData> m_assetLookup = new Dictionary<string, AssetBundleData>();

	public List<AssetBundleData> Bundles
	{
		get
		{
			return m_bundles;
		}
	}

	private void OnEnable()
	{
		for (int i = 0; i < m_bundles.Count; i++)
		{
			for (int j = 0; j < m_bundles[i].Assets.Count; j++)
			{
				m_assetLookup.Add(m_bundles[i].Assets[j], m_bundles[i]);
			}
		}
	}

	public AssetBundleData GetAssetBundleDataForAssetName(string assetName)
	{
		AssetBundleData value = null;
		m_assetLookup.TryGetValue(assetName, out value);
		return value;
	}

	public AssetBundleData GetAssetBundleDataForBundleName(string bundleName)
	{
		for (int i = 0; i < m_bundles.Count; i++)
		{
			if (m_bundles[i].BundleName.Equals(bundleName))
			{
				return m_bundles[i];
			}
		}
		return null;
	}

	public int GetAssetBundlesForBaseName(string baseName, out List<AssetBundleData> bundles)
	{
		bundles = new List<AssetBundleData>();
		for (int i = 0; i < m_bundles.Count; i++)
		{
			if (m_bundles[i].BundleBaseName.Equals(baseName))
			{
				bundles.Add(m_bundles[i]);
			}
		}
		return bundles.Count;
	}
}
