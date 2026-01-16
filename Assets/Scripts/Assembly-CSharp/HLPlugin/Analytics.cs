using UnityEngine;

namespace HLPlugin
{
	public class Analytics
	{
		private const string c_analyticsInterface = "com.sega.sonicboomandroid.plugin.analytics.HLAnalyticsInterface";

		private const string c_analyticsEvent = "com.sega.sonicboomandroid.plugin.analytics.AnalyticsEvent";

		private const string c_AddParameter = "AddParameter";

		private const string c_SendEvent = "SendEvent";

		public static void Init()
		{
		}

		public static void SetTouchMetricsScreenAndActivity(bool active, string currentScreen)
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.analytics.HLAnalyticsInterface");
				androidJavaClass.CallStatic("SetTouchMetricsScreenAndActivity", active, currentScreen);
			}
			catch (AndroidJavaException)
			{
			}
		}

		public static void SendTelemetryEvent(TelemetryEvent telemetryEvent)
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.analytics.HLAnalyticsInterface");
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.sega.sonicboomandroid.plugin.analytics.AnalyticsEvent", telemetryEvent.EventType);
				for (int i = 0; i < telemetryEvent.Parameters.Count; i++)
				{
					TelemetryEvent.ParameterPair parameterPair = telemetryEvent.Parameters[i];
					androidJavaObject.Call("AddParameter", parameterPair.Key, parameterPair.Value);
				}
				androidJavaClass.CallStatic("SendEvent", androidJavaObject);
			}
			catch (AndroidJavaException)
			{
			}
		}

		public static void InitialSLSessionInfo(bool isDistribution, string playerID, string facebookID, string gamecenterID, string vipTimeRemaining, string sessionIndex, string deepLinkId)
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.analytics.HLAnalyticsInterface");
				androidJavaClass.CallStatic("InitialSLSessionInfo", isDistribution, playerID, facebookID, gamecenterID, vipTimeRemaining, sessionIndex, deepLinkId);
			}
			catch (AndroidJavaException)
			{
			}
		}

		public static void FinalSLSessionInfo(string playerID, string facebookID, string gamecenterID, string sessionLength, string playTime, string graphicSettings, string inboxVisits, string age, string ageRange)
		{
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.analytics.HLAnalyticsInterface");
				androidJavaClass.CallStatic("FinalSLSessionInfo", playerID, facebookID, gamecenterID, sessionLength, playTime, graphicSettings, inboxVisits, age, ageRange);
			}
			catch (AndroidJavaException)
			{
			}
		}
	}
}
