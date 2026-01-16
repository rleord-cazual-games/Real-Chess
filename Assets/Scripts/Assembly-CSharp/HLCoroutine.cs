using UnityEngine;

public class HLCoroutine : MonoBehaviour
{
	private static HLCoroutine m_instance;

	public static HLCoroutine Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new GameObject("HLCoroutine", typeof(HLCoroutine)).GetComponent<HLCoroutine>();
				Object.DontDestroyOnLoad(m_instance);
			}
			return m_instance;
		}
	}

	public static bool IsInstanceNull()
	{
		return m_instance == null;
	}
}
