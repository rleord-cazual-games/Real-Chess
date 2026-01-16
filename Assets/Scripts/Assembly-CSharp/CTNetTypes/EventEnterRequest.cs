namespace CTNetTypes
{
	public class EventEnterRequest : HLNetSerializableObject
	{
		private int m_eventId;

		public int EventId
		{
			get
			{
				return m_eventId;
			}
			set
			{
				m_eventId = value;
			}
		}

		public EventEnterRequest()
		{
			m_eventId = 0;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("eventId", m_eventId, false))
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
			if (!objectMap.deserialize("eventId", out m_eventId, false))
			{
				return false;
			}
			return true;
		}

		public static EventEnterRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			EventEnterRequest eventEnterRequest = new EventEnterRequest();
			if (!eventEnterRequest.deserialize(objectMap))
			{
				return null;
			}
			return eventEnterRequest;
		}
	}
}
