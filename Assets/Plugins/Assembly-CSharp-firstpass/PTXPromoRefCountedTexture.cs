using UnityEngine;

public class PTXPromoRefCountedTexture
{
	private Sprite m_texture;

	private int m_refCount;

	public PTXPromoRefCountedTexture(Sprite tex)
	{
		m_texture = tex;
	}

	public void DecrementRefCount()
	{
		m_refCount--;
	}

	public Sprite PeekTexture()
	{
		return m_texture;
	}

	public Sprite GetTexture()
	{
		m_refCount++;
		return m_texture;
	}

	public int GetRefCount()
	{
		return m_refCount;
	}
}
