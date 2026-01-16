namespace CTNetTypes
{
	public class EventDataRequest : HLNetSerializableObject
	{
		private int[] m_events;

		public int[] Events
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

		public EventDataRequest()
		{
			m_events = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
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
			if (!objectMap.deserialize("events", out m_events, false))
			{
				return false;
			}
			return true;
		}

		public static EventDataRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			EventDataRequest eventDataRequest = new EventDataRequest();
			if (!eventDataRequest.deserialize(objectMap))
			{
				return null;
			}
			return eventDataRequest;
		}
	}
}
