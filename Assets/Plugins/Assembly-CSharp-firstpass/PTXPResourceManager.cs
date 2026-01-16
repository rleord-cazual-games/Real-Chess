using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PTXPResourceManager : MonoBehaviour
{
	private const string DESTINATION_FOLDER = "grid";

	private const string META_FILENAME = "settings.json";

	private string m_localFolder = string.Empty;

	private PTXPromoTexturePool m_mainImagePool;

	private PTXPromoTexturePool m_iconImagePool;

	private PTXPDownloadManager m_downloadManager;

	public void Initialise(PTXPDownloadManager dm, int iconImagePoolSize, int mainImagePoolSize)
	{
		m_downloadManager = dm;
		m_iconImagePool = new PTXPromoTexturePool(iconImagePoolSize);
		m_mainImagePool = new PTXPromoTexturePool(mainImagePoolSize);
		PTXPromo.DebugLog("PTXPromoResourceManager : Initialise");
		m_localFolder = Path.Combine(PTXPromo.Config.PersistentDataPath, "grid");
		if (!Directory.Exists(m_localFolder))
		{
			Directory.CreateDirectory(m_localFolder);
		}
	}

	public void DownloadMetaData(string metadataURL, Action<bool> metaDataDownloadCallback)
	{
		m_downloadManager.StartDownload("settings.json", m_localFolder, metadataURL, true, metaDataDownloadCallback);
	}

	public string RequestMetaData()
	{
		string path = Path.Combine(m_localFolder, "settings.json");
		if (File.Exists(path))
		{
			return File.ReadAllText(path);
		}
		return null;
	}

	public void VerifyAdResources(PTXPromoAd[] ads)
	{
		string[] files = Directory.GetFiles(m_localFolder);
		List<string> list = new List<string>();
		for (int i = 0; i < files.Length; i++)
		{
			list.Add(Path.GetFileName(files[i]));
		}
		List<string> list2 = new List<string>();
		for (int j = 0; j < ads.Length; j++)
		{
			list2.Add(ads[j].IconTexture.LocalFileName);
			list2.Add(ads[j].FullScreenTexture.LocalFileName);
		}
		DeleteObsoleteAssets(list, list2);
		DownloadRequiredAssets(ads, list);
	}

	private void DeleteObsoleteAssets(List<string> localFiles, List<string> remoteFiles)
	{
		for (int i = 0; i < localFiles.Count; i++)
		{
			if (localFiles[i].CompareTo("settings.json") != 0 && !remoteFiles.Contains(localFiles[i]))
			{
				File.Delete(Path.Combine(m_localFolder, localFiles[i]));
			}
		}
	}

	private void DownloadRequiredAssets(PTXPromoAd[] ads, List<string> localFiles)
	{
		foreach (PTXPromoAd pTXPromoAd in ads)
		{
			if (!localFiles.Contains(pTXPromoAd.IconTexture.LocalFileName))
			{
				m_downloadManager.StartDownload(pTXPromoAd.IconTexture.LocalFileName, m_localFolder, pTXPromoAd.IconTexture.URL, false, PTXPromo.PTXPDownloadCompleteCallback);
			}
			if (!localFiles.Contains(pTXPromoAd.FullScreenTexture.LocalFileName))
			{
				m_downloadManager.StartDownload(pTXPromoAd.FullScreenTexture.LocalFileName, m_localFolder, pTXPromoAd.FullScreenTexture.URL, false, PTXPromo.PTXPDownloadCompleteCallback);
			}
		}
	}

	public Sprite RequestIconTexture(PTXPromoTexture texMeta)
	{
		return HandleTextureRequest(m_iconImagePool, texMeta);
	}

	public Sprite RequestFullScreenTexture(PTXPromoTexture texMeta)
	{
		return HandleTextureRequest(m_mainImagePool, texMeta);
	}

	private Sprite HandleTextureRequest(PTXPromoTexturePool pool, PTXPromoTexture texMeta)
	{
		Sprite sprite = null;
		if (pool.IsResourceLoaded(texMeta.LocalFileName))
		{
			return pool.GetTextureFromResource(texMeta.LocalFileName);
		}
		if (!pool.PoolHasFreeSpace())
		{
			List<string> resourcessWithNoReference = pool.GetResourcessWithNoReference();
			if (resourcessWithNoReference.Count <= 0 || !pool.FreeUpPoolSlot(resourcessWithNoReference[0]))
			{
				return null;
			}
		}
		sprite = LoadTextureFromDevice(texMeta);
		if (sprite != null)
		{
			pool.AddResource(texMeta.LocalFileName, sprite);
			return pool.GetTextureFromResource(texMeta.LocalFileName);
		}
		m_downloadManager.StartDownload(texMeta.LocalFileName, m_localFolder, texMeta.URL, false, PTXPromo.PTXPDownloadCompleteCallback);
		return sprite;
	}

	public void ReleaseIconTexture(Sprite texture)
	{
		HandleTextureRelease(m_iconImagePool, texture);
	}

	public void ReleaseFullScreenTexture(Sprite texture)
	{
		HandleTextureRelease(m_mainImagePool, texture);
	}

	private void HandleTextureRelease(PTXPromoTexturePool pool, Sprite texture)
	{
		pool.ReleaseResource(texture);
	}

	private Sprite LoadTextureFromDevice(PTXPromoTexture texMeta)
	{
		Texture2D texture2D = null;
		string path = Path.Combine(m_localFolder, texMeta.LocalFileName);
		if (!File.Exists(path))
		{
			return null;
		}
		byte[] data = File.ReadAllBytes(path);
		texture2D = new Texture2D(2, 2, TextureFormat.ETC2_RGBA8, false);
		texture2D.LoadImage(data);
		return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
	}
}
