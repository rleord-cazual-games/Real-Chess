using System;

namespace SonicDash.UI.Content
{
	[Serializable]
	public class StateToThemeMapping
	{
		public string m_name = "default";

		public EventBanner.EventBannerState m_eventState;

		public string m_themeState = "active";
	}
}
