using System;
using System.Collections.Generic;
using System.Xml.Serialization;

[Serializable]
[XmlRoot("AssetBundleDownloadStatus")]
public class AssetBundleDownloadStatus
{
	[Serializable]
	public class DownloadStatus
	{
		[XmlAttribute("name")]
		public string m_bundleName;

		[XmlAttribute("crc")]
		public int m_crc;

		public string BundleName
		{
			get
			{
				return m_bundleName;
			}
		}

		public int CRC
		{
			get
			{
				return m_crc;
			}
		}

		public DownloadStatus()
		{
			m_bundleName = null;
			m_crc = 0;
		}

		public DownloadStatus(string name, int crc)
		{
			m_bundleName = name;
			m_crc = crc;
		}

		public void SetCRC(int crc)
		{
			m_crc = crc;
		}
	}

	[XmlArray("AssetBundles")]
	[XmlArrayItem("Bundle")]
	public List<DownloadStatus> m_downloadsStatus = new List<DownloadStatus>();

	[XmlArray("KeyList")]
	[XmlArrayItem("Key")]
	public List<string> m_keyList = new List<string>();

	[XmlAttribute("catalogVersion")]
	public int m_catalogVersion;

	public void SetDownloadedBundleCRC(string bundleName, int crc)
	{
		for (int i = 0; i < m_downloadsStatus.Count; i++)
		{
			if (m_downloadsStatus[i].BundleName.Equals(bundleName))
			{
				m_downloadsStatus[i].SetCRC(crc);
				return;
			}
		}
		m_downloadsStatus.Add(new DownloadStatus(bundleName, crc));
	}

	public int GetCRCForBundle(string bundleName)
	{
		for (int i = 0; i < m_downloadsStatus.Count; i++)
		{
			if (m_downloadsStatus[i].BundleName.Equals(bundleName))
			{
				return m_downloadsStatus[i].CRC;
			}
		}
		return 0;
	}

	public void AddKey(string key)
	{
		if (!keyExists(key))
		{
			m_keyList.Add(key);
		}
	}

	public bool keyExists(string key)
	{
		for (int i = 0; i < m_keyList.Count; i++)
		{
			if (m_keyList[i].Equals(key))
			{
				return true;
			}
		}
		return false;
	}

	public void IncrementCatalogVersion()
	{
		m_catalogVersion++;
	}
}
