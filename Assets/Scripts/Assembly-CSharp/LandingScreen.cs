using SonicDash.Events;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

public class LandingScreen : MonoBehaviour
{
	[SerializeField]
	private Button m_characterSelectLeft;

	[SerializeField]
	private Button m_characterSelectCentre;

	[SerializeField]
	private Button m_characterSelectRight;

	[SerializeField]
	private PropertyReference m_eventNotification;

	[SerializeField]
	private PropertyReference m_eventCount;

	private void Awake()
	{
		if (m_characterSelectLeft != null)
		{
			m_characterSelectLeft.onClick.AddListener(OnCharacterLeftClicked);
		}
		if (m_characterSelectCentre != null)
		{
			m_characterSelectCentre.onClick.AddListener(OnCharacterCentreClicked);
		}
		if (m_characterSelectRight != null)
		{
			m_characterSelectRight.onClick.AddListener(OnCharacterRightClicked);
		}
	}

	public void RefreshEventsNotification()
	{
		if (MonoSingleton<EventsController>.Instance.GetNewEventCount() > 0)
		{
			if (m_eventNotification != null)
			{
				m_eventNotification.Set(true);
			}
			if (m_eventCount != null)
			{
				m_eventCount.Set(MonoSingleton<EventsController>.Instance.GetNewEventCount().ToString());
			}
		}
		else if (m_eventNotification != null)
		{
			m_eventNotification.Set(false);
		}
	}

	public void OnCharacterLeftClicked()
	{
		CharacterSelectPage.ScreenSelectMode = CharacterSelectPage.SelectMode.CharacterLeft;
	}

	public void OnCharacterCentreClicked()
	{
		CharacterSelectPage.ScreenSelectMode = CharacterSelectPage.SelectMode.CharacterCentre;
	}

	public void OnCharacterRightClicked()
	{
		CharacterSelectPage.ScreenSelectMode = CharacterSelectPage.SelectMode.CharacterRight;
	}
}
