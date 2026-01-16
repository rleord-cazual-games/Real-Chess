using System;
using System.Collections;
using SonicDash.Events;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class IngameEvent : MonoBehaviour
	{
		[Serializable]
		public class EventDetails
		{
			[SerializeField]
			public GameObject m_event;

			[SerializeField]
			public AnimationClip m_startAnim;

			[SerializeField]
			public AnimationClip m_leaveAnim;
		}

		[SerializeField]
		public EventDetails m_singleEvent;

		[SerializeField]
		private float m_timeBetweenPanels = 1f;

		[SerializeField]
		private float m_timePanelsOnScreen = 3f;

		private bool m_showEvents;

		public string EventName
		{
			get
			{
				if (MonoSingleton<EventsController>.Instance != null && MonoSingleton<EventsController>.Instance.LastActiveEvent != null)
				{
					return MonoSingleton<EventsController>.Instance.LastActiveEvent.Title;
				}
				return string.Empty;
			}
			private set
			{
			}
		}

		public void ShowEvents()
		{
			m_showEvents = true;
			EventDetails singleEvent = m_singleEvent;
			if (singleEvent != null)
			{
				StartCoroutine(ShowEvent(singleEvent, null));
				StartCoroutine(HideEvent(singleEvent, null));
			}
		}

		public void HideEvents()
		{
			m_showEvents = false;
			if (m_singleEvent != null)
			{
				m_singleEvent.m_event.SetActive(false);
			}
		}

		public IEnumerator ShowEvent(EventDetails thisEvent, EventDetails nextEvent)
		{
			if (!m_showEvents)
			{
				yield break;
			}
			if (thisEvent != null && thisEvent.m_event != null)
			{
				thisEvent.m_event.SetActive(true);
				if (thisEvent.m_startAnim != null)
				{
					Animator component = thisEvent.m_event.GetComponent<Animator>();
					if (component != null)
					{
						component.Play(thisEvent.m_startAnim.name, 0, 0f);
					}
				}
			}
			if (nextEvent != null)
			{
				yield return new WaitForSeconds(m_timeBetweenPanels);
				StartCoroutine(ShowEvent(nextEvent, null));
			}
		}

		public IEnumerator HideEvent(EventDetails thisEvent, EventDetails nextEvent)
		{
			if (nextEvent != null)
			{
				StartCoroutine(HideEvent(nextEvent, null));
			}
			if (thisEvent == null)
			{
				yield break;
			}
			if (m_showEvents)
			{
				yield return new WaitForSeconds(m_timePanelsOnScreen);
				if (thisEvent.m_leaveAnim != null)
				{
					Animator eventAnimator = thisEvent.m_event.GetComponent<Animator>();
					if (eventAnimator != null)
					{
						eventAnimator.Play(thisEvent.m_leaveAnim.name, 0, 0f);
					}
					float length = thisEvent.m_leaveAnim.length;
					yield return new WaitForSeconds(length);
				}
			}
			if (thisEvent.m_event != null)
			{
				thisEvent.m_event.SetActive(false);
			}
		}
	}
}
