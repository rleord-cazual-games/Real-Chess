using System;
using System.Collections.Generic;
using System.Globalization;
using CTNetTypes;
using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Missions;

namespace SonicDash.Events
{
	public class EventDefinition
	{
		public enum Classification
		{
			Progress = 0,
			Ranking = 1,
			Daily = 2,
			Global = 3
		}

		public enum State
		{
			Inactive = 0,
			Open = 1,
			Closed = 2
		}

		private const string c_theme = "theme";

		private const string c_zones = "zones";

		private const string c_boss = "boss";

		private const string c_timeLimit = "timelimit";

		private const string c_track = "track";

		private const string c_showinterstitial = "showinterstitial";

		private const string c_hidden = "hidden";

		private const string c_contentid = "contentid";

		private const string c_priority = "priority";

		private const string c_tutorialStringTop = "tutorialstringtop";

		private const string c_tutorialStringBottom = "tutorialstringbottom";

		private const string c_updateScoreNotAdd = "updatescorenotadd";

		private static string SaveProperty_EventId = "Event_Id";

		private static string SaveProperty_EventDisplaySlot = "Event_DisplaySlot";

		private static string SaveProperty_EventCriteria = "Event_Criteria";

		private static string SaveProperty_EventClassification = "Event_Classification";

		private static string SaveProperty_EventRequiredXP = "Event_RequiredXP";

		private static string SaveProperty_EventRequiredCharacter = "Event_Character";

		private static string SaveProperty_EventSpecialLineUp = "Event_SpecialLineUp";

		private static string SaveProperty_EventTitle = "Event_Title";

		private static string SaveProperty_EventInfo = "Event_Info";

		private static string SaveProperty_EventBannerImage = "Event_BannerImage";

		private static string SaveProperty_EventCost = "Event_Cost";

		private static string SaveProperty_EventStart = "Event_Start";

		private static string SaveProperty_EventExpiry = "Event_Expiry";

		private static string SaveProperty_EventState = "Event_State";

		private static string SaveProperty_EventNumProgressRewards = "Event_NumProgressRewards";

		private static string SaveProperty_EventProgressRewardName = "ProgressReward_";

		private static string SaveProperty_EventNumRankingRewards = "Event_NumRankingRewards";

		private static string SaveProperty_EventRankingRewardName = "RankingReward_";

		private static string SaveProperty_EventParameterKey = "EventParamKey_";

		private static string SaveProperty_EventParameterVal = "EventParamVal_";

		private Classification m_classification;

		private CharacterDefines.Type m_requiredCharacter;

		private CharacterDefines.Type[] m_specialLineUp = new CharacterDefines.Type[3];

		private string m_title = "Event";

		private string m_info = "Objective";

		private string m_bannerImage = string.Empty;

		private string m_cachedTitle;

		private int m_cost = 1;

		private int m_eventId = -1;

		private int m_displaySlot;

		private int m_requiredXP;

		private State m_state;

		private MissionCriteria m_criteria;

		private EventReward[] m_progressRewards;

		private EventReward[] m_rankingRewards;

		private DateTime m_expiry;

		private DateTime m_startTime;

		private Dictionary<string, string> m_parameters;

		public Classification EventClassification
		{
			get
			{
				return m_classification;
			}
		}

		public MissionCriteria Criteria
		{
			get
			{
				return m_criteria;
			}
		}

		public int RequiredXP
		{
			get
			{
				return m_requiredXP;
			}
		}

		public CharacterDefines.Type RequiredCharacter
		{
			get
			{
				return m_requiredCharacter;
			}
		}

		public CharacterDefines.Type[] SpecialLineUp
		{
			get
			{
				return m_specialLineUp;
			}
		}

		public bool HasSpecialLineUp
		{
			get
			{
				return m_specialLineUp[1] != CharacterDefines.Type.None;
			}
		}

		public string SpecialZones
		{
			get
			{
				return GetRawParameter("zones");
			}
		}

		public string SpecialBoss
		{
			get
			{
				return GetRawParameter("boss");
			}
		}

		public string TimeLimit
		{
			get
			{
				return GetRawParameter("timelimit");
			}
		}

		public string Track
		{
			get
			{
				return GetRawParameter("track");
			}
		}

		public string SpecialTheme
		{
			get
			{
				return GetRawParameter("theme");
			}
		}

