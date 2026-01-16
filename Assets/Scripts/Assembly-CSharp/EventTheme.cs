using System;
using System.Collections.Generic;

[Serializable]
public class EventTheme
{
	public string m_name = "EventTheme";

	public string m_themeId = "default";

	public List<EventThemeContainer> m_themeSettings;
}
