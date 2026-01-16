using Hardlight.UI;
using UnityEngine;
using UnityEngine.UI;

public class EventInfoThemeUpdater : MonoBehaviour
{
	[SerializeField]
	private GameObject m_eventRewardsContainer;

	[SerializeField]
	private GameObject m_eventProgressArrowContainer;

	[SerializeField]
	private GameObject m_eventProgressComplete;

	[SerializeField]
	private Image m_header_specialBackgroundImage;

	[SerializeField]
	private Hardlight.UI.Gradient m_header_backgroundGradient;

	[SerializeField]
	private Hardlight.UI.Gradient m_header_specialBackgroundGradient;

	[SerializeField]
	private GameObject m_header_prizeContainer;

	[SerializeField]
	private Image m_header_specialImage;

	[SerializeField]
	private Text m_header_titleText;

	[SerializeField]
	private Text m_header_percentCompleteText;

	[SerializeField]
	private Text m_header_rewardText;

	[SerializeField]
	private Transform m_header_customPrefabContainerObject;

	private GameObject m_header_instancedPrefab;

	private GameObject m_lastPrefabInstanced;

	[SerializeField]
	private Hardlight.UI.Gradient m_page_backgroundGradient;

	public void ApplyTheme(EventStateThemeSetting themeSettings)
	{
		if (themeSettings != null)
		{
			UpdateHeaderContent(themeSettings);
			UpdateProgressArrowContent(themeSettings);
			UpdateRewardListContent(themeSettings);
			UpdatePageContent(themeSettings);
		}
	}

	private void UpdateHeaderContent(EventStateThemeSetting themeSettings)
	{
		if (themeSettings.m_page_backgroundPrefabActive && themeSettings.m_page_backgroundPrefab != null)
		{
			if (m_lastPrefabInstanced != themeSettings.m_page_backgroundPrefab)
			{
				m_lastPrefabInstanced = themeSettings.m_page_backgroundPrefab;
				m_header_instancedPrefab = Object.Instantiate(themeSettings.m_page_backgroundPrefab);
				m_header_instancedPrefab.transform.SetParent(m_header_customPrefabContainerObject, false);
			}
		}
		else if (m_header_instancedPrefab != null)
		{
			Object.Destroy(m_header_instancedPrefab);
		}
		m_header_specialBackgroundImage.gameObject.SetActive(themeSettings.m_page_backgroundImageActive);
		if (themeSettings.m_page_backgroundImage != null)
		{
			m_header_specialBackgroundImage.sprite = themeSettings.m_page_backgroundImage;
		}
		m_header_backgroundGradient.StartColour = themeSettings.m_page_header_StartColour;
		m_header_backgroundGradient.EndColour = themeSettings.m_page_header_EndColour;
		m_header_specialBackgroundGradient.StartColour = themeSettings.m_page_header_StartColour;
		m_header_specialBackgroundGradient.EndColour = themeSettings.m_page_header_EndColour;
		if (themeSettings.m_page_specialImageActive && themeSettings.m_banner_specialImage != null)
		{
			m_header_specialImage.sprite = themeSettings.m_banner_specialImage;
			m_header_specialImage.gameObject.SetActive(themeSettings.m_page_specialImageActive);
			m_header_prizeContainer.SetActive(false);
		}
		else
		{
			m_header_prizeContainer.SetActive(themeSettings.m_page_prizeImageActive);
			m_header_specialImage.gameObject.SetActive(false);
		}
		m_header_titleText.color = themeSettings.m_banner_textColour;
		m_header_percentCompleteText.color = themeSettings.m_banner_textColour;
		m_header_rewardText.color = themeSettings.m_banner_textColour;
	}

	private void UpdateRewardListContent(EventStateThemeSetting themeSettings)
	{
		if (!(m_eventRewardsContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_eventRewardsContainer.transform.childCount; i++)
		{
			Transform child = m_eventRewardsContainer.transform.GetChild(i);
			if (child != null)
			{
				EventInfoRewardThemeUpdate component = child.GetComponent<EventInfoRewardThemeUpdate>();
				if (component != null)
				{
					component.SetContent(themeSettings);
				}
			}
		}
	}

	private void UpdateProgressArrowContent(EventStateThemeSetting themeSettings)
	{
		if (m_eventProgressArrowContainer != null)
		{
			for (int i = 0; i < m_eventProgressArrowContainer.transform.childCount; i++)
			{
				Transform child = m_eventProgressArrowContainer.transform.GetChild(i);
				if (child != null)
				{
					EventInfoProgressThemeUpdater component = child.GetComponent<EventInfoProgressThemeUpdater>();
					if (component != null)
					{
						component.SetContent(themeSettings);
					}
				}
			}
		}
		if (m_eventProgressComplete != null)
		{
			EventInfoProgressThemeUpdater component2 = m_eventProgressComplete.GetComponent<EventInfoProgressThemeUpdater>();
			if (component2 != null)
			{
				component2.SetContent(themeSettings);
			}
		}
	}

	private void UpdatePageContent(EventStateThemeSetting themeSettings)
	{
		m_page_backgroundGradient.StartColour = themeSettings.m_page_background_startColour;
		m_page_backgroundGradient.EndColour = themeSettings.m_page_background_endColour;
	}
}
