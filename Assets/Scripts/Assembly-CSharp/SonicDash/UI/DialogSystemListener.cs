using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Events/Dialog System Listener")]
	public class DialogSystemListener : MonoBehaviour
	{
		[SerializeField]
		protected UnityEvent m_onDialogSystemOpened = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onDialogSystemClosed = new UnityEvent();

		protected void OnEnable()
		{
			DialogSystem.Instance.OnSystemOpened += DialogSystemOpenedHandler;
			DialogSystem.Instance.OnSystemClosed += DialogSystemClosedHandler;
		}

		protected void OnDisable()
		{
			DialogSystem.Instance.OnSystemOpened -= DialogSystemOpenedHandler;
			DialogSystem.Instance.OnSystemClosed -= DialogSystemClosedHandler;
		}

		private void DialogSystemOpenedHandler()
		{
			m_onDialogSystemOpened.Invoke();
		}

		private void DialogSystemClosedHandler()
		{
			m_onDialogSystemClosed.Invoke();
		}
	}
}