		public bool ShowInterstitial
		{
			get
			{
				return StringToBool(GetRawParameter("showinterstitial"));
			}
		}

		public bool IsHiddenEvent
		{
			get
			{
				string rawParameter = GetRawParameter("hidden");
				return StringToBool(rawParameter);
			}
		}

		public string ContentId
		{
			get
			{
				return GetRawParameter("contentid");
			}
		}

		public int Priority
		{
			get
			{
				return StringToInt(GetRawParameter("priority"));
			}
		}

		public string TutorialStringTop
		{
			get
			{
				return GetRawParameter("tutorialstringtop");
			}
		}

		public string TutorialStringBottom
		{
			get
			{
				return GetRawParameter("tutorialstringbottom");
			}
		}

		public bool UpdateScoreNotAdd
		{
			get
			{
				return StringToBool(GetRawParameter("updatescorenotadd"));
			}
		}

		public string Title
		{
			get
			{
				if (HLLanguage.Strings == null)
				{
					return string.Empty;
				}
				if (m_cachedTitle == null)
				{
					string text = null;
					if (string.IsNullOrEmpty(m_title))
					{
						switch (EventClassification)
						{
						case Classification.Daily:
							text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DAILY_EVENT);
							break;
						case Classification.Progress:
							text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PROGRESS_EVENT);
							break;
						case Classification.Ranking:
							text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_RANKING_EVENT);
							break;
						case Classification.Global:
							text = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_GLOBAL_EVENT);
							break;
						}
						if (text != null)
						{
							m_cachedTitle = text;
						}
					}
					else
					{
						try
						{
							LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), m_title);
							text = HLLanguage.Strings.GetString(stringID);
						}
						catch
						{
							text = m_title;
						}
						if (text != null)
						{
							m_cachedTitle = string.Format(text, Target);
						}
					}
				}
				return m_cachedTitle;
			}
		}

		public string Goal
		{
			get
			{
				return m_criteria.GoalText;
			}
		}

		public string Info
		{
			get
			{
				return m_info;
			}
		}

		public string BannerImage
		{
			get
			{
				return m_bannerImage;
			}
		}

		public int Cost
		{
			get
			{
				return m_cost;
			}
		}

		public int EventId
		{
			get
			{
				return m_eventId;
			}
		}

		public int DisplaySlot
		{
			get
			{
				return m_displaySlot;
			}
		}

		public EventReward[] ProgressRewards
		{
			get
			{
				return m_progressRewards;
			}
		}

		public EventReward[] RankingRewards
		{
			get
			{
				return m_rankingRewards;
			}
		}

		public DateTime Expiry
		{
			get
			{
				return m_expiry;
			}
		}

		public bool IsValid
		{
			get
			{
				return m_eventId > 0;
			}
		}

		public bool IsOpen
		{
			get
			{
				return m_state == State.Open;
			}
		}

		public bool IsClosed
		{
			get
			{
				return m_state == State.Closed;
			}
		}

		public TimeSpan TimeUntilStart
		{
			get
			{
				return m_startTime - HLTime.GetCurrentTime().CurrentTime;
			}
		}

		public TimeSpan Duration
		{
			get
			{
				if (EventClassification == Classification.Daily)
				{
					return new TimeSpan(24, 0, 0);
				}
				return m_expiry - m_startTime;
			}
		}

		public int Target
		{
			get
			{
				if (m_progressRewards != null && m_progressRewards.Length > 0)
				{
					return m_progressRewards[m_progressRewards.Length - 1].Threshold;
				}
				return 0;
			}
		}

		private int StringToInt(string inputString)
		{
			bool flag = false;
			int result = -1;
			if (inputString != null)
			{
				if (int.TryParse(inputString, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
				{
					return result;
				}
				return -1;
			}
			return -1;
		}

		private bool StringToBool(string inputString)
		{
			bool flag = false;
			if (inputString != null)
			{
				return inputString.Contains("true");
			}
			return false;
		}

		public string GetRawParameter(string key)
		{
			if (m_parameters == null)
			{
				return null;
			}
			string value = null;
			if (m_parameters.TryGetValue(key, out value))
			{
				return value;
			}
			return null;
		}

		public bool IsMiniProgress()
		{
			if (EventClassification == Classification.Progress && Duration.TotalHours < (double)MonoSingleton<EventsController>.Instance.MiniProgressEventThresholdTimeInHours)
			{
				return true;
			}
			return false;
		}

		public void CreateFromServerData(EventDef serverData)
		{
			m_criteria = MonoSingleton<MissionManager>.Instance.FindMissionCriteria(serverData.ScoringStat);
			Classification[] array = (Classification[])Enum.GetValues(typeof(Classification));
			if (serverData.Type >= 0 && serverData.Type < array.Length)
			{
				m_classification = array[serverData.Type];
			}
			CharacterDefines.Type[] array2 = (CharacterDefines.Type[])Enum.GetValues(typeof(CharacterDefines.Type));
			m_requiredCharacter = CharacterDefines.Type.None;
			if (serverData.RequiredCharacter != null)
			{
				m_requiredCharacter = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(serverData.RequiredCharacter));
			}
			m_specialLineUp[0] = CharacterDefines.Type.None;
			m_specialLineUp[1] = CharacterDefines.Type.None;
			m_specialLineUp[2] = CharacterDefines.Type.None;
			if (serverData.SpecialLineUp != null)
			{
				string[] specialLineUp = serverData.SpecialLineUp.Split(',');
				switch (specialLineUp.Length)
				{
				case 1:
					m_specialLineUp[1] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(specialLineUp[0]));
					break;
				case 2:
					m_specialLineUp[1] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(specialLineUp[0]));
					m_specialLineUp[0] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(specialLineUp[1]));
					break;
				default:
					m_specialLineUp[0] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(specialLineUp[0]));
					m_specialLineUp[1] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(specialLineUp[1]));
					m_specialLineUp[2] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(specialLineUp[2]));
					break;
				case 0:
					break;
				}
			}
			m_title = serverData.Title;
			m_cachedTitle = null;
			m_info = serverData.Info;
			m_cost = serverData.Cost;
			m_eventId = serverData.EventId;
			m_displaySlot = serverData.DisplaySlot;
			m_requiredXP = serverData.RequiredXP;
			if (m_classification == Classification.Daily)
			{
				long startTimeUTC = serverData.StartTimeUTC;
				DateTime dateTime = Utilities.FromUnixTime(startTimeUTC);
				TimeSpan utcOffset = TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
				m_startTime = dateTime - utcOffset;
				m_expiry = m_startTime.AddDays(1.0);
			}
			else
			{
				long startTimeUTC2 = serverData.StartTimeUTC;
				m_startTime = Utilities.FromUnixTime(startTimeUTC2);
				long endTimeUTC = serverData.EndTimeUTC;
				m_expiry = Utilities.FromUnixTime(endTimeUTC);
			}
			State[] array3 = (State[])Enum.GetValues(typeof(State));
			if (serverData.State >= 0 && serverData.State < array3.Length)
			{
				m_state = array3[serverData.State];
			}
			EventRewardDef[] progressRewards = serverData.ProgressRewards;
			if (progressRewards.Length > 0)
			{
				m_progressRewards = new EventReward[progressRewards.Length];
				int num = 0;
				for (int num2 = 0; num2 < progressRewards.Length; num2++)
				{
					EventReward eventReward = new EventReward();
					eventReward.CreateFromServerData(progressRewards[num2]);
					m_progressRewards[num] = eventReward;
					num++;
				}
				SortRewards(m_progressRewards);
			}
			progressRewards = serverData.Rewards;
			if (progressRewards.Length > 0)
			{
				m_rankingRewards = new EventReward[progressRewards.Length];
				int num3 = 0;
				for (int num4 = 0; num4 < progressRewards.Length; num4++)
				{
					EventReward eventReward2 = new EventReward();
					eventReward2.CreateFromServerData(progressRewards[num4]);
					m_rankingRewards[num3] = eventReward2;
					num3++;
				}
				SortRewards(m_rankingRewards);
			}
			if (SpritesIncludedInRewards(m_progressRewards) || SpritesIncludedInRewards(m_rankingRewards))
			{
				int num5 = MonoSingleton<FeatureUnlockManager>.Instance.FeatureUnlockedLevel(LanguageStringIdentifier.FEATURE_UNLOCK_SPRITES) + 1;
				if (m_requiredXP < num5)
				{
					m_requiredXP = num5;
				}
			}
			m_bannerImage = serverData.BannerImage;
			m_parameters = new Dictionary<string, string>();
			EventParamPair[] array4 = serverData.Params;
			if (array4.Length > 0)
			{
				for (int num6 = 0; num6 < array4.Length; num6++)
				{
					m_parameters[array4[num6].Key] = array4[num6].Value;
				}
			}
		}

		public void SortRewards(EventReward[] rewards)
		{
			Array.Sort(rewards, (EventReward reward1, EventReward reward2) => reward1.Threshold.CompareTo(reward2.Threshold));
		}

		public void CloseEvent()
		{
			m_state = State.Closed;
		}

		public void SetupNotifications(bool hasStarted, bool enteredEvent)
		{
			if (!(MonoSingleton<EventsController>.Instance != null) || HLTime.GetCurrentTime().CurrentTime.CompareTo(m_expiry) > 0)
			{
				return;
			}
			EventsController.NotificationControl notificationControl = MonoSingleton<EventsController>.Instance.GetNotificationControl(EventClassification, IsMiniProgress());
			if (notificationControl == null)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("action", "GoToPage");
			dictionary.Add("pageName", "events");
			Dictionary<string, string> actionAndParams = dictionary;
			if (!enteredEvent)
			{
				return;
			}
			if (PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.EventIsEnding) && notificationControl.SendAboutToEndNotification)
			{
				DateTime dateTime = m_expiry.AddHours(notificationControl.AboutToEndTimeOffset);
				if (HLTime.GetCurrentTime().CurrentTime.CompareTo(dateTime) < 0)
				{
					bool flag = true;
					if (notificationControl.AboutToEndMaxLocalRestrictionTime > notificationControl.AboutToEndMinLocalRestrictionTime)
					{
						DateTime date = dateTime.Date;
						date -= -TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
						DateTime value = date.AddHours(notificationControl.AboutToEndMinLocalRestrictionTime);
						DateTime value2 = date.AddHours(notificationControl.AboutToEndMaxLocalRestrictionTime);
						if (dateTime.CompareTo(value) < 0 || dateTime.CompareTo(value2) > 0)
						{
							flag = false;
						}
					}
					if (flag && MonoSingleton<EventsController>.Instance.AllowNotification(dateTime))
					{
						LanguageStringIdentifier languageStringIdentifier = notificationControl.AboutToEndNotificationTextId;
						if (languageStringIdentifier == LanguageStringIdentifier.None)
						{
							languageStringIdentifier = LanguageStringIdentifier.NOTIFICATION_EVENT_FINISHING;
						}
						string format = HLLanguage.Strings.GetString(languageStringIdentifier);
						int num = (m_expiry - dateTime).Hours;
						if (num <= 0)
						{
							num = 1;
						}
						string message = string.Format(format, Title, num.ToString());
						MonoSingleton<NotificationManager>.Instance.ScheduleNotification(message, dateTime, NotificationManager.NotificationType.EventIsEnding, "EventId_" + EventId, actionAndParams);
					}
				}
			}
			if (!PlayerState.Instance.IsNotificationEnabled(NotificationManager.NotificationType.CollectPrize) || !notificationControl.SendFinishedNotification)
			{
				return;
			}
			DateTime dateTime2 = m_expiry.AddHours(notificationControl.FinishedTimeOffset);
			if (HLTime.GetCurrentTime().CurrentTime.CompareTo(dateTime2) >= 0)
			{
				return;
			}
			bool flag2 = true;
			if (notificationControl.FinishedMaxLocalRestrictionTime > notificationControl.FinishedMinLocalRestrictionTime)
			{
				DateTime date2 = dateTime2.Date;
				date2 -= -TimeZone.CurrentTimeZone.GetUtcOffset(dateTime2);
				DateTime value3 = date2.AddHours(notificationControl.FinishedMinLocalRestrictionTime);
				DateTime value4 = date2.AddHours(notificationControl.FinishedMaxLocalRestrictionTime);
				if (dateTime2.CompareTo(value3) < 0 || dateTime2.CompareTo(value4) > 0)
				{
					flag2 = false;
				}
			}
			if (flag2 && MonoSingleton<EventsController>.Instance.AllowNotification(dateTime2))
			{
				LanguageStringIdentifier languageStringIdentifier2 = notificationControl.FinishedNotificationTextId;
				if (languageStringIdentifier2 == LanguageStringIdentifier.None)
				{
					languageStringIdentifier2 = LanguageStringIdentifier.NOTIFICATION_EVENT_COMPLETED;
				}
				string format2 = HLLanguage.Strings.GetString(languageStringIdentifier2);
				string message = string.Format(format2, Title);
				MonoSingleton<NotificationManager>.Instance.ScheduleNotification(message, dateTime2, NotificationManager.NotificationType.CollectPrize, "EventId_" + EventId, actionAndParams);
			}
		}

		public void OnPropertyStoreSave(HLPropertyList propertyList, string eventName)
		{
			propertyList.AddProperty(eventName + SaveProperty_EventId, m_eventId);
			if (m_criteria != null)
			{
				propertyList.AddProperty(eventName + SaveProperty_EventCriteria, m_criteria.Key);
			}
			propertyList.AddProperty(eventName + SaveProperty_EventDisplaySlot, m_displaySlot);
			propertyList.AddProperty(eventName + SaveProperty_EventClassification, m_classification);
			propertyList.AddProperty(eventName + SaveProperty_EventRequiredXP, m_requiredXP);
			propertyList.AddProperty(eventName + SaveProperty_EventRequiredCharacter, m_requiredCharacter);
			propertyList.AddProperty(eventName + SaveProperty_EventSpecialLineUp + "[0]", m_specialLineUp[0]);
			propertyList.AddProperty(eventName + SaveProperty_EventSpecialLineUp + "[1]", m_specialLineUp[1]);
			propertyList.AddProperty(eventName + SaveProperty_EventSpecialLineUp + "[2]", m_specialLineUp[2]);
			propertyList.AddProperty(eventName + SaveProperty_EventTitle, m_title);
			propertyList.AddProperty(eventName + SaveProperty_EventInfo, m_info);
			propertyList.AddProperty(eventName + SaveProperty_EventBannerImage, m_bannerImage);
			propertyList.AddProperty(eventName + SaveProperty_EventCost, m_cost);
			propertyList.AddProperty(eventName + SaveProperty_EventStart, m_startTime);
			propertyList.AddProperty(eventName + SaveProperty_EventExpiry, m_expiry);
			propertyList.AddProperty(eventName + SaveProperty_EventState, m_state);
			int num = 0;
			foreach (KeyValuePair<string, string> parameter in m_parameters)
			{
				propertyList.AddProperty(eventName + SaveProperty_EventParameterKey + num, parameter.Key);
				propertyList.AddProperty(eventName + SaveProperty_EventParameterVal + num, parameter.Value);
				num++;
			}
			if (m_progressRewards != null)
			{
				propertyList.AddProperty(eventName + SaveProperty_EventNumProgressRewards, m_progressRewards.Length);
				for (int i = 0; i < m_progressRewards.Length; i++)
				{
					m_progressRewards[i].OnPropertyStoreSave(propertyList, eventName + SaveProperty_EventProgressRewardName + i);
				}
			}
			else
			{
				propertyList.AddProperty(eventName + SaveProperty_EventNumProgressRewards, 0);
			}
			if (m_rankingRewards != null)
			{
				propertyList.AddProperty(eventName + SaveProperty_EventNumRankingRewards, m_rankingRewards.Length);
				for (int j = 0; j < m_rankingRewards.Length; j++)
				{
					m_rankingRewards[j].OnPropertyStoreSave(propertyList, eventName + SaveProperty_EventRankingRewardName + j);
				}
			}
			else
			{
				propertyList.AddProperty(eventName + SaveProperty_EventNumRankingRewards, 0);
			}
		}

		public void OnPropertyStoreLoad(HLPropertyList propertyList, string eventName)
		{
			if (propertyList.PropertyValid(eventName + SaveProperty_EventId))
			{
				m_eventId = propertyList.AsInt(eventName + SaveProperty_EventId);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventCriteria))
			{
				string keyValue = propertyList.AsString(eventName + SaveProperty_EventCriteria);
				m_criteria = MonoSingleton<MissionManager>.Instance.FindMissionCriteria(keyValue);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventDisplaySlot))
			{
				m_displaySlot = propertyList.AsInt(eventName + SaveProperty_EventDisplaySlot);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventClassification))
			{
				string classificationName = propertyList.AsString(eventName + SaveProperty_EventClassification);
				Classification[] array = (Classification[])Enum.GetValues(typeof(Classification));
				m_classification = Array.Find(array, (Classification classificationValue) => classificationValue.ToString().Equals(classificationName));
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventRequiredXP))
			{
				m_requiredXP = propertyList.AsInt(eventName + SaveProperty_EventRequiredXP);
			}
			CharacterDefines.Type[] array2 = (CharacterDefines.Type[])Enum.GetValues(typeof(CharacterDefines.Type));
			if (propertyList.PropertyValid(eventName + SaveProperty_EventRequiredCharacter))
			{
				string characterName = propertyList.AsString(eventName + SaveProperty_EventRequiredCharacter);
				m_requiredCharacter = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(characterName));
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventSpecialLineUp + "[0]"))
			{
				string characterName2 = propertyList.AsString(eventName + SaveProperty_EventSpecialLineUp + "[0]");
				m_specialLineUp[0] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(characterName2));
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventSpecialLineUp + "[1]"))
			{
				string characterName3 = propertyList.AsString(eventName + SaveProperty_EventSpecialLineUp + "[1]");
				m_specialLineUp[1] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(characterName3));
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventSpecialLineUp + "[2]"))
			{
				string characterName4 = propertyList.AsString(eventName + SaveProperty_EventSpecialLineUp + "[2]");
				m_specialLineUp[2] = Array.Find(array2, (CharacterDefines.Type characterValue) => characterValue.ToString().Equals(characterName4));
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventTitle))
			{
				m_title = propertyList.AsString(eventName + SaveProperty_EventTitle);
				m_cachedTitle = null;
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventInfo))
			{
				m_info = propertyList.AsString(eventName + SaveProperty_EventInfo);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventBannerImage))
			{
				m_bannerImage = propertyList.AsString(eventName + SaveProperty_EventBannerImage);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventCost))
			{
				m_cost = propertyList.AsInt(eventName + SaveProperty_EventCost);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventStart))
			{
				string value = propertyList.AsString(eventName + SaveProperty_EventStart);
				m_startTime = Convert.ToDateTime(value);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventExpiry))
			{
				string value2 = propertyList.AsString(eventName + SaveProperty_EventExpiry);
				m_expiry = Convert.ToDateTime(value2);
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventState))
			{
				string stateName = propertyList.AsString(eventName + SaveProperty_EventState);
				State[] array3 = (State[])Enum.GetValues(typeof(State));
				m_state = Array.Find(array3, (State stateValue) => stateValue.ToString().Equals(stateName));
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventNumProgressRewards))
			{
				int num = propertyList.AsInt(eventName + SaveProperty_EventNumProgressRewards);
				if (num > 0)
				{
					m_progressRewards = new EventReward[num];
					for (int num2 = 0; num2 < m_progressRewards.Length; num2++)
					{
						EventReward eventReward = new EventReward();
						m_progressRewards[num2] = eventReward;
						eventReward.OnPropertyStoreLoad(propertyList, eventName + SaveProperty_EventProgressRewardName + num2);
					}
				}
			}
			if (propertyList.PropertyValid(eventName + SaveProperty_EventNumRankingRewards))
			{
				int num3 = propertyList.AsInt(eventName + SaveProperty_EventNumRankingRewards);
				if (num3 > 0)
				{
					m_rankingRewards = new EventReward[num3];
					for (int num4 = 0; num4 < m_rankingRewards.Length; num4++)
					{
						EventReward eventReward2 = new EventReward();
						m_rankingRewards[num4] = eventReward2;
						eventReward2.OnPropertyStoreLoad(propertyList, eventName + SaveProperty_EventRankingRewardName + num4);
					}
				}
			}
			m_parameters = new Dictionary<string, string>();
			for (int num5 = 0; propertyList.PropertyValid(eventName + SaveProperty_EventParameterKey + num5); num5++)
			{
				string key = propertyList.AsString(eventName + SaveProperty_EventParameterKey + num5);
				string value3 = propertyList.AsString(eventName + SaveProperty_EventParameterVal + num5);
				m_parameters[key] = value3;
			}
		}

		private bool SpritesIncludedInRewards(EventReward[] rewards)
		{
			if (rewards != null)
			{
				for (int i = 0; i < rewards.Length; i++)
				{
					for (int j = 0; j < rewards[i].NumRewards; j++)
					{
						string reward = rewards[i].GetReward(j);
						if (reward == "SpriteBox")
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}
}
