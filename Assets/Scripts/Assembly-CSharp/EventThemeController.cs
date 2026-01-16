using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class EventThemeController : MonoSingleton<EventThemeController>
{
	[SerializeField]
	private bool m_enableThemePreview;

	[SerializeField]
	private string m_overideThemeId = "shadow";

	[SerializeField]
	private List<EventTheme> m_eventThemes;

	private string m_defaultThemeId = "default";

	public static string m_eventInfoMenuStateId = "info";

	protected override void Awake()
	{
		base.Awake();
	}

	public EventStateThemeSetting GetThemeSettings(string themeState, string themeId)
	{
		EventStateThemeSetting eventStateThemeSetting = SearchForThemeSettings(themeState, themeId);
		if (eventStateThemeSetting == null)
		{
			eventStateThemeSetting = SearchForThemeSettings(themeState, m_defaultThemeId);
		}
		return eventStateThemeSetting;
	}

	private EventStateThemeSetting SearchForThemeSettings(string themeState, string themeId)
	{
		for (int i = 0; i < m_eventThemes.Count; i++)
		{
			if (!(m_eventThemes[i].m_themeId == themeId) || m_eventThemes[i].m_themeSettings == null)
			{
				continue;
			}
			for (int j = 0; j < m_eventThemes[i].m_themeSettings.Count; j++)
			{
				if (m_eventThemes[i].m_themeSettings[j].m_name == themeState && themeState != null)
				{
					return m_eventThemes[i].m_themeSettings[j].m_visualSettings;
				}
			}
		}
		return null;
	}
}
