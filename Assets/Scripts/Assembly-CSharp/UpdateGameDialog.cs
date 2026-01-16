using SonicDash;
using UnityEngine;

public class UpdateGameDialog : MonoBehaviour
{
	private bool m_allowPlayToContinue;

	public bool AllowPlayToContinue
	{
		get
		{
			return m_allowPlayToContinue;
		}
		private set
		{
			m_allowPlayToContinue = value;
		}
	}

	public void Setup()
	{
		m_allowPlayToContinue = false;
	}

	public void OpenAppStore()
	{
		Application.OpenURL(MonoSingleton<RateUs>.Instance.StoreURL);
	}
}
