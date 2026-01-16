namespace CTNetTypes
{
	public class EventEnterResponse : HLNetSerializableObject
	{
		public enum EnterType
		{
			Entered = 0,
			EventNotOpen = 1,
			EventNotFound = 2,
			OtherError = 3
		}

		private int m_status;

		private int m_enterStatus;

		private EventData m_eventData;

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

		public int EnterStatus
		{
			get
			{
				return m_enterStatus;
			}
			set
			{
				m_enterStatus = value;
			}
		}

		public EventData EventData
		{
			get
			{
				return m_eventData;
			}
			set
			{
				m_eventData = value;
			}
		}

		public EventEnterResponse()
		{
			m_status = 0;
			m_enterStatus = 0;
			m_eventData = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("enterStatus", m_enterStatus, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventData", m_eventData, true))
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
			if (!objectMap.deserialize("enterStatus", out m_enterStatus, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventData", out m_eventData, true))
			{
				return false;
			}
			return true;
		}

		public static EventEnterResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			EventEnterResponse eventEnterResponse = new EventEnterResponse();
			if (!eventEnterResponse.deserialize(objectMap))
			{
				return null;
			}
			return eventEnterResponse;
		}
	}
}
