using System.Collections.Generic;

namespace HLPlugin
{
	public class TrackingEvent
	{
		private static bool m_inited;

		public static bool Inited
		{
			get
			{
				return m_inited;
			}
		}

		public static void Initialise()
		{
			AppsFlyer.setAppsFlyerKey("r3XYRja9GGyFPYRUpDVffd");
			AppsFlyer.setIsDebug(false);
			AppsFlyer.setAppID("com.sega.sonicboomandroid");
			m_inited = true;
		}

		public static void Send(string eventName, Dictionary<string, string> eventData)
		{
			AppsFlyer.trackRichEvent(eventName, eventData);
		}
	}
}
