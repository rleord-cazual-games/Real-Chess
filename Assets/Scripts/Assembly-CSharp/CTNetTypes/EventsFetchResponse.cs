namespace CTNetTypes
{
	public class EventsFetchResponse : HLNetSerializableObject
	{
		private int m_status;

		private string m_eventsHash;

		private EventDef[] m_events;

		public int Status
		{
			get
			{
				return m_status;
			}
			set
			{
				m_status = value;
			}
		}

		public string EventsHash
		{
			get
			{
				return m_eventsHash;
			}
			set
			{
				m_eventsHash = value;
			}
		}

		public EventDef[] Events
		{
			get
			{
				return m_events;
			}
			set
			{
				m_events = value;
			}
		}

		public EventsFetchResponse()
		{
			m_status = 0;
			m_eventsHash = null;
			m_events = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventsHash", m_eventsHash, false))
			{
				return false;
			}
			if (!objectMap.serialize("events", m_events, false))
			{
				return false;
			}
			return true;
		}

		public HLNetObjectMap toObject()
		{
			HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
			if (!serialize(hLNetObjectMap))
			{
				return null;
			}
			return hLNetObjectMap;
		}

		public bool deserialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.deserialize("status", out m_status, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventsHash", out m_eventsHash, false))
			{
				return false;
			}
			if (!objectMap.deserialize("events", out m_events, false))
			{
				return false;
			}
			return true;
		}

		public static EventsFetchResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			EventsFetchResponse eventsFetchResponse = new EventsFetchResponse();
			if (!eventsFetchResponse.deserialize(objectMap))
			{
				return null;
			}
			return eventsFetchResponse;
		}
	}
}
