using System.Collections;
using UnityEngine;

public class AssetBundleHandle
{
	private AssetBundleManager.AssetBundleRef m_ref;

	public bool IsRequiredBundleReady
	{
		get
		{
			return m_ref.IsRequiredBundleReady;
		}
	}

	public bool IsReady
	{
		get
		{
			return m_ref.IsReady;
		}
	}

	public bool IsLatest
	{
		get
		{
			return m_ref.IsLatest;
		}
	}

	public bool IsLatestPending
	{
		get
		{
			return m_ref.IsLatestPending;
		}
	}

	public bool IsLoaded
	{
		get
		{
			return m_ref.IsLoaded;
		}
	}

	public AssetBundle Bundle
	{
		get
		{
			return m_ref.m_assetBundle;
		}
	}

	public int CRC
	{
		get
		{
			return m_ref.m_crc;
		}
	}

	public AssetBundleManager.AssetBundleRef Ref
	{
		get
		{
			return m_ref;
		}
	}

	public AssetBundleHandle(AssetBundleManager.AssetBundleRef assetBundleRef)
	{
		m_ref = assetBundleRef;
	}

	public IEnumerator Load()
	{
		yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(AssetBundleManager.Load(m_ref));
	}

	public void Unload(bool unloadRequiredBundles = false)
	{
		AssetBundleManager.Unload(m_ref, unloadRequiredBundles);
	}

	public void UnloadAll(bool unloadRequiredBundles = false)
	{
		AssetBundleManager.UnloadAll(m_ref, unloadRequiredBundles);
	}

	public IEnumerator UpdateToLatest()
	{
		yield return MonoSingleton<AssetBundleManager>.Instance.StartCoroutine(MonoSingleton<AssetBundleManager>.Instance.UpdateToLatest(m_ref));
	}
}
