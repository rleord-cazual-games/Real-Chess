using System.Collections;
using UnityEngine;

public class AssetHandle
{
	private AssetManager.AssetRef m_ref;

	public bool IsReady
	{
		get
		{
			return m_ref.m_asset != null;
		}
	}

	public Object Asset
	{
		get
		{
			return m_ref.m_asset;
		}
	}

	public bool IsLatest
	{
		get
		{
			return m_ref.m_assetBundle.IsLatest && m_ref.m_assetBundle.CRC == m_ref.m_loadedCRC;
		}
	}

	public bool IsLatestPending
	{
		get
		{
			return m_ref.m_assetBundle.IsLatestPending;
		}
	}

	public AssetHandle(AssetManager.AssetRef assetBundleRef)
	{
		m_ref = assetBundleRef;
	}

	public IEnumerator Load()
	{
		yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(AssetManager.Load(m_ref));
	}

	public void UnloadBundle()
	{
		AssetManager.UnloadBundle(m_ref);
	}

	public IEnumerator UpdateToLatest()
	{
		if (!IsLatest && IsLatestPending)
		{
			yield return MonoSingleton<AssetManager>.Instance.StartCoroutine(AssetManager.Reload(m_ref));
		}
	}

	public void ClearAsset(bool unloadAsset)
	{
		if (unloadAsset)
		{
			AssetManager.UnloadBundle(m_ref);
		}
		else
		{
			m_ref.m_asset = null;
		}
	}
}
