using UnityEngine;

public class ABGameObjectDestroyer : MonoBehaviour
{
	[SerializeField]
	private bool m_destroyGameObject;

	private void Update()
	{
		if (m_destroyGameObject)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
