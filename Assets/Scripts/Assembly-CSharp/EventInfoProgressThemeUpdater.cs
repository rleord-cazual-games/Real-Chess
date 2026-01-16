using Hardlight.UI;
using UnityEngine;
using UnityEngine.UI;

public class EventInfoProgressThemeUpdater : MonoBehaviour
{
	[SerializeField]
	private Hardlight.UI.Gradient m_complete_innerCircle;

	[SerializeField]
	private Hardlight.UI.Gradient m_complete_outerCircle;

	[SerializeField]
	private Text m_complete_numberText;

	[SerializeField]
	private Hardlight.UI.Gradient m_inProgress_innerCircle;

	[SerializeField]
	private Text m_inProgress_numberText;

	public void SetContent(EventStateThemeSetting activeThemeSettings)
	{
		if (activeThemeSettings != null)
		{
			if ((bool)m_complete_numberText)
			{
				m_complete_numberText.color = activeThemeSettings.m_page_progressMarkerComplete_TextColour;
			}
			if ((bool)m_complete_innerCircle)
			{
				m_complete_innerCircle.StartColour = activeThemeSettings.m_page_progressMarkerComplete_StartColour;
			}
			if ((bool)m_complete_innerCircle)
			{
				m_complete_innerCircle.EndColour = activeThemeSettings.m_page_progressMarkerComplete_EndColour;
			}
			if ((bool)m_complete_outerCircle)
			{
				m_complete_outerCircle.StartColour = activeThemeSettings.m_page_progressMarkerOutline_StartColour;
			}
			if ((bool)m_complete_outerCircle)
			{
				m_complete_outerCircle.EndColour = activeThemeSettings.m_page_progressMarkerOutline_EndColour;
			}
			if ((bool)m_inProgress_numberText)
			{
				m_inProgress_numberText.color = activeThemeSettings.m_banner_textSecondaryColour;
			}
			if ((bool)m_inProgress_innerCircle)
			{
				m_inProgress_innerCircle.StartColour = activeThemeSettings.m_page_progressMarker_StartColour;
			}
			if ((bool)m_inProgress_innerCircle)
			{
				m_inProgress_innerCircle.EndColour = activeThemeSettings.m_page_progressMarker_EndColour;
			}
		}
	}
}
