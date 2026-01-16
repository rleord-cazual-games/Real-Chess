namespace CTNetTypes
{
	public class EventParamPair : HLNetSerializableObject
	{
		private string m_key;

		private string m_value;

		public string Key
		{
			get
			{
				return m_key;
			}
			set
			{
				m_key = value;
			}
		}

		public string Value
		{
			get
			{
				return m_value;
			}
			set
			{
				m_value = value;
			}
		}

		public EventParamPair()
		{
			m_key = null;
			m_value = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("key", m_key, false))
			{
				return false;
			}
			if (!objectMap.serialize("value", m_value, false))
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
			if (!objectMap.deserialize("key", out m_key, false))
			{
				return false;
			}
			if (!objectMap.deserialize("value", out m_value, false))
			{
				return false;
			}
			return true;
		}

		public static EventParamPair fromObject(HLNetObjectMapInterface objectMap)
		{
			EventParamPair eventParamPair = new EventParamPair();
			if (!eventParamPair.deserialize(objectMap))
			{
				return null;
			}
			return eventParamPair;
		}
	}
}
