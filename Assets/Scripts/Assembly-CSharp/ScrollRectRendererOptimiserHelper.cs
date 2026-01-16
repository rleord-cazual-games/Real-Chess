using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollRectRendererOptimiserHelper : MonoBehaviour
{
	private List<Graphic> m_graphics;

	public void SetEnabled(bool enabled)
	{
		if (m_graphics == null)
		{
			m_graphics = new List<Graphic>(base.gameObject.GetComponentsInChildren<Graphic>(true));
		}
		if (m_graphics == null)
		{
			return;
		}
		for (int i = 0; i < m_graphics.Count; i++)
		{
			if (m_graphics[i] != null)
			{
				m_graphics[i].enabled = enabled;
			}
		}
	}

	private void Awake()
	{
		m_graphics = new List<Graphic>(base.gameObject.GetComponentsInChildren<Graphic>(true));
	}
}
