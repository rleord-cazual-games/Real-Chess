using System;
using System.Collections.Generic;
using CTNetTypes;
using SonicDash;
using SonicDash.Events;

public class ServerDispatchEvents : MonoSingleton<ServerDispatchEvents>
{
	private string m_eventsHash = "none";

	private List<EventDefinition> m_eventDefinitions;

	private int m_playerRank;

	private int m_goalsReached;

	private int m_goalsReachedAcc;

	private const string SaveProperty_PlayerRank = "ServerDispatchEvents_PlayerRank";

	private const string SaveProperty_EventsHash = "ServerDispatchEvents_EventsHash";

	private const string SaveProperty_GoalsReached = "ServerDispatchEvents_GoalsReached";

	public List<EventDefinition> EventDefinitions
	{
		get
		{
			return m_eventDefinitions;
		}
	}

	public int PlayerRank
	{
		get
		{
			return m_playerRank;
		}
	}

	private ServerDispatchEvents()
	{
		m_eventDefinitions = new List<EventDefinition>();
		m_playerRank = 0;
		m_goalsReachedAcc = 0;
		m_goalsReached = 0;
	}

	private void Start()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
		HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
	}

	private void Update()
	{
	}

	public void OnLogin(LoginResponse loginResponse)
	{
		if (loginResponse.PlayerRank != m_playerRank)
		{
			m_playerRank = loginResponse.PlayerRank;
			HLEventDispatch.GenerateEvent("EventPlayerRankChanged");
		}
		RefreshEvents(loginResponse.EventsHash);
	}

	public void OnKeepAlive(KeepAliveResponse keepAliveResponse)
	{
		RefreshEvents(keepAliveResponse.EventsHash);
		if (keepAliveResponse.PlayerRank != m_playerRank)
		{
			m_playerRank = keepAliveResponse.PlayerRank;
			HLEventDispatch.GenerateEvent("EventPlayerRankChanged");
		}
	}

	public void RefreshEvents(string eventsHash)
	{
		if (m_eventsHash == eventsHash)
		{
			HLEventDispatch.GenerateEvent("EventDataUpToDate");
		}
		else
		{
			StartCoroutine(CTNetGetEvents.send(GetEventsCallback));
		}
	}

	private void GetEventsCallback(int status, object value)
	{
		if (status != 0)
		{
			return;
		}
		EventsFetchResponse eventsFetchResponse = value as EventsFetchResponse;
		List<EventDefinition> list = new List<EventDefinition>();
		using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Removing Expired Entered Events"))
		{
			for (int i = 0; i < eventsFetchResponse.Events.Length; i++)
			{
				EventDef serverData = eventsFetchResponse.Events[i];
				EventDefinition eventDefinition = new EventDefinition();
				eventDefinition.CreateFromServerData(serverData);
				bool flag = !eventDefinition.IsClosed && eventDefinition.TimeUntilStart.TotalHours < 24.0;
				if (eventDefinition.IsClosed && MonoSingleton<EventsController>.Instance.HasEvent(eventDefinition.EventId))
				{
					flag = true;
				}
				if (!flag && MonoSingleton<EventsController>.Instance.HasEnteredEvent(eventDefinition.EventId))
				{
					if ((DateTime.Now - eventDefinition.Expiry).Days < 2)
					{
						flag = true;
					}
					else
					{
						playerStateWriter.PlayerState.RemoveEnteredEvent(eventDefinition.EventId);
					}
				}
				if (flag)
				{
					list.Add(eventDefinition);
				}
			}
		}
		m_eventsHash = eventsFetchResponse.EventsHash;
		m_eventDefinitions = list;
		HLEventDispatch.GenerateEvent("EventDefinitionsUpdated");
	}

	public void EnterEvent(int eventId)
	{
		EventEnterRequest eventEnterRequest = new EventEnterRequest();
		eventEnterRequest.EventId = eventId;
		StartCoroutine(CTNetEventEnter.send(eventEnterRequest, EventEnterCallback));
	}

	private void EventEnterCallback(int status, object value)
	{
		if (status == 0)
		{
			EventEnterResponse eventEnterResponse = value as EventEnterResponse;
			if (eventEnterResponse.EnterStatus == 0)
			{
				HLEventDispatch.GenerateEvent("EnterEventResponse", eventEnterResponse.EnterStatus);
				EventDataResponse eventDataResponse = new EventDataResponse();
				eventDataResponse.EventDatas = new EventData[1];
				eventDataResponse.EventDatas[0] = eventEnterResponse.EventData;
				HLEventDispatch.GenerateEvent("EventDataUpdated", eventDataResponse);
			}
			else
			{
				HLEventDispatch.GenerateEvent("EnterEventResponse", eventEnterResponse.EnterStatus);
			}
		}
		else
		{
			HLEventDispatch.GenerateEvent("EnterEventResponse", 3);
		}
	}

	public void AddGoalsReached(int numGoalsReached)
	{
		m_goalsReachedAcc += numGoalsReached;
	}

	public void EventDataFetch(int eventId)
	{
		EventDataRequest eventDataRequest = new EventDataRequest();
		eventDataRequest.Events = new int[1];
		eventDataRequest.Events[0] = eventId;
		StartCoroutine(CTNetEventData.send(eventDataRequest, EventDataCallback));
	}

	public void EventsDataFetch(int[] eventIdList)
	{
		if (eventIdList == null || eventIdList.Length == 0)
		{
			return;
		}
		EventDataRequest eventDataRequest = new EventDataRequest();
		eventDataRequest.Events = eventIdList;
		StartCoroutine(CTNetEventData.send(eventDataRequest, EventDataCallback));
		if (m_goalsReachedAcc > 0)
		{
			if (m_goalsReached < 1)
			{
				ServerDispatch.ForceKeepAlive();
			}
			m_goalsReached += m_goalsReachedAcc;
			m_goalsReachedAcc = 0;
		}
	}

	private void EventDataCallback(int status, object value)
	{
		if (status == 0)
		{
			EventDataResponse parameter = value as EventDataResponse;
			HLEventDispatch.GenerateEvent("EventDataUpdated", parameter);
		}
	}

	private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
	{
		propertyList.AddProperty("ServerDispatchEvents_PlayerRank", m_playerRank);
		propertyList.AddProperty("ServerDispatchEvents_EventsHash", m_eventsHash);
		propertyList.AddProperty("ServerDispatchEvents_GoalsReached", m_goalsReached);
	}

	private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
	{
		if (propertyList.PropertyValid("ServerDispatchEvents_PlayerRank"))
		{
			m_playerRank = propertyList.AsInt("ServerDispatchEvents_PlayerRank");
		}
		if (propertyList.PropertyValid("ServerDispatchEvents_EventsHash"))
		{
			m_eventsHash = propertyList.AsString("ServerDispatchEvents_EventsHash");
		}
		if (propertyList.PropertyValid("ServerDispatchEvents_GoalsReached"))
		{
			m_goalsReached = propertyList.AsInt("ServerDispatchEvents_GoalsReached");
			m_goalsReachedAcc = 0;
		}
	}
}
