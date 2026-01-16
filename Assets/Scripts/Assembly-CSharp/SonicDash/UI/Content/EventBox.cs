using Hardlight.Localisation;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class EventBox : MonoBehaviour
	{
		[SerializeField]
		private string m_resetAnimationName = "event_reset_box";

		[SerializeField]
		private GameObject m_iconDaily;

		[SerializeField]
		private GameObject m_iconProgress;

		[SerializeField]
		private GameObject m_iconGlobal;

		[SerializeField]
		private GameObject m_iconRanking;

		[SerializeField]
		private GameObject m_textDesc;

		private void OnEnable()
		{
			ResetAnimation();
			if (MonoSingleton<EventsController>.Instance != null)
			{
				SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
				if (lastActiveEvent != null)
				{
					UpdateIcons();
					UpdateText();
				}
			}
		}

		private void ResetAnimation()
		{
			if (!string.IsNullOrEmpty(m_resetAnimationName))
			{
				Animator component = GetComponent<Animator>();
				if ((bool)component)
				{
					component.Play(m_resetAnimationName, -1, 0f);
				}
			}
		}

		private void UpdateIcons()
		{
			SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
			if (lastActiveEvent != null)
			{
				ActivateIcon(m_iconDaily, lastActiveEvent.EventClassification == EventDefinition.Classification.Daily);
				ActivateIcon(m_iconProgress, lastActiveEvent.EventClassification == EventDefinition.Classification.Progress);
				ActivateIcon(m_iconGlobal, lastActiveEvent.EventClassification == EventDefinition.Classification.Global);
				ActivateIcon(m_iconRanking, lastActiveEvent.EventClassification == EventDefinition.Classification.Ranking);
			}
		}

		private void ActivateIcon(GameObject obj, bool bActive)
		{
			if (obj != null)
			{
				obj.SetActive(bActive);
			}
		}

		private void UpdateText()
		{
			SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
			if (lastActiveEvent == null || !(m_textDesc != null))
			{
				return;
			}
			Text component = m_textDesc.GetComponent<Text>();
			if (component != null)
			{
				if (lastActiveEvent.AllProgressRewardsCompleted())
				{
					component.text = HLLanguage.Strings.GetString(LanguageStringIdentifier.EVENT_COMPLETE_HUD);
				}
				else
				{
					component.text = lastActiveEvent.Info;
				}
			}
		}
	}
}
