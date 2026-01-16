namespace CTNetTypes
{
	public class EventSegmentEntry : HLNetSerializableObject
	{
		private long m_score;

		private long m_percent;

		private string m_name;

		public long Score
		{
			get
			{
				return m_score;
			}
			set
			{
				m_score = value;
			}
		}

		public long Percent
		{
			get
			{
				return m_percent;
			}
			set
			{
				m_percent = value;
			}
		}

		public string Name
		{
			get
			{
				return m_name;
			}
			set
			{
				m_name = value;
			}
		}

		public EventSegmentEntry()
		{
			m_score = 0L;
			m_percent = 0L;
			m_name = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("score", m_score, false))
			{
				return false;
			}
			if (!objectMap.serialize("percent", m_percent, false))
			{
				return false;
			}
			if (!objectMap.serialize("name", m_name, false))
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
			if (!objectMap.deserialize("score", out m_score, false))
			{
				return false;
			}
			if (!objectMap.deserialize("percent", out m_percent, false))
			{
				return false;
			}
			if (!objectMap.deserialize("name", out m_name, false))
			{
				return false;
			}
			return true;
		}

		public static EventSegmentEntry fromObject(HLNetObjectMapInterface objectMap)
		{
			EventSegmentEntry eventSegmentEntry = new EventSegmentEntry();
			if (!eventSegmentEntry.deserialize(objectMap))
			{
				return null;
			}
			return eventSegmentEntry;
		}
	}
}
