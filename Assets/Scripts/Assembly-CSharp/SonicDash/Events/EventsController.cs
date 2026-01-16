using System;
using System.Collections.Generic;
using CTNetTypes;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.UI;
using SonicDash.UI.Content;
using UnityEngine;

namespace SonicDash.Events
{
	public class EventsController : MonoSingleton<EventsController>
	{
		[Serializable]
		public class NotificationControl
		{
			[SerializeField]
			private EventDefinition.Classification m_classification = EventDefinition.Classification.Daily;

			[SerializeField]
			private bool m_miniProgress;

			[SerializeField]
			private bool m_sendStartNotification = true;

			[SerializeField]
			private float m_startTimeOffsetInHours;

			[SerializeField]
			private float m_startMinLocalRestrictedTime;

			[SerializeField]
			private float m_startMaxLocalRestrictedTime;

			[SerializeField]
			private LanguageStringIdentifier m_startNotificationTextId;

			[SerializeField]
			private bool m_sendAboutToEndNotification;

			[SerializeField]
			private float m_aboutToEndTimeOffsetInHours;

			[SerializeField]
			private float m_aboutToEndMinLocalRestrictedTime;

			[SerializeField]
			private float m_aboutToEndMaxLocalRestrictedTime;

			[SerializeField]
			private LanguageStringIdentifier m_aboutToEndNotificationTextId;

			[SerializeField]
			private bool m_sendFinishedNotification;

			[SerializeField]
			private float m_finishedTimeOffsetInHours;

			[SerializeField]
			private float m_finishedMinLocalRestrictedTime;

			[SerializeField]
			private float m_finishedMaxLocalRestrictedTime;

			[SerializeField]
			private LanguageStringIdentifier m_finishedNotificationTextId;

			public EventDefinition.Classification Classification
			{
				get
				{
					return m_classification;
				}
			}

			public bool IsMiniProgress
			{
				get
				{
					return m_miniProgress;
				}
			}

			public bool SendStartNotification
			{
				get
				{
					return m_sendStartNotification;
				}
			}

			public float StartTimeOffset
			{
				get
				{
					return m_startTimeOffsetInHours;
				}
			}

			public float StartMinLocalRestrictionTime
			{
				get
				{
					return m_startMinLocalRestrictedTime;
				}
			}

			public float StartMaxLocalRestrictionTime
			{
				get
				{
					return m_startMaxLocalRestrictedTime;
				}
			}

			public LanguageStringIdentifier StartNotificationTextId
			{
				get
				{
					return m_startNotificationTextId;
				}
			}

			public bool SendAboutToEndNotification
			{
				get
				{
					return m_sendAboutToEndNotification;
				}
			}

			public float AboutToEndTimeOffset
			{
				get
				{
					return m_aboutToEndTimeOffsetInHours;
				}
			}

			public float AboutToEndMinLocalRestrictionTime
			{
				get
				{
					return m_aboutToEndMinLocalRestrictedTime;
				}
			}

			public float AboutToEndMaxLocalRestrictionTime
			{
				get
				{
					return m_aboutToEndMaxLocalRestrictedTime;
				}
			}

			public LanguageStringIdentifier AboutToEndNotificationTextId
			{
				get
				{
					return m_aboutToEndNotificationTextId;
				}
			}

			public bool SendFinishedNotification
			{
				get
				{
					return m_sendFinishedNotification;
				}
			}

			public float FinishedTimeOffset
			{
				get
				{
					return m_finishedTimeOffsetInHours;
				}
			}

			public float FinishedMinLocalRestrictionTime
			{
				get
				{
					return m_finishedMinLocalRestrictedTime;
				}
			}

			public float FinishedMaxLocalRestrictionTime
			{
				get
				{
					return m_finishedMaxLocalRestrictedTime;
				}
			}

			public LanguageStringIdentifier FinishedNotificationTextId
			{
				get
				{
					return m_finishedNotificationTextId;
				}
			}

