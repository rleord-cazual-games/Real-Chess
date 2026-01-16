using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Events/Delayed Event")]
	public class DelayedUnityEvent : MonoBehaviour
	{
		[SerializeField]
		private UnityEvent m_event = new UnityEvent();

		[SerializeField]
		private float m_delayTime;

		[SerializeField]
		private bool m_blockMultipleTriggers;

		private bool m_triggerActive;

		public void Trigger()
		{
			if (!m_blockMultipleTriggers || !m_triggerActive)
			{
				StartCoroutine(DoTrigger());
			}
		}

		private IEnumerator DoTrigger()
		{
			m_triggerActive = true;
			if (m_delayTime > 0f)
			{
				yield return StartCoroutine(Utilities.WaitForRealSeconds(m_delayTime));
			}
			m_event.Invoke();
			m_triggerActive = false;
		}
	}
}
