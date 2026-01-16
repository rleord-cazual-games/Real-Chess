using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PTXPromoTexturePool
{
	private int m_maxPoolSize;

	private Dictionary<string, PTXPromoRefCountedTexture> m_pool;

	private Dictionary<Sprite, string> m_textureDict;

	public PTXPromoTexturePool(int poolSize)
	{
		m_maxPoolSize = poolSize;
		m_pool = new Dictionary<string, PTXPromoRefCountedTexture>();
		m_textureDict = new Dictionary<Sprite, string>();
	}

	public void AddResource(string name, Sprite tex)
	{
		m_pool[name] = new PTXPromoRefCountedTexture(tex);
		m_textureDict[tex] = name;
	}

	public Sprite GetTextureFromResource(string name)
	{
		return m_pool[name].GetTexture();
	}

	public bool IsResourceLoaded(Sprite texture)
	{
		return m_textureDict.ContainsKey(texture);
	}

	public bool IsResourceLoaded(string name)
	{
		return m_pool.ContainsKey(name);
	}

	public void CleanResourcesWithNoReferences()
	{
		if (m_pool == null || m_pool.Count <= 0)
		{
			return;
		}
		IEnumerable<KeyValuePair<string, PTXPromoRefCountedTexture>> enumerable = m_pool.Where((KeyValuePair<string, PTXPromoRefCountedTexture> f) => f.Value.GetRefCount() == 0);
		foreach (KeyValuePair<string, PTXPromoRefCountedTexture> item in enumerable)
		{
			m_pool.Remove(item.Key);
		}
	}

	public List<string> GetResourcessWithNoReference()
	{
		List<string> list = new List<string>();
		IEnumerable<KeyValuePair<string, PTXPromoRefCountedTexture>> enumerable = m_pool.Where((KeyValuePair<string, PTXPromoRefCountedTexture> f) => f.Value.GetRefCount() == 0);
		foreach (KeyValuePair<string, PTXPromoRefCountedTexture> item in enumerable)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public bool FreeUpPoolSlot(string name)
	{
		if (m_pool.ContainsKey(name))
		{
			Sprite key = m_pool[name].PeekTexture();
			m_pool.Remove(name);
			m_textureDict.Remove(key);
			return true;
		}
		return false;
	}

	public bool PoolHasFreeSpace()
	{
		return (m_maxPoolSize - m_pool.Count > 0) ? true : false;
	}

	public void ReleaseResource(Sprite texture)
	{
		if (texture != null)
		{
			string key = m_textureDict[texture];
			m_pool[key].DecrementRefCount();
		}
	}
}
