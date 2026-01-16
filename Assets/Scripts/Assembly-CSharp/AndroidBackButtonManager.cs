using System.Collections.Generic;
using UnityEngine;

public class AndroidBackButtonManager : MonoSingleton<AndroidBackButtonManager>
{
	private List<AndroidBackButtonTrigger> m_triggers = new List<AndroidBackButtonTrigger>();

	public void Register(AndroidBackButtonTrigger trigger)
	{
		m_triggers.Add(trigger);
	}

	public void Unregister(AndroidBackButtonTrigger trigger)
	{
		m_triggers.Remove(trigger);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			for (int i = 0; i < m_triggers.Count && (!m_triggers[i].isActiveAndEnabled || !m_triggers[i].Process()); i++)
			{
			}
		}
	}
}
