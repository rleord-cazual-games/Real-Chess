using SonicDash.UI.Content;
using UnityEngine;

public class EventButton : MonoBehaviour
{
	[SerializeField]
	private int m_index;

	public int Index
	{
		get
		{
			return m_index;
		}
		set
		{
			m_index = value;
		}
	}

	public void OnClick()
	{
		if (Index < 0)
		{
			EventInfo.SetEvent(null);
		}
	}
}
