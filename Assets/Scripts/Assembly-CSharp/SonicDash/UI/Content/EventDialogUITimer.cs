using Hardlight.Localisation;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	[RequireComponent(typeof(Text))]
	public class EventDialogUITimer : MonoBehaviour
	{
		[SerializeField]
		private Text m_timeLeftLabelText;

		[SerializeField]
		private bool m_isLabelDuration;

		[SerializeField]
		private DialogContentController m_contentController;

		private SonicDash.Events.Event m_event;

		private void Start()
		{
			m_event = MonoSingleton<EventsController>.Instance.GetEventWithInterstitial();
			m_timeLeftLabelText = GetComponentsInChildren<Text>()[0];
		}

		private void OnEnable()
		{
			if (m_timeLeftLabelText == null)
			{
				m_timeLeftLabelText = GetComponentsInChildren<Text>()[0];
			}
			if (m_contentController != null)
			{
				m_event = m_contentController.CurrentEvent;
			}
			if (m_event != null && m_isLabelDuration)
			{
				string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPECIAL_EVENT_DURATION);
				string arg = HLLanguage.Strings.GetString(LanguageStringIdentifier.DURATION_DAYS);
				string arg2 = m_event.Duration.Days.ToString();
				m_timeLeftLabelText.text = string.Format(format, arg2, arg);
			}
		}

		private void Update()
		{
			if (!m_isLabelDuration)
			{
				UpdateTimer();
			}
		}

		private void UpdateTimer()
		{
			if (m_event == null && m_contentController != null)
			{
				m_event = m_contentController.CurrentEvent;
			}
			if (m_timeLeftLabelText != null && m_timeLeftLabelText.gameObject.activeSelf && m_event != null)
			{
				m_timeLeftLabelText.text = m_event.TimeRemainingSimple();
			}
		}
	}
}
