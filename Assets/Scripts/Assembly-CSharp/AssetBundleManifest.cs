using System;
using UnityEngine;

public class AssetBundleManifest : ScriptableObject
{
	[Serializable]
	public struct AssetInfo
	{
		public string name;

		public string path;

		public int crc
		{
			get
			{
				return HLCRC32.GenerateInt(name);
			}
		}

		public AssetInfo(string name, string path)
		{
			this.name = name;
			this.path = path;
		}
	}

	[SerializeField]
	private bool m_recurseIntoFolders;

	[SerializeField]
	private string[] m_dataToBundle;

	[SerializeField]
	private AssetInfo[] m_assets;

	[SerializeField]
	private bool m_isSceneBundle;

	[SerializeField]
	private bool m_excludeTextures;

	[SerializeField]
	private int m_splitSize = -1;

	public AssetInfo[] assets
	{
		get
		{
			return m_assets;
		}
		set
		{
			m_assets = value;
		}
	}

	public bool IsSceneBundle
	{
		get
		{
			return m_isSceneBundle;
		}
	}

	public int SplitSize
	{
		get
		{
			return m_splitSize;
		}
	}
}
