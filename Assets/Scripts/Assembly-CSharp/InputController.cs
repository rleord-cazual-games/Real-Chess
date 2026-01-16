using UnityEngine;

public class InputController : MonoBehaviour
{
	[SerializeField]
	private float m_doubleTapTimeLimit = 0.5f;

	private void Start()
	{
		SimpleGestureMonitor.Instance.DoubleTapTimeLimit = m_doubleTapTimeLimit;
	}

	private void Update()
	{
		SimpleGestureMonitor.Instance.Update();
	}
}
