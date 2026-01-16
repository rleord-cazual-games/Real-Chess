using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ServerConnectionButtonHelper : MonoBehaviour
{
	private Button m_button;

	private void Awake()
	{
		m_button = GetComponent<Button>();
	}

	private void Update()
	{
		if (m_button != null)
		{
			m_button.interactable = ServerDispatch.GetConnectionState() != ServerDispatch.ConnectionState.NoInternet;
		}
	}
}
