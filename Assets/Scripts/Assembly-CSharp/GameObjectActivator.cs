using UnityEngine;

public class GameObjectActivator : MonoBehaviour
{
	[SerializeField]
	private GameObject m_objectToActivate;

	private void Start()
	{
		if (m_objectToActivate != null)
		{
			m_objectToActivate.SetActive(true);
		}
	}
}
