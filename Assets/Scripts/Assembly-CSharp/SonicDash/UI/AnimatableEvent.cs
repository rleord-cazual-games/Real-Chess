using UnityEngine;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Events/Animatable Event")]
	public class AnimatableEvent : MonoBehaviour
	{
		[SerializeField]
		protected NamedUnityEvent[] m_namedEvents;

		public void TriggerEvent(string eventName)
		{
			if (string.IsNullOrEmpty(eventName))
			{
				return;
			}
			for (int i = 0; i < m_namedEvents.Length; i++)
			{
				if (m_namedEvents[i].m_eventName == eventName)
				{
					m_namedEvents[i].m_event.Invoke();
				}
			}
		}
	}
}
