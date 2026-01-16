namespace CTNetTypes
{
	public class EventDataResponse : HLNetSerializableObject
	{
		private int m_status;

		private EventData[] m_eventDatas;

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

		public EventData[] EventDatas
		{
			get
			{
				return m_eventDatas;
			}
			set
			{
				m_eventDatas = value;
			}
		}

		public EventDataResponse()
		{
			m_status = 0;
			m_eventDatas = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventDatas", m_eventDatas, false))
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
			if (!objectMap.deserialize("eventDatas", out m_eventDatas, false))
			{
				return false;
			}
			return true;
		}

		public static EventDataResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			EventDataResponse eventDataResponse = new EventDataResponse();
			if (!eventDataResponse.deserialize(objectMap))
			{
				return null;
			}
			return eventDataResponse;
		}
	}
}