			public NotificationControl(EventDefinition.Classification classification, bool miniProgress, bool startNotification, float startOffset, float startMinTime, float startMaxTime, bool endSoonNotification, float endSoonOffset, float endSoonMinTime, float endSoonMaxTime, bool finishedNotification, float finishedOffset, float finishedMinTime, float finishedMaxTime)
			{
				m_classification = classification;
				m_miniProgress = miniProgress;
				m_sendStartNotification = startNotification;
				m_startTimeOffsetInHours = startOffset;
				m_startMinLocalRestrictedTime = startMinTime;
				m_startMaxLocalRestrictedTime = startMaxTime;
				m_startNotificationTextId = LanguageStringIdentifier.None;
				m_sendAboutToEndNotification = endSoonNotification;
				m_aboutToEndTimeOffsetInHours = endSoonOffset;
				m_aboutToEndMinLocalRestrictedTime = endSoonMinTime;
				m_aboutToEndMaxLocalRestrictedTime = endSoonMaxTime;
				m_aboutToEndNotificationTextId = LanguageStringIdentifier.None;
				m_sendFinishedNotification = finishedNotification;
				m_finishedTimeOffsetInHours = finishedOffset;
				m_finishedMinLocalRestrictedTime = finishedMinTime;
				m_finishedMaxLocalRestrictedTime = finishedMaxTime;
				m_finishedNotificationTextId = LanguageStringIdentifier.None;
			}
		}

		[Serializable]
		public class RankDisplayData
		{
			public Sprite m_sprite;

			public LanguageStringIdentifier m_stringId;

			public int m_level;
		}

		private class RefreshEventData
		{
			public float m_timeLeft;

			public int m_eventId;

			public bool m_forceKeepAlive;
		}

		private static string SaveProperty_NumEvents = "Events_Count";

		private static string SaveProperty_NumProcessedMessages = "Processed_Messages_Count";

		private static string SaveProperty_EventMessage = "Event_Message_";

		[SerializeField]
		private float m_eventRefreshTime = 128f;

		[SerializeField]
		private float m_eventHurryUpWarningTime = 128f;

		[SerializeField]
		private float m_eventNotificationThresholdInHours = 24f;

		[SerializeField]
		private float m_miniProgressEventDisplayFinishedTimeInHours = 0.1666667f;

		[SerializeField]
		private float m_miniProgressEventThresholdInHours = 4f;

		[SerializeField]
		private float m_maxiProgressEventDisplayFinishedTimeInHours = 4f;

		[SerializeField]
		private float m_timeAfterFirstEventUntilNotificationsAllowed = 4f;

		[SerializeField]
		private bool m_useDisplaySlotsFromServer;

		[SerializeField]
		private NotificationControl[] m_notificationControl = new NotificationControl[5]
		{
			new NotificationControl(EventDefinition.Classification.Daily, false, true, 9.5f, 0f, 0f, false, 0f, 0f, 0f, false, 0f, 0f, 0f),
			new NotificationControl(EventDefinition.Classification.Global, false, false, 0f, 0f, 0f, false, 0f, 0f, 0f, false, 0f, 0f, 0f),
			new NotificationControl(EventDefinition.Classification.Ranking, false, false, 0f, 0f, 0f, false, 0f, 0f, 0f, true, 0f, 10f, 22f),
			new NotificationControl(EventDefinition.Classification.Progress, true, false, 0f, 0f, 0f, false, 0f, 0f, 0f, false, 0f, 0f, 0f),
			new NotificationControl(EventDefinition.Classification.Progress, false, false, 0f, 0f, 0f, true, -1.5f, 0f, 0f, false, 0f, 0f, 0f)
		};

		private static readonly int MaxLeagues = 7;

		private static readonly int MaxDivsPerLeague = 3;

		public static readonly int MaxRankIcons = MaxLeagues * MaxDivsPerLeague;

		public RankDisplayData[] m_rankDisplayData = new RankDisplayData[MaxRankIcons];

		public Sprite[] m_bannerSprites;

		private List<Event> m_events;

		private List<RefreshEventData> m_delayedRefreshEvents = new List<RefreshEventData>();

		private List<long> m_processedMessages = new List<long>();

		private Event m_eventRunEnded;

		private Event m_lastActiveEvent;

		private int m_newEvents;

		private bool m_refreshEvents;

		private bool m_firstRefreshComplete;

		private bool m_refreshNotifications;

		private bool m_askToEnableEventFinishNotification;

		private DateTime m_lastRefresh;

		private static List<EventDefinition.Classification> s_eventOrder = new List<EventDefinition.Classification>
		{
			EventDefinition.Classification.Daily,
			EventDefinition.Classification.Progress,
			EventDefinition.Classification.Ranking,
			EventDefinition.Classification.Global
		};

