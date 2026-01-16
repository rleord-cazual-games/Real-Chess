using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviourEvents : MonoBehaviour
{
	[SerializeField]
	private UnityEvent m_onEnable = new UnityEvent();

	[SerializeField]
	private UnityEvent m_onDisable = new UnityEvent();

	protected void OnEnable()
	{
		m_onEnable.Invoke();
	}

	protected void OnDisable()
	{
		m_onDisable.Invoke();
	}
}
