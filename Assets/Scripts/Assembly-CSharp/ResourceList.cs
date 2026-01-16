using System.Collections.Generic;
using UnityEngine;

public class ResourceList : ScriptableObject
{
	[SerializeField]
	private List<string> m_items = new List<string>();

	public List<string> Items
	{
		get
		{
			return m_items;
		}
	}

	public bool Exists(string filename)
	{
		for (int i = 0; i < m_items.Count; i++)
		{
			if (m_items[i].Equals(filename))
			{
				return true;
			}
		}
		return false;
	}
}