		public Event EventRunEnded
		{
			get
			{
				return m_eventRunEnded;
			}
			set
			{
				m_eventRunEnded = value;
			}
		}

		public Event LastActiveEvent
		{
			get
			{
				return m_lastActiveEvent;
			}
			set
			{
				m_lastActiveEvent = value;
			}
		}

		public float EventRefreshTime
		{
			get
			{
				return m_eventRefreshTime;
			}
		}

		public float EventHurryUpWarningTime
		{
			get
			{
				return m_eventHurryUpWarningTime;
			}
		}

		public float EventNotificationThresholdInHours
		{
			get
			{
				return m_eventNotificationThresholdInHours;
			}
		}

		public bool AskToEnableEventFinishNotification
		{
			get
			{
				return m_askToEnableEventFinishNotification;
			}
			set
			{
				m_askToEnableEventFinishNotification = value;
			}
		}

		public float MiniProgressEventThresholdTimeInHours
		{
			get
			{
				return m_miniProgressEventThresholdInHours;
			}
		}

		public bool HasEverEnteredEvent
		{
			get
			{
				return PlayerState.Instance.FirstEventPlayTime != DateTime.MinValue;
			}
		}

		public DateTime FirstEventPlayTime
		{
			get
			{
				return PlayerState.Instance.FirstEventPlayTime;
			}
		}

		public bool HasEnteredEvent(int eventId)
		{
			return PlayerState.Instance != null && PlayerState.Instance.EnteredEvents.Contains(eventId);
		}

		public NotificationControl GetNotificationControl(EventDefinition.Classification classification, bool miniProgress)
		{
			for (int i = 0; i < m_notificationControl.Length; i++)
			{
				if (m_notificationControl[i].Classification == classification && (classification != EventDefinition.Classification.Progress || m_notificationControl[i].IsMiniProgress == miniProgress))
				{
					return m_notificationControl[i];
				}
			}
			return null;
		}

		protected override void Awake()
		{
			base.Awake();
			m_events = new List<Event>(32);
		}

		private void Start()
		{
			m_refreshEvents = false;
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("EventDefinitionsUpdated", this);
			HLEventDispatch.RegisterInterest("EventDataUpdated", this);
			HLEventDispatch.RegisterInterest("OnInboxMessagesHasNewMessage", this);
			HLEventDispatch.RegisterInterest("OnInboxMessagesFetched", this);
			HLEventDispatch.RegisterInterest("CutsceneFinished", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		}

		public void OnApplicationPause(bool pause)
		{
			if (!pause)
			{
				RefreshEvents();
			}
		}

		private void Event_CutsceneFinished()
		{
			if (MonoSingleton<EventsController>.Instance.HasEnrolledEvent())
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_event);
			}
		}

