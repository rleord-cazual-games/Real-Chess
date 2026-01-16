using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Events/Menu System Listener")]
	public class MenuSystemListener : MonoBehaviour
	{
		[SerializeField]
		protected UnityEvent m_onMenuSystemOpened = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onMenuSystemClosed = new UnityEvent();

		protected void OnEnable()
		{
			MenuSystem.Instance.OnSystemOpened += MenuSystemOpenedHandler;
			MenuSystem.Instance.OnSystemClosed += MenuSystemClosedHandler;
		}

		protected void OnDisable()
		{
			MenuSystem.Instance.OnSystemOpened -= MenuSystemOpenedHandler;
			MenuSystem.Instance.OnSystemClosed -= MenuSystemClosedHandler;
		}

		private void MenuSystemOpenedHandler()
		{
			m_onMenuSystemOpened.Invoke();
		}

		private void MenuSystemClosedHandler()
		{
			m_onMenuSystemClosed.Invoke();
		}
	}
}
