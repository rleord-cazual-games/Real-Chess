using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Hardlight;
using SonicDash.AgeRangeLimit;
using SonicDash.Events;
using SonicDash.FTUE;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.UI
{
	[RequireComponent(typeof(ABTesting))]
	public class InterstitialTriggerController : MonoBehaviour
	{
		[Flags]
		public enum TriggerType
		{
			OnceDaily = 1,
			TimeInterval = 2,
			NumberOfImpressions = 4,
			NumberOfRuns = 8,
			DateInterval = 0x10,
			EventActive = 0x20,
			MinimumRunsToday = 0x40,
			MinimumRunsSession = 0x80,
			FacebookLogin = 0x100,
			OnceSession = 0x200
		}

		[Flags]
		public enum LocationType
		{
			PageLocation = 1,
			AfterDailyBonus = 2
		}

		public enum WhenToShow
		{
			EnteringPage = 0,
			LeavingPage = 1
		}

		public enum IntervalType
		{
			hours = 0,
			minutes = 1,
			days = 2
		}

		private DialogPage m_thisDialogPage;

		[SerializeField]
		public DialogPageIdentifier m_pageToOpen;

		[SerializeField]
		public DialogContentController m_contentController;

		[SerializeField]
		[BitMask(typeof(TriggerType))]
		public TriggerType m_triggerType = TriggerType.OnceDaily;

		[SerializeField]
		public bool m_killSwitch;

		[SerializeField]
		public bool m_allowInFtue;

		[SerializeField]
		public string m_dialogId = string.Empty;

		[SerializeField]
		[BitMask(typeof(TriggerType))]
		public LocationType m_locationType = LocationType.PageLocation;

		[SerializeField]
		public MenuPageIdentifier m_location;

		[SerializeField]
		public WhenToShow m_locationTiming;

		[SerializeField]
		public int m_timesToShowTotal = -1;

		[SerializeField]
		public int m_minRunCount = -1;

		[SerializeField]
		public int m_intervalInRuns = -1;

		[SerializeField]
		public int m_intervalInDays = -1;

		[SerializeField]
		public float m_intervalInHours = -1f;

		[SerializeField]
		public float m_intervalInMinutes = -1f;

		[SerializeField]
		public string m_startDate = "12/11/2015 18:11";

		[SerializeField]
		public string m_endDate = "18/11/2015 18:11";

		[SerializeField]
		public int m_minRunsToday = -1;

		[SerializeField]
		public int m_minRunsSession = -1;

		[SerializeField]
		public bool m_loginCheck;

		[SerializeField]
		public bool m_priorityOverAds;

		[SerializeField]
		public bool m_showAdIfDialogNotShown;

		private int m_timesShown;

		private bool m_shownSession;

		private bool m_canShow;

		private SonicDash.Events.Event m_event;

		private DateTime m_currentDayTracking;

		private bool m_dataLoaded;

		private long m_runCountAtDate = -1L;

		private static List<InterstitialTriggerController> s_listOfDialogs;

		private void Awake()
		{
			if (s_listOfDialogs == null)
			{
				s_listOfDialogs = new List<InterstitialTriggerController>();
				s_listOfDialogs.Add(this);
			}
			else
			{
				s_listOfDialogs.Add(this);
			}
			m_thisDialogPage = GetComponent<DialogPage>();
			RegisterWithInterStitialTriggerManager();
			m_currentDayTracking = Utilities.FromUnixTime(0L);
			m_runCountAtDate = 0L;
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("MenuSystemPageClosing", this);
			HLEventDispatch.RegisterInterest("MenuSystemPageOpened", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
			if (m_showAdIfDialogNotShown)
			{
				MonoSingleton<InterstitialAdsManager>.Instance.RegisterForAds(m_dialogId, m_location.ToString());
			}
		}

		private void OnDisable()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private DateTime DialogLastShown(string key)
		{
			DateTime dateTime = Utilities.FromUnixTime(0L);
			return GetDateTimeFromDialogManagerPlayerState("DialogTimeLastShown_" + key, Utilities.FromUnixTime(0L));
		}

		private DateTime CurrentDayTracking(string key)
		{
			DateTime dateTime = Utilities.FromUnixTime(0L);
			return GetDateTimeFromDialogManagerPlayerState("DialogDateTracked_" + key, Utilities.FromUnixTime(0L));
		}

		private bool WasDialogShownToday(string key)
		{
			DateTime dateTime = DialogLastShown(key);
			DateTime now = DateTime.Now;
			if (now.Day > dateTime.Day || now.Month > dateTime.Month || now.Year > dateTime.Year)
			{
				return false;
			}
			return true;
		}

		private bool WasDialogShownInTimeSpan(string key, float timeSpan, IntervalType interval)
		{
			TimeSpan timeSpan2 = DateTime.Now - DialogLastShown(key);
			if (interval == IntervalType.hours && timeSpan2.TotalHours > (double)timeSpan)
			{
				return false;
			}
			if (interval == IntervalType.minutes && timeSpan2.TotalMinutes > (double)timeSpan)
			{
				return false;
			}
			if (interval == IntervalType.days && timeSpan2.TotalDays > (double)timeSpan)
			{
				return false;
			}
			return true;
		}

		private bool TimeRequirementsHaveBeenMet()
		{
			IntervalType intervalType = IntervalType.hours;
			if (m_intervalInHours > 0f)
			{
				intervalType = IntervalType.hours;
				if (!WasDialogShownInTimeSpan(m_dialogId, m_intervalInHours, intervalType))
				{
					return true;
				}
			}
			else if (m_intervalInMinutes > 0f)
			{
				intervalType = IntervalType.minutes;
				if (!WasDialogShownInTimeSpan(m_dialogId, m_intervalInMinutes, intervalType))
				{
					return true;
				}
			}
			else if (m_intervalInDays > 0)
			{
				intervalType = IntervalType.days;
				if (!WasDialogShownInTimeSpan(m_dialogId, m_intervalInDays, intervalType))
				{
					return true;
				}
			}
			return false;
		}

		private bool RunCountRequirementsHaveBeenMet()
		{
			long num = RunsLastShowDialog(m_dialogId);
			long num2 = CurrentRunCount();
			if (num == -1)
			{
				if (num2 >= m_minRunCount)
				{
					return true;
				}
			}
			else if (num2 - num >= m_intervalInRuns)
			{
				return true;
			}
			return false;
		}

		private long RunsLastShowDialog(string key)
		{
			return GetLongFromDialogManagerPlayerState("DialogRunLastShown_" + key, -1L);
		}

		private long CurrentRunCount()
		{
			return MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile);
		}

		private int TimesShownDialog(string key)
		{
			m_timesShown = GetIntFromDialogManagerPlayerState("DialogTimesShown_" + key, 0);
			return m_timesShown;
		}

		private bool ImpressionRequirements()
		{
			if (TimesShownDialog(m_dialogId) < m_timesToShowTotal)
			{
				return true;
			}
			return false;
		}

		private bool RunsPerSessionRequirements()
		{
			long stat = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_Session);
			if (stat >= m_minRunsSession)
			{
				return true;
			}
			return false;
		}

		private bool RunsTodayRequirements()
		{
			if (m_dataLoaded)
			{
				if ((DateTime.Now - m_currentDayTracking).TotalDays > 1.0)
				{
					m_currentDayTracking = DateTime.Now;
					m_runCountAtDate = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile);
					return false;
				}
				long num = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile) - m_runCountAtDate;
				if (num >= m_minRunsToday)
				{
					return true;
				}
				return false;
			}
			m_currentDayTracking = DateTime.Now;
			m_runCountAtDate = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile);
			return false;
		}

		private bool DateRequirements()
		{
			DateTime dateTime = Utilities.FromUnixTime(0L);
			DateTime dateTime2 = Utilities.FromUnixTime(0L);
			if (string.IsNullOrEmpty(m_startDate) || string.IsNullOrEmpty(m_endDate))
			{
				return false;
			}
			try
			{
				dateTime = DateTime.ParseExact(m_startDate, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
				dateTime2 = DateTime.ParseExact(m_endDate, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				return false;
			}
			DateTime now = DateTime.Now;
			if (now >= dateTime && now <= dateTime2)
			{
				return true;
			}
			return false;
		}

		private bool EventRequirements()
		{
			if (m_event == null)
			{
				m_event = MonoSingleton<EventsController>.Instance.GetEventWithInterstitial();
			}
			if (m_event != null && m_event.IsOpen)
			{
				return true;
			}
			return false;
		}

		private bool FacebookLoginRequirements()
		{
			if (SLPluginSocial.IsSocialLoggedIn() == m_loginCheck && !MonoSingleton<AgeLimitManager>.Instance.IsFeatureBlocked(FeatureAgeRangeGated.Social))
			{
				return true;
			}
			return false;
		}

		protected virtual void Event_MenuSystemPageClosing(MenuPage thePage)
		{
			if ((m_locationType & LocationType.PageLocation) == LocationType.PageLocation && m_location.ToString() == thePage.Identifier && m_locationTiming == WhenToShow.LeavingPage)
			{
				TryToDisplay();
			}
		}

		protected virtual void Event_MenuSystemPageOpened(MenuPage thePage)
		{
			if ((m_locationType & LocationType.PageLocation) == LocationType.PageLocation && m_location.ToString() == thePage.Identifier && m_locationTiming == WhenToShow.EnteringPage)
			{
				TryToDisplay();
			}
		}

		protected void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			if ((m_triggerType & TriggerType.MinimumRunsToday) == TriggerType.MinimumRunsToday)
			{
				propertyList.AddProperty("DialogDateTracked" + m_dialogId, m_currentDayTracking.ToString("dd/MM/yyyy HH:mm"));
				propertyList.AddProperty("RunCountAtDate" + m_dialogId, m_runCountAtDate.ToString());
			}
		}

		protected void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			if ((m_triggerType & TriggerType.MinimumRunsToday) == TriggerType.MinimumRunsToday)
			{
				if (propertyList.PropertyValid("DialogDateTracked" + m_dialogId))
				{
					string s = propertyList.AsString("DialogDateTracked" + m_dialogId);
					try
					{
						m_currentDayTracking = DateTime.ParseExact(s, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
					}
					catch (Exception)
					{
					}
				}
				else
				{
					m_currentDayTracking = Utilities.FromUnixTime(0L);
				}
				if (propertyList.PropertyValid("RunCountAtDate" + m_dialogId))
				{
					m_runCountAtDate = propertyList.AsLong("RunCountAtDate" + m_dialogId);
				}
				else
				{
					m_runCountAtDate = MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile);
				}
			}
			m_dataLoaded = true;
		}

		private bool HasPermissionToTrigger()
		{
			if ((m_triggerType & TriggerType.EventActive) == TriggerType.EventActive && m_canShow)
			{
				return true;
			}
			if ((m_triggerType & TriggerType.EventActive) != TriggerType.EventActive)
			{
				return true;
			}
			return false;
		}

		protected virtual bool TryToDisplay_Derived()
		{
			return true;
		}

		private bool TryToDisplay(bool nonEvent = false)
		{
			if (!HasPermissionToTrigger())
			{
				return false;
			}
			if (m_killSwitch)
			{
				return false;
			}
			if (!MonoSingleton<FTUEManager>.Instance.IsEventFTUEComplete() && !m_allowInFtue)
			{
				return false;
			}
			if (nonEvent && (m_locationType & LocationType.AfterDailyBonus) != LocationType.AfterDailyBonus)
			{
				return false;
			}
			if ((m_triggerType & TriggerType.OnceDaily) == TriggerType.OnceDaily && !ShouldDialogBeShownToday(m_dialogId))
			{
				return false;
			}
			if ((m_triggerType & TriggerType.TimeInterval) == TriggerType.TimeInterval && !TimeRequirementsHaveBeenMet())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.NumberOfRuns) == TriggerType.NumberOfRuns && !RunCountRequirementsHaveBeenMet())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.NumberOfImpressions) == TriggerType.NumberOfImpressions && !ImpressionRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.DateInterval) == TriggerType.DateInterval && !DateRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.MinimumRunsToday) == TriggerType.MinimumRunsToday && !RunsTodayRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.MinimumRunsSession) == TriggerType.MinimumRunsSession && !RunsPerSessionRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.FacebookLogin) == TriggerType.FacebookLogin && !FacebookLoginRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.OnceSession) == TriggerType.OnceSession && !ShouldDialogBeShownSession())
			{
				return false;
			}
			if (!TryToDisplay_Derived())
			{
				return false;
			}
			MarkDialogAsShownNow(m_dialogId);
			StartCoroutine(DelayShowDialog(0.2f));
			return true;
		}

		private IEnumerator DelayShowDialog(float seconds)
		{
			yield return new WaitForSeconds(seconds);
			while (Ads.InterstitialsShowing && !m_priorityOverAds)
			{
				yield return null;
			}
			yield return null;
			DialogSystem.Instance.EnqueuePage(m_pageToOpen);
			if (m_contentController != null)
			{
				m_contentController.SetContent(m_dialogId, m_event);
			}
			DialogShowComplete();
		}

		private int GetIntFromDialogManagerPlayerState(string key, int defaultValue)
		{
			if (PlayerState.Instance.DialogManager.ContainsKey(key))
			{
				int result = 0;
				if (int.TryParse(PlayerState.Instance.DialogManager[key], out result))
				{
					return result;
				}
			}
			return defaultValue;
		}

		private long GetLongFromDialogManagerPlayerState(string key, long defaultValue)
		{
			if (PlayerState.Instance.DialogManager.ContainsKey(key))
			{
				long result = 0L;
				if (long.TryParse(PlayerState.Instance.DialogManager[key], out result))
				{
					return result;
				}
			}
			return defaultValue;
		}

		private float GetFloatFromDialogManagerPlayerState(string key, float defaultValue)
		{
			if (PlayerState.Instance.DialogManager.ContainsKey(key))
			{
				return Convert.ToSingle(PlayerState.Instance.DialogManager[key], CultureInfo.InvariantCulture);
			}
			return defaultValue;
		}

		private DateTime GetDateTimeFromDialogManagerPlayerState(string key, DateTime defaultValue)
		{
			if (PlayerState.Instance.DialogManager.ContainsKey(key))
			{
				DateTime now = DateTime.Now;
				try
				{
					return DateTime.ParseExact(PlayerState.Instance.DialogManager[key], "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					return defaultValue;
				}
			}
			return defaultValue;
		}

		public bool ShouldDialogBeShownSession()
		{
			if (!m_shownSession)
			{
				return true;
			}
			return false;
		}

		public bool ShouldDialogBeShownToday(string key)
		{
			if (!WasDialogShownToday(key))
			{
				return true;
			}
			return false;
		}

		public void MarkDialogAsShownNow(string key)
		{
			string value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
			m_timesShown++;
			m_shownSession = true;
			using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
			{
				nonCriticalPlayerStateWriter.PlayerState.SetDialogManagerProperty("DialogTimeLastShown_" + key, value);
				nonCriticalPlayerStateWriter.PlayerState.SetDialogManagerProperty("DialogTimesShown_" + key, m_timesShown.ToString());
				nonCriticalPlayerStateWriter.PlayerState.SetDialogManagerProperty("DialogRunLastShown_" + key, CurrentRunCount().ToString());
			}
		}

		public bool TryToShow(bool nonEvent = false)
		{
			return TryToDisplay(nonEvent);
		}

		public static bool TryToShowDialog(string dialogId = "")
		{
			if (XPProgressManager.LevelUpShownSinceLastRun)
			{
				return false;
			}
			if (dialogId == string.Empty && s_listOfDialogs != null)
			{
				int i = 0;
				bool flag = false;
				for (; i < s_listOfDialogs.Count; i++)
				{
					if (flag)
					{
						break;
					}
					flag = s_listOfDialogs[i].TryToShow(true);
				}
				return flag;
			}
			if (s_listOfDialogs != null)
			{
				int j;
				for (j = 0; s_listOfDialogs[j].m_dialogId != dialogId; j++)
				{
				}
				return s_listOfDialogs[j].TryToShow(true);
			}
			return false;
		}

		public void SetPermissionToShow(bool value)
		{
			m_canShow = value;
		}

		public void SetEventInstance(SonicDash.Events.Event newEvent)
		{
			m_event = newEvent;
		}

		public bool CanShow()
		{
			if ((m_triggerType & TriggerType.OnceDaily) == TriggerType.OnceDaily && !ShouldDialogBeShownToday(m_dialogId))
			{
				return false;
			}
			if ((m_triggerType & TriggerType.TimeInterval) == TriggerType.TimeInterval && !TimeRequirementsHaveBeenMet())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.NumberOfRuns) == TriggerType.NumberOfRuns && !RunCountRequirementsHaveBeenMet())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.NumberOfImpressions) == TriggerType.NumberOfImpressions && !ImpressionRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.DateInterval) == TriggerType.DateInterval && !DateRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.MinimumRunsToday) == TriggerType.MinimumRunsToday && !RunsTodayRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.MinimumRunsSession) == TriggerType.MinimumRunsSession && !RunsPerSessionRequirements())
			{
				return false;
			}
			if ((m_triggerType & TriggerType.OnceSession) == TriggerType.OnceSession && !ShouldDialogBeShownSession())
			{
				return false;
			}
			return true;
		}

		private void RegisterWithInterStitialTriggerManager()
		{
			if (MonoSingleton<InterstitialTriggerManager>.Instance != null)
			{
				MonoSingleton<InterstitialTriggerManager>.Instance.RegisterDialogTriggers(this);
			}
		}

		private void DialogShowComplete()
		{
			MonoSingleton<InterstitialTriggerManager>.Instance.CheckDialogTriggers();
			m_canShow = false;
		}
	}
}
