using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
	[SerializeField]
	private float m_delayBeforeDestroy = 5f;

	private void Awake()
	{
		Invoke("Destroy", m_delayBeforeDestroy);
	}

	private void Destroy()
	{
		Object.Destroy(base.gameObject);
	}
}
