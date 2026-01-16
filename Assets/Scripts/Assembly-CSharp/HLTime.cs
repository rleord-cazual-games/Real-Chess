using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class HLTime : MonoBehaviour
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[PlayerStateStruct]
	public struct HLDateTime
	{
		public DateTime CurrentTime { get; set; }

		public bool IsTrustedTime { get; set; }
	}

	public const string HLDateTimeStringFormat = "dd/MM/yyyy HH:mm";

	public const string HLDateStringFormat = "dd/MM/yyyy";

	private static DateTime s_currentTime = DateTime.UtcNow;

	private static HLDateTime s_currentHLTime = default(HLDateTime);

	private bool m_shouldUpdate;

	public static bool IsTrustedTime { get; private set; }

	public static bool ServerContacted { get; set; }

	private static HLTime Instance { get; set; }

	public static HLDateTime GetCurrentTime()
	{
		if (IsTrustedTime)
		{
			s_currentHLTime.CurrentTime = s_currentTime;
		}
		else
		{
			s_currentHLTime.CurrentTime = DateTime.UtcNow;
		}
		s_currentHLTime.IsTrustedTime = IsTrustedTime;
		return s_currentHLTime;
	}

	public static void UpdateTimeFromTrustedSource(long milisecons, bool valid)
	{
		if (valid)
		{
			s_currentTime = new DateTime(1970, 1, 1).AddMilliseconds(milisecons);
			Instance.m_shouldUpdate = true;
			IsTrustedTime = true;
		}
		ServerContacted = true;
	}

	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			m_shouldUpdate = false;
			IsTrustedTime = false;
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		if (m_shouldUpdate)
		{
			s_currentTime = s_currentTime.AddTicks((long)(Time.unscaledDeltaTime * 10000000f));
		}
	}
}
