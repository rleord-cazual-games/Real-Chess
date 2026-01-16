using System.Collections;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.UI;

public class EventsButtonContentHandler : MonoBehaviour
{
	public enum EventsButtonMode
	{
		WinRSR = 0,
		EventName = 1,
		TimerCountdown = 2,
		Max = 3
	}

	[SerializeField]
	private GameObject m_winRSR;

	[SerializeField]
	private GameObject m_eventNameDetails;

	[SerializeField]
	private RectTransform m_scrollViewport;

	[SerializeField]
	private RectTransform m_scrollContent;

	[SerializeField]
	private GameObject m_eventTimerDetails;

	[SerializeField]
	private Text m_eventNameDetailsText;

	[SerializeField]
	private Text m_eventTimerDetailsText;

	[SerializeField]
	private float m_cycleTime = 3f;

	[SerializeField]
	[Tooltip("Controls the amount of additional time given to scrolling event names that overflow the button.\nSetting to 0 will force the scroll to complete within the specified Cycle Time.")]
	[Range(0f, 1f)]
	private float m_readingSpeed = 1f;

	[SerializeField]
	[Tooltip("Two oscillations means back and forth.")]
	private int m_numberOfOscillations = 2;

	[SerializeField]
	[Tooltip("In seconds.")]
	private float m_textScrollStartEndPause = 0.5f;

	[SerializeField]
	private ScrollRect m_scrollRect;

	[SerializeField]
	private Animator m_buttonCallout;

	[SerializeField]
	private string m_buttonCalloutAnimation;

	private SonicDash.Events.Event m_bestEvent;

	private EventsButtonMode m_currentMode = EventsButtonMode.TimerCountdown;

	private Button m_button;

	private void Awake()
	{
		m_button = GetComponent<Button>();
	}

	private void OnEnable()
	{
		FindBestEventToDisplay();
	}

	private void Start()
	{
		ChooseNextMode();
		if (m_buttonCallout != null && m_buttonCalloutAnimation != null)
		{
			m_buttonCallout.Play(m_buttonCalloutAnimation);
		}
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void ChooseNextMode()
	{
		int currentMode = (int)m_currentMode;
		currentMode++;
		int num = 3;
		if (currentMode == num)
		{
			currentMode = 0;
		}
		m_currentMode = (EventsButtonMode)currentMode;
		CallAppropriateCoroutine();
	}

	private void CallAppropriateCoroutine()
	{
		switch (m_currentMode)
		{
		case EventsButtonMode.WinRSR:
			StartCoroutine(WinRSRLoop());
			break;
		case EventsButtonMode.EventName:
			StartCoroutine(EventNameLoop());
			break;
		case EventsButtonMode.TimerCountdown:
			StartCoroutine(TimerCountdownLoop());
			break;
		default:
			StartCoroutine(WinRSRLoop());
			break;
		}
	}

	private IEnumerator WinRSRLoop()
	{
		m_currentMode = EventsButtonMode.WinRSR;
		UpdateDisplayElements();
		yield return new WaitForSeconds(m_cycleTime);
		ChooseNextMode();
	}

	private IEnumerator TimerCountdownLoop()
	{
		FindBestEventToDisplay();
		if (m_bestEvent != null)
		{
			UpdateDisplayElements();
			m_currentMode = EventsButtonMode.TimerCountdown;
			float m_timer = m_cycleTime;
			while (m_timer > 0f)
			{
				m_eventTimerDetailsText.text = m_bestEvent.TimeStatus();
				m_timer -= Time.deltaTime;
				yield return null;
			}
		}
		ChooseNextMode();
	}

	private IEnumerator EventNameLoop()
	{
		FindBestEventToDisplay();
		if (m_bestEvent != null)
		{
			m_currentMode = EventsButtonMode.EventName;
			UpdateDisplayElements();
			m_eventNameDetailsText.text = m_bestEvent.Title;
			yield return new WaitForEndOfFrame();
			float m_viewportWidth = 0f;
			float m_contentWidth = 0f;
			if (m_scrollViewport != null)
			{
				m_viewportWidth = m_scrollViewport.rect.width;
			}
			if (m_scrollContent != null)
			{
				m_contentWidth = m_scrollContent.rect.width;
			}
			bool scrollFinished = true;
			float currentPosition = 0f;
			float m_scrollSpeed = m_viewportWidth * (float)m_numberOfOscillations / m_cycleTime;
			if (m_scrollSpeed == 0f)
			{
				m_scrollSpeed = 1f;
			}
			float m_adjustedCycleTime = m_cycleTime + (m_contentWidth - m_viewportWidth) / m_scrollSpeed * m_readingSpeed;
			float m_textScrollSpeed = (float)m_numberOfOscillations / m_adjustedCycleTime;
			if (m_contentWidth > m_viewportWidth)
			{
				scrollFinished = false;
				yield return new WaitForSeconds(m_textScrollStartEndPause);
			}
			else
			{
				yield return new WaitForSeconds(m_cycleTime);
			}
			while (!scrollFinished)
			{
				currentPosition += m_textScrollSpeed * Time.deltaTime;
				m_scrollRect.horizontalNormalizedPosition = Mathf.PingPong(currentPosition, 1f);
				yield return null;
				if (currentPosition > (float)m_numberOfOscillations)
				{
					scrollFinished = true;
					yield return new WaitForSeconds(m_textScrollStartEndPause);
				}
			}
		}
		ChooseNextMode();
	}

	private void FindBestEventToDisplay()
	{
		m_bestEvent = MonoSingleton<EventsController>.Instance.GetEventForLandingScreenEventButton();
	}

	private void UpdateDisplayElements()
	{
		if (m_button.interactable)
		{
			if (m_currentMode == EventsButtonMode.WinRSR)
			{
				m_winRSR.SetActive(true);
				m_eventNameDetails.SetActive(false);
				m_eventTimerDetails.SetActive(false);
			}
			else if (m_currentMode == EventsButtonMode.EventName)
			{
				m_winRSR.SetActive(false);
				m_eventNameDetails.SetActive(true);
				m_eventTimerDetails.SetActive(false);
			}
			else if (m_currentMode == EventsButtonMode.TimerCountdown)
			{
				m_winRSR.SetActive(false);
				m_eventTimerDetails.SetActive(true);
				m_eventNameDetails.SetActive(false);
			}
		}
		else
		{
			m_winRSR.SetActive(false);
			m_eventNameDetails.SetActive(false);
			m_eventTimerDetails.SetActive(false);
		}
	}
}