		private void Update()
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				Event obj = m_events[i];
				obj.Update();
			}
			FirstTimeRefresh();
			if (ServerDispatch.IsServerOnline())
			{
				if (m_refreshEvents)
				{
					List<int> list = new List<int>(PlayerState.Instance.EnteredEvents);
					for (int j = 0; j < m_events.Count; j++)
					{
						Event obj2 = m_events[j];
						if (obj2.HasStarted() && !obj2.HasFinished() && obj2.EventClassification == EventDefinition.Classification.Global && !list.Contains(obj2.EventId))
						{
							list.Add(obj2.EventId);
						}
					}
					if (list.Count > 0)
					{
						MonoSingleton<ServerDispatchEvents>.Instance.EventsDataFetch(list.ToArray());
					}
					m_refreshEvents = false;
					m_lastRefresh = HLTime.GetCurrentTime().CurrentTime;
				}
				else if (m_lastRefresh.CompareTo(DateTime.MinValue) != 0 && (HLTime.GetCurrentTime().CurrentTime - m_lastRefresh).TotalSeconds > 256.0)
				{
					m_refreshEvents = true;
				}
				for (int k = 0; k < m_delayedRefreshEvents.Count; k++)
				{
					RefreshEventData refreshEventData = m_delayedRefreshEvents[k];
					refreshEventData.m_timeLeft -= Time.deltaTime;
					if (refreshEventData.m_timeLeft <= 0f)
					{
						if (refreshEventData.m_forceKeepAlive)
						{
							ServerDispatch.ForceKeepAlive();
						}
						MonoSingleton<ServerDispatchEvents>.Instance.EventDataFetch(refreshEventData.m_eventId);
						m_delayedRefreshEvents.Remove(refreshEventData);
					}
				}
			}
			if (m_refreshNotifications)
			{
				MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.EventIsEnding);
				MonoSingleton<NotificationManager>.Instance.CancelNotifications(NotificationManager.NotificationType.CollectPrize);
				for (int l = 0; l < m_events.Count; l++)
				{
					m_events[l].SetupNotifications();
				}
				m_refreshNotifications = false;
			}
		}

		public int GetNewEventCount()
		{
			return m_newEvents;
		}

		public void ClearNumNewEvents()
		{
			m_newEvents = 0;
		}

		public void StartEventRun(Event runEvent)
		{
			MonoSingleton<PlayerStats>.Instance.ResetStatsPerRun();
			runEvent.Enrol();
			if (!MonoSingleton<EventsController>.Instance.HasEnteredEvent(runEvent.EventId))
			{
				switch (runEvent.EventClassification)
				{
				case EventDefinition.Classification.Progress:
					Telemetry.A13_ProgressEventAction(runEvent, "Event Start");
					Telemetry.A14_LeaderboardEventAction(runEvent, "Event Start");
					break;
				case EventDefinition.Classification.Ranking:
					Telemetry.A15_RankingEventAction(runEvent, "Event Start");
					break;
				case EventDefinition.Classification.Global:
					Telemetry.A16_GlobalEventAction(runEvent, "Event Start");
					break;
				case EventDefinition.Classification.Daily:
					Telemetry.A17_DailyEventAction(runEvent, "Event Start");
					break;
				}
			}
		}

		private void SortEvents()
		{
			m_events.Sort(delegate(Event event1, Event event2)
			{
				int num = s_eventOrder.FindIndex((EventDefinition.Classification eventClassification) => eventClassification.Equals(event1.EventClassification));
				int num2 = s_eventOrder.FindIndex((EventDefinition.Classification eventClassification) => eventClassification.Equals(event2.EventClassification));
				if (num != num2)
				{
					return num - num2;
				}
				float num3 = (float)event1.Duration.TotalSeconds;
				float num4 = (float)event2.Duration.TotalSeconds;
				int num5 = (int)(num3 - num4);
				if (num5 != 0)
				{
					return num5;
				}
				if (!event1.HasExpired())
				{
					if (event2.HasExpired())
					{
						return -1;
					}
					return event1.TimeRemaining.CompareTo(event2.TimeRemaining);
				}
				return (!event2.HasExpired()) ? 1 : event2.TimeRemaining.CompareTo(event1.TimeRemaining);
			});
		}

		public Event GetEvent(int idx)
		{
			if (idx < 0)
			{
				return m_eventRunEnded;
			}
			if (idx < m_events.Count)
			{
				return m_events[idx];
			}
			return null;
		}

		public Event GetLastEventRun()
		{
			return m_eventRunEnded;
		}

		public int GetNumEvents()
		{
			return m_events.Count;
		}

		public bool HasActiveEvents(EventDefinition.Classification classification)
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				Event obj = m_events[i];
				if (obj.EventClassification == classification && !obj.HasExpired())
				{
					return true;
				}
			}
			return false;
		}

		public bool HasEvent(int eventId)
		{
			if (FindEvent(eventId) != null)
			{
				return true;
			}
			return false;
		}

		public string GetEnrolledEventTitle()
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				Event obj = m_events[i];
				if (obj.Enrolled)
				{
					return obj.Title;
				}
			}
			return string.Empty;
		}

		public Event GetEventWithInterstitial()
		{
			List<Event> list = new List<Event>();
			GetVisibleEvents(list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].ShowInterstitial)
				{
					return list[i];
				}
			}
			return null;
		}

		public Event GetEventForLandingScreenEventButton()
		{
			List<Event> list = new List<Event>();
			GetVisibleEvents(list);
			if (list.Count > 0)
			{
				TimeSpan timeSpan = DateTime.Now - Utilities.FromUnixTime(0L);
				int index = 0;
				for (int i = 0; i < list.Count; i++)
				{
					if (!list[i].HasExpired() && list[i].TimeRemaining < timeSpan)
					{
						timeSpan = list[i].TimeRemaining;
						index = i;
					}
				}
				return list[index];
			}
			return null;
		}

		public List<Event> GetEventListWithInterstitial()
		{
			List<Event> list = new List<Event>();
			GetVisibleEvents(list);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (!list[num].ShowInterstitial)
				{
					list.RemoveAt(num);
				}
			}
			return list;
		}

		public Event GetEventWithInterstitialById(string contentId)
		{
			List<Event> list = new List<Event>();
			GetVisibleEvents(list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Def.ContentId == contentId)
				{
					return list[i];
				}
			}
			return null;
		}

		public void GetVisibleEvents(List<Event> visibleEvents)
		{
			if (m_useDisplaySlotsFromServer)
			{
				Event[] array = new Event[32];
				visibleEvents.Clear();
				for (int i = 0; i < m_events.Count; i++)
				{
					Event obj = m_events[i];
					int displaySlot = obj.Def.DisplaySlot;
					if (displaySlot < 0 || displaySlot >= 32)
					{
						continue;
					}
					if (array[displaySlot] != null)
					{
						Event obj2 = array[displaySlot];
						bool flag = obj2.HasStarted() && !obj2.HasFinished();
						bool flag2 = MonoSingleton<EventsController>.Instance.HasEnteredEvent(obj2.EventId);
						bool flag3 = obj2.HasFinished();
						if (flag && flag2)
						{
							continue;
						}
						bool flag4 = obj.HasStarted() && !obj.HasFinished();
						bool flag5 = MonoSingleton<EventsController>.Instance.HasEnteredEvent(obj.EventId);
						bool flag6 = obj.HasFinished();
						if ((!flag4 || !flag5) && ((flag && !flag4) || (flag2 && !flag5) || (!flag3 && flag6)))
						{
							continue;
						}
					}
					array[displaySlot] = obj;
				}
				for (int j = 0; j < 32; j++)
				{
					if (array[j] != null)
					{
						visibleEvents.Add(array[j]);
					}
				}
			}
			else
			{
				visibleEvents.Clear();
				Event obj3 = FindVisibleEventbyType(EventDefinition.Classification.Daily);
				if (obj3 != null)
				{
					visibleEvents.Add(obj3);
				}
				obj3 = FindVisibleEventbyType(EventDefinition.Classification.Progress, 0f, m_miniProgressEventThresholdInHours, m_miniProgressEventDisplayFinishedTimeInHours);
				if (obj3 != null)
				{
					visibleEvents.Add(obj3);
				}
				obj3 = FindVisibleEventbyType(EventDefinition.Classification.Progress, m_miniProgressEventThresholdInHours, 0f, m_maxiProgressEventDisplayFinishedTimeInHours);
				if (obj3 != null)
				{
					visibleEvents.Add(obj3);
				}
				obj3 = FindVisibleEventbyType(EventDefinition.Classification.Ranking);
				if (obj3 != null)
				{
					visibleEvents.Add(obj3);
				}
				obj3 = FindVisibleEventbyType(EventDefinition.Classification.Global);
				if (obj3 != null)
				{
					visibleEvents.Add(obj3);
				}
			}
		}

		public bool HasEnrolledEvent()
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				Event obj = m_events[i];
				if (obj.Enrolled)
				{
					return true;
				}
			}
			return false;
		}

		public void RefreshEvents()
		{
			if (m_lastRefresh.CompareTo(DateTime.MinValue) == 0)
			{
				m_refreshEvents = true;
				return;
			}
			DateTime currentTime = HLTime.GetCurrentTime().CurrentTime;
			if ((currentTime - m_lastRefresh).TotalSeconds > 256.0)
			{
				m_refreshEvents = true;
			}
		}

		public void FirstTimeRefresh()
		{
			if (ServerDispatch.IsServerOnline() && !m_firstRefreshComplete)
			{
				m_firstRefreshComplete = true;
				m_refreshEvents = true;
			}
		}

		public void DelayedRefreshEventData(int eventId, float delay, bool forceKeepAlive = false)
		{
			RefreshEventData refreshEventData = new RefreshEventData();
			refreshEventData.m_eventId = eventId;
			refreshEventData.m_timeLeft = delay;
			refreshEventData.m_forceKeepAlive = forceKeepAlive;
			m_delayedRefreshEvents.Add(refreshEventData);
		}

		public bool AllowNotification(DateTime time)
		{
			if (!MonoSingleton<EventsController>.Instance.HasEverEnteredEvent || time - MonoSingleton<EventsController>.Instance.FirstEventPlayTime < TimeSpan.FromHours(m_timeAfterFirstEventUntilNotificationsAllowed))
			{
				return false;
			}
			return true;
		}

		private void Event_StartRunning()
		{
			m_eventRunEnded = null;
		}

		private void Event_EventDefinitionsUpdated()
		{
			m_newEvents = 0;
			List<EventDefinition> eventDefinitions = MonoSingleton<ServerDispatchEvents>.Instance.EventDefinitions;
			for (int i = 0; i < eventDefinitions.Count; i++)
			{
				if (eventDefinitions[i].IsValid)
				{
					Event obj = FindEvent(eventDefinitions[i].EventId);
					if (obj == null)
					{
						Event obj2 = new Event(eventDefinitions[i]);
						LoadEventBannerImage(obj2);
						m_events.Add(obj2);
						m_newEvents++;
					}
					else
					{
						obj.UpdateDefinition(eventDefinitions[i]);
						LoadEventBannerImage(obj);
					}
				}
			}
			List<Event> list = new List<Event>();
			for (int j = 0; j < m_events.Count; j++)
			{
				int checkEventId = m_events[j].EventId;
				if (eventDefinitions.Find((EventDefinition eventDef) => eventDef.EventId == checkEventId) == null)
				{
					list.Add(m_events[j]);
				}
			}
			for (int num = 0; num < list.Count; num++)
			{
				m_events.Remove(list[num]);
			}
			List<int> list2 = new List<int>();
			for (int num2 = 0; num2 < PlayerState.Instance.EnteredEvents.Count; num2++)
			{
				bool flag = true;
				int num3 = PlayerState.Instance.EnteredEvents[num2];
				for (int num4 = 0; num4 < m_events.Count; num4++)
				{
					if (!flag)
					{
						break;
					}
					if (m_events[num4].EventId == num3)
					{
						flag = false;
					}
				}
				if (flag)
				{
					list2.Add(num3);
				}
			}
			if (list2.Count > 0)
			{
				using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Removing Dead Entered Events"))
				{
					for (int num5 = 0; num5 < list2.Count; num5++)
					{
						playerStateWriter.PlayerState.RemoveEnteredEvent(list2[num5]);
					}
				}
			}
			SortEvents();
		}

		public void Event_EventDataUpdated(EventDataResponse response)
		{
			m_refreshNotifications = true;
			for (int i = 0; i < response.EventDatas.Length; i++)
			{
				int eventId = response.EventDatas[i].EventId;
				Event obj = FindEvent(eventId);
				if (obj == null)
				{
					continue;
				}
				long eventProgress = response.EventDatas[i].EventProgress;
				obj.SetProgress((int)eventProgress);
				bool flag = response.EventDatas[i].EventState == 2;
				if (obj.EventClassification == EventDefinition.Classification.Global)
				{
					obj.SetGlobalProgress(response.EventDatas[i].EventGlobalProgress, response.EventDatas[i].EventGlobalProgressVelocity);
					obj.SetSegments(response.EventDatas[i].Segments);
				}
				else
				{
					obj.SetLeaderboard(response.EventDatas[i].Entries, response.EventDatas[i].RankUpThreshold, flag);
				}
				if (!obj.IsOpen)
				{
					continue;
				}
				if (flag)
				{
					obj.CloseEvent();
					switch (obj.EventClassification)
					{
					case EventDefinition.Classification.Progress:
					{
						if (obj.PercentageComplete() >= 100f)
						{
							Telemetry.A13_ProgressEventAction(obj, "Event Complete");
						}
						else
						{
							Telemetry.A13_ProgressEventAction(obj, "Event Fail");
						}
						int position2;
						int total2;
						obj.LocalPlayerRanking(out position2, out total2);
						int num = obj.CalcRewardIndexFromRank(position2);
						if (num < 0 || num >= obj.GetNumRankingRewards())
						{
							Telemetry.A14_LeaderboardEventAction(obj, "Event Fail");
						}
						break;
					}
					case EventDefinition.Classification.Ranking:
						if (!string.IsNullOrEmpty(obj.LatestReward))
						{
							int position;
							int total;
							obj.LocalPlayerRanking(out position, out total);
							if (position > obj.GetPromotionRank() || obj.PromotionConfirmed)
							{
								Telemetry.A15_RankingEventAction(obj, "Event End");
							}
						}
						break;
					case EventDefinition.Classification.Global:
						if (obj.PercentageComplete() >= 100f)
						{
							Telemetry.A16_GlobalEventAction(obj, "Event Complete");
						}
						else
						{
							Telemetry.A16_GlobalEventAction(obj, "Event Fail");
						}
						break;
					case EventDefinition.Classification.Daily:
						if (obj.PercentageComplete() >= 100f)
						{
							Telemetry.A17_DailyEventAction(obj, "Event Complete");
						}
						else
						{
							Telemetry.A17_DailyEventAction(obj, "Event Fail");
						}
						break;
					}
				}
				else if (obj.HasFinished() && obj.EventClassification != EventDefinition.Classification.Daily)
				{
					float delay = 64f + UnityEngine.Random.Range(0f, 64f);
					MonoSingleton<EventsController>.Instance.DelayedRefreshEventData(obj.EventId, delay, true);
				}
			}
		}

		private void Event_OnInboxMessagesHasNewMessage()
		{
			ProcessServerDispatchMessages((int)ServerDispatchMessages.LastFetchedMessageId);
		}

		private void Event_OnInboxMessagesFetched()
		{
			ProcessServerDispatchMessages(0);
		}

		private void ProcessServerDispatchMessages(int startIndex)
		{
			if (ServerDispatchMessages.Messages == null)
			{
				return;
			}
			for (int i = startIndex; i < ServerDispatchMessages.Messages.Count; i++)
			{
				ServerDispatchMessages.MessageEntry messageEntry = ServerDispatchMessages.Messages[i];
				if (m_processedMessages.Contains(messageEntry.MessageID))
				{
					continue;
				}
				bool flag = false;
				if (messageEntry.MessageType == 2)
				{
					int eventId = messageEntry.EventId;
					Event obj = FindEvent(eventId);
					if (obj != null)
					{
						obj.SetPromotionConfirmed();
						if (!obj.IsOpen && !string.IsNullOrEmpty(obj.LatestReward))
						{
							Telemetry.A15_RankingEventAction(obj, "Event End");
						}
					}
				}
				else if (messageEntry.MessageType == 3)
				{
					int eventId2 = messageEntry.EventId;
					Event obj2 = FindEvent(eventId2);
					if (obj2 != null)
					{
						obj2.SetLatestReward(messageEntry.GiftProductId);
						switch (obj2.EventClassification)
						{
						case EventDefinition.Classification.Progress:
							if (obj2.IsOpen)
							{
								Telemetry.A13_ProgressEventAction(obj2, "Event Reward");
							}
							break;
						case EventDefinition.Classification.Global:
							Telemetry.A16_GlobalEventAction(obj2, "Event Reward");
							break;
						case EventDefinition.Classification.Daily:
							Telemetry.A17_DailyEventAction(obj2, "Event Reward");
							break;
						}
						flag = true;
					}
				}
				else if (messageEntry.MessageType == 4)
				{
					int eventId3 = messageEntry.EventId;
					Event obj3 = FindEvent(eventId3);
					if (obj3 != null)
					{
						obj3.SetLatestReward(messageEntry.GiftProductId);
						switch (obj3.EventClassification)
						{
						case EventDefinition.Classification.Progress:
							Telemetry.A14_LeaderboardEventAction(obj3, "Event Complete");
							break;
						case EventDefinition.Classification.Ranking:
							if (!obj3.IsOpen)
							{
								int position;
								int total;
								obj3.LocalPlayerRanking(out position, out total);
								if (position > obj3.GetPromotionRank() || obj3.PromotionConfirmed)
								{
									Telemetry.A15_RankingEventAction(obj3, "Event End");
								}
							}
							break;
						case EventDefinition.Classification.Global:
							Telemetry.A16_GlobalEventAction(obj3, "Event Reward");
							break;
						}
						flag = true;
					}
				}
				if (flag)
				{
					m_processedMessages.Add(messageEntry.MessageID);
				}
			}
		}

		private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			int num = 0;
			List<int> list = new List<int>();
			for (int i = 0; i < m_events.Count; i++)
			{
				if (!m_events[i].HasExpired() || MonoSingleton<EventsController>.Instance.HasEnteredEvent(m_events[i].EventId))
				{
					num++;
					list.Add(i);
				}
			}
			propertyList.AddProperty(SaveProperty_NumEvents, num);
			for (int j = 0; j < num; j++)
			{
				Event obj = m_events[list[j]];
				string eventName = "Event_" + j;
				obj.OnPropertyStoreSave(propertyList, eventName);
			}
			propertyList.AddProperty(SaveProperty_NumProcessedMessages, m_processedMessages.Count);
			for (int k = 0; k < m_processedMessages.Count; k++)
			{
				propertyList.AddProperty(SaveProperty_EventMessage + k, m_processedMessages[k]);
			}
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			if (propertyList.PropertyValid(SaveProperty_NumEvents))
			{
				int num = propertyList.AsInt(SaveProperty_NumEvents);
				m_refreshNotifications = true;
				for (int i = 0; i < num; i++)
				{
					string eventName = "Event_" + i;
					Event obj = Event.OnPropertyStoreLoad(propertyList, eventName);
					LoadEventBannerImage(obj);
					if (FindEvent(obj.EventId) == null)
					{
						m_events.Add(obj);
					}
				}
			}
			if (propertyList.PropertyValid(SaveProperty_NumProcessedMessages))
			{
				int num2 = propertyList.AsInt(SaveProperty_NumProcessedMessages);
				m_processedMessages.Clear();
				for (int j = 0; j < num2; j++)
				{
					string propertyName = SaveProperty_EventMessage + j;
					if (propertyList.PropertyValid(propertyName))
					{
						long item = propertyList.AsLong(propertyName);
						m_processedMessages.Add(item);
					}
				}
			}
			m_refreshEvents = true;
			SortEvents();
		}

		private void RefreshEventBanners()
		{
			if (MenuSystem.Instance.CurrentPage != null && MenuSystem.Instance.CurrentPage.GetType() == typeof(EventsMenu))
			{
				EventsMenu eventsMenu = (EventsMenu)MenuSystem.Instance.CurrentPage;
				eventsMenu.Refresh();
			}
		}

		private Event FindEvent(EventDefinition definition)
		{
			return FindEvent(definition.EventId);
		}

		private Event FindEvent(int eventId)
		{
			for (int i = 0; i < m_events.Count; i++)
			{
				if (m_events[i].EventId == eventId)
				{
					return m_events[i];
				}
			}
			return null;
		}

		private Event FindVisibleEventbyType(EventDefinition.Classification eventClassification, float minDuration = 0f, float maxDuration = 0f, float showExpireTime = 0f)
		{
			Event obj = null;
			for (int i = 0; i < m_events.Count; i++)
			{
				Event obj2 = m_events[i];
				if (obj2.EventClassification != eventClassification || ((!((float)obj2.Duration.TotalHours < maxDuration) || !(maxDuration > 0f)) && (!((float)obj2.Duration.TotalHours >= minDuration) || !(minDuration > 0f)) && (maxDuration != 0f || minDuration != 0f)))
				{
					continue;
				}
				if (obj2.HasStarted())
				{
					if (!obj2.HasExpired())
					{
						obj = obj2;
					}
					else if (showExpireTime > (float)(0.0 - obj2.TimeRemaining.TotalHours) && obj == null)
					{
						obj = obj2;
					}
				}
				else if (obj == null)
				{
					obj = obj2;
				}
			}
			return obj;
		}

		private void LoadEventBannerImage(Event theEvent)
		{
			string bannerImageName = theEvent.BannerImageName;
			if (m_bannerSprites != null && !string.IsNullOrEmpty(bannerImageName))
			{
				for (int i = 0; i < m_bannerSprites.Length; i++)
				{
					if (bannerImageName.CompareTo(m_bannerSprites[i].name) == 0)
					{
						theEvent.SetBannerImage(m_bannerSprites[i]);
						break;
					}
				}
			}
			if (theEvent.EventClassification != EventDefinition.Classification.Ranking)
			{
				return;
			}
			int num = theEvent.RankAtStart;
			if (num < 0)
			{
				num = MonoSingleton<ServerDispatchEvents>.Instance.PlayerRank;
			}
			if (num >= 0)
			{
				if (num >= MaxRankIcons)
				{
					num = MaxRankIcons - 1;
				}
				theEvent.SetRankImage(m_rankDisplayData[num].m_sprite);
			}
		}

		public string GetEventRankString(int rank)
		{
			if (rank >= MaxRankIcons)
			{
				rank = MaxRankIcons - 1;
			}
			string arg = HLLanguage.Strings.GetString(m_rankDisplayData[rank].m_stringId);
			return string.Format("{0} {1}", arg, m_rankDisplayData[rank].m_level);
		}
	}
}
